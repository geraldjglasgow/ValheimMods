"""The carved heads beside the workshop's five: each a field, its bounds, and the height its neck ends at (`start`)."""
import numpy as np

from sculpt import (ball, both, box, curve, cut, disc, egg, foot, mirror, radii, ring, slab, tube, turn, union)


def neck(p, line, *size, across=1.0):
    c = curve(line, 10)
    return tube(p, c, radii(len(c), *size), (across, 1, 1))


def eye(p, d, at, r, brow=0.6):
    """An eye set into d at x > 0: a socket, the ball in it and a lid over it."""
    at = np.asarray(at)
    d = cut(0.012, d, ball(p, at + [r * 0.35, 0, 0], r * 1.25))
    d = union(0.004, d, ball(p, at - [r * 0.15, 0, 0], r))
    lid = tube(p, curve([at + [r * 0.1, r * 0.2, -r * 1.5], at + [r * 0.35, r * 1.05, 0], at + [r * 0.1, r * 0.1, r * 1.5]], 6), radii(13, 0.3 * r, brow * r, 0.3 * r))
    return union(0.006, d, lid)


def ram(p):
    q = mirror(p)
    d = neck(q, [(0, 0.08, 0), (0, 0.35, -0.03), (0, 0.65, -0.01), (0, 0.86, 0.05)], 0.15, 0.135, 0.125, 0.12)
    skull = union(0.06, egg(q, (0, 0.93, 0.07), (0.115, 0.125, 0.135)), tube(q, curve([(0, 0.925, 0.12), (0, 0.865, 0.235), (0, 0.785, 0.3)], 8), radii(17, 0.112, 0.093, 0.074), (0.8, 1, 1)))
    d = union(0.05, d, skull)
    for i, y in enumerate(np.arange(0.2, 0.84, 0.085)):  # the fleece: rows of curls round the neck
        for a in np.arange(0 if i % 2 else 26, 181, 52):
            s, c = np.sin(np.radians(a)), np.cos(np.radians(a))
            d = union(0.018, d, ball(q, (0.118 * s, y, -0.02 + 0.125 * c), 0.043))
    d = cut(0.01, d, tube(q, [(0.0, 0.752, 0.37), (0.045, 0.758, 0.32), (0.074, 0.8, 0.235)], [0.009, 0.01, 0.004]), ball(q, (0.03, 0.803, 0.366), 0.014))
    d = eye(q, d, (0.083, 0.935, 0.175), 0.024)
    t = np.linspace(0, 1, 60)
    a = np.radians(75 + 455 * t)
    r = 0.185 * (1 - 0.62 * t)
    horn = np.stack([0.07 + 0.165 * t ** 0.75, 0.9 + r * np.sin(a), 0.0 + r * np.cos(a) - 0.01], 1)
    size = 0.062 * (1 - 0.8 * t) * (1 + 0.1 * np.sin(t * 95))
    ear = tube(q, [(0.09, 0.9, 0.06), (0.15, 0.86, 0.1), (0.19, 0.83, 0.11)], [0.022, 0.028, 0.008], (1, 0.6, 1))
    return union(0.01, union(0.012, d, ear), tube(q, horn, size)), 0.78


