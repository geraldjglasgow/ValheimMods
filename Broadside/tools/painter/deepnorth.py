"""Paints the Deep North's ship textures from nothing: timberwood planks, bloodgold, frost ferns and moose hide.

    python deepnorth.py <Broadside/Broadside/assets>

Writes the rudder's hammer icon (kw_rudder_deepnorth, 64 px) and kw_deepnorth_hull (2048 x 512: sixteen strakes outside, sixteen inside, 32 px a metre), _keel and _deck (128 x 128)
with their relief or normal maps, metal masks and glow maps, laid out as KwUv, KwKeelUv and KwDeckLayout read them. The colours
are the game's: timberwood's red-brown bark and peach wood, amber bloodgold, the frost core's ice blue. Nothing is read or copied.
"""
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

OUT = Path(sys.argv[1])
RNG = np.random.default_rng(1908)

# timberwood from its cracks to its heart
WOOD = np.array([[52, 27, 21], [92, 56, 45], [134, 90, 74], [172, 123, 103], [204, 156, 133], [230, 190, 166]], float)
BARK = np.array([[44, 22, 17], [84, 50, 40], [118, 76, 62], [146, 100, 83]], float)
GOLD = np.array([[74, 26, 9], [138, 58, 12], [196, 102, 18], [226, 152, 34], [248, 206, 98]], float)
ICE = np.array([[24, 74, 112], [48, 128, 178], [104, 186, 222], [196, 234, 246]], float)
HIDE = np.array([[50, 36, 28], [88, 66, 52], [122, 98, 80], [158, 134, 112]], float)
THREAD = np.array([206, 182, 146], float)
RIME = np.array([[122, 150, 172], [178, 202, 218], [230, 240, 246]], float)


def ramp(colours, t):
    """Colours along a ramp at t, 0 to 1."""
    t = np.clip(t, 0, 1) * (len(colours) - 1)
    i = np.minimum(t.astype(int), len(colours) - 2)
    f = (t - i)[..., None]
    return colours[i] * (1 - f) + colours[i + 1] * f


def noise(h, w, cy, cx):
    """Smooth noise 0 to 1 repeating both ways: cy by cx cells over the picture."""
    g = RNG.random((cy, cx))
    y, x = np.arange(h) * cy / h, np.arange(w) * cx / w
    y0, x0 = y.astype(int), x.astype(int)
    fy, fx = (y - y0)[:, None], (x - x0)[None, :]
    fy, fx = fy * fy * (3 - 2 * fy), fx * fx * (3 - 2 * fx)
    y1, x1 = (y0 + 1) % cy, (x0 + 1) % cx
    a = g[np.ix_(y0, x0)] * (1 - fx) + g[np.ix_(y0, x1)] * fx
    b = g[np.ix_(y1, x0)] * (1 - fx) + g[np.ix_(y1, x1)] * fx
    return a * (1 - fy) + b * fy


class Sheet:
    """A picture being painted: its colour, painted relief, metal and glow."""

    def __init__(self, h, w):
        self.c, self.r = np.zeros((h, w, 3)), np.zeros((h, w))
        self.m, self.e = np.zeros((h, w)), np.zeros((h, w, 3))

    def lay(self, at, colour, a=1.0, relief=None, metal=None, glow=None):
        a = np.broadcast_to(np.asarray(a, float), self.r[at].shape)
        self.c[at] = self.c[at] * (1 - a[..., None]) + colour * a[..., None]
        self.e[at] = self.e[at] * (1 - a[..., None]) + (0 if glow is None else glow * a[..., None])
        self.m[at] = self.m[at] * (1 - a) + (metal or 0) * a
        if relief is not None:
            self.r[at] = self.r[at] * (1 - a) + relief * a


