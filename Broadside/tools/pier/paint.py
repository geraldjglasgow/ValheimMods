"""Paints the later docks' atlases, bs_pier_<wood>.png (256 colours) and its relief bs_pier_<wood>_h.png (greys, KwRelief).

    python paint.py <assets folder> [wood ...]

The layout is KwPierAtlas's (change both together): 1024 px square, strips 512 px long two side by side, from the top a
row of 64 end-grain tiles, the square timbers, the round poles, the metal bands, the deck boards, and last 64 rows of plain
wood that repeat both ways, sawn on the left and in its bark on the right (the dockside props' wood, KwPierSwatch). Needs numpy and Pillow. The same seed gives the same picture."""
import sys
from pathlib import Path

import numpy as np
from PIL import Image

import woods

SIZE, LENGTH, PLAIN = 1024, 512, 64

# rows of strips and their height in texels: timbers, poles, bands, boards
LAYOUT = {
    "elderbark": (woods.ElderBark, (0, 8), (10, 32), (4, 8), (49, 12)),
    "silverwood": (woods.Silver, (24, 8), (0, 8), (4, 8), (90, 8)),
    "tarredwood": (woods.Tarred, (16, 12), (0, 8), (4, 8), (60, 12)),
    "yggdrasil": (woods.Yggdrasil, (0, 8), (10, 24), (4, 8), (84, 8)),
    "ashwood": (woods.Ashwood, (16, 12), (0, 8), (4, 8), (60, 12)),
    "timberwood": (woods.Timberwood, (12, 8), (8, 24), (4, 8), (78, 8)),
}


def paint(name):
    make, timbers, poles, bands, boards = LAYOUT[name]
    wood, rng = make(), np.random.default_rng(sum(ord(c) * 31 ** i for i, c in enumerate(name)) % 2 ** 32)
    rgb, relief = np.zeros((SIZE, SIZE, 3)), np.zeros((SIZE, SIZE))

    def put(strip, y, x):
        h, w = strip["relief"].shape
        rgb[y:y + h, x:x + w], relief[y:y + h, x:x + w] = strip["rgb"], strip["relief"]

    put(wood.end(rng, 64), 0, 0)
    y = 16
    for (rows, tall), brush in ((timbers, "timber"), (poles, "pole"), (bands, "strap"), (boards, "board")):
        for _ in range(rows):
            for x in (0, LENGTH):
                put(getattr(wood, brush)(rng, tall, LENGTH), y, x)
            y += tall
    assert y <= SIZE - PLAIN, (name, y)
    put(wood.swatch(rng, PLAIN, LENGTH), SIZE - PLAIN, 0)
    put(wood.rough(rng, PLAIN, LENGTH), SIZE - PLAIN, LENGTH)
    return np.clip(rgb, 0, 255), relief


def save(name, folder):
    rgb, relief = paint(name)
    picture = Image.fromarray(rgb.round().astype(np.uint8)).quantize(224, method=Image.Quantize.MEDIANCUT, dither=Image.Dither.NONE)
    picture.save(folder / f"bs_pier_{name}.png", optimize=True)
    # the greys KwRelief reads: (relief + 0.5) / 5.5, in steps of two so the file stays small
    grey = np.clip(np.round((relief - relief.min() + 0.1) / 5.5 * 255 / 2) * 2, 0, 255).astype(np.uint8)
    Image.fromarray(grey).save(folder / f"bs_pier_{name}_h.png", optimize=True)
    sizes = [(folder / f"bs_pier_{name}{end}.png").stat().st_size // 1024 for end in ("", "_h")]
    print(f"{name:11} albedo {sizes[0]} KB, relief {sizes[1]} KB, boards' mean {rgb[600:900].mean((0, 1)).round().astype(int).tolist()}, greys to {grey.max()}")


if __name__ == "__main__":
    out = Path(sys.argv[1])
    for wood in sys.argv[2:] or LAYOUT:
        save(wood, out)