def bear(p):
    q = mirror(p)
    d = neck(q, [(0, 0.08, 0), (0, 0.4, -0.04), (0, 0.72, -0.02), (0, 0.84, 0.02)], 0.16, 0.165, 0.17, 0.165)
    skull = union(0.05, egg(q, (0, 0.93, 0.05), (0.17, 0.145, 0.16)), egg(q, (0.075, 0.86, 0.1), (0.09, 0.08, 0.1)))
    muzzle = union(0.03, box(q, (0, 0.9, 0.26), (0.07, 0.045, 0.1), 0.04), egg(q, (0, 0.93, 0.35), (0.045, 0.032, 0.03)))
    jaw = tube(q, [(0, 0.8, 0.13), (0, 0.79, 0.3)], [0.065, 0.045], (1, 0.6, 1))
    d = union(0.045, d, skull, muzzle)
    d = union(0.03, d, jaw)
    d = cut(0.006, d, box(turn(q, (0, 0.835, 0.27), 'x', 6), (0, 0, 0.05), (0.09, 0.014, 0.11), 0.01), ball(q, (0.022, 0.937, 0.378), 0.012))
    for x, z, up in ((0.045, 0.335, 1), (0.05, 0.285, 1), (0.036, 0.3, -1)):  # teeth
        d = union(0.003, d, tube(q, [(x, 0.835 + 0.018 * up, z), (x, 0.835 - 0.014 * up, z + 0.004)], [0.011, 0.003]))
    d = union(0.02, d, cut(0.012, egg(q, (0.135, 1.05, 0.02), (0.055, 0.06, 0.032)), egg(q, (0.14, 1.055, 0.055), (0.034, 0.038, 0.03))))
    d = eye(q, d, (0.08, 0.965, 0.178), 0.018, 0.8)
    for i, y in enumerate(np.arange(0.2, 0.86, 0.075)):  # fur: tufts laid like shingles, pointing down
        for a in np.arange(0 if i % 2 else 18, 181, 36):
            s, c = np.sin(np.radians(a)), np.cos(np.radians(a))
            at = np.array([0.152 * s, y, -0.035 + 0.152 * c])
            out = np.array([s, 0, c])
            d = union(0.012, d, tube(q, [at + [0, 0.045, 0], at + out * 0.017 - [0, 0.015, 0], at + out * 0.024 - [0, 0.06, 0]], [0.012, 0.026, 0.005]))
    return d, 0.76


def stag(p):
    q = mirror(p)
    d = neck(q, [(0, 0.08, 0), (0, 0.35, -0.06), (0, 0.68, -0.05), (0, 0.88, 0.02)], 0.145, 0.12, 0.095, 0.085, across=0.85)
    skull = union(0.05, egg(q, (0, 0.93, 0.05), (0.08, 0.085, 0.11)), tube(q, curve([(0, 0.92, 0.08), (0, 0.87, 0.19), (0, 0.815, 0.275)], 8), radii(17, 0.08, 0.06, 0.05), (0.82, 1, 1)))
    d = union(0.05, d, skull)
    for i in range(9):  # the ruff down its breast
        y = 0.74 - i * 0.058
        z = np.interp(y, [0.2, 0.35, 0.68, 0.8], [0.09, 0.06, 0.042, 0.06])
        for x in ((0.0, 0.056) if i % 2 else (0.028, 0.078)):
            d = union(0.014, d, tube(q, [(x, y, z - 0.02 - x * 0.35), (x * 1.08, y - 0.035, z + 0.018 - x * 0.35), (x, y - 0.095, z + 0.022 - x * 0.35)], [0.02, 0.025, 0.005]))
    d = cut(0.008, d, tube(q, [(0, 0.783, 0.32), (0.035, 0.793, 0.27), (0.056, 0.83, 0.2)], [0.008, 0.008, 0.003]), ball(q, (0.024, 0.832, 0.318), 0.011))
    d = eye(q, d, (0.064, 0.935, 0.12), 0.021)
    ear = cut(0.008, tube(q, [(0.06, 0.965, 0.0), (0.13, 1.0, -0.03), (0.2, 1.01, -0.05)], [0.02, 0.034, 0.007], (1, 1, 0.7)), tube(q, [(0.09, 0.985, 0.025), (0.14, 1.005, 0.015), (0.18, 1.01, -0.01)], [0.008, 0.017, 0.004]))
    d = union(0.012, d, ear)
    beam = curve([(0.035, 1.0, 0.02), (0.1, 1.1, -0.06), (0.21, 1.22, -0.1), (0.25, 1.36, -0.06), (0.21, 1.48, 0.0)], 8)
    d = union(0.01, d, tube(q, beam, radii(len(beam), 0.028, 0.025, 0.021, 0.016, 0.006)))
    for a, b, c, r in (((0.055, 1.04, -0.01), (0.08, 1.08, 0.08), (0.085, 1.15, 0.13), 0.017), ((0.14, 1.145, -0.08), (0.18, 1.18, 0.02), (0.18, 1.25, 0.07), 0.017),
                       ((0.235, 1.27, -0.095), (0.31, 1.33, -0.12), (0.33, 1.42, -0.12), 0.016), ((0.25, 1.36, -0.06), (0.3, 1.43, -0.02), (0.31, 1.5, 0.0), 0.014)):
        d = union(0.012, d, tube(q, curve([a, b, c], 6), radii(13, r, r * 0.8, 0.005)))
    return d, 0.78


