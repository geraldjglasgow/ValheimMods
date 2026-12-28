"""The stern carvings: boards that hang flat on a stern (their backs at z = 0, x across, y up, z out of the ship)."""
import numpy as np

from sculpt import ball, box, curve, cut, egg, mirror, radii, ring, slab, tube, union

HALF = 0.02


def strand(p, line, wide, high=0.02, over=None):
    """A carved band lying on a board along a flat line: rounded, as wide as given, passing over where `over` lifts it."""
    c = curve([(x, y, 0) for x, y in line], 8)
    lift = np.full(len(c), 2 * HALF) if over is None else 2 * HALF + over(np.linspace(0, 1, len(c)))
    c[:, 2] = lift
    return tube(p, c, np.full(len(c), wide), (1, 1, high / wide))


def spiral(at, r, turns, begin, way=1, shrink=0.18, n=26):
    t = np.linspace(0, 1, n)
    a = begin + way * turns * 2 * np.pi * t
    s = r * (1 - (1 - shrink) * t)
    return [(at[0] + k * np.cos(b), at[1] + k * np.sin(b)) for k, b in zip(s, a)]


def dragons(p):
    """A crescent board, 1.9 m across: two dragons facing outward, their tails knotted in the middle."""
    q = mirror(p)
    x = np.clip(q[:, 0] / 0.95, 0, 1)
    top = 0.115 + 0.155 * np.cos(np.pi * np.minimum(x * 1.35, 1)) * 0.5 + 0.0775 - 0.03 * x ** 3
    low = -0.2 + 0.2 * x ** 2.4
    edge = np.maximum(np.maximum(q[:, 1] - top, low - q[:, 1]) * 0.94, q[:, 0] - 0.95)
    d = np.maximum(edge, np.abs(q[:, 2] - HALF) - HALF)
    d = union(0.003, d, np.hypot(edge + 0.012, q[:, 2] - 2 * HALF) - 0.0135)
    body = [(0.07, -0.09), (0.16, 0.07), (0.3, 0.06), (0.4, -0.055), (0.53, -0.045), (0.63, 0.04)]
    d = union(0.004, d, strand(q, body, 0.04, 0.03))
    d = union(0.004, d, strand(q, spiral((0.0, 0.03), 0.13, 0.9, -1.1, 1, 0.75), 0.021, 0.026))
    head = union(0.02, egg(q, (0.67, 0.055, 2 * HALF), (0.062, 0.05, 0.036)), tube(q, [(0.7, 0.05, 2 * HALF), (0.8, 0.055, 2 * HALF), (0.86, 0.075, 2 * HALF)], [0.036, 0.024, 0.02], (1, 1, 0.9)))
    jaw = tube(q, [(0.69, 0.02, 2 * HALF), (0.77, 0.0, 2 * HALF), (0.83, 0.012, 2 * HALF)], [0.024, 0.017, 0.011])
    d = union(0.006, d, head, jaw)
    d = union(0.003, cut(0.004, d, ball(q, (0.69, 0.075, 0.08), 0.017)), ball(q, (0.69, 0.075, 0.068), 0.011))
    d = union(0.004, d, strand(q, [(0.65, 0.09), (0.58, 0.125), (0.5, 0.115), (0.47, 0.085)], 0.015, 0.024))
    d = union(0.004, d, strand(q, [(0.33, 0.02), (0.36, -0.1), (0.29, -0.14), (0.23, -0.115)], 0.018, 0.026), strand(q, [(0.52, -0.05), (0.56, -0.105), (0.49, -0.125)], 0.014, 0.024))
    d = union(0.004, d, strand(q, spiral((0.33, 0.15), 0.052, 1.2, 3.5, -1), 0.013, 0.022), egg(q, (0, 0.03, 2 * HALF), (0.034, 0.034, 0.03)))
    return d


