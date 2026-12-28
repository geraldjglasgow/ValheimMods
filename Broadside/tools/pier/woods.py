"""The six later dock woods: each one's strips, painted with brush.py. Colours measured by eye and average from the game's
own woods and metals (2026-12-25: frostwood_d, woodpile_diffuse, DarkWoodBeams_d, ShootStack_d, BlackWood_d,
flametalbeam_d, bloodgold_bar_d, Carapace_d, frostcore_d), none of their pixels used."""
import numpy as np
from brush import *


def plank(rng, h, w, colours, tone=0.5, contrast=0.13, long=44, short=7, wave=0.0, spread=0.07, knot=1.2, split=1.0,
          top=0.12, bottom=-0.3, wear=0.0):
    """A board: its own tone, grain, blotches, knots and splits, a lit edge and a shaded one, paler where feet go."""
    g = grain(rng, h, w, long, short, wave)
    t = tone + rng.normal(0, spread) + contrast * g + 0.05 * noise(rng, h, w, 34, 5)
    k, kr = knots(rng, h, w, knot)
    cut = splits(rng, h, w, split)
    middle = np.sin(np.linspace(0, np.pi, h))[:, None]
    t = t + k + edges(h, top, bottom) + wear * middle * np.clip(0.6 + 0.5 * noise(rng, 1, w, 60), 0, 1.4) - 0.5 * cut
    relief = 0.07 * g + kr - 0.5 * cut + edges(h, -0.16, -0.34)
    return {"rgb": ramp(t, colours), "relief": relief, "tone": t}


class Wood:
    """What a wood paints: ends, timbers, round poles, metal, boards, and a plain stretch that repeats both ways."""
    finish = 1.0

    def swatch(self, rng, h, w):
        s = plank(rng, h, w, self.boards, knot=5, split=5, top=0, bottom=0, spread=0, wave=getattr(self, "wave", 0))
        s["relief"] -= edges(h, -0.16, -0.34)
        return s

    def rough(self, rng, h, w):
        """The same in its bark, or at its roughest: what a decoration's poles and logs wear."""
        return self.pole(rng, h, w) if hasattr(self, "pole") else self.worn(rng, self.swatch(rng, h, w))


class ElderBark(Wood):
    boards = [(44, 35, 24), (82, 66, 46), (112, 94, 68), (138, 118, 88)]
    skin = [(36, 31, 25), (76, 70, 57), (108, 102, 86), (142, 135, 117)]
    moss, iron = (74, 80, 42), [(40, 40, 42), (78, 79, 82), (108, 110, 114), (150, 152, 156)]

    def end(self, rng, n):
        return ends(rng, n, [(70, 46, 28), (128, 90, 56), (166, 122, 78), (190, 148, 100)], self.skin, 0.55, 0.6)

    def pole(self, rng, h, w):
        s = bark(rng, h, w, self.skin, (17, 1.5), 0.4, 1.05)
        s["rgb"] = mix(s["rgb"], self.moss, patches(rng, h, w, 15, 3.5, 1.05, 0.6) * np.clip(1.35 - s["tone"], 0, 1))
        return s

    def timber(self, rng, h, w):
        return self.pole(rng, h, w)

    def board(self, rng, h, w):
        # a slab sawn once through the log: its two long edges still in the bark
        s = plank(rng, h, w, self.boards, 0.52, 0.14, 36, 6, 0.8, 0.08, 2.2, 1.6, 0, 0, 0.07)
        b = bark(rng, h, w, self.skin, (12, 1.0), 0.4, 0.5)
        rows = np.arange(h)[:, None]
        inner = 0.9 + 0.75 * noise(rng, 1, w, 7) + 0.35 * noise(rng, 1, w, 2)
        lower = 1.1 + 0.8 * noise(rng, 1, w, 8) + 0.35 * noise(rng, 1, w, 2)
        edge = (rows < inner) | (h - 1 - rows < lower)
        rim = ((rows < inner + 1) | (h - 1 - rows < lower + 1)) & ~edge
        s["rgb"] = np.where(edge[..., None], b["rgb"] * 0.9, s["rgb"])
        s["rgb"] = np.where(rim[..., None], s["rgb"] * 0.72, s["rgb"])
        s["relief"] = np.where(edge, b["relief"] - 0.35, s["relief"])
        near = np.clip(1.2 - np.minimum(rows, h - 1 - rows) / 3.0, 0, 1)
        s["rgb"] = mix(s["rgb"], self.moss, near * patches(rng, h, w, 11, 1.5, 0.9, 0.6))
        nails(rng, s, 36, self.iron[1], (62, 40, 24), (4, h - 5))
        return s

    def strap(self, rng, h, w):
        return metal(rng, h, w, self.iron, ((96, 58, 34), 0.7))


