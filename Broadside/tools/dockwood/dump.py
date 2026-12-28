"""Every dockside decoration's bundle: its drawn parts (mesh in the prefab's frame, uv, material) and its textures, to decor/<id>.*"""
import json, os, struct, sys
from pathlib import Path
import numpy as np
import UnityPy
from PIL import Image
import tempfile
ASSETS = Path(__file__).resolve().parents[2] / "Broadside" / "assets"
WORK = Path(tempfile.gettempdir()) / "bs_dockwood"  # the bundles' meshes and textures, written by dump.py
B, O = ASSETS / "bundles", WORK
O.mkdir(exist_ok=True)


def quat(q):
    x, y, z, w = q["x"], q["y"], q["z"], q["w"]
    return np.array([[1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)], [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)], [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)]])


def v3(v):
    return np.array([v["x"], v["y"], v["z"]])


info = {}
for f in sorted(B.glob("bs_dock_*.windows")):
    name = f.name.split(".")[0]
    env = UnityPy.load(str(f))
    objs = {o.path_id: o for o in env.objects}
    tree = {}
    def rd(pid):
        if pid not in tree:
            tree[pid] = objs[pid].read_typetree()
        return tree[pid]
    root = None
    for k, v in env.container.items():
        if k.endswith(".prefab"):
            root = v.m_PathID
    parts, mats, texs = [], {}, {}
    def comps(g):
        return [(objs[c["component"]["m_PathID"]].type.name, c["component"]["m_PathID"]) for c in rd(g)["m_Component"] if c["component"]["m_PathID"] in objs]
    def walk(g, M):
        cs = dict(comps(g))
        t = rd(cs["Transform"])
        L = np.eye(4)
        L[:3, :3] = quat(t["m_LocalRotation"]) * v3(t["m_LocalScale"])
        L[:3, 3] = v3(t["m_LocalPosition"])
        W = M @ L
        if "MeshFilter" in cs and "MeshRenderer" in cs:
            mid = rd(cs["MeshFilter"])["m_Mesh"]["m_PathID"]
            m = objs[mid].read()
            from UnityPy.helpers.MeshHelper import MeshHandler
            h = MeshHandler(m); h.process()
            vs = np.array(h.m_Vertices, float).reshape(len(h.m_Vertices), -1)[:, :3]; ns = np.array(h.m_Normals, float).reshape(len(h.m_Normals), -1)[:, :3]; us = np.array(h.m_UV0, float).reshape(len(h.m_UV0), -1)[:, :2]
            tr = h.get_triangles()
            names = []
            for r in rd(cs["MeshRenderer"])["m_Materials"]:
                mt = rd(r["m_PathID"]); te = dict((a, b) for a, b in mt["m_SavedProperties"]["m_TexEnvs"]); e = {}
                for key in ("_MainTex", "_BumpMap", "_MetallicGlossMap"):
                    p = te.get(key, {}).get("m_Texture", {}).get("m_PathID", 0)
                    if p:
                        e[key] = objs[p].read().m_Name; texs[e[key]] = p
                mats[mt["m_Name"]] = dict(tex=e, color=dict(mt["m_SavedProperties"]["m_Colors"]).get("_Color")); names.append(mt["m_Name"])
            parts.append(dict(name=rd(g)["m_Name"], v=(np.c_[vs, np.ones(len(vs))] @ W.T)[:, :3], n=ns @ np.linalg.inv(W[:3, :3]), u=us, t=[np.array(x).reshape(-1, 3) for x in tr], mats=names))
        for c in t["m_Children"]:
            walk(rd(c["m_PathID"])["m_GameObject"]["m_PathID"], W)
    walk(root, np.eye(4))
    for n, p in texs.items():
        o = objs[p].read(); o.image.save(O / f"{name}__{n}.png")
    with open(O / f"{name}.mesh", "wb") as w:
        subs = [(p, i) for p in parts for i in range(len(p["t"]))]
        w.write(struct.pack("<i", len(subs)))
        for p, i in subs:
            t = p["t"][i]; s = (p["name"] + "|" + p["mats"][min(i, len(p["mats"]) - 1)]).encode()
            w.write(struct.pack("<iii", len(s), len(p["v"]), t.size)); w.write(s)
            w.write(p["v"].astype("<f4").tobytes()); w.write(p["n"].astype("<f4").tobytes()); w.write(p["u"].astype("<f4").tobytes()); w.write(t.astype("<i4").tobytes())
    info[name] = dict(mats=mats, parts=[(p["name"], p["mats"], len(p["v"])) for p in parts])
    allv = np.concatenate([p["v"] for p in parts]); print(name, {k: v["tex"] for k, v in mats.items()}, [(p["name"], len(p["v"])) for p in parts], "box", allv.min(0).round(2).tolist(), allv.max(0).round(2).tolist())
(O / "info.json").write_text(json.dumps(info, indent=1))
