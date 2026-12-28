"""A plain picture of a mesh: a depth buffer, one lamp over the shoulder and a little light from the sky, wood coloured."""
import numpy as np
from PIL import Image


def picture(v, n, f, size=420, yaw=35, pitch=12, wood=(0.62, 0.46, 0.3)):
    a, b = np.radians(yaw), np.radians(pitch)
    spin = np.array([[np.cos(a), 0, -np.sin(a)], [0, 1, 0], [np.sin(a), 0, np.cos(a)]])
    tilt = np.array([[1, 0, 0], [0, np.cos(b), -np.sin(b)], [0, np.sin(b), np.cos(b)]])
    m = tilt @ spin
    p, q = v @ m.T, n @ m.T
    low, high = p.min(0), p.max(0)
    scale = 0.92 * size / max(high[0] - low[0], high[1] - low[1])
    at = (p[:, :2] - (low[:2] + high[:2]) / 2) * scale
    at = np.stack([size / 2 - at[:, 0], size / 2 - at[:, 1]], 1)  # looking back along +z: the right hand is -x
    depth, normal = np.full((size, size), -1e9), np.zeros((size, size, 3))
    for t in f:
        (x0, y0), (x1, y1), (x2, y2) = at[t]
        area = (x1 - x0) * (y2 - y0) - (x2 - x0) * (y1 - y0)
        if abs(area) < 1e-9:
            continue
        xs = np.arange(max(int(min(x0, x1, x2)), 0), min(int(max(x0, x1, x2)) + 2, size))
        ys = np.arange(max(int(min(y0, y1, y2)), 0), min(int(max(y0, y1, y2)) + 2, size))
        if not len(xs) or not len(ys):
            continue
        gx, gy = np.meshgrid(xs, ys)
        w1 = ((gx - x0) * (y2 - y0) - (x2 - x0) * (gy - y0)) / area
        w2 = ((x1 - x0) * (gy - y0) - (gx - x0) * (y1 - y0)) / area
        w0 = 1 - w1 - w2
        z = w0 * p[t[0], 2] + w1 * p[t[1], 2] + w2 * p[t[2], 2]
        hit = (w0 >= -1e-6) & (w1 >= -1e-6) & (w2 >= -1e-6) & (z > depth[gy, gx])
        depth[gy[hit], gx[hit]] = z[hit]
        normal[gy[hit], gx[hit]] = (w0[..., None] * q[t[0]] + w1[..., None] * q[t[1]] + w2[..., None] * q[t[2]])[hit]
    normal /= np.maximum(np.linalg.norm(normal, axis=2), 1e-9)[..., None]
    lamp = np.array([0.45, 0.62, 0.64])
    light = 0.22 + 0.16 * (normal[..., 1] + 1) / 2 + 0.72 * np.clip(normal @ (lamp / np.linalg.norm(lamp)), 0, 1)
    out = np.where((depth > -1e8)[..., None], np.array(wood) * light[..., None], 0.88)
    return Image.fromarray((np.clip(out, 0, 1) ** (1 / 1.25) * 255).astype(np.uint8))


def sheet(pictures, across):
    w, h = pictures[0].size
    rows = (len(pictures) + across - 1) // across
    out = Image.new('RGB', (w * across, h * rows), (225, 225, 225))
    for i, picture_ in enumerate(pictures):
        out.paste(picture_, ((i % across) * w, (i // across) * h))
    return out