def boar(p):
    q = mirror(p)
    d = neck(q, [(0, 0.08, 0), (0, 0.38, -0.05), (0, 0.68, -0.04), (0, 0.82, 0.02)], 0.155, 0.15, 0.15, 0.14)
    wedge = tube(q, curve([(0, 0.86, 0.03), (0, 0.83, 0.15), (0, 0.775, 0.28), (0, 0.745, 0.37)], 8), radii(25, 0.15, 0.125, 0.085, 0.068), (0.92, 1, 1))
    d = union(0.05, d, wedge)
    snout = disc(turn(q, (0, 0.74, 0.425), 'x', 18), (0, 0, 0), 0.074, 0.018, 0.014)
    d = union(0.014, d, snout)
    d = cut(0.005, d, egg(q, (0.026, 0.747, 0.448), (0.013, 0.018, 0.02)))
    d = cut(0.008, d, tube(q, [(0.05, 0.695, 0.4), (0.082, 0.715, 0.29), (0.11, 0.77, 0.19)], [0.009, 0.011, 0.004]))
    tusk = curve([(0.064, 0.695, 0.31), (0.115, 0.705, 0.34), (0.138, 0.775, 0.355), (0.124, 0.855, 0.34)], 6)
    d = union(0.006, d, tube(q, tusk, radii(len(tusk), 0.021, 0.02, 0.015, 0.004)))
    upper = curve([(0.068, 0.745, 0.29), (0.1, 0.76, 0.3), (0.112, 0.805, 0.295)], 5)
    d = union(0.005, d, tube(q, upper, radii(len(upper), 0.015, 0.013, 0.004)))
    d = eye(q, d, (0.101, 0.885, 0.14), 0.017, 0.95)
    d = union(0.015, d, cut(0.008, tube(q, [(0.09, 0.95, -0.02), (0.14, 1.03, -0.02), (0.155, 1.1, 0.005)], [0.028, 0.034, 0.006], (0.8, 1, 0.7)), tube(q, [(0.11, 0.97, 0.022), (0.147, 1.04, 0.02)], [0.012, 0.012])))
    crest = curve([(0, 0.98, 0.12), (0, 1.0, 0.0), (0, 0.93, -0.13), (0, 0.72, -0.185), (0, 0.45, -0.19), (0, 0.22, -0.155)], 12)
    for i in range(1, len(crest) - 1, 3):  # the bristles down its back
        way = crest[i + 1] - crest[i - 1]
        out = np.array([0, way[2], -way[1]]) / np.linalg.norm(way)
        out = out if out @ (crest[i] - [0, 0.6, 0.02]) > 0 else -out
        lean = out * 0.055 + way / np.linalg.norm(way) * 0.03
        d = union(0.008, d, tube(q, [crest[i] - out * 0.03, crest[i] + lean], [0.024, 0.005], (0.75, 1, 1)))
    for i, y in enumerate(np.arange(0.22, 0.74, 0.075)):  # hide laid in ragged rows
        for a in np.arange(14 if i % 2 else 32, 160, 36):
            s, c = np.sin(np.radians(a)), np.cos(np.radians(a))
            at, out = np.array([0.142 * s, y, -0.045 + 0.142 * c]), np.array([s, 0, c])
            d = union(0.01, d, tube(q, [at + [0, 0.05, 0], at + out * 0.012, at + out * 0.02 - [0, 0.055, 0]], [0.01, 0.02, 0.004]))
    return d, 0.72


