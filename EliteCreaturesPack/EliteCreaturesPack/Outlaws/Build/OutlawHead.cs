using System;
using System.Collections.Generic;
using System.Linq;
using EliteCreaturesPack.Outlaws.Data;
using UnityEngine;

namespace EliteCreaturesPack.Outlaws.Build
{
    /// <summary>
    /// The deer's and the boar's head worn as a hood, cut from the game's own trophies as a world loads: turned to look
    /// ahead, sized, set on the skull, its lower jaw and backing plate left off, then reshaped with the head beneath.
    /// The same steps and numbers as the workshop's src/garb.py (trophy) and src/outlaws.py.
    /// </summary>
    internal sealed class OutlawHead
    {
        public string Trophy = "";
        private float size, nod, horns = 1f;
        private Vector3 at;
        private Func<Vector3, bool> keep = null!;

        /// <summary>The head an outlaw wears, or null.</summary>
        public static OutlawHead? Of(string who) => who switch
        {
            "archer" => new OutlawHead { Trophy = "TrophyDeer", size = 0.92f, at = new Vector3(0f, -0.120f, 1.975f), nod = -9f, horns = 0.62f, keep = p => p.z > 1.918f || (p.y > -0.02f && p.z > 1.70f) },
            "chief" => new OutlawHead { Trophy = "TrophyBoar", size = 0.74f, at = new Vector3(0f, -0.150f, 1.985f), nod = -13f, keep = p => p.z > 1.912f || p.y > -0.01f },
            _ => null,
        };

        public Mesh Build(OutlawFile file, Transform root, MeshFilter model, Matrix4x4[] bind)
        {
            Mesh source = model.sharedMesh;
            Vector3[] placed = Place(root.worldToLocalMatrix * model.transform.localToWorldMatrix, source);
            float rear = placed.Max(p => p.y);
            var weight = new BoneWeight { boneIndex0 = file.Bone("Head"), weight0 = 1f };
            var mesh = new Mesh
            {
                name = Trophy + "_outlaw", vertices = placed.Select(p => OutlawShape.Move(file, p, weight)).ToArray(), uv = source.uv,
                boneWeights = placed.Select(_ => weight).ToArray(), bindposes = bind, subMeshCount = source.subMeshCount,
            };
            for (int s = 0; s < source.subMeshCount; s++)
            {
                mesh.SetTriangles(Cut(source.GetTriangles(s), placed, rear), s);
            }
            mesh.normals = OutlawShape.Smooth(source.vertices, mesh.vertices, mesh.triangles);
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>From how it hangs on a wall (snout up, crown toward -y) to how it sits on a head.</summary>
        private Vector3[] Place(Matrix4x4 hung, Mesh source)
        {
            Vector3[] p = source.vertices.Select(v => OutlawShape.ToWorkshop(hung.MultiplyPoint3x4(v))).ToArray();
            Vector3 middle = p.Aggregate(Vector3.zero, (sum, v) => sum + v) / p.Length;
            float a = nod * Mathf.Deg2Rad, cos = Mathf.Cos(a), sin = Mathf.Sin(a);
            Vector3 ahead = new Vector3(0f, -cos, -sin), up = new Vector3(0f, -sin, cos), side = Vector3.Cross(up, ahead);
            for (int i = 0; i < p.Length; i++)
            {
                Vector3 v = p[i] - middle;
                // along (crown x snout), the crown, the snout
                (float x, float y, float z) = (Vector3.Dot(v, Vector3.Cross(Vector3.down, Vector3.forward)), -v.y, v.z);
                p[i] = (side * x + up * y + ahead * z) * size;
            }
            if (horns < 1f && source.subMeshCount > 1)
            {
                Trim(p, source.GetTriangles(1).Distinct().ToArray());
            }
            return p.Select(v => v + at).ToArray();
        }

        /// <summary>Antlers drawn in toward their roots, each side on its own.</summary>
        private void Trim(Vector3[] p, int[] antlers)
        {
            foreach (int side in new[] { -1, 1 })
            {
                int[] one = antlers.Where(i => p[i].x * side > 0f).ToArray();
                Vector3 root = one.OrderBy(i => p[i].z).Take(12).Aggregate(Vector3.zero, (sum, i) => sum + p[i]) / Mathf.Min(12, one.Length);
                foreach (int i in one)
                {
                    p[i] = root + (p[i] - root) * horns;
                }
            }
        }

        private int[] Cut(int[] triangles, Vector3[] p, float rear)
        {
            var kept = new List<int>();
            for (int t = 0; t < triangles.Length; t += 3)
            {
                (int a, int b, int c) = (triangles[t], triangles[t + 1], triangles[t + 2]);
                if (keep(p[a]) && keep(p[b]) && keep(p[c]) && !Plate(p[a], p[b], p[c], rear))
                {
                    kept.AddRange(new[] { a, b, c });
                }
            }
            return kept.ToArray();
        }

        /// <summary>The flat back it hung by.</summary>
        private static bool Plate(Vector3 a, Vector3 b, Vector3 c, float rear)
        {
            Vector3 n = Vector3.Cross(b - a, c - a);
            return n.magnitude > 1e-9f && Mathf.Abs((n / n.magnitude).y) > 0.8f && (a.y + b.y + c.y) / 3f > rear - 0.1f;
        }
    }
}