def sun(p):
    """A round board, 0.96 m across: a boss in a ring of eight curling rays, a rope round its rim."""
    r, a = np.hypot(p[:, 0], p[:, 1]), np.arctan2(p[:, 1], p[:, 0])
    d = np.minimum(np.maximum(r - 0.45, np.abs(p[:, 2] - HALF) - HALF), 1e9)
    d = union(0.005, d, egg(p, (0, 0, 2 * HALF), (0.095, 0.095, 0.05)), ring(p, (0, 0, 2 * HALF), 0.125, 0.014))
    step = 2 * np.pi / 8
    b = np.mod(a - r * 2.6 + step / 2, step) - step / 2
    wide = np.interp(r, [0.14, 0.2, 0.3, 0.385], [0.026, 0.05, 0.036, 0.004])
    d = union(0.004, d, np.maximum(np.hypot(np.maximum(np.abs(b) * r - wide, 0), np.maximum(p[:, 2] - 0.052, 0)) - 0.009, np.maximum(np.maximum(0.13 - r, r - 0.395), 0.03 - p[:, 2])))
    twist = 0.0052 * np.cos(a * 34 + np.arctan2(p[:, 2] - 2 * HALF, r - 0.437) * 2)
    return union(0.004, d, np.hypot(r - 0.437, p[:, 2] - 2 * HALF) - 0.024 - twist)


def scroll(p):
    """A bracket, 0.9 m long and 0.45 high: a vine rolling along the rail into a great scroll, for a quarter; the other hand by turning its face."""
    line = [(-0.43, 0.12), (-0.3, 0.16), (-0.12, 0.14), (0.05, 0.06)] + spiral((0.22, 0.0), 0.185, 1.55, 2.75, -1)
    c = curve([(x, y, 2 * HALF) for x, y in line], 8)
    wide = radii(len(c), 0.02, 0.034, 0.037, 0.036, 0.034, 0.031, 0.028, 0.024)
    d = tube(p, c, wide, (1, 1, 0.8))
    d = cut(0.005, d, tube(p, c + [0, 0, 0.03], wide * 0.3))
    d = np.maximum(union(0.006, d, slabbed(p, line)), -p[:, 2])
    leaves = (((-0.3, 0.14), (-0.25, 0.04), (-0.14, 0.02), 1), ((-0.12, 0.13), (-0.1, 0.0), (0.0, -0.06), 1), ((-0.36, 0.15), (-0.31, 0.215), (-0.21, 0.225), 1), ((-0.1, 0.15), (-0.03, 0.215), (0.07, 0.215), 1))
    for a, b, c, _ in leaves:
        l = curve([(*a, HALF), (*b, 1.7 * HALF), (*c, HALF)], 6)
        leaf = np.maximum(tube(p, l, radii(len(l), 0.016, 0.044, 0.006), (1, 1, 0.75)), -p[:, 2])
        d = union(0.005, d, cut(0.004, leaf, tube(p, l + [0, 0, 0.034], radii(len(l), 0.004, 0.008, 0.002))))
    return union(0.005, d, np.maximum(egg(p, (0.22, 0.0, HALF), (0.05, 0.05, 0.055)), -p[:, 2]))


def slabbed(p, line):
    """The board behind a line, its foot on the stern."""
    c = curve([(x, y, 0) for x, y in line], 6)
    q = p.copy()
    q[:, 2] = 0
    near = tube(q, c, np.full(len(c), 0.056))
    return np.maximum(near, np.abs(p[:, 2] - HALF * 0.75) - HALF * 0.75)


BOARDS = {
    'dragons': (dragons, (-1.0, -0.24, 0), (1.0, 0.3, 0.1), True),
    'sun': (sun, (-0.49, -0.49, 0), (0.49, 0.49, 0.1), False),
    'scroll': (scroll, (-0.5, -0.28, 0), (0.5, 0.28, 0.1), False),
}
TRIANGLES = {'dragons': 5600, 'sun': 4600, 'scroll': 3600}


def field(name):
    make = BOARDS[name][0]
    return lambda p: np.maximum(make(p), -p[:, 2])