def maiden(p):
    q = mirror(p)
    body = curve([(0, 0.1, 0), (0, 0.3, 0.02), (0, 0.46, 0.05), (0, 0.58, 0.05)], 8)
    d = tube(q, body, radii(len(body), 0.15, 0.125, 0.14, 0.12), (1.05, 1, 0.92))
    d = union(0.05, d, tube(q, [(0, 0.64, 0.02), (0.15, 0.6, 0.0)], [0.065, 0.055]), egg(q, (0.062, 0.52, 0.135), (0.062, 0.066, 0.055)))
    arm = curve([(0.17, 0.59, 0.0), (0.2, 0.44, -0.01), (0.15, 0.33, 0.08), (0.05, 0.36, 0.165)], 8)
    d = union(0.018, d, tube(q, arm, radii(len(arm), 0.05, 0.04, 0.036, 0.027)), egg(q, (0.022, 0.375, 0.178), (0.035, 0.03, 0.024)))
    d = union(0.03, d, tube(q, [(0, 0.62, 0.02), (0, 0.76, 0.035)], [0.056, 0.047]))
    for i, a in enumerate(np.arange(0, 181, 22.5)):  # the gown's folds
        s, c = np.sin(np.radians(a)), np.cos(np.radians(a))
        d = union(0.012, d, tube(q, curve([(0.098 * s, 0.37, 0.03 + 0.09 * c), (0.13 * s, 0.24, 0.02 + 0.115 * c), (0.155 * s, 0.13, 0.13 * c)], 5), radii(11, 0.008, 0.015, 0.019)))
    d = union(0.006, d, ring(turn(q, (0, 0.4, 0.035), 'x', 8) / [1.08, 1, 1], (0, 0, 0), 0.118, 0.013, axis=1))
    face = union(0.03, egg(q, (0, 0.86, 0.05), (0.075, 0.098, 0.088)), egg(q, (0, 0.8, 0.083), (0.045, 0.045, 0.045)))
    d = union(0.018, d, face)
    d = cut(0.02, d, egg(q, (0.036, 0.872, 0.148), (0.024, 0.016, 0.022)))
    d = union(0.004, d, egg(q, (0.031, 0.87, 0.118), (0.016, 0.0095, 0.013)))
    d = union(0.01, d, tube(q, [(0, 0.89, 0.128), (0, 0.838, 0.153)], [0.009, 0.0135]), tube(q, [(0.008, 0.893, 0.134), (0.052, 0.893, 0.112)], [0.008, 0.007]))
    d = union(0.005, d, egg(q, (0, 0.807, 0.127), (0.022, 0.0065, 0.012)), egg(q, (0, 0.793, 0.124), (0.018, 0.0065, 0.012)))
    helm = cut(0.004, egg(q, (0, 0.9, 0.03), (0.092, 0.115, 0.108)), box(q, (0, 0.8, 0.05), (0.2, 0.115, 0.3)))
    d = union(0.004, d, helm, tube(q, [(0, 0.918, 0.146), (0, 1.0, 0.09), (0, 1.02, 0.02)], [0.011, 0.012, 0.014]))
    band = curve([(0, 0.915, 0.135), (0.07, 0.915, 0.105), (0.1, 0.915, 0.03), (0.07, 0.915, -0.05), (0, 0.915, -0.085)], 6)
    d = union(0.003, d, tube(q, band, np.full(len(band), 0.0125)))
    for i, (rise, long) in enumerate(((78, 0.17), (56, 0.2), (34, 0.205), (13, 0.18))):  # the helm's wings, four feathers fanned back
        c, s = np.cos(np.radians(rise)), np.sin(np.radians(rise))
        root = np.array([0.096 + 0.004 * i, 0.935, 0.045 - 0.012 * i])
        mid, tip = root + [0.022, long * 0.55 * s + 0.012, -long * 0.55 * c], root + [0.036, long * s + 0.02, -long * c]
        d = union(0.004, d, tube(q, curve([root, mid, tip], 6), radii(13, 0.02, 0.03, 0.011), (0.5, 1, 1)))
    d = union(0.004, d, disc(q, (0.1, 0.935, 0.045), 0.03, 0.012, 0.006, axis=0))
    for i in range(17):  # a braid over each shoulder
        y = 0.8 - i * 0.027
        x = 0.088 + 0.028 * np.sin(min(i / 7, 1) * 1.5)
        z = 0.01 + 0.13 * min(i / 8, 1) ** 1.4
        side = 0.011 * (1 if i % 2 else -1)
        d = union(0.004, d, egg(q, (x + side, y, z), (0.021, 0.024, 0.021)))
    d = union(0.05, d, egg(q, (0, 0.8, -0.03), (0.082, 0.13, 0.055)))
    return d, 0.62


