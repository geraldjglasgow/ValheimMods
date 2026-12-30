using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Heads
{
    /// <summary>
    /// One cut through a hewn body: where its middle is, which way the body goes there, and how far it reaches to the sides,
    /// up and down from the middle. A body bends in its own upright plane: x is across it.
    /// </summary>
    public readonly struct Rib
    {
        /// <summary>The way is in degrees from forward (z) toward up; full is how square the section is (0.7 round, 1 a box).</summary>
        public Rib(float z, float y, float way, float wide, float top, float bottom, float full = 0.74f, float x = 0f)
        {
            float a = way * Mathf.Deg2Rad;
            (Middle, Up, Wide, Top, Bottom, Full) = (new Vector3(x, y, z), new Vector3(0f, Mathf.Cos(a), -Mathf.Sin(a)), wide, top, bottom, full);
        }

        public Vector3 Middle { get; }
        public Vector3 Up { get; }
        public float Wide { get; }
        public float Top { get; }
        public float Bottom { get; }
        public float Full { get; }

        /// <summary>The eight corners of the section, from the top round its right side.</summary>
        public Vector3[] Corners()
        {
            float side = Wide * Full;
            return new[] { At(0f, Top), At(side, Top * Full), At(Wide, 0f), At(side, -Bottom * Full), At(0f, -Bottom), At(-side, -Bottom * Full), At(-Wide, 0f), At(-side, Top * Full) };
        }

        private Vector3 At(float x, float up) => Middle + new Vector3(x, 0f, 0f) + Up * up;
    }

    /// <summary>
    /// Bodies hewn from the solid, for beast heads: gathers flat faces and lays them with their edges soft where the wood bends a
    /// little and sharp where it turns, as the game's own carved heads are.
    /// </summary>
    public sealed class Hewn
    {
        private readonly struct Face
        {
            public Face(Vector3[] corners, Vector2[] map, Vector3 normal)
            {
                (Corners, Map, Normal) = (corners, map, normal);
            }

            public Vector3[] Corners { get; }
            public Vector2[] Map { get; }
            public Vector3 Normal { get; }
        }

        private readonly Shape shape;
        private readonly Swatch swatch;
        private readonly Frame at;
        private readonly float size, sharp;
        private readonly List<Face> faces = new List<Face>();

        /// <summary>Hewn in this frame and at this size; edges sharper than so many degrees stay edges.</summary>
        public Hewn(Shape shape, Swatch swatch, Frame at, float size, float sharp = 42f)
        {
            (this.shape, this.swatch, this.at, this.size, this.sharp) = (shape, swatch, at, size, Mathf.Cos(sharp * Mathf.Deg2Rad));
        }

        /// <summary>A body through these cuts, closed at both ends, its grain along it.</summary>
        public Hewn Body(params Rib[] ribs)
        {
            float length = 0f, girth = 2f * ribs.Max(r => r.Wide + Mathf.Max(r.Top, r.Bottom));
            for (int i = 0; i + 1 < ribs.Length; i++)
                length += Vector3.Distance(ribs[i].Middle, ribs[i + 1].Middle);
            Vector2 whole = new Vector2(length, girth * 0.5f) * size, place = swatch.Place(whole.x, whole.y, shape.Random);
            float run = 0f;
            for (int i = 0; i + 1 < ribs.Length; i++)
            {
                float next = run + Vector3.Distance(ribs[i].Middle, ribs[i + 1].Middle);
                Vector3[] a = ribs[i].Corners(), b = ribs[i + 1].Corners();
                Vector3 inside = (ribs[i].Middle + ribs[i + 1].Middle) * 0.5f;
                for (int k = 0; k < 8; k++)
                {
                    int n = (k + 1) % 8;
                    float from = Mathf.Abs(4 - k) * girth * 0.125f, to = Mathf.Abs(4 - (k + 1)) * girth * 0.125f;
                    Vector2 Map(float along, float across) => swatch.At(along * size, across * size, whole, place);
                    Add(inside, new[] { a[k], a[n], b[n], b[k] }, new[] { Map(run, from), Map(run, to), Map(next, to), Map(next, from) });
                }
                run = next;
            }
            End(ribs[0], ribs[1].Middle);
            End(ribs[ribs.Length - 1], ribs[ribs.Length - 2].Middle);
            return this;
        }

        private void End(Rib rib, Vector3 inside)
        {
            Vector3[] corners = rib.Corners();
            if (rib.Wide > 0.004f)
                Flat(inside, corners);
        }

        /// <summary>A flat face, the side away from this point, the wood's picture straight across it.</summary>
        public Hewn Flat(Vector3 inside, params Vector3[] corners)
        {
            Vector3 u = (corners[1] - corners[0]).normalized, n = Vector3.Cross(corners[1] - corners[0], corners[2] - corners[0]).normalized, v = Vector3.Cross(n, u);
            Vector2[] flat = corners.Select(c => new Vector2(Vector3.Dot(c - corners[0], v), Vector3.Dot(c - corners[0], u))).ToArray();
            Vector2 min = flat.Aggregate(Vector2.Min), whole = (flat.Aggregate(Vector2.Max) - min) * size, place = swatch.Place(whole.x, whole.y, shape.Random);
            return Add(inside, corners, flat.Select(p => swatch.At((p.x - min.x) * size, (p.y - min.y) * size, whole, place)).ToArray());
        }

        private Hewn Add(Vector3 inside, Vector3[] corners, Vector2[] map)
        {
            // Both halves of a bent face count for the way it faces; corners that lie on each other make it a triangle.
            Vector3 normal = Vector3.Cross(corners[2] - corners[0], (corners.Length > 3 ? corners[3] : corners[2]) - corners[1]);
            if (normal.sqrMagnitude < 1e-12f)
                return this;
            Vector3 middle = corners.Aggregate((a, b) => a + b) / corners.Length;
            faces.Add(new Face(corners, map, normal.normalized * (Vector3.Dot(normal, middle - inside) < 0f ? -1f : 1f)));
            return this;
        }

        /// <summary>Lays everything gathered into the shape.</summary>
        public void Lay()
        {
            Dictionary<(int, int, int), List<Vector3>> around = new Dictionary<(int, int, int), List<Vector3>>();
            foreach (Face face in faces)
            {
                foreach (Vector3 corner in face.Corners)
                {
                    if (!around.TryGetValue(Key(corner), out List<Vector3> normals))
                        around[Key(corner)] = normals = new List<Vector3>();
                    normals.Add(face.Normal);
                }
            }
            MeshPart part = shape.Part(swatch.Look);
            Dictionary<(int, int, int, int, int), int> laid = new Dictionary<(int, int, int, int, int), int>();
            foreach (Face face in faces)
                Lay(part, face, around, laid);
        }

        private void Lay(MeshPart part, Face face, Dictionary<(int, int, int), List<Vector3>> around, Dictionary<(int, int, int, int, int), int> laid)
        {
            int[] corners = new int[face.Corners.Length];
            for (int i = 0; i < corners.Length; i++)
            {
                (int x, int y, int z) = Key(face.Corners[i]);
                Vector3 normal = Vector3.zero;
                foreach (Vector3 near in around[(x, y, z)])
                    normal += Vector3.Dot(near, face.Normal) > sharp ? near : Vector3.zero;
                normal = normal.normalized;
                int facing = Mathf.RoundToInt(normal.x * 40f) * 10000 + Mathf.RoundToInt(normal.y * 40f) * 100 + Mathf.RoundToInt(normal.z * 40f);
                int place = Mathf.RoundToInt(face.Map[i].x * 2000f) * 10007 + Mathf.RoundToInt(face.Map[i].y * 2000f);
                if (!laid.TryGetValue((x, y, z, facing, place), out corners[i]))
                    laid[(x, y, z, facing, place)] = corners[i] = part.Vertex(at.Point(face.Corners[i] * size), at.Way(normal), face.Map[i]);
            }
            for (int i = 1; i + 1 < corners.Length; i++)
                part.Triangle(corners[0], corners[i], corners[i + 1]);
        }

        private static (int, int, int) Key(Vector3 p) => (Mathf.RoundToInt(p.x * 2000f), Mathf.RoundToInt(p.y * 2000f), Mathf.RoundToInt(p.z * 2000f));
    }
}