class Silver(Wood):
    """Fine wood gone grey on the mountain, its grain stood out by frost, shod in silver."""
    boards = [(74, 65, 56), (118, 105, 90), (150, 136, 118), (184, 172, 154)]
    silver = [(74, 80, 92), (138, 146, 160), (186, 193, 204), (236, 240, 246)]
    rime = (214, 224, 232)

    def end(self, rng, n):
        return ends(rng, n, [(92, 74, 56), (142, 118, 92), (176, 152, 124), (202, 182, 156)], None, 0.55, 0.5)

    def worn(self, rng, s):
        s["rgb"] *= 0.84
        self.frosted(rng, s, 1.2, 0.5)
        return s

    def frosted(self, rng, s, over, share):
        h, w = s["relief"].shape
        s["rgb"] = mix(s["rgb"], self.rime, np.clip(noise(rng, h, w, 9, 0.6) - over, 0, 1) * share)

    def timber(self, rng, h, w):
        s = plank(rng, h, w, self.boards, 0.46, 0.15, 60, 9, 0, 0.05, 0.6, 1.4, 0.16, -0.3)
        self.frosted(rng, s, 1.5, 0.5)
        return s

    def board(self, rng, h, w):
        s = plank(rng, h, w, self.boards, 0.53, 0.16, 62, 8, 0, 0.09, 1.0, 1.8, 0.1, -0.36, 0.06)
        self.frosted(rng, s, 1.5, 0.55)
        nails(rng, s, 26, self.silver[2], None)
        return s

    def strap(self, rng, h, w):
        return metal(rng, h, w, self.silver, ((92, 98, 112), 1.0))


class Tarred(Wood):
    """Boards payed over with tar until it lies in the seams and runs down the timbers, worn back to brown on top."""
    boards = [(17, 14, 11), (38, 30, 21), (62, 47, 31), (96, 73, 47)]
    pitch, sheen = (19, 16, 14), (74, 68, 62)
    black = [(21, 24, 22), (45, 52, 47), (68, 78, 70), (122, 134, 124)]

    def end(self, rng, n):
        return ends(rng, n, [(24, 18, 12), (52, 39, 26), (82, 62, 40), (108, 84, 56)], None, 0.42, 0.5)

    def worn(self, rng, s):
        self.tar(rng, s, 0.0, 24)
        return s

    def tar(self, rng, s, over, runs):
        h, w = s["relief"].shape
        film = np.clip((noise(rng, h, w, 15, 2.0) - over) * 2.2, 0, 1)
        s["rgb"] = mix(s["rgb"], self.pitch, film * 0.88)
        s["relief"] += 0.22 * film
        # light caught along a film's upper edge
        lip = np.clip(film - np.roll(film, 1, 0), 0, 1)
        s["rgb"] = mix(s["rgb"], self.sheen, lip * 0.45)
        for _ in range(rng.poisson(runs)):
            y, x, n = rng.integers(1, h - 1), rng.integers(0, w - 30), rng.integers(8, 30)
            s["rgb"][y, x:x + n] = s["rgb"][y, x:x + n] * 0.25 + np.asarray(self.pitch) * 0.75
            s["rgb"][y, x + n - 1] = self.sheen
            s["relief"][y, x:x + n] += 0.25

    def timber(self, rng, h, w):
        s = plank(rng, h, w, self.boards, 0.4, 0.12, 40, 8, 0, 0.05, 0.8, 1.0, 0.14, -0.2)
        self.tar(rng, s, 0.15, 5)
        return s

    def board(self, rng, h, w):
        s = plank(rng, h, w, self.boards, 0.5, 0.13, 40, 7, 0, 0.08, 1.2, 1.2, 0, 0, 0.2)
        self.tar(rng, s, 0.85, 2)
        rows = np.arange(h)[:, None]
        for row, reach in ((rows, 0.9), (h - 1 - rows, 1.3)):
            bead = row < reach + 0.55 * noise(rng, 1, w, 5)
            s["rgb"] = np.where(bead[..., None], np.asarray(self.pitch, float), s["rgb"])
            s["relief"] = np.where(bead, 0.1, s["relief"])
        glint = (rng.random((1, w)) < 0.12) & (noise(rng, 1, w, 9) > 0.2)
        s["rgb"][1] = np.where(glint[0][:, None], np.asarray(self.sheen, float), s["rgb"][1])
        nails(rng, s, 34, self.black[2], None, (3, h - 4))
        return s

    def strap(self, rng, h, w):
        return metal(rng, h, w, self.black, ((26, 24, 21), 0.8))


