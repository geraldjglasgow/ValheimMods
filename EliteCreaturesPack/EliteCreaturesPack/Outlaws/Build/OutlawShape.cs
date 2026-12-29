using System.Collections.Generic;
using System.Linq;
using EliteCreaturesPack.Outlaws.Data;
using UnityEngine;

namespace EliteCreaturesPack.Outlaws.Build
{
    /// <summary>
    /// The game's player body, and what is worn on it, in an outlaw's shape: every point is pushed by the shape's soft
    /// swellings and then moved with its bones, by the weights the game gave it. The same sums as the workshop's
    /// src/body.py, in the workshop's axes (x to his left, y behind him, z up).
    /// </summary>
    internal static class OutlawShape
    {
        /// <summary>A skinned mesh of the game's made for the player's skeleton, reshaped and rebound to the outlaw's bones.</summary>
        public static Mesh Reshape(OutlawFile file, SkinnedMeshRenderer body, Mesh source, Matrix4x4[] bind)
        {
            Matrix4x4 stand = body.transform.parent.worldToLocalMatrix * body.transform.localToWorldMatrix;
            int[] map = body.bones.Select(b => file.Bone(b.name)).ToArray();
            Vector3[] from = source.vertices, to = new Vector3[from.Length];
            BoneWeight[] weights = source.boneWeights;
            for (int i = 0; i < from.Length; i++)
            {
                weights[i] = Renumber(weights[i], map);
                to[i] = Move(file, ToWorkshop(stand.MultiplyPoint3x4(from[i])), weights[i]);
            }
            var mesh = new Mesh { name = source.name + "_outlaw", vertices = to, uv = source.uv, boneWeights = weights, bindposes = bind, subMeshCount = source.subMeshCount };
            for (int s = 0; s < source.subMeshCount; s++)
            {
                mesh.SetTriangles(source.GetTriangles(s), s);
            }
            mesh.normals = Smooth(from, to, mesh.triangles);
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Vector3 ToWorkshop(Vector3 unity) => new Vector3(-unity.x, -unity.z, unity.y);

        /// <summary>One point (workshop axes) into the outlaw's shape (Unity's axes, soles on the ground).</summary>
        public static Vector3 Move(OutlawFile file, Vector3 at, BoneWeight w)
        {
            Vector3 q = at;
            foreach (float[] bump in file.Bumps)
            {
                q += Swell(bump, at);
            }
            Vector3 moved = By(file, w.boneIndex0, q) * w.weight0 + By(file, w.boneIndex1, q) * w.weight1 + By(file, w.boneIndex2, q) * w.weight2 + By(file, w.boneIndex3, q) * w.weight3;
            moved /= Mathf.Max(w.weight0 + w.weight1 + w.weight2 + w.weight3, 1e-6f);
            return new Vector3(-moved.x, moved.z - file.Floor, -moved.y);
        }

        private static Vector3 Swell(float[] bump, Vector3 at)
        {
            float x = (at.x - bump[0]) / bump[3], y = (at.y - bump[1]) / bump[4], z = (at.z - bump[2]) / bump[5];
            float near = Mathf.Exp(-(x * x + y * y + z * z));
            if (bump.Length != 10)
            {
                return near * new Vector3(bump[6], bump[7], bump[8]);
            }
            Vector2 outward = new Vector2(at.x - bump[6], at.y - bump[7]).normalized * bump[8];
            return near * new Vector3(outward.x, outward.y, bump[9]);
        }

        private static Vector3 By(OutlawFile file, int bone, Vector3 q)
        {
            float[] m = file.Shape;
            int o = bone * 16;
            return new Vector3(
                m[o] * q.x + m[o + 1] * q.y + m[o + 2] * q.z + m[o + 3],
                m[o + 4] * q.x + m[o + 5] * q.y + m[o + 6] * q.z + m[o + 7],
                m[o + 8] * q.x + m[o + 9] * q.y + m[o + 10] * q.z + m[o + 11]);
        }

        private static BoneWeight Renumber(BoneWeight w, int[] map)
        {
            (w.boneIndex0, w.boneIndex1, w.boneIndex2, w.boneIndex3) = (map[w.boneIndex0], map[w.boneIndex1], map[w.boneIndex2], map[w.boneIndex3]);
            return w;
        }

        /// <summary>Lit as one skin: a texture's seam splits points that lie in one place, and must not show in the light.</summary>
        public static Vector3[] Smooth(Vector3[] places, Vector3[] points, int[] triangles)
        {
            float grain = 1e-5f * Mathf.Max(0.01f, places.Max(v => v.magnitude));
            Vector3Int[] place = places.Select(v => Vector3Int.RoundToInt(v / grain)).ToArray();
            var sum = new Dictionary<Vector3Int, Vector3>();
            for (int t = 0; t < triangles.Length; t += 3)
            {
                (int a, int b, int c) = (triangles[t], triangles[t + 1], triangles[t + 2]);
                Vector3 face = Vector3.Cross(points[b] - points[a], points[c] - points[a]);
                foreach (int i in new[] { a, b, c })
                {
                    sum.TryGetValue(place[i], out Vector3 had);
                    sum[place[i]] = had + face;
                }
            }
            return place.Select(k => sum.TryGetValue(k, out Vector3 n) && n != Vector3.zero ? n.normalized : Vector3.up).ToArray();
        }
    }
}
