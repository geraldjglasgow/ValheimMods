"""The wood mask of each dockside bundle: its UV islands told apart by colour, checked against the seven the workshop painted in tiers.
Values: 0 not wood, 1 sawn wood with its grain down the picture, 2 with its grain across it, 3 bark."""
import struct, sys
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw
import tempfile
ASSETS = Path(__file__).resolve().parents[2] / "Broadside" / "assets"
WORK = Path(tempfile.gettempdir()) / "bs_dockwood"  # the bundles' meshes and textures, written by dump.py
D, A = WORK, ASSETS
TIERED = ["anchor", "beacon", "bell", "creels", "fenders", "mooringpost", "netrack"]


def mesh(name):
    b = (D / f"{name}.mesh").read_bytes(); o = 4; out = []
    for _ in range(struct.unpack_from("<i", b)[0]):
        ls, nv, nt = struct.unpack_from("<iii", b, o); o += 12
        s = b[o:o + ls].decode(); o += ls
        v = np.frombuffer(b, "<f4", nv * 3, o).reshape(-1, 3); o += nv * 12
        n = np.frombuffer(b, "<f4", nv * 3, o).reshape(-1, 3); o += nv * 12
        u = np.frombuffer(b, "<f4", nv * 2, o).reshape(-1, 2); o += nv * 8
        t = np.frombuffer(b, "<i4", nt, o).reshape(-1, 3); o += nt * 4
        out.append((s, v, n, u, t))
    return out


def islands(name, size):
    """Each texel's UV island, -1 where no triangle comes within two texels."""
    ids = np.full((size, size), -1, int); base = 0
    for s, v, n, u, t in mesh(name):
        if s.split("|")[1] != name:
            continue
        key = np.round(u * size * 8).astype(int); _, inv = np.unique(key, axis=0, return_inverse=True); inv = inv.ravel()
        parent = np.arange(inv.max() + 1)
        def find(a):
            while parent[a] != a:
                parent[a] = parent[parent[a]]; a = parent[a]
            return a
        for a, b, c in inv[t]:
            ra, rb, rc = find(a), find(b), find(c); parent[rb] = ra; parent[find(rc)] = ra
        for tri in t:
            i = base + find(inv[tri[0]]); p = np.c_[u[tri][:, 0] * size, (1 - u[tri][:, 1]) * size]
            x0, x1, y0, y1 = int(max(0, p[:, 0].min() - 1)), int(min(size - 1, p[:, 0].max() + 1)), int(max(0, p[:, 1].min() - 1)), int(min(size - 1, p[:, 1].max() + 1))
            if x1 < x0 or y1 < y0:
                continue
            yy, xx = np.mgrid[y0:y1 + 1, x0:x1 + 1]; X, Y = xx + .5, yy + .5
            d = (p[1, 0] - p[0, 0]) * (p[2, 1] - p[0, 1]) - (p[2, 0] - p[0, 0]) * (p[1, 1] - p[0, 1])
            if abs(d) < 1e-9:
                continue
            a = ((X - p[0, 0]) * (p[2, 1] - p[0, 1]) - (p[2, 0] - p[0, 0]) * (Y - p[0, 1])) / d; b = ((p[1, 0] - p[0, 0]) * (Y - p[0, 1]) - (X - p[0, 0]) * (p[1, 1] - p[0, 1])) / d
            e = 0.02; inside = (a >= -e) & (b >= -e) & (a + b <= 1 + e); ids[y0:y1 + 1, x0:x1 + 1][inside] = i
        base += len(parent)
    return ids


def heights(name):
    """Each island's highest corner, as islands() numbers them."""
    size = load(name, "albedo").shape[0]; base = 0; top = {}
    for s, v, n, u, t in mesh(name):
        if s.split("|")[1] != name:
            continue
        key = np.round(u * size * 8).astype(int); _, inv = np.unique(key, axis=0, return_inverse=True); inv = inv.ravel(); parent = np.arange(inv.max() + 1)
        def find(a):
            while parent[a] != a:
                parent[a] = parent[parent[a]]; a = parent[a]
            return a
        for a, b, c in inv[t]:
            ra, rb, rc = find(a), find(b), find(c); parent[rb] = ra; parent[find(rc)] = ra
        for k in range(len(v)):
            i = base + find(inv[k]); top[i] = max(top.get(i, -9), v[k, 1])
        base += len(parent)
    return top


def grow(ids, valid, n):
    for _ in range(n):
        for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)):
            s = np.roll(ids, (dy, dx), (0, 1)); take = (ids < 0) & (s >= 0) & valid; ids = np.where(take, s, ids)
    return ids


