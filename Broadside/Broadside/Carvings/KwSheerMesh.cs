using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A planking part's carved strake (<see cref="KwSheer"/>) as a mesh along both its sides, just under the sheer: each
    /// strand swept along the hull's outside face, following it as it rises and draws in toward a stem, a low arch whose feet
    /// are sunk in the planking (so only what is seen is drawn), its ends closed; left out where an opening is cut. Mapped on
    /// a keel texture's carving swatch, the grain along the strand. About 600 triangles a metre of each side. Unity axes round
    /// the part's pivot, as the planking's own mesh. The numbers are plain arithmetic (<see cref="Build"/>).
    /// </summary>
    public sealed class KwSheerMesh
    {
        private const int Steps = 10, Arch = 4;
        private const float Sunk = 0.012f, Clear = 0.03f, Grain = 0.5f;

        private readonly KwDef def;
        private readonly float side;
        private readonly List<Vector3> at = new List<Vector3>(), ways = new List<Vector3>();
        private readonly List<float> along = new List<float>();

        public List<Vector3> Vertices { get; } = new List<Vector3>();
        public List<Vector3> Normals { get; } = new List<Vector3>();
        public List<Vector2> Uv { get; } = new List<Vector2>();
        public List<int> Triangles { get; } = new List<int>();

        // The strake's middle and the way out of the hull there, station by station along one side, with how far along it is.
        private KwSheerMesh(KwDef def, float side, int pattern)
        {
            (this.def, this.side) = (def, side);
            foreach (Station station in def.Stations)
            {
                (Vector2 on, Vector2 way) = Down(station.Half, KwSheer.Down(pattern));
                Vector3 p = new Vector3(station.X, on.x * side, on.y);
                along.Add(at.Count == 0 ? 0f : along[along.Count - 1] + (p - at[at.Count - 1]).magnitude);
                at.Add(p);
                ways.Add(new Vector3(0f, way.x * side, way.y));
            }
        }

        /// <summary>The strake's looks for a planking part from its paint segment, in its tier's keel wood and its paint; null for none.</summary>
        public static (Material Look, Mesh Mesh)? Of(KwDef def, string paint, KwBiomeTier tier)
        {
            (int pattern, int colour) = KwSheer.Read(paint);
            Material? wood = pattern > 0 && def.Stations.Count > 1 ? KwBiomeLooks.For(KwPart.Keel, tier) : null;
            if (wood == null)
                return null;
            Mesh mesh = new Mesh { name = def.Name + "_sheer" };
            KwSheerMesh both = Build(def, pattern);
            mesh.SetVertices(both.Vertices);
            mesh.SetNormals(both.Normals);
            mesh.SetUVs(0, both.Uv);
            mesh.SetColors(both.Vertices.ConvertAll(_ => Color.white));
            mesh.SetTriangles(both.Triangles, 0);
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return ((colour >= 0 ? KwPaintLooks.Over(wood, colour) : wood) ?? wood, mesh);
        }

        /// <summary>Both sides' strands.</summary>
        public static KwSheerMesh Build(KwDef def, int pattern)
        {
            KwSheerMesh port = new KwSheerMesh(def, 1f, pattern), starboard = new KwSheerMesh(def, -1f, pattern);
            port.Carve(pattern);
            starboard.Carve(pattern);
            int first = port.Vertices.Count;
            port.Vertices.AddRange(starboard.Vertices);
            port.Normals.AddRange(starboard.Normals);
            port.Uv.AddRange(starboard.Uv);
            port.Triangles.AddRange(starboard.Triangles.ConvertAll(i => i + first));
            return port;
        }

        private void Carve(int pattern)
        {
            float length = along[along.Count - 1], repeat = KwSheer.Repeat(pattern);
            int repeats = Mathf.Max(1, Mathf.RoundToInt(length / repeat));
            foreach (Func<float, KwSheerPoint> strand in KwSheer.Strands(pattern))
            {
                int last = -1;
                for (int i = 0; i <= repeats * Steps; i++)
                    last = Ring(strand, i, repeats, length, last);
                if (last >= 0)
                    Cap(last, true);
            }
        }

        // One ring of a strand at step i, joined to the last one (-1: none, its end closed); its place among the corners, or -1 in an opening.
        private int Ring(Func<float, KwSheerPoint> strand, int i, int repeats, float length, int last)
        {
            float step = 1f / Steps, share = (float)i / (repeats * Steps);
            KwSheerPoint here = strand(i * step % 1f);
            (Vector3 centre, Vector3 way) = Place(share * length, here);
            if (Holed(centre))
            {
                if (last >= 0)
                    Cap(last, true);
                return -1;
            }
            Vector3 wide = Vector3.Cross(way, Run(strand, i * step, share * length, repeats, length)).normalized;
            int first = Vertices.Count;
            for (int k = 0; k < Arch; k++)
            {
                float a = Mathf.PI * k / (Arch - 1);
                Vector3 p = centre + wide * (here.Wide * Mathf.Cos(a)) + way * (k == 0 || k == Arch - 1 ? -Sunk - here.Lift : here.High * Mathf.Sin(a));
                Add(p, (wide * (Mathf.Cos(a) / here.Wide) + way * (Mathf.Sin(a) / here.High)).normalized, new Vector2(share * length * Grain, (0.02f * k + here.Across) * Grain));
            }
            if (last >= 0)
                Join(last, first);
            else
                Cap(first, false);
            return first;
        }

        // The way a strand runs at a place along the strake: from its middle a hair before to a hair after.
        private Vector3 Run(Func<float, KwSheerPoint> strand, float turns, float s, int repeats, float length)
        {
            Vector3 Near(float by) => Place(Mathf.Clamp(s + by, 0f, length), strand(Mathf.Repeat(turns + by * repeats / length, 1f))).At;
            return (Near(0.004f) - Near(-0.004f)).normalized;
        }

        // A strand's middle so far along the strake, and the way out of the hull there.
        private (Vector3 At, Vector3 Way) Place(float s, KwSheerPoint p)
        {
            int i = 0;
            while (i + 2 < along.Count && s > along[i + 1])
                i++;
            float f = Mathf.Clamp01((s - along[i]) / Mathf.Max(along[i + 1] - along[i], 1e-5f));
            Vector3 way = Vector3.Lerp(ways[i], ways[i + 1], f).normalized, run = (at[i + 1] - at[i]).normalized;
            way = (way - run * Vector3.Dot(way, run)).normalized;
            Vector3 up = Vector3.Cross(run, way) * side;
            return (Vector3.Lerp(at[i], at[i + 1], f) + up * p.Across + way * (KwPlanks.Lap * 0.5f + p.Lift), way);
        }

        // The point so far down a section from its sheer, measured round it, and the way out of the hull there.
        private static (Vector2 At, Vector2 Way) Down(Vector2[] half, float down)
        {
            for (int j = half.Length - 1; j > 0; j--)
            {
                Vector2 step = half[j - 1] - half[j];
                float long_ = step.magnitude;
                if (down > long_ && j > 1)
                {
                    down -= long_;
                    continue;
                }
                Vector2 run = long_ > 1e-6f ? step / long_ : new Vector2(0f, -1f);
                return (half[j] + run * Mathf.Min(down, long_), new Vector2(-run.y, run.x));
            }
            return (half[0], new Vector2(1f, 0f));
        }

        // Whether a point lies in one of the part's openings on this side, or against its frame.
        private bool Holed(Vector3 p)
        {
            foreach (KwOpening o in def.Openings)
            {
                if (o.OnPort == side > 0f && p.x > o.U0 - Clear && p.x < o.U1 + Clear && p.z > o.Sill - Clear && p.z < o.Top + Clear)
                    return true;
            }
            return false;
        }

        private void Add(Vector3 kit, Vector3 normal, Vector2 uv)
        {
            Vertices.Add(KwMesh.ToUnity(kit - new Vector3(def.Pivot.x, 0f, def.Pivot.y)));
            Normals.Add(KwMesh.ToUnity(normal));
            Uv.Add(KwKeelUv.Carving(uv));
        }

        // Two rings joined, their faces out (the kit's axes to Unity's are a mirror, and so is the one side to the other).
        private void Join(int a, int b)
        {
            for (int k = 0; k + 1 < Arch; k++)
            {
                Face(a + k, b + k, b + k + 1);
                Face(a + k, b + k + 1, a + k + 1);
            }
        }

        // A strand's end closed: the ring as a fan, facing on (far) or back along the strake.
        private void Cap(int ring, bool far)
        {
            Vector3 run = KwMesh.ToUnity(new Vector3(far ? 1f : -1f, 0f, 0f));
            int first = Vertices.Count;
            for (int k = 0; k < Arch; k++)
            {
                Vertices.Add(Vertices[ring + k]);
                Normals.Add(run);
                Uv.Add(Uv[ring + k]);
            }
            for (int k = 1; k + 1 < Arch; k++)
                Face(first, first + k, first + k + 1);
        }

        // One triangle turned to face the way its corners' normals do.
        private void Face(int a, int b, int c)
        {
            bool front = Vector3.Dot(Vector3.Cross(Vertices[b] - Vertices[a], Vertices[c] - Vertices[a]), Normals[a] + Normals[b] + Normals[c]) >= 0f;
            Triangles.AddRange(front ? new[] { a, b, c } : new[] { a, c, b });
        }
    }
}