def shield(p):
    d = neck(p, [(0, 0.08, 0), (0, 0.3, -0.03), (0, 0.6, -0.04)], 0.14, 0.11, 0.095, across=1.1)
    for side, z in ((1, -0.012), (-1, -0.045)):  # two bearded axes crossed behind it, one before the other
        q = turn(p, (0, 0.62, z), 'z', 38 * side)
        d = union(0.004, d, tube(q, [(0, -0.42, 0), (0, 0.42, 0)], [0.021, 0.017]), ball(q, (0, -0.43, 0), 0.027))
        blade = slab(q, [(0, 0.24, 0), (0, 0.38, 0), (-side * 0.13, 0.415, 0), (-side * 0.175, 0.31, 0), (-side * 0.15, 0.165, 0), (-side * 0.075, 0.235, 0)], 0.007)
        thick = np.clip(1 + (q[:, 0] * -side) / -0.2, 0.25, 1)
        d = union(0.004, d, blade - 0.009 * thick, box(q, (side * 0.012, 0.31, 0), (0.036, 0.062, 0.027), 0.01))
    d = union(0.01, d, box(p, (0, 0.6, 0.0), (0.06, 0.1, 0.05), 0.02))
    dome = p - [0, 0.6, 0.075 - 0.55]
    r = np.hypot(p[:, 0], p[:, 1] - 0.6)
    plate = np.maximum(np.abs(np.linalg.norm(dome, axis=1) - 0.55) - 0.016, r - 0.3)
    grooves = np.min([np.abs(p[:, 0] - x) for x in np.arange(-0.24, 0.25, 0.08)], axis=0)
    face = 0.091 - 0.55 + np.sqrt(np.maximum(0.55 ** 2 - r ** 2, 0.01))
    plate = np.maximum(plate, -np.maximum(grooves - 0.007, face - 0.011 - p[:, 2]))
    d = union(0.004, d, plate)
    d = union(0.004, d, np.hypot(r - 0.297, p[:, 2] - (face - 0.012)) - 0.022)
    a = np.arctan2(p[:, 0], p[:, 1] - 0.6)
    for k in range(12):
        t = k * np.pi / 6
        d = union(0.002, d, ball(p, (0.297 * np.sin(t), 0.6 + 0.297 * np.cos(t), 0.02), 0.014))
    swirl = np.abs(np.mod(a * 3 / (2 * np.pi) + r * 4.2 + 0.5, 1) - 0.5) * 2 * np.pi * r / 3  # three arms turning out of the boss
    d = union(0.004, d, np.maximum(np.hypot(np.maximum(swirl - 0.015, 0), p[:, 2] - face) - 0.014, np.maximum(r - 0.27, 0.09 - r)))
    d = union(0.006, d, egg(p, (0, 0.6, 0.09), (0.077, 0.077, 0.066)), ring(p, (0, 0.6, 0.09), 0.088, 0.013))
    return d, 0.27