class Yggdrasil(Wood):
    """Shoots of the great tree: red-brown, the grain in waves, a little moss, beads of sap, dark chitin plates."""
    wave = 1.5
    boards = [(60, 39, 26), (98, 69, 47), (128, 94, 66), (166, 126, 94)]
    skin = [(52, 33, 22), (90, 61, 42), (122, 87, 62), (160, 120, 90)]
    moss, sap = (92, 104, 36), (206, 132, 44)
    shell = [(14, 23, 25), (30, 47, 48), (52, 84, 82), (138, 146, 122)]

    def end(self, rng, n):
        return ends(rng, n, [(88, 52, 36), (142, 96, 68), (180, 132, 100), (206, 164, 132)], self.skin, 0.5, 0.4)

    def pole(self, rng, h, w):
        # smooth bark, its lines turning slowly round the stem
        g = warp(grain(rng, h, w, 34, 9), 3.2 * noise(rng, 1, w, 34) + np.linspace(0, h, w, endpoint=False)[None])
        t = 0.5 + 0.17 * g + 0.07 * noise(rng, h, w, 30, 5)
        s = {"rgb": ramp(t, self.skin), "relief": 0.2 * g, "tone": t}
        s["rgb"] = mix(s["rgb"], self.moss, patches(rng, h, w, 20, 2.6, 1.35, 0.7))
        return s

    def timber(self, rng, h, w):
        return self.pole(rng, h, w)

    def board(self, rng, h, w):
        s = plank(rng, h, w, self.boards, 0.52, 0.16, 34, 7, self.wave, 0.09, 0.9, 0.6, 0.12, -0.34, 0.04)
        rows = np.arange(h)[:, None]
        if rng.random() < 0.3:
            s["rgb"] = mix(s["rgb"], self.moss, np.clip(1 - rows / 2.2, 0, 1) * patches(rng, h, w, 9, 1, 0.7, 0.7))
        for _ in range(rng.poisson(0.9)):
            y, x = rng.integers(1, h - 2), rng.integers(2, w - 6)
            s["rgb"][y, x:x + 3] = self.sap
            s["rgb"][y, x] = (244, 196, 110)
            s["rgb"][y + 1, x:x + 3] *= 0.6
            s["relief"][y, x:x + 3] += 0.35
        nails(rng, s, 30, self.shell[2], None)
        return s

    def strap(self, rng, h, w):
        s = metal(rng, h, w, self.shell, None, 0, [((104, 122, 104), 1.5)])
        # plates lapping along it: a lit rim, a dark line under it
        x = int(rng.integers(3, 9))
        while x < w - 2:
            s["rgb"][:, x] = ramp(np.float64(0.86), self.shell)
            s["rgb"][:, x + 1] = ramp(np.float64(0.04), self.shell)
            s["relief"][:, x] += 0.35
            s["relief"][:, x + 1] -= 0.35
            x += int(rng.integers(8, 13))
        return s