def grain(h, w, tone, period=3.4, knots=0):
    """Planed timber, the grain along x: growth lines that wander and bend round knots, streaks, soft light and dark. Tone and relief."""
    y, x = np.mgrid[0:h, 0:w].astype(float)
    bend = 2.6 * noise(h, w, 2, max(2, w // 80)) + 1.1 * noise(h, w, 2, max(2, w // 26))
    dark = np.zeros((h, w))
    for _ in range(knots):
        ky, kx, k = RNG.uniform(0.25, 0.75) * h, RNG.uniform(0.08, 0.92) * w, RNG.uniform(1.0, 1.9)
        d = np.hypot((x - kx) / 2.3, y - ky)
        bend += np.sign(y - ky) * 2.6 * np.exp(-((x - kx) / 9) ** 2) * np.exp(-np.abs(y - ky) / 4)
        dark = np.maximum(dark, np.clip(1.35 - d / k, 0, 1))
    line = np.clip(np.sin((y + bend) * 2 * np.pi / period) - 0.25, 0, 1) / 0.75
    streak = np.stack([noise(1, w, 1, max(2, w // 18))[0] for _ in range(h)]) - 0.5
    fine = np.stack([noise(1, w, 1, max(2, w // 5))[0] for _ in range(h)]) - 0.5
    broad = noise(h, w, 1, max(2, w // 60)) - 0.5
    t = tone - 0.17 * line + 0.3 * streak + 0.13 * fine + 0.2 * broad - 0.42 * dark
    return t, -0.10 * line + 0.10 * streak - 0.2 * dark


def bark(h, w):
    """Timberwood's bark, ridged along the grain with dark cracks between the ridges."""
    ridge = np.stack([noise(1, w, 1, max(2, w // 9))[0] for _ in range(h)])
    crack = np.clip((0.42 - ridge) / 0.2, 0, 1)
    return ramp(BARK, 0.25 + 0.75 * ridge - 0.4 * crack), 0.28 * ridge - 0.3 * crack


def metal(h, w, wear=0.2):
    """Bloodgold: amber patches running to deep red."""
    t = 0.56 + 0.62 * (noise(h, w, max(2, h // 6), max(2, w // 7)) - 0.5) + wear * (RNG.random((h, w)) - 0.5)
    return t


def gold(s, y0, y1, x0, x1, studs=(), proud=0.34):
    """A bloodgold plate from (y0, x0) to before (y1, x1): lit along its upper edge, dark along its lower, a shadow under it."""
    h, w = y1 - y0, x1 - x0
    t = metal(h, w)
    t[0] += 0.2
    t[-1] -= 0.26
    if w > 2:
        t[:, 0] += 0.06
        t[:, -1] -= 0.12
    s.lay(np.s_[y0:y1, x0:x1], ramp(GOLD, t), relief=proud, metal=1)
    if y1 < s.r.shape[0]:
        s.c[y1, x0:x1] *= 0.55
    for (y, x) in studs:
        s.lay(np.s_[y:y + 1, x:x + 1], GOLD[4][None, None], relief=proud + 0.25, metal=1)
        if y + 1 < y1:
            s.lay(np.s_[y + 1:y + 2, x:x + 1], GOLD[0][None, None], relief=proud, metal=1)


def fern(length, half, step=4):
    """One frost fern lying along x from its root at 0: a stem and barbs either side, shorter toward its tip. Brightness, 0 for none."""
    p = np.zeros((2 * half + 1, length))
    p[half, :] = np.linspace(0.95, 0.5, length)
    for k, x in enumerate(range(2, length - 1, step)):
        reach = max(1, round(half * (1 - 0.72 * x / length)))
        for i in range(1, reach + 1):
            if x + i < length:
                v = 0.9 - 0.42 * i / (half + 1)
                p[half - i, x + i] = p[half + i, x + i] = max(v, p[half - i, x + i])
                if i == 2 and reach > 2 and x + i + 1 < length:
                    p[half - i, x + i + 1] = p[half + i, x + i + 1] = 0.45
    return p


def frieze_tile(half):
    """Four metres of carved frieze, 128 px: a frost star in the middle, a fern running out to each side of it."""
    p = np.zeros((2 * half + 1, 128))
    f = fern(46, half)
    p[:, 72:118] = f
    p[:, 10:56] = f[:, ::-1]
    for i in range(-half, half + 1):
        a = 1.0 - 0.09 * abs(i)
        p[half + i, 64] = p[half, 64 + i] = a
        if 0 < abs(i) < half:
            p[half + i, 64 + i] = p[half + i, 64 - i] = 0.62
    p[half, 57:72] = np.maximum(p[half, 57:72], 0.85)
    return p


def inlay(s, at, pattern, strength=1.0):
    """Frost-blue inlay let into the wood under it, glowing a little."""
    on = pattern > 0
    cold = ramp(ICE, 0.12 + 0.88 * pattern)
    shine = ramp(ICE, 0.2 + 0.34 * pattern) * (0.12 + 0.3 * pattern[..., None])  # deep blue, so daylight does not wash it white
    s.lay(at, cold, on * 0.96, relief=-0.16, glow=shine * strength)


def rime(s, at, most, reach, seed_cells):
    """Hoar frost grown down out of a seam: here and there along it, a thin crust with fine needles under it."""
    h, w = s.r[at].shape
    deep = np.clip(noise(1, w, 1, seed_cells)[0] - 0.56, 0, 1) / 0.44 * reach
    needles = np.clip(noise(1, w, 1, max(2, w // 2))[0] - 0.45, 0, 1) * 2.2 * (deep > 0.4)
    y = np.arange(h)[:, None]
    crust = np.clip((deep[None] - y) / 1.8, 0, 1)
    a = np.maximum(crust, 0.5 * np.clip((deep + needles)[None] - y, 0, 1)) * most
    white = ramp(RIME, 0.92 - 0.13 * y + 0.18 * (noise(h, w, 2, max(2, w // 7)) - 0.5) * np.ones((h, w)))
    metal_here, glow_here = s.m[at].copy(), s.e[at].copy()
    s.lay(at, white, a, relief=0.12)
    s.m[at], s.e[at] = metal_here * (a < 0.4), glow_here * (1 - a[..., None])


def boards(w):
    """Where a strake's boards end: 2.5 to 7 m each, round the texture's length."""
    ends, x = [], int(RNG.integers(0, 90))
    first = x
    while x < w + first - 70:
        ends.append(x % w)
        x += int(RNG.integers(80, 225))
    return sorted(ends)


def lap(s, top, light=1.24):
    """A strake's own light: the shadow of the one over it on its head, its proud lower edge catching the sky."""
    for row, k, deep in ((0, 0.34, -0.5), (1, 0.7, -0.16), (14, 0.94, 0.05), (15, light, 0.26)):
        s.c[top + row] *= k
        s.e[top + row] *= min(1, k)
        s.r[top + row] += deep


def planks(s, top, w, tone, plates=True, dim=1.0):
    """One strake of timberwood boards, each its own shade; some keep a strip of bark at their head."""
    ends = boards(w)
    for i, x0 in enumerate(ends):
        x1 = ends[(i + 1) % len(ends)]
        run = (x1 - x0) % w or w
        cols = (x0 + np.arange(run)) % w
        t, r = grain(16, run, tone + RNG.uniform(-0.17, 0.14), RNG.uniform(3.0, 4.2), int(RNG.random() < 0.6) + int(RNG.random() < 0.25))
        warm = 1 + RNG.uniform(-0.04, 0.07)
        c = ramp(WOOD, t) * np.array([warm, 1, 2 - warm])
        if RNG.random() < 0.34:
            skin, rough = bark(8, run)
            edge = 3.2 + 3.6 * noise(1, run, 1, max(2, run // 22))[0]
            a = np.clip(edge[None] - np.arange(8)[:, None], 0, 1)
            c[:8] = c[:8] * (1 - a[..., None]) + skin * a[..., None]
            r[:8] = r[:8] * (1 - a) + rough * a
        rows = np.arange(top, top + 16)
        s.c[np.ix_(rows, cols)], s.r[np.ix_(rows, cols)] = c * dim, r
    for x in ends:
        s.c[top + 1:top + 15, x] *= 0.28
        s.r[top + 1:top + 15, x] -= 0.5
        if plates and 5 < x < w - 6:
            gold(s, top + 3, top + 14, x - 3, x + 4, studs=((top + 5, x - 2), (top + 5, x + 2), (top + 11, x - 2), (top + 11, x + 2)))
    return ends


def nails(s, top, w, row=12, every=16, skip=()):
    """Bloodgold rivets along the lap, half a metre apart."""
    for x in range(7, w - 2, every):
        if any(abs(x - e) < 6 for e in skip):
            continue
        s.lay(np.s_[top + row:top + row + 2, x:x + 2], np.array([[GOLD[4], GOLD[2]], [GOLD[2], GOLD[0]]]), relief=0.36, metal=1)
        s.c[top + row + 2, x:x + 2] *= 0.6


def frieze(s, top, w, tile):
    """The carved strake: bark-dark timber between two bloodgold beads, the frost ferns let into it, a boss every four metres."""
    t, r = grain(16, w, 0.2, 3.6, 0)
    s.c[top:top + 16], s.r[top:top + 16] = ramp(WOOD, t), r - 0.12
    for x in range(0, w, 128):
        inlay(s, np.s_[top + 3:top + 12, x:x + 128], tile)
    gold(s, top + 1, top + 3, 0, w, proud=0.3)
    gold(s, top + 12, top + 14, 0, w, proud=0.3)
    for x in range(0, w, 128):
        for (dy, half) in ((3, 1), (4, 2), (5, 3), (6, 4), (7, 4), (8, 4), (9, 3), (10, 2), (11, 1)):
            for a, b in ((x, x + half), (x + 128 - half, x + 128)):
                gold(s, top + dy, top + dy + 1, a, b, proud=0.42)
        s.lay(np.s_[top + 6:top + 9, x:x + 2], ramp(ICE, np.array([[0.9, 0.8], [1.0, 0.7], [0.6, 0.5]])), relief=0.5, glow=ICE[1] * 0.4)
        s.lay(np.s_[top + 6:top + 9, x + 126:x + 128], ramp(ICE, np.array([[0.8, 0.9], [0.7, 1.0], [0.5, 0.6]])), relief=0.5, glow=ICE[1] * 0.4)


def quilt(h, w, across=24):
    """Moose hide in uneven pieces sewn edge to edge: soft short hair, each its own brown, a seam drawn in between them and light thread over it."""
    hair = noise(h, w, max(2, h // 2), max(2, w // 2)) * 0.6 + noise(h, w, max(2, h // 5), max(2, w // 5)) * 0.4
    tone, puff = np.zeros((h, w)), np.zeros((h, w))
    cuts, x = [], 0
    while x < w - across // 2:
        cuts.append(x)
        x += int(RNG.integers(round(across * 0.62), round(across * 1.38) + 1))
    for i, x0 in enumerate(cuts):
        x1 = cuts[i + 1] if i + 1 < len(cuts) else w
        d = np.minimum(np.arange(x1 - x0), np.arange(x1 - x0)[::-1])
        soft = np.clip(d / 5, 0, 1)
        tone[:, x0:x1] = RNG.uniform(0.38, 0.78) + 0.16 * (soft - 1)
        puff[:, x0:x1] = soft * 0.26
    c = ramp(HIDE, tone + 0.42 * (hair - 0.5) + 0.2 * (noise(h, w, 2, max(2, w // 16)) - 0.5))
    for x0 in cuts:
        c[:, x0] *= 0.62
        puff[:, x0] = -0.2
        for y in range(2, h - 2, 4):
            for k in (-1, 0, 1):
                c[y - k, (x0 + k) % w] = THREAD * (0.8 if k else 0.95)
    return c, puff + 0.14 * hair


def hull():
    s, w = Sheet(512, 2048), 2048
    tile = frieze_tile(4)
    for k in range(16):
        top = 16 * k
        if k % 4 == 1:
            frieze(s, top, w, tile)
        else:
            nails(s, top, w, skip=planks(s, top, w, 0.6))
        lap(s, top)
        rime(s, np.s_[top:top + 8, 0:w], 0.9, 5.2, 58)
    for k in range(16):
        top = 256 + 16 * k
        if k % 4 in (2, 3):
            s.c[top:top + 16], s.r[top:top + 16] = quilt(16, w)
        else:
            nails(s, top, w, every=32, skip=planks(s, top, w, 0.5, plates=False, dim=0.86))
        lap(s, top, 1.12)
    return s


def keel():
    s, w = Sheet(128, 128), 128
    t, r = grain(128, w, 0.42, 3.6, 0)
    s.c, s.r = ramp(WOOD, t), r
    rough, ridges = bark(5, w)
    s.lay(np.s_[0:5, 0:w], rough, 0.85, relief=ridges)
    side, _ = grain(14, w, 0.18, 3.6, 0)
    s.lay(np.s_[8:22, 0:w], ramp(WOOD, side), relief=-0.12)
    inlay(s, np.s_[9:20, 0:w], np.pad(frieze_tile(5), 0))
    gold(s, 6, 8, 0, w)
    gold(s, 21, 23, 0, w)
    gold(s, 27, 32, 0, w, studs=[(28, x) for x in range(6, w, 12)])
    for x, spans in ((0, ((0, 32),)), (62, ((0, 6), (23, 32)))):
        for y0, y1 in spans:
            gold(s, y0, y1, x, x + 5, studs=[(y, x + 2) for y in ((2, 14, 25) if y1 - y0 > 20 else (y0 + 2,))], proud=0.44)
        gold(s, 32, 44, x, x + 5, studs=((34, x + 2), (41, x + 2)))
    s.c[32] *= 0.6
    gold(s, 44, 56, 0, w, studs=[(y, x) for y in (46, 53) for x in range(4, w, 16)])
    for x in (31, 95):
        s.c[44:56, x] *= 0.4
        s.r[44:56, x] = 0.05
    rib, lines = grain(8, w, 0.58, 3.2, 1)
    s.c[56:64], s.r[56:64] = ramp(WOOD, rib), lines
    s.m[56:64], s.c[56], s.c[63] = 0, s.c[56] * 0.55, s.c[63] * 1.15
    for x in range(8, w, 32):
        s.lay(np.s_[59:61, x:x + 2], np.array([[GOLD[4], GOLD[2]], [GOLD[2], GOLD[0]]]), relief=0.3, metal=1)
    swatch, lines = grain(64, w, 0.56, 4.4, 3)
    s.c[64:], s.r[64:] = ramp(WOOD, swatch), lines
    gold(s, 64, 128, 40, 45, studs=[(y, 42) for y in range(68, 126, 10)])
    rime(s, np.s_[0:9, 0:w], 0.8, 6, 5)
    rime(s, np.s_[23:28, 0:w], 0.7, 4, 5)
    return s


def deck():
    s, n = Sheet(128, 128), 128
    turned = Sheet(128, 128)  # painted with the boards along x, then stood up
    for b in range(16):
        t, r = grain(8, n, 0.6 + RNG.uniform(-0.12, 0.12), RNG.uniform(3.0, 4.0), int(RNG.random() < 0.4))
        turned.c[8 * b:8 * b + 8], turned.r[8 * b:8 * b + 8] = ramp(WOOD, t), r
        for x in RNG.choice(np.arange(6, n - 6, 16), 1 if b % 3 else 2, replace=False):
            turned.c[8 * b + 1:8 * b + 8, x] *= 0.34
            turned.r[8 * b + 1:8 * b + 8, x] -= 0.4
            for d in (-3, 3):
                turned.lay(np.s_[8 * b + 4:8 * b + 5, x + d:x + d + 1], GOLD[3][None, None], relief=0.3, metal=1)
    runner(turned, 64)
    for b in range(16):
        turned.c[8 * b] *= 0.26
        turned.r[8 * b] -= 0.45
        turned.c[8 * b + 1] *= 0.86
        turned.c[8 * b + 7] *= 1.1
        if b != 8:
            rime(turned, np.s_[8 * b:8 * b + 4, 0:n], 0.62, 2.8, 5)
    s.c, s.r, s.m, s.e = turned.c.transpose(1, 0, 2), turned.r.T, turned.m.T, turned.e.transpose(1, 0, 2)
    for (left, top) in ((17, 10), (89, 74)):
        hides(s, top, left, 26, 22)
    return s


def runner(s, top):
    """The carved board: two bloodgold lines and a chain of frost lozenges that reads the same run either way, 16 px a link."""
    n = s.r.shape[1]
    t, r = grain(8, n, 0.2, 3.4, 0)
    s.c[top:top + 8], s.r[top:top + 8] = ramp(WOOD, t), r - 0.1
    link = np.zeros((5, 16))
    for x in range(16):
        d = min(x, 15 - x)
        link[2, x] = 0.95 if d > 4 else 0.55
        for off, near in ((1, (2, 5)), (2, (3, 4))):
            if d in near:
                link[2 - off, x] = link[2 + off, x] = 0.8 - 0.14 * off
    inlay(s, np.s_[top + 2:top + 7, 0:n], np.tile(link, (1, n // 16)), 0.8)
    gold(s, top + 1, top + 2, 0, n, proud=0.2)
    gold(s, top + 7, top + 8, 0, n, proud=0.2)


def hides(s, top, left, h, w):
    """A moose hide of four patches laid on the deck, its edge uneven, its shadow round it."""
    c, r = np.zeros((h, w, 3)), np.zeros((h, w))
    for y0, y1 in ((0, h // 2), (h // 2, h)):
        c[y0:y1], r[y0:y1] = quilt(y1 - y0, w, w // 2)
        c[y0] *= 0.62
        for x in range(3, w - 2, 4):
            for k in (-1, 0, 1):
                c[max(0, y0 + k), x + k] = THREAD * (0.8 if k else 0.95)
    edge = np.ones((h, w))
    for i in range(w):
        edge[:RNG.integers(0, 2), i] = 0
        edge[h - RNG.integers(0, 2):, i] = 0
    for i in range(h):
        edge[i, :RNG.integers(0, 2)] = 0
        edge[i, w - RNG.integers(0, 2):] = 0
    s.c[top + 1:top + h + 1, left + 1:left + w + 1] *= 0.5
    s.lay(np.s_[top:top + h, left:left + w], c, edge, relief=r + 0.24)


def lum(c):
    return (c[..., 0] * 0.3 + c[..., 1] * 0.59 + c[..., 2] * 0.11) / 255


def palette(c, n=256):
    """The picture in n colours of its own, the rare bright ones (gold, ice) kept: a few rounds of k-means on evened-out counts."""
    flat = np.clip(c, 0, 255).reshape(-1, 3)
    seen, back, count = np.unique((flat / 4).astype(int), axis=0, return_inverse=True, return_counts=True)
    p, weight = seen * 4.0 + 2, count.astype(float) ** 0.45
    mids = p[RNG.choice(len(p), n, replace=False, p=weight / weight.sum())]
    for _ in range(14):
        near = np.concatenate([((q[:, None] - mids[None]) ** 2).sum(-1).argmin(1) for q in np.array_split(p, max(1, len(p) // 4000))])
        for i in range(n):
            mine = near == i
            if mine.any():
                mids[i] = (p[mine] * weight[mine, None]).sum(0) / weight[mine].sum()
    picture = Image.fromarray(near[back.reshape(-1)].astype(np.uint8).reshape(c.shape[:2]), "P")
    picture.putpalette(np.clip(mids, 0, 255).astype(np.uint8).tobytes())
    return picture


def save(s, part, relief):
    name = f"kw_deepnorth_{part}"
    if relief:
        palette(s.c).save(OUT / f"{name}.png", optimize=True)
        grey = (lum(s.c) * 1.5 + s.r * 1.25 + 0.9) / 5.5
        Image.fromarray(np.clip(grey * 255, 0, 255).astype(np.uint8), "L").save(OUT / f"{name}_h.png", optimize=True)
    else:
        rgba = np.dstack([np.clip(s.c, 0, 255), np.full(s.r.shape, 255)])
        Image.fromarray(rgba.astype(np.uint8), "RGBA").save(OUT / f"{name}.png", optimize=True)
        high = lum(s.c) * 1.5 + s.r * 1.25
        across = np.clip((np.roll(high, -1, 1) - np.roll(high, 1, 1)) / 2, -1.4, 1.4)
        up = np.clip((np.roll(high, 1, 0) - np.roll(high, -1, 0)) / 2, -1.4, 1.4)
        n = np.dstack([-across, -up, np.ones_like(high)])
        n /= np.linalg.norm(n, axis=-1, keepdims=True)
        packed = np.dstack([n * 127.5 + 127.5, np.full(high.shape, 255)])
        Image.fromarray(np.round(packed).astype(np.uint8), "RGBA").save(OUT / f"{name}_n.png", optimize=True)
    on = (s.m > 0.5).astype(float)
    mask = np.dstack([on * 255, on * 0, on * 0, 76 + on * 179]).astype(np.uint8)
    Image.fromarray(mask, "RGBA").save(OUT / f"{name}_m.png", optimize=True)
    Image.fromarray(np.clip(s.e, 0, 255).astype(np.uint8), "RGB").save(OUT / f"{name}_e.png", optimize=True)


# the rudder's blade as KwRudderTierDeepNorth has it: height over the post's foot, how far aft it reaches there
BLADE = [(0.05, 0.7), (0.2, 1.1), (0.9, 1.2), (1.8, 1.02), (2.4, 0.6), (2.75, 0.14)]


class Icon:
    """The rudder from its side, painted eight times as big as it is saved: shapes in metres, x aft to fore, y up."""

    N, SCALE, AT = 512, 148.0, (290, 466)

    def __init__(self):
        self.c, self.a = np.zeros((self.N, self.N, 3)), np.zeros((self.N, self.N))

    def spot(self, x, y):
        return self.AT[0] + x * self.SCALE, self.AT[1] - y * self.SCALE

    def shape(self, points, colours, tone, across=False, soft=9.0):
        """A shape in a material's ramp: grain or patches in it, lit on its upper left edge, shaded to its lower right."""
        m = Image.new("L", (self.N, self.N), 0)
        ImageDraw.Draw(m).polygon([self.spot(*p) for p in points], fill=255)
        mask = np.asarray(m) / 255.0
        blur = np.asarray(m.filter(ImageFilter.GaussianBlur(soft))) / 255.0
        lean = np.roll(blur, (-int(soft / 2), -int(soft / 2)), (0, 1)) - np.roll(blur, (int(soft / 2), int(soft / 2)), (0, 1))
        lines = noise(self.N, self.N, 150, 7) if across else noise(self.N, self.N, 7, 90)
        t = tone + 0.34 * (lines - 0.5) + 0.2 * (noise(self.N, self.N, 9, 9) - 0.5) + 0.75 * lean
        self.c = self.c * (1 - mask[..., None]) + ramp(colours, t) * mask[..., None]
        self.a = np.maximum(self.a, mask)

    def dot(self, x, y, r, colours, tone):
        self.shape([(x + r * np.cos(k), y + r * np.sin(k)) for k in np.linspace(0, 2 * np.pi, 20, endpoint=False)], colours, tone, soft=4)

    def save(self, name):
        full = Image.fromarray(np.clip(self.a * 255, 0, 255).astype(np.uint8), "L")
        rim = np.asarray(full.filter(ImageFilter.MaxFilter(13)).filter(ImageFilter.GaussianBlur(2.5))) / 255.0
        colour = self.c * self.a[..., None] + np.array([30, 18, 14.0]) * (1 - self.a[..., None])
        big = Image.fromarray(np.dstack([np.clip(colour, 0, 255), np.maximum(rim * 0.92, self.a) * 255]).astype(np.uint8), "RGBA")
        big.resize((64, 64), Image.Resampling.LANCZOS).save(OUT / name, optimize=True)


def rudder():
    """Four broad timberwood boards bound in bloodgold, four straps on the stock, a capped head and a ringed tiller."""
    i, foot, tip = Icon(), 0.05, 2.75
    aft = lambda y: float(np.interp(y, [z for z, _ in BLADE], [w for _, w in BLADE]))
    edge = lambda y0, y1, inset=0.0: [(-max(0.02, aft(y) - inset), y) for y in np.linspace(y0, y1, 14)]
    i.shape(edge(foot, tip) + [(0, tip), (0, foot)], GOLD, 0.6)
    step = (tip - foot) / 4
    for k in range(4):
        y0, y1 = foot + k * step + (0.1 if k == 0 else 0.045), foot + (k + 1) * step - 0.045
        i.shape(edge(y0, y1, 0.115) + [(0, y1), (0, y0)], WOOD, 0.53 + 0.07 * (k % 2), across=True)
    for k in range(1, 4):
        for s in (0.25, 0.55, 0.85):
            i.dot(-s * (aft(foot + k * step) - 0.1), foot + k * step, 0.028, GOLD, 0.95)
    i.shape([(-0.06, -0.08), (0.12, -0.08), (0.12, 2.86), (-0.06, 2.86)], WOOD, 0.33)
    for share in (0.08, 0.32, 0.56, 0.8):
        y = share * 2.8
        i.shape([(-0.3, y), (0.15, y - 0.02), (0.15, y + 0.13), (-0.3, y + 0.11)], GOLD, 0.62, soft=6)
        i.dot(-0.2, y + 0.055, 0.026, GOLD, 1.0)
    i.shape([(0.08, 2.68), (1.12, 2.76), (1.12, 2.86), (0.08, 2.82)], WOOD, 0.6, across=True, soft=6)
    for x in (0.32, 0.62, 0.92):
        i.shape([(x, 2.66), (x + 0.07, 2.66), (x + 0.07, 2.89), (x, 2.89)], GOLD, 0.7, soft=5)
    i.dot(1.16, 2.81, 0.085, GOLD, 0.72)
    i.shape([(-0.11, 2.62), (0.17, 2.62), (0.17, 2.9), (-0.11, 2.9)], WOOD, 0.5, soft=6)
    i.shape([(-0.14, 2.86), (0.2, 2.86), (0.2, 2.96), (-0.14, 2.96)], GOLD, 0.68, soft=6)
    i.save("kw_rudder_deepnorth.png")


if __name__ == "__main__":
    save(hull(), "hull", True)
    save(keel(), "keel", False)
    save(deck(), "deck", False)
    rudder()
    print({p.name: p.stat().st_size for p in sorted(OUT.glob("kw_*deepnorth*"))})