def drake(p):
    q = mirror(p)
    line = curve([(0, 0.08, 0), (0, 0.3, 0.05), (0, 0.55, 0.03), (0, 0.8, -0.07), (0, 1.0, -0.05), (0, 1.09, 0.06)], 10)
    d = tube(q, line, radii(len(line), 0.15, 0.135, 0.125, 0.092, 0.078, 0.075), (0.9, 1, 1))
    head = union(0.035, egg(q, (0, 1.11, 0.1), (0.078, 0.074, 0.11)), tube(q, curve([(0, 1.11, 0.14), (0, 1.095, 0.27), (0, 1.1, 0.38)], 6), radii(13, 0.066, 0.046, 0.036), (1.05, 0.85, 1)))
    jaw = tube(q, curve([(0, 1.045, 0.1), (0, 0.99, 0.23), (0, 0.975, 0.33)], 6), radii(13, 0.05, 0.033, 0.018), (1.05, 0.75, 1))
    d = union(0.035, d, head)
    d = union(0.015, d, jaw, egg(q, (0.022, 1.128, 0.385), (0.017, 0.018, 0.022)))
    d = cut(0.004, d, ball(q, (0.026, 1.132, 0.405), 0.009))
    for z, x in ((0.35, 0.03), (0.3, 0.036), (0.25, 0.041)):  # fangs
        d = union(0.003, d, tube(q, [(x, 1.075, z), (x, 1.035, z + 0.005)], [0.011, 0.003]), tube(q, [(x * 0.8, 0.99 + (0.35 - z) * 0.15, z - 0.03), (x * 0.8, 1.025 + (0.35 - z) * 0.15, z - 0.028)], [0.009, 0.003]))
    d = union(0.004, d, tube(q, curve([(0, 1.03, 0.16), (0, 1.02, 0.28), (0, 1.045, 0.38), (0, 1.075, 0.44)], 6), radii(19, 0.016, 0.016, 0.012, 0.005), (1.3, 0.8, 1)))
    d = eye(q, d, (0.066, 1.135, 0.165), 0.018, 0.9)
    horn = curve([(0.05, 1.16, 0.06), (0.085, 1.21, -0.04), (0.1, 1.235, -0.15), (0.085, 1.3, -0.23)], 6)
    d = union(0.008, d, tube(q, horn, radii(len(horn), 0.027, 0.022, 0.015, 0.004)))
    fin = curve([(0.07, 1.08, 0.04), (0.12, 1.07, -0.04), (0.15, 1.09, -0.1)], 6)
    d = union(0.008, d, tube(q, fin, radii(len(fin), 0.02, 0.02, 0.004), (0.7, 1, 1)))
    for i in range(6, len(line) - 6, 4):  # a crest of spines down its back
        way = line[i + 1] - line[i - 1]
        out = np.array([0, way[2], -way[1]]) / np.linalg.norm(way)
        size = 0.13 - 0.05 * i / len(line)
        d = union(0.006, d, tube(q, [line[i] + out * (size - 0.05), line[i] + out * (size + 0.055) - way / np.linalg.norm(way) * 0.03], [0.026, 0.004], (0.55, 1, 1)))
    for i in range(5, 38, 4):  # belly plates
        way = line[i + 1] - line[i - 1]
        front = -np.array([0, way[2], -way[1]]) / np.linalg.norm(way)
        r = np.interp(i / len(line), np.linspace(0, 1, 6), (0.15, 0.135, 0.125, 0.092, 0.078, 0.075))
        d = union(0.006, d, tube(q, [line[i] + front * (r - 0.012), line[i] + front * (r - 0.012) + [0.052, 0.006, 0]], [0.021, 0.014]))
    root, wrist = np.array([0.09, 0.5, -0.03]), np.array([0.3, 0.86, -0.14])
    tips = [np.array(t) for t in ((0.62, 1.12, -0.24), (0.66, 0.84, -0.27), (0.56, 0.58, -0.25), (0.36, 0.4, -0.18))]
    wing = tube(q, [root, wrist], [0.038, 0.026])
    fan = [wrist, *tips]
    for a, b in zip(fan[1:-1], fan[2:]):  # each web hollowed between its fingers
        sag = (a + b) / 2 * 0.84 + wrist * 0.16
        wing = union(0.004, wing, slab(q, [wrist, a, sag], 0.006) - 0.004, slab(q, [wrist, sag, b], 0.006) - 0.004)
    low = (tips[3] + root) / 2 * 0.86 + wrist * 0.14
    wing = union(0.004, wing, slab(q, [wrist, tips[3], low], 0.006) - 0.004, slab(q, [wrist, low, root], 0.006) - 0.004)
    for t in tips:
        bow = curve([wrist, (wrist + t) / 2 + [0, 0.025, 0.02], t], 6)
        wing = union(0.006, wing, tube(q, bow, radii(len(bow), 0.02, 0.015, 0.006)))
    wing = union(0.005, wing, tube(q, [wrist, wrist + [0.0, 0.085, 0.03]], [0.018, 0.003]))
    return union(0.02, d, wing), 0.42


HEADS = {
    'ram': (ram, (-0.34, 0, -0.3), (0.34, 1.2, 0.52), True),
    'bear': (bear, (-0.3, 0, -0.3), (0.3, 1.18, 0.46), True),
    'stag': (stag, (-0.42, 0, -0.3), (0.42, 1.58, 0.48), True),
    'boar': (boar, (-0.3, 0, -0.34), (0.3, 1.2, 0.58), True),
    'maiden': (maiden, (-0.32, 0, -0.32), (0.32, 1.26, 0.32), True),
    'shield': (shield, (-0.44, 0, -0.24), (0.44, 1.1, 0.24), False),
    'drake': (drake, (-0.74, 0, -0.38), (0.74, 1.38, 0.52), True),
}


def field(name):
    make = HEADS[name][0]
    return lambda p: np.maximum(union(0.015, foot(p), make(p)[0]), -p[:, 1])


def start(name):
    return HEADS[name][0](np.zeros((1, 3)))[1]
TRIANGLES = {'stag': 5400, 'maiden': 6000, 'shield': 5200, 'drake': 6400, 'bear': 5200, 'ram': 5200}