class Ashwood(Wood):
    """Wood the fire has been over: checked into char on its faces, the brown heart showing where it is worn."""
    boards = [(14, 12, 12), (33, 29, 27), (52, 44, 37), (82, 66, 50)]
    ash, ember = (112, 106, 102), (178, 70, 24)
    steel = [(30, 36, 45), (66, 77, 93), (104, 117, 138), (176, 190, 212)]

    def end(self, rng, n):
        return ends(rng, n, [(18, 15, 14), (44, 36, 30), (72, 58, 45), (98, 80, 62)], None, 0.42, 0.8)

    def worn(self, rng, s):
        self.char(rng, s, 0.9, 0.004)
        return s

    def char(self, rng, s, share, embers):
        """Checks across the grain that make blocks of char, ash along some, a live ember deep in a very few."""
        h, w = s["relief"].shape
        burnt = np.clip(noise(rng, h, w, 30, 4) + share, 0, 1)
        y = 0
        while y < h:
            tall = int(rng.integers(2, 5))
            x = int(rng.integers(0, 7))
            while x < w:
                y1 = min(h, y + tall)
                on = burnt[min(h - 1, y + 1), x % w] > 0.35
                if on and rng.random() < 0.72:
                    # a check seldom runs straight or whole across its row, nor as deep as the next
                    y0, deep = y + int(rng.random() < 0.4), rng.uniform(0.3, 0.75)
                    lean = x + int(rng.integers(-1, 2)) if y1 - y0 > 2 else x
                    s["rgb"][y0:y1 - 1, x] *= deep
                    s["rgb"][y1 - 1, min(w - 1, max(0, lean))] *= deep
                    s["relief"][y0:y1, x] -= 0.9 * (1 - deep)
                    if x + 1 < w and rng.random() < 0.55:
                        s["rgb"][y:y1, x + 1] = s["rgb"][y:y1, x + 1] * 0.62 + np.asarray(self.ash) * 0.38
                    if rng.random() < embers:
                        s["rgb"][min(h - 1, y + 1), x] = self.ember
                x += int(rng.integers(4, 17))
            if y > 0:
                line = (burnt[y] > 0.4) & (noise(rng, 1, w, 5)[0] > -0.6)
                s["rgb"][y] = np.where(line[:, None], s["rgb"][y] * 0.6, s["rgb"][y])
                s["relief"][y] -= 0.3 * line
            y += tall
        s["rgb"] = mix(s["rgb"], (24, 22, 22), burnt * 0.42)

    def timber(self, rng, h, w):
        s = plank(rng, h, w, self.boards, 0.42, 0.11, 36, 7, 0, 0.05, 0.5, 1.0, 0.16, -0.2)
        self.char(rng, s, 0.75, 0.014)
        return s

    def board(self, rng, h, w):
        s = plank(rng, h, w, self.boards, 0.58, 0.13, 40, 7, 0, 0.1, 0.8, 1.4, 0.14, -0.34, 0.12)
        self.char(rng, s, 0.05, 0.006)
        nails(rng, s, 34, self.steel[2], None, (3, h - 4))
        return s

    def strap(self, rng, h, w):
        return metal(rng, h, w, self.steel, None, 13, [((96, 160, 186), 1.5), ((176, 104, 88), 1.6)])


class Timberwood(Wood):
    """The Deep North's timber: straight peach-tan boards and red-brown bark; the cold is only the rime lying on it."""
    boards = [(112, 72, 57), (152, 105, 87), (177, 129, 109), (212, 170, 149)]
    skin = [(60, 29, 22), (98, 59, 47), (124, 81, 66), (160, 113, 96)]
    gold = [(104, 40, 11), (170, 82, 20), (212, 128, 28), (246, 188, 82)]
    rime, ice = (232, 238, 241), (150, 206, 230)

    def end(self, rng, n):
        return ends(rng, n, [(158, 108, 88), (202, 156, 132), (232, 194, 172), (252, 226, 208)], self.skin, 0.55, 0.35)

    def frost(self, rng, s, over, share, ferns):
        h, w = s["relief"].shape
        rows = np.arange(h)[:, None]
        seam = np.where(rows == 0, 1.0, np.where(rows == h - 1, 0.75, np.where(rows == 1, 0.3, 0.0)))
        lies = seam * np.clip((noise(rng, 1, w, 11) + 0.5 * noise(rng, h, w, 1.2) - over) * 0.9, 0, 1)
        s["rgb"] = mix(s["rgb"], self.rime, lies * share)
        # a dusting of it a little way in from the seam
        dust = np.roll(lies, 1, 0) * (rng.random((h, w)) < 0.35)
        s["rgb"] = mix(s["rgb"], self.rime, dust * share * 0.6)
        s["relief"] += 0.3 * lies
        for _ in range(rng.poisson(ferns)):
            fern(rng, s, int(rng.integers(4, w - 24)), int(rng.integers(2, h - 2)), int(rng.integers(9, 19)), self.ice, 0.5)

    def pole(self, rng, h, w):
        s = bark(rng, h, w, self.skin, (19, 1.1), 0.25, 0.95)
        s["rgb"] = mix(s["rgb"], self.rime, np.clip(noise(rng, h, w, 9, 1.1) - 1.9, 0, 1) * np.clip(s["tone"] * 1.6 - 0.5, 0, 1))
        return s

    def timber(self, rng, h, w):
        s = plank(rng, h, w, self.boards, 0.47, 0.11, 90, 16, 0, 0.05, 0.4, 0.5, 0.13, -0.26)
        self.frost(rng, s, 1.3, 0.65, 0.12)
        return s

    def board(self, rng, h, w):
        s = plank(rng, h, w, self.boards, 0.54, 0.115, 96, 15, 0, 0.09, 0.7, 0.7, 0.08, -0.36, 0.05)
        self.frost(rng, s, 1.1, 0.75, 0.3)
        nails(rng, s, 43, self.gold[2], None)
        return s

    def strap(self, rng, h, w):
        return metal(rng, h, w, self.gold, ((150, 52, 14), 0.7))
