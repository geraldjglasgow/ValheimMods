"""Brushes for the dock atlases (paint.py): noise with a direction, colour ramps, boards, bark, knots, nails and metal.

Everything is painted from random numbers and colours; no picture is read. Arrays are (rows, columns): the grain runs
along a row. A strip is a dict of its colour (h, w, 3; 0 to 255) and its relief (h, w; in the units KwRelief reads)."""
import numpy as np


def _smooth(field, sigma, axis):
    """A gaussian blur along one axis, wrapped round (so everything made here repeats along it)."""
    if sigma <= 0:
        return field
    n = field.shape[axis]
    f = np.fft.fftfreq(n)
    k = np.exp(-2.0 * (np.pi * f * sigma) ** 2)
    shape = [1, 1]
    shape[axis] = n
    return np.real(np.fft.ifft(np.fft.fft(field, axis=axis) * k.reshape(shape), axis=axis))


def noise(rng, h, w, along, across=0.0):
    """Noise of spread 1, this many texels long along the grain and across it."""
    n = _smooth(_smooth(rng.standard_normal((h, w)), along, 1), across, 0)
    return (n - n.mean()) / (n.std() + 1e-9)


def ramp(t, colours):
    """A number 0 to 1 as a colour between the ramp's, darkest first."""
    c = np.asarray(colours, float)
    x = np.clip(t, 0, 1) * (len(c) - 1)
    i = np.minimum(x.astype(int), len(c) - 2)
    f = (x - i)[..., None]
    return c[i] * (1 - f) + c[i + 1] * f


def mix(rgb, colour, share):
    share = np.clip(np.asarray(share, float), 0, 1)
    share = share[..., None] if share.ndim == 2 else share
    return rgb * (1 - share) + np.asarray(colour, float) * share


def warp(field, shift):
    """Each column of a field moved down by shift(column), so straight grain runs in waves (wrapped)."""
    h, w = field.shape
    rows = np.arange(h)[:, None] + np.broadcast_to(shift, (h, w))
    lo = np.floor(rows).astype(int)
    f = rows - lo
    cols = np.arange(w)[None, :]
    return field[lo % h, cols] * (1 - f) + field[(lo + 1) % h, cols] * f


def grain(rng, h, w, long=44, short=7, wave=0.0, wide=70):
    """Grain lines a texel wide that swell and fade along the wood, with a few shorter ones; in waves when asked."""
    lines = 0.8 * noise(rng, h, w, long, 0.25) + 0.45 * noise(rng, h, w, short, 0.2)
    if wave > 0:
        lines = warp(lines, wave * noise(rng, 1, w, wide)[0])
    return lines / lines.std()


def patches(rng, h, w, along, across, over, most=0.7):
    """Patches of something growing or lying on the wood: soft at their rims and broken up inside, 0 to most."""
    lies = noise(rng, h, w, along, across) + 0.55 * noise(rng, h, w, 1.6, 0.7)
    return np.clip((lies - over) * 0.8, 0, most)


def knots(rng, h, w, chance, colour_t=-0.4):
    """Dark knots with a paler rim: what they add to the wood's tone, and to its relief."""
    tone, rise = np.zeros((h, w)), np.zeros((h, w))
    yy, xx = np.mgrid[0:h, 0:w]
    for _ in range(rng.poisson(chance)):
        y, x = rng.uniform(1.5, h - 2.5), rng.uniform(4, w - 4)
        ry, rx = rng.uniform(0.9, min(2.0, max(1.0, h * 0.16))), rng.uniform(1.6, 3.4)
        d = np.hypot((yy - y) / ry, (xx - x) / rx)
        tone += np.where(d < 1, colour_t * (1.1 - 0.4 * d), 0) + np.where((d >= 1) & (d < 1.7), 0.1, 0)
        rise -= np.where(d < 1, 0.18, 0)
        # the grain darkened a little before and after it
        tone -= 0.12 * np.exp(-((yy - y) / (ry * 1.3)) ** 2 - ((xx - x) / 12.0) ** 2)
    return tone, rise


def splits(rng, h, w, count, least=8, most=44):
    """Thin dark cracks along the grain, now and then stepping a texel."""
    cut = np.zeros((h, w))
    for _ in range(rng.poisson(count)):
        y, x, n = rng.integers(1, max(2, h - 1)), rng.integers(0, w), rng.integers(least, most)
        for i in range(n):
            if rng.random() < 0.05:
                y = int(np.clip(y + rng.choice([-1, 1]), 1, h - 2))
            cut[y, (x + i) % w] = min(1.0, 3.0 * min(i + 1, n - i) / n)
    return cut


def edges(h, top, bottom):
    """A board's two long edges: what they add to its tone (rows from its top edge)."""
    e = np.zeros((h, 1))
    e[0], e[h - 1] = top, bottom
    if h > 9:
        e[1], e[h - 2] = top * 0.35, bottom * 0.35
    return e


