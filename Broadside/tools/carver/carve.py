"""Carves Broadside's heads and boards and bakes them for the mod (Carvings/CARVINGS.md, "The carver").

    python carve.py [--look folder] [--rough] [--only ram,bear] [--out folder]

Each carving is a distance field (heads.py, boards.py) made into a closed mesh, simplified, checked (closed, outward) and
written to Broadside/Broadside/assets/carvings/<name>.bin, which the mod embeds; --look also draws it from four sides;
--rough only draws it, coarsely and unsimplified, writing nothing. Needs numpy and Pillow.

The file, gzipped, little endian: "BSC1", float the neck's top (0 for a board), ushort corners, ushort triangles, then per corner
three shorts (1/20000 m), three signed bytes (the normal) and two shorts (its place in the wood, 1/8192), then three
ushorts a triangle, its front outward.
"""
import argparse
import gzip
import pathlib
import struct
import sys
import time

import numpy as np

sys.path.insert(0, str(pathlib.Path(__file__).parent))
import boards
import heads
import look
import mesh

OUT = pathlib.Path(__file__).resolve().parents[2] / 'Broadside' / 'assets' / 'carvings'


def carve(name, cell, target):
    if name in heads.HEADS:
        field, (_, low, high, even) = heads.field(name), heads.HEADS[name]
        start, centre, floor = heads.start(name), (0, 0.6, 0.15), True
    else:
        field, (_, low, high, even) = boards.field(name), boards.BOARDS[name]
        start, centre, floor = 0.0, (0, 0, 0), False
    half = np.ceil(high[0] / cell) + 1
    low = (-half * cell, low[1] - 2 * cell, low[2] - 2 * cell)
    high = (half * cell, high[1] + 2 * cell, high[2] + 2 * cell)
    if even:  # a cell's middle on the plane it is mirrored in
        low, high = (low[0] - cell / 2, low[1], low[2]), (high[0] + cell / 2, high[1], high[2])
    v, f = mesh.nets(*mesh.sample(field, low, high, cell), cell)
    if even:
        v[np.abs(v[:, 0]) < 0.3 * cell, 0] = 0
        v, f = mesh.halve(v, f)
    flat = np.abs(v[:, 1 if floor else 2]) < 0.35 * cell
    rim = np.abs(v[:, 0]) < 1e-9
    v = mesh.settle(field, v)
    v[flat, 1 if floor else 2] = 0
    if even:
        v[rim, 0] = 0
    if target:
        v, f = mesh.simplify(v, f, target // 2 if even else target, 0 if even else None)
    if even:
        v, f = mesh.whole(v, f)
    return (*mesh.weld(v, f), start, centre)


def write(path, at, n, uv, f, start):
    data = [b'BSC1', struct.pack('<fHH', start, len(at), len(f))]
    for p, m, t in zip(np.round(at * 20000).astype(int), np.round(n * 127).astype(int), np.round(uv * 8192).astype(int)):
        data.append(struct.pack('<hhhbbbhh', *p, *m, *t))
    data.append(f.astype('<u2').tobytes())  # (b - a) x (c - a) points out, which is a front face in Unity too
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_bytes(gzip.compress(b''.join(data), 9, mtime=0))


def main():
    a = argparse.ArgumentParser()
    a.add_argument('--look')
    a.add_argument('--rough', action='store_true')
    a.add_argument('--only', default='')
    a.add_argument('--out', default=str(OUT))
    a = a.parse_args()
    names = a.only.split(',') if a.only else list(heads.HEADS) + list(boards.BOARDS)
    for name in names:
        began = time.time()
        head = name in heads.HEADS
        target = 0 if a.rough else (heads if head else boards).TRIANGLES.get(name, 4400)
        v, f, start, centre = carve(name, 0.016 if a.rough else 0.0095 if head else 0.008, target)
        at, n, uv, t = mesh.split(v, f, centre=centre)
        open_, litres = mesh.check(v, f)
        print(f'{name}: {len(f)} triangles, {len(at)} corners, {open_} open edges, {litres:.1f} l, {time.time() - began:.0f} s', flush=True)
        if a.look:
            folder = pathlib.Path(a.look)
            folder.mkdir(parents=True, exist_ok=True)
            views = ((35, 10), (90, 5), (0, 5), (205, 15)) if head else ((0, 0), (30, 15), (180, 0), (75, 5))
            look.sheet([look.picture(at, n, t, 400, *view) for view in views], 4).save(folder / f'{name}.png')
        if not a.rough:
            if open_ or litres <= 0 or len(at) > 65000:
                sys.exit(f'{name} is not a closed mesh facing outward; not written')
            write(pathlib.Path(a.out) / f'{name}.bin', at, n, uv, t, start)


if __name__ == '__main__':
    main()
