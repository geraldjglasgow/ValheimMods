"""A distance field made into a closed mesh (surface nets), simplified (quadric edge collapses) and split for its texture."""
import heapq

import numpy as np


def sample(field, low, high, cell):
    n = np.ceil((np.asarray(high) - np.asarray(low)) / cell).astype(int) + 1
    axes = [low[i] + np.arange(n[i]) * cell for i in range(3)]
    grid = np.stack(np.meshgrid(*axes, indexing='ij'), -1).reshape(-1, 3)
    d = np.concatenate([field(part) for part in np.array_split(grid, max(1, len(grid) // 400000))])
    return d.reshape(n), np.asarray(low, float)


def nets(d, low, cell):
    """Surface nets: a vertex in every cell the surface crosses, a quad (two triangles, outward) for every crossed grid edge."""
    inside = d < 0
    corner = [(i, j, k) for i in (0, 1) for j in (0, 1) for k in (0, 1)]
    size = np.array(d.shape) - 1
    cut = lambda a, c: a[c[0]:c[0] + size[0], c[1]:c[1] + size[1], c[2]:c[2] + size[2]]
    count = sum(cut(inside, c).astype(int) for c in corner)
    cells = np.argwhere((count > 0) & (count < 8))
    number = -np.ones(size, int)
    number[tuple(cells.T)] = np.arange(len(cells))
    total, hits = np.zeros((len(cells), 3)), np.zeros(len(cells))
    for a in corner:
        for axis in range(3):
            if a[axis]:
                continue
            b = tuple(1 if i == axis else a[i] for i in range(3))
            da, db = d[tuple((cells + a).T)], d[tuple((cells + b).T)]
            cross = (da < 0) != (db < 0)
            t = np.where(cross, da / np.where(cross, da - db, 1), 0)
            at = np.array(a, float) + np.outer(t, np.eye(3)[axis])
            total += at * cross[:, None]
            hits += cross
    v = low + (cells + total / hits[:, None]) * cell
    faces = []
    for axis in range(3):
        u, w = (axis + 1) % 3, (axis + 2) % 3
        lead = [slice(1, -1)] * 3
        lead[axis] = slice(0, -1)
        a = inside[tuple(lead)]
        lead[axis] = slice(1, None)
        b = inside[tuple(lead)]
        for flip in (False, True):
            at = np.argwhere((a & ~b) if not flip else (~a & b))
            off = np.ones(3, int)
            off[axis] = 0
            at = at + off
            eu, ew = np.eye(3, dtype=int)[u], np.eye(3, dtype=int)[w]
            q = [number[tuple((at - s * eu - t * ew).T)] for s, t in ((0, 0), (1, 0), (1, 1), (0, 1))]
            if flip:
                q = q[::-1]
            faces += [np.stack([q[0], q[1], q[2]], 1), np.stack([q[0], q[2], q[3]], 1)]
    return v, np.concatenate(faces)


def settle(field, v, steps=3, eps=1e-3):
    """Vertices walked onto the surface along its slope (surface nets round every edge a little)."""
    for _ in range(steps):
        d = field(v)
        g = np.stack([field(v + e) - field(v - e) for e in np.eye(3) * eps], 1) / (2 * eps)
        v = v - np.clip(d, -0.006, 0.006)[:, None] * g / np.maximum((g * g).sum(1), 0.25)[:, None]
    return v


def simplify(v, f, target, plane=None):
    """Quadric edge collapses down to so many triangles; vertices on the plane x = 0 (a half to be mirrored) stay on it."""
    v, f = [np.array(p) for p in v], [list(t) for t in f]
    on = [plane is not None and abs(p[0]) < 1e-6 for p in v]
    q = [np.zeros((4, 4)) for _ in v]
    at = [set() for _ in v]
    for i, t in enumerate(f):
        a, b, c = (v[k] for k in t)
        n = np.cross(b - a, c - a)
        area = np.linalg.norm(n)
        if area > 1e-14:
            e = np.append(n / area, -(n / area) @ a)
            for k in t:
                q[k] += np.outer(e, e) * area
        for k in t:
            at[k].add(i)
    alive, stamp = [True] * len(f), [0] * len(v)
    left, heap = len(f), []

    def plan(a, b):
        m = q[a] + q[b]
        options = [v[a], v[b], (v[a] + v[b]) / 2]
        if on[a] != on[b]:
            options = [v[a] if on[a] else v[b]]
        elif not on[a]:
            try:
                options.append(np.linalg.solve(m[:3, :3] + np.eye(3) * 1e-9, -m[:3, 3]))
            except np.linalg.LinAlgError:
                pass
        best = min(options, key=lambda p: np.append(p, 1) @ m @ np.append(p, 1) + (1 if np.linalg.norm(p - v[a]) > 0.06 else 0))
        cost = max(np.append(best, 1) @ m @ np.append(best, 1), 0) + 1e-7 * np.linalg.norm(v[a] - v[b]) ** 2
        heapq.heappush(heap, (cost, a, b, stamp[a], stamp[b], tuple(best)))

    seen = set()
    for t in f:
        for a, b in ((t[0], t[1]), (t[1], t[2]), (t[2], t[0])):
            if (min(a, b), max(a, b)) not in seen:
                seen.add((min(a, b), max(a, b)))
                plan(min(a, b), max(a, b))
    while left > target and heap:
        _, a, b, sa, sb, to = heapq.heappop(heap)
        if stamp[a] != sa or stamp[b] != sb or not at[a] or not at[b]:
            continue
        to = np.array(to)
        ring = lambda k: {x for i in at[k] for x in f[i]} - {k}
        shared = at[a] & at[b]
        if len(ring(a) & ring(b)) != len(shared) or not shared:
            continue
        if flips(v, f, at[a] - shared, a, to) or flips(v, f, at[b] - shared, b, to):
            continue
        for i in shared:
            alive[i] = False
            left -= 1
            for k in f[i]:
                at[k].discard(i)
        for i in at[b]:
            f[i][f[i].index(b)] = a
        at[a] |= at[b]
        at[b] = set()
        v[a], q[a], on[a] = to, q[a] + q[b], on[a] or on[b]
        stamp[a] += 1
        stamp[b] += 1
        for k in ring(a):
            plan(min(a, k), max(a, k))
    return pack(np.array(v), np.array([t for t, ok in zip(f, alive) if ok]))


def flips(v, f, faces, k, to):
    for i in faces:
        a, b, c = (v[x] for x in f[i])
        d, e, g = (to if x == k else v[x] for x in f[i])
        n, m = np.cross(b - a, c - a), np.cross(e - d, g - d)
        if n @ m < 0.2 * np.linalg.norm(n) * np.linalg.norm(m) or np.linalg.norm(m) < 1e-12:
            return True
    return False


def pack(v, f):
    used, back = np.unique(f, return_inverse=True)
    return v[used], back.reshape(-1, 3)


def halve(v, f):
    """The half at x >= 0 of a mesh sampled evenly about x = 0 (a grid line on it), its rim put on the plane."""
    keep = f[(v[f][:, :, 0] > -1e-9).all(1)]
    v, f = pack(v, keep)
    edges = {}
    for t in f:
        for a, b in ((t[0], t[1]), (t[1], t[2]), (t[2], t[0])):
            edges[(a, b)] = 1
    rim = {k for (a, b) in edges if (b, a) not in edges for k in (a, b)}
    v[list(rim), 0] = 0
    return v, f


def whole(v, f):
    """A half and its mirror image as one closed mesh, joined along x = 0."""
    n = len(v)
    other = np.where(np.abs(v[:, 0]) < 1e-9, np.arange(n), np.arange(n) + n)
    m = v * np.array([-1, 1, 1])
    return pack(np.concatenate([v, m]), np.concatenate([f, other[f][:, ::-1]]))


def weld(v, f, grid=20000):
    """Corners at one place (as the file keeps places) made one, and the faces that leaves without a size dropped."""
    _, first, back = np.unique(np.round(v * grid).astype(int), axis=0, return_index=True, return_inverse=True)
    f = back.reshape(-1)[f]
    return pack(v[first], f[(f[:, 0] != f[:, 1]) & (f[:, 1] != f[:, 2]) & (f[:, 2] != f[:, 0])])


def split(v, f, crease=50, centre=(0, 0.6, 0.2)):
    """Corners with a normal each (smooth but over a crease) and a planar place in the wood by the face's main way."""
    n = np.cross(v[f[:, 1]] - v[f[:, 0]], v[f[:, 2]] - v[f[:, 0]])
    unit = n / np.maximum(np.linalg.norm(n, axis=1), 1e-15)[:, None]
    round_ = [[] for _ in v]
    for i, t in enumerate(f):
        for k in t:
            round_[k].append(i)
    limit = np.cos(np.radians(crease))
    corners, index, out = {}, [], []
    for i, t in enumerate(f):
        axis = int(np.argmax(np.abs(unit[i]) * np.array([1.0, 0.8, 1.0])))
        for k in t:
            near = [j for j in round_[k] if unit[j] @ unit[i] > limit]
            m = n[near].sum(0)
            if np.linalg.norm(m) < 1e-12:  # a sliver with no way of its own takes its largest neighbour's
                m = n[max(round_[k], key=lambda j: np.linalg.norm(n[j]))]
            m /= max(np.linalg.norm(m), 1e-15)
            key = (int(k), axis, *np.round(m * 24).astype(int))
            if key not in corners:
                corners[key] = len(index)
                index.append((k, axis, m))
            out.append(corners[key])
    at = np.array([v[k] for k, _, _ in index])
    way, normals = np.array([a for _, a, _ in index]), np.array([m for _, _, m in index])
    c = at - np.asarray(centre)
    uv = np.where((way == 1)[:, None], c[:, [2, 0]], np.where((way == 0)[:, None], c[:, [1, 2]], c[:, [1, 0]])) * 0.5
    return at, normals, uv, np.array(out).reshape(-1, 3)


def check(v, f):
    """Closed (every edge met once each way) and outward (its volume positive); the volume in litres."""
    edges = {}
    for t in f:
        for a, b in ((t[0], t[1]), (t[1], t[2]), (t[2], t[0])):
            edges[(a, b)] = edges.get((a, b), 0) + 1
    open_ = sum(1 for (a, b), n in edges.items() if edges.get((b, a), 0) != n)
    volume = np.einsum('ij,ij->i', v[f[:, 0]], np.cross(v[f[:, 1]], v[f[:, 2]])).sum() / 6
    return open_, volume * 1000
