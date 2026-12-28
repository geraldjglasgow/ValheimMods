"""Writes assets/bs_dock_<id>_wood.png: the wood of each dockside bundle (masks.py), hand-corrected island by island.
Run dump.py first (UnityPy, numpy, Pillow), then this; the masks are laid over the textures in WORK/masks_all.png to look at.
Palette index 0 not wood, 1 sawn (grain down the picture), 2 sawn (grain across it), 3 bark."""
import sys
import numpy as np
from PIL import Image, ImageDraw
from masks import *

ALL = ("wood", "grey", "skin")
# what counts as wood in each; islands left out by a texel in them (256 px); bark where a pole still has it
RULES = {
    "ironanchor": dict(take=("wood",)), "lanternpole": dict(take=("wood",)), "vane": dict(take=("wood",)),
    "salvage": dict(take=("wood", "skin")), "tarpot": dict(take=("wood", "skin")),
    "sailbolts": dict(take=ALL, under=0.17),
    "noticeboard": dict(drop=[(74, 111)]),
    "pennants": dict(take=("wood",), least=900),
    "hangnet": dict(least=250),
    "sailframe": dict(drop=[(37, 107), (125, 107), (37, 51), (64, 51)]),
    "shieldrack": dict(drop=[(92, 128), (129, 165), (126, 205), (98, 165), (129, 230)]),
    "steambox": dict(drop=[(101, 147)]),
    "pilings": dict(take=ALL + ("dark",), least=300, bark=("dark", "skin", "wood", "grey")),
    "scaffold": dict(bark=("skin", "grey")), "netrack": dict(bark=("grey", "skin", "other", "dark")), "fenders": dict(bark=("grey", "skin", "other", "dark")),
    "shavings": dict(take=ALL + ("other", "dark")),
}


def mask(n):
    name = "bs_dock_" + n; al, me, ids, rows = classify(name); size = al.shape[0]; out = np.zeros((size, size), np.uint8); r = RULES.get(n, {})
    truth = None
    if n in TIERED:
        c = np.asarray(Image.open(A / f"{name}_albedo_core.png").convert("RGB")).astype(int); f = np.asarray(Image.open(A / f"{name}_albedo_fine.png").convert("RGB")).astype(int)
        truth = (np.abs(al - c).max(2) > 6) | (np.abs(al - f).max(2) > 6)
    top = heights(name) if "under" in r else {}
    dropped = {ids[y * size // 256, x * size // 256] for x, y in r.get("drop", [])}
    for i, k, med, count, cx, cy, flow, (x, y) in rows:
        if truth is not None:
            if truth[y, x].mean() <= 0.5:
                continue
        elif k not in r.get("take", ALL) or i in dropped or count < r.get("least", 0) * (size / 256) ** 2 or top.get(i, 0) > r.get("under", 99):
            continue
        out[y, x] = 3 if k in r.get("bark", ()) else 1 if flow else 2
    # weed on a piling, and iron on a post, are not wood
    green = al[..., 1] > al[..., 0] + 2
    out[green] = 0
    if me is not None:
        out[me[..., 0] > 100] = 0
    return al, out


if __name__ == "__main__":
    names = [f.name.split(".")[0][8:] for f in sorted(D.glob("*.mesh"))]; names = [n for n in names if n not in ("lanternhead", "ropecoils")]; W = 380; total = 0
    im = Image.new("RGB", (7 * (W + 4), 5 * (W + 16)), (15, 15, 15)); d = ImageDraw.Draw(im); tint = np.array([(0, 0, 0), (255, 150, 40), (90, 200, 255), (120, 255, 90)])
    for q, n in enumerate(names):
        al, m = mask(n); p = Image.fromarray(m, "P"); p.putpalette([0, 0, 0, 85, 85, 85, 170, 170, 170, 255, 255, 255]); f = A / f"bs_dock_{n}_wood.png"; p.save(f, optimize=True, bits=2); total += f.stat().st_size
        v = np.where(m[..., None] > 0, al * .6 + tint[m] * .4, al * .5); x, y = (q % 7) * (W + 4), (q // 7) * (W + 16); im.paste(Image.fromarray(v.clip(0, 255).astype(np.uint8)).resize((W, W), 0), (x, y + 14)); d.text((x + 3, y + 1), f"{n}  {f.stat().st_size} B  {(m > 0).mean() * 100:.0f}%", fill=(255, 255, 0))
    im.save(WORK / "masks_all.png"); print(len(names), "masks", total, "bytes")
