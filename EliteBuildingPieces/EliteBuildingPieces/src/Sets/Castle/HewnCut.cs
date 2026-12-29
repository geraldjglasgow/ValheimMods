using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Castle
{
    /// <summary>
    /// One plane through a block's triangles (<see cref="Hewn.Cut"/>, <see cref="Hewn.Score"/>): sorts them into those
    /// behind it and those beyond, with the new corners along it added to the block's own lists, and closes the cut with a
    /// flat face when asked. Triangles keep their winding.
    /// </summary>
    public sealed class HewnCut
    {
        private readonly List<Vector3> points, normals;
        private readonly List<Vector2> uvs;
        private readonly Vector3 normal;
        private readonly float[] beyond;
        private readonly Dictionary<long, int> crossings = new Dictionary<long, int>();
        private readonly List<int> rim = new List<int>();
        private readonly List<int> near = new List<int>(4), far = new List<int>(4);

        public HewnCut(List<Vector3> points, List<Vector3> normals, List<Vector2> uvs, Vector3 at, Vector3 normal)
        {
            (this.points, this.normals, this.uvs, this.normal) = (points, normals, uvs, normal);
            beyond = new float[points.Count];
            for (int i = 0; i < beyond.Length; i++)
                beyond[i] = Vector3.Dot(points[i] - at, normal);
        }

        /// <summary>The triangles behind the plane and those beyond it, three corners each.</summary>
        public List<int> Behind { get; } = new List<int>();
        public List<int> Beyond { get; } = new List<int>();

        /// <summary>Takes the block's triangles through the cut.</summary>
        public void Through(IReadOnlyList<int> triangles)
        {
            for (int i = 0; i < triangles.Count; i += 3)
            {
                near.Clear();
                far.Clear();
                Edge(triangles[i], triangles[i + 1]);
                Edge(triangles[i + 1], triangles[i + 2]);
                Edge(triangles[i + 2], triangles[i]);
                Fan(near, Behind);
                Fan(far, Beyond);
            }
        }

        private void Edge(int a, int b)
        {
            bool inside = beyond[a] <= 0f;
            (inside ? near : far).Add(a);
            if (inside == beyond[b] <= 0f)
                return;
            int cross = Crossing(Mathf.Min(a, b), Mathf.Max(a, b));
            near.Add(cross);
            far.Add(cross);
            rim.Add(cross);
        }

        private static void Fan(List<int> corners, List<int> into)
        {
            for (int i = 1; i + 1 < corners.Count; i++)
            {
                into.Add(corners[0]);
                into.Add(corners[i]);
                into.Add(corners[i + 1]);
            }
        }

        private int Crossing(int a, int b)
        {
            long key = ((long)a << 32) | (uint)b;
            if (crossings.TryGetValue(key, out int made))
                return made;
            float share = beyond[a] / (beyond[a] - beyond[b]);
            Add(points[a] + (points[b] - points[a]) * share, (normals[a] + (normals[b] - normals[a]) * share).normalized, uvs[a] + (uvs[b] - uvs[a]) * share);
            return crossings[key] = points.Count - 1;
        }

        /// <summary>
        /// A flat face over the cut, as a fan from its middle: right for any cut through a block, whose outline can be
        /// seen whole from its middle. The stone lies on it at the swatch's own scale.
        /// </summary>
        public void Close(Swatch face)
        {
            if (rim.Count < 6)
                return;
            Vector3 u = Mathf.Abs(normal.y) < 0.9f ? Vector3.Cross(new Vector3(0f, 1f, 0f), normal).normalized : new Vector3(1f, 0f, 0f);
            Vector3 v = Vector3.Cross(normal, u), middle = Vector3.zero;
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = -min;
            foreach (int i in rim)
            {
                Vector2 p = new Vector2(Vector3.Dot(points[i], u), Vector3.Dot(points[i], v));
                (min, max) = (Vector2.Min(min, p), Vector2.Max(max, p));
                middle += points[i] / rim.Count;
            }
            int Corner(Vector3 p) => Add(p, normal, face.At(Vector3.Dot(p, u) - min.x, Vector3.Dot(p, v) - min.y, max - min, Vector2.zero));
            Dictionary<Vector3Int, int> laid = new Dictionary<Vector3Int, int>();
            int Rim(Vector3 p) => laid.TryGetValue(Grain(p), out int made) ? made : laid[Grain(p)] = Corner(p);
            int hub = Corner(middle);
            for (int i = 0; i < rim.Count; i += 2)
                Facing(hub, Rim(points[rim[i]]), Rim(points[rim[i + 1]]));
        }

        // Corners closer than a tenth of a millimetre are one: the block's own corners lie double along its seams.
        private static Vector3Int Grain(Vector3 p) =>
            new Vector3Int((int)System.Math.Round(p.x * 1e4), (int)System.Math.Round(p.y * 1e4), (int)System.Math.Round(p.z * 1e4));

        private void Facing(int a, int b, int c)
        {
            bool turned = Vector3.Dot(Vector3.Cross(points[b] - points[a], points[c] - points[a]), normal) < 0f;
            Behind.Add(a);
            Behind.Add(turned ? c : b);
            Behind.Add(turned ? b : c);
        }

        private int Add(Vector3 point, Vector3 facing, Vector2 uv)
        {
            points.Add(point);
            normals.Add(facing);
            uvs.Add(uv);
            return points.Count - 1;
        }
    }
}