def load(name, kind):
    f = D / f"{name}__{name}_{kind}.png"
    return np.asarray(Image.open(f).convert("RGB")).astype(float) if f.exists() else None


def kindof(c, spread):
    """An island's stuff from its median colour: wood, bark, or anything else."""
    r, g, b = c; L = (r + g + b) / 3
    if L < 8:
        return "none"
    rg, gb = (r - g) / L, (g - b) / L
    if L < 48:
        return "dark"          # soot, tar, iron: only wood where a picture says so
    if rg > 0.165 and gb > 0.15:
        return "wood" if rg > 0.24 or gb > 0.29 or L > 125 else "skin"   # brown wood, or browner bark
    if 0.045 < rg and 0.05 < gb < 0.195 and L < 150:
        return "grey"          # weathered wood or bark
    return "other"


def classify(name, force=None):
    al = load(name, "albedo"); me = load(name, "metal"); size = al.shape[0]
    valid = al.sum(2) > 6; ids = grow(islands(name, size), valid, 5)
    out = np.zeros((size, size), np.uint8); rows = []
    order = np.argsort(ids.ravel()); flat = ids.ravel()[order]; cuts = np.r_[np.flatnonzero(np.r_[True, flat[1:] != flat[:-1]]), len(flat)]
    gx, gy = np.abs(np.diff(al.mean(2), axis=1, prepend=0)), np.abs(np.diff(al.mean(2), axis=0, prepend=0))
    for a, b in zip(cuts[:-1], cuts[1:]):
        i = flat[a]
        if i < 0:
            continue
        px = order[a:b]; y, x = np.unravel_index(px, (size, size)); c = al[y, x]; med = np.median(c, 0); k = kindof(med, c.std(0))
        metal = me is not None and (me[y, x, 0] > 100).mean() > 0.4
        k = "metal" if metal else k
        inner = (np.roll(ids, 1, 1)[y, x] == i) & (np.roll(ids, 1, 0)[y, x] == i); flow = not (inner.sum() > 40 and gy[y, x][inner].sum() > 1.45 * gx[y, x][inner].sum())
        rows.append([i, k, med, len(px), int(x.mean()), int(y.mean()), flow, (x, y)])
    return al, me, ids, rows


def sheet(names, file, cols=5, W=380):
    """Each albedo with what is taken for wood coloured by its kind, the rest dimmed."""
    tint = dict(wood=(255, 150, 40), grey=(90, 200, 255), skin=(120, 255, 90), dark=(255, 60, 200))
    im = Image.new("RGB", (cols * (W + 4), ((len(names) + cols - 1) // cols) * (W + 16)), (15, 15, 15)); d = ImageDraw.Draw(im)
    for q, n in enumerate(names):
        al, me, ids, rows = classify("bs_dock_" + n); v = al * 0.45
        for i, k, med, count, cx, cy, flow, (x, y) in rows:
            if k in tint:
                v[y, x] = al[y, x] * 0.6 + np.array(tint[k]) * 0.4
        x, y = (q % cols) * (W + 4), (q // cols) * (W + 16); im.paste(Image.fromarray(v.clip(0, 255).astype(np.uint8)).resize((W, W), 0), (x, y + 14)); d.text((x + 3, y + 1), n, fill=(255, 255, 0))
    im.save(file)


if __name__ == "__main__":
    for n in TIERED:
        name = "bs_dock_" + n; al, me, ids, rows = classify(name); c = np.asarray(Image.open(A / f"{name}_albedo_core.png").convert("RGB")).astype(int); f = np.asarray(Image.open(A / f"{name}_albedo_fine.png").convert("RGB")).astype(int)
        truth = (np.abs(al - c).max(2) > 6) | (np.abs(al - f).max(2) > 6); ok = tot = 0; wrong = []
        for i, k, med, count, cx, cy, flow, (x, y) in rows:
            t = truth[y, x].mean() > 0.5; w = k in ("wood", "grey", "skin"); tot += count; ok += count * (t == w)
            if t != w and count > 12:
                wrong.append((k, med.round().astype(int).tolist(), count, "is wood" if t else "is not"))
        print(f"{n}: {ok / tot * 100:.1f}% of texels right, {len(rows)} islands; wrong: {sorted(wrong, key=lambda q: -q[2])[:9]}")
    if len(sys.argv) > 1:
        rest = [f.name.split(".")[0][8:] for f in sorted(D.glob("*.mesh"))]; rest = [r for r in rest if r not in TIERED and r != "lanternhead"]; print(len(rest), rest)
        sheet(rest[:14], WORK / "mask_a.png"); sheet(rest[14:], WORK / "mask_b.png")