def nails(rng, strip, every, colour, stain, rows=None, start=None):
    """Nail heads across a board every so many texels, a shade under each, with a stain running along the grain."""
    rgb, h, w = strip["rgb"], strip["rgb"].shape[0], strip["rgb"].shape[1]
    colour = np.asarray(colour, float)
    x = rng.integers(3, every) if start is None else start
    while x < w - 2:
        for y in (rows or (2, h - 3)):
            at = int(np.clip(x + rng.integers(-1, 2), 1, w - 2))
            if stain is not None:
                n = rng.integers(3, 9)
                for i in range(n):
                    k = 0.42 * (1 - i / n)
                    for s in (at + i, at - i // 2):
                        if 0 <= s < w:
                            rgb[y, s] = rgb[y, s] * (1 - k) + np.asarray(stain, float) * k
            rgb[y, at] = rgb[y, at] * 0.2 + colour * 0.68
            rgb[y + 1, at] = rgb[y + 1, at] * 0.7
            strip["relief"][y, at] += 0.35
        x += every + rng.integers(-1, 2)


def bark(rng, h, w, colours, ridge=(15, 1.5), plates=0.35, deep=0.9):
    """Furrowed bark round a log (it repeats round it too): long ridges with dark furrows between, broken into plates."""
    n = noise(rng, h, w, ridge[0], ridge[1])
    m = noise(rng, h, w, ridge[0] * 0.5, ridge[1] * 0.6)
    body = 1 - np.exp(-np.abs(n + 0.35 * m) * 1.5)
    cross = noise(rng, h, w, 1.1, 2.4)
    body *= 1 - plates * np.clip(cross - 1.1, 0, 1)
    tone = 0.08 + 0.72 * body + 0.09 * noise(rng, h, w, 2.2, 0.5) + 0.07 * noise(rng, h, w, 40, 6)
    return {"rgb": ramp(tone, colours), "relief": deep * body + 0.05 * noise(rng, h, w, 3, 0.4), "tone": tone}


def ends(rng, n, colours, rim=None, tone=0.5, cracks=0.4):
    """A row of n end-grain tiles 16 texels square: rings round a heart in the log (or off to one side in a sawn timber)."""
    out, relief = np.zeros((16, 16 * n, 3)), np.zeros((16, 16 * n))
    yy, xx = np.mgrid[0:16, 0:16]
    for i in range(n):
        if rim is not None:
            cy, cx, pitch = 7.5 + rng.uniform(-1, 1), 7.5 + rng.uniform(-1, 1), rng.uniform(1.7, 2.3)
        else:
            a, far = rng.uniform(0, 2 * np.pi), rng.uniform(5, 16)
            cy, cx, pitch = 7.5 + far * np.sin(a), 7.5 + far * np.cos(a), rng.uniform(1.8, 2.8)
        d = np.hypot(yy - cy, xx - cx) + 0.35 * noise(rng, 16, 16, 2.5, 2.5)
        t = tone + rng.uniform(-0.08, 0.08) + 0.13 * np.cos(2 * np.pi * d / pitch) + 0.06 * rng.standard_normal((16, 16))
        r = 0.07 * np.cos(2 * np.pi * d / pitch)
        if rng.random() < cracks:
            a = rng.uniform(0, 2 * np.pi)
            for s in np.linspace(0, rng.uniform(4, 8), 24):
                y, x = int(round(cy + s * np.sin(a))), int(round(cx + s * np.cos(a)))
                if 0 <= y < 16 and 0 <= x < 16:
                    t[y, x], r[y, x] = t[y, x] - 0.42, -0.4
        tile = ramp(t, colours)
        if rim is not None:
            edge = np.hypot(yy - 7.5, xx - 7.5)
            tile = np.where((edge > 6.3)[..., None], ramp(0.35 + 0.2 * rng.standard_normal((16, 16)), rim), tile)
        else:
            frame = (yy == 0) | (yy == 15) | (xx == 0) | (xx == 15)
            tile = np.where(frame[..., None], tile * 0.8, tile)
        out[:, i * 16:i * 16 + 16], relief[:, i * 16:i * 16 + 16] = tile, r
    return {"rgb": out, "relief": relief}


def metal(rng, h, w, colours, spots=None, rivets=13, flares=None):
    """A hammered band: dents, a lit upper edge and a dark lower one, rivet heads along its middle."""
    dents = noise(rng, h, w, 2.6, 1.1)
    tone = 0.5 + 0.15 * dents + 0.1 * noise(rng, h, w, 14, 2)
    tone[0] += 0.24
    tone[h - 1] -= 0.32
    rgb = ramp(tone, colours)
    relief = 0.1 * dents
    relief[0] -= 0.25
    relief[h - 1] -= 0.4
    if spots is not None:
        rgb = mix(rgb, spots[0], np.clip(noise(rng, h, w, 3.5, 1.3) - spots[1], 0, 1) * 0.8)
    for colour, over in flares or []:
        rgb = mix(rgb, colour, np.clip(noise(rng, h, w, 6, 2) - over, 0, 1) * 0.75)
    if rivets:
        light, dark = ramp(np.float64(0.98), colours), ramp(np.float64(0.12), colours)
        for x in range(int(rng.integers(2, rivets)), w - 2, rivets):
            y = h // 2
            rgb[y - 1:y + 1, x:x + 2] = ramp(np.float64(0.78), colours)
            rgb[y - 1, x] = light
            rgb[y + 1, x:x + 2] = dark
            rgb[y, x + 1] = ramp(np.float64(0.5), colours)
            relief[y - 1:y + 1, x:x + 2] += 0.5
    return {"rgb": rgb, "relief": relief}


def fern(rng, strip, x, y, length, colour, share):
    """A little frost fern lying along the grain: a stem with barbs leaning forward off it."""
    rgb, h, w = strip["rgb"], strip["rgb"].shape[0], strip["rgb"].shape[1]

    def dot(r, c, k):
        if 0 <= r < h and 0 <= c < w:
            rgb[r, c] = rgb[r, c] * (1 - k) + np.asarray(colour, float) * k

    for i in range(length):
        dot(y, x + i, share)
        if i % 3 == 1:
            reach = max(1, round((1 - abs(2 * i / length - 0.8)) * 3))
            for s in range(1, reach + 1):
                dot(y - s, x + i + s, share * 0.8)
                dot(y + s, x + i + s, share * 0.8)
