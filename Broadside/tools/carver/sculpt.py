"""The carver's clay: distance fields on numpy points, joined smoothly, for Broadside's carved heads and boards.

Every function takes points p (N x 3: x across, y up, z the way the carving looks, metres) and gives the distance to a
shape (negative inside). `union`, `cut` and `both` join them with a soft edge k metres wide.
"""
import numpy as np


def union(k, *ds):
    d = ds[0]
    for e in ds[1:]:
        if k <= 0:
            d = np.minimum(d, e)
            continue
        h = np.clip(0.5 + 0.5 * (e - d) / k, 0, 1)
        d = e + (d - e) * h - k * h * (1 - h)
    return d


def cut(k, d, *es):
    for e in es:
        d = -union(k, -d, e)
    return d


def both(k, a, b):
    return -union(k, -a, -b)


def mirror(p):
    q = p.copy()
    q[:, 0] = np.abs(q[:, 0])
    return q


def turn(p, at, axis, degrees):
    """Points in a frame standing at `at`, turned so many degrees about an axis (x, y or z)."""
    a = np.radians(degrees)
    c, s = np.cos(a), np.sin(a)
    r = {'x': [[1, 0, 0], [0, c, -s], [0, s, c]], 'y': [[c, 0, s], [0, 1, 0], [-s, 0, c]], 'z': [[c, -s, 0], [s, c, 0], [0, 0, 1]]}[axis]
    return (p - np.asarray(at)) @ np.asarray(r)


def ball(p, at, r):
    return np.linalg.norm(p - np.asarray(at), axis=1) - r


def egg(p, at, r):
    r = np.asarray(r, float)
    q = (p - np.asarray(at)) / r
    k0 = np.linalg.norm(q, axis=1)
    k1 = np.linalg.norm(q / r, axis=1)
    return np.where(k0 < 1e-6, -r.min(), k0 * (k0 - 1) / np.maximum(k1, 1e-9))


def box(p, at, half, round_=0.0):
    q = np.abs(p - np.asarray(at)) - (np.asarray(half) - round_)
    return np.linalg.norm(np.maximum(q, 0), axis=1) + np.minimum(q.max(axis=1), 0) - round_


def disc(p, at, r, half, round_=0.0, axis=2):
    q = p - np.asarray(at)
    other = [i for i in range(3) if i != axis]
    a = np.linalg.norm(q[:, other], axis=1) - (r - round_)
    b = np.abs(q[:, axis]) - (half - round_)
    return np.minimum(np.maximum(a, b), 0) + np.hypot(np.maximum(a, 0), np.maximum(b, 0)) - round_


def ring(p, at, r, tube, axis=2):
    q = p - np.asarray(at)
    other = [i for i in range(3) if i != axis]
    return np.hypot(np.linalg.norm(q[:, other], axis=1) - r, q[:, axis]) - tube


def tube(p, pts, radii, squash=(1, 1, 1)):
    """A round tube along a line of points, its radius at each; squash thins it along an axis (0.5: half as thick)."""
    s = np.asarray(squash, float)
    q = p / s
    pts = np.asarray(pts, float) / s
    best = np.full(len(p), 1e9)
    for a, b, ra, rb in zip(pts[:-1], pts[1:], radii[:-1], radii[1:]):
        ab = b - a
        t = np.clip(((q - a) @ ab) / max(ab @ ab, 1e-12), 0, 1)
        best = np.minimum(best, np.linalg.norm(q - a - t[:, None] * ab, axis=1) - (ra + (rb - ra) * t))
    return best * s.min()


def curve(points, n=24):
    """A smooth line through the points (Catmull-Rom), n steps between each two."""
    pts = [np.asarray(q, float) for q in points]
    pts = [2 * pts[0] - pts[1]] + pts + [2 * pts[-1] - pts[-2]]
    out = []
    for i in range(1, len(pts) - 2):
        for t in np.linspace(0, 1, n, endpoint=False):
            a, b, c, d = pts[i - 1:i + 3]
            out.append(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t ** 2 + (3 * b - a - 3 * c + d) * t ** 3))
    out.append(pts[-2])
    return np.array(out)


def radii(n, *stops):
    return np.interp(np.linspace(0, 1, n), np.linspace(0, 1, len(stops)), stops)


def slab(p, corners, half):
    """A thin flat plate through a planar outline (3D corners, in order), half its thickness each way."""
    c = np.asarray(corners, float)
    n = np.cross(c[1] - c[0], c[2] - c[0])
    n /= np.linalg.norm(n)
    u = (c[1] - c[0]) / np.linalg.norm(c[1] - c[0])
    v = np.cross(n, u)
    q = p - c[0]
    flat, poly = np.stack([q @ u, q @ v], 1), np.stack([(c - c[0]) @ u, (c - c[0]) @ v], 1)
    d = np.full(len(p), 1e9)
    inside = np.zeros(len(p), bool)
    for i in range(len(poly)):
        a, b = poly[i], poly[(i + 1) % len(poly)]
        ab, ap = b - a, flat - a
        t = np.clip((ap @ ab) / (ab @ ab), 0, 1)
        d = np.minimum(d, np.linalg.norm(ap - t[:, None] * ab, axis=1))
        cross = (a[1] > flat[:, 1]) != (b[1] > flat[:, 1])
        with np.errstate(divide='ignore', invalid='ignore'):
            inside ^= cross & (flat[:, 0] < (b[0] - a[0]) * (flat[:, 1] - a[1]) / (b[1] - a[1]) + a[0])
    e = np.where(inside, -d, d)
    h = np.abs(q @ n) - half
    return np.minimum(np.maximum(e, h), 0) + np.hypot(np.maximum(e, 0), np.maximum(h, 0))


def foot(p):
    """The moulded block every head stands on: 0.42 across, 0.32 along the keel, its shoulder 0.136 up."""
    return union(0.012, box(p, (0, 0.03, 0), (0.21, 0.07, 0.16), 0.012), box(p, (0, 0.105, 0), (0.178, 0.03, 0.135), 0.018))
