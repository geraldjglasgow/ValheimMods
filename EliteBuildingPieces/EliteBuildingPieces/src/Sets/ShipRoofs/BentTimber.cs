using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.ShipRoofs
{
    /// <summary>A cut across a bent timber: its middle, the way across it and the way through it, and how wide and deep it is there.</summary>
    public readonly struct Station
    {
        public Station(Vector3 middle, Vector3 across, Vector3 through, float wide, float deep)
        {
            (Middle, Across, Through, Wide, Deep) = (middle, across.normalized, through.normalized, wide, deep);
        }

        public Vector3 Middle { get; }
        public Vector3 Across { get; }
        public Vector3 Through { get; }
        public float Wide { get; }
        public float Deep { get; }

        public Vector3 At(Vector2 share) => Middle + Across * (share.x * Wide * 0.5f) + Through * (share.y * Deep * 0.5f);
        public Vector3 Way(Vector2 share) => Across * share.x + Through * share.y;
    }

    /// <summary>
    /// A squared timber grown or bent to a line, as ships' ribs, keels and stems are: four flat sides with the edges taken off,
    /// soft along the bend, sharp across it. Its grain runs along the line.
    /// </summary>
    public static class BentTimber
    {
        /// <summary>Lays the timber through its cuts, the edges taken off by so many metres; its ends are closed where asked.</summary>
        public static void Lay(Shape s, Swatch swatch, IReadOnlyList<Station> line, float edge, bool closeStart = true, bool closeEnd = true)
        {
            float[] run = new float[line.Count];
            for (int i = 1; i < line.Count; i++)
                run[i] = run[i - 1] + Vector3.Distance(line[i - 1].Middle, line[i].Middle);
            for (int side = 0; side < 8; side++)
                Side(s.Part(swatch.Look), s, swatch, line, run, side, edge);
            if (closeStart)
                End(s, swatch.End, line[0], line[0].Middle - line[1].Middle, edge);
            if (closeEnd)
                End(s, swatch.End, line[line.Count - 1], line[line.Count - 1].Middle - line[line.Count - 2].Middle, edge);
        }

        // The eight corners of the section round the timber, as shares of its half width and half depth.
        private static Vector2 Corner(Station at, int i, float edge)
        {
            Vector2 cut = new Vector2(1f - 2f * edge / at.Wide, 1f - 2f * edge / at.Deep);
            switch ((i + 8) % 8)
            {
                case 0: return new Vector2(cut.x, 1f);
                case 1: return new Vector2(1f, cut.y);
                case 2: return new Vector2(1f, -cut.y);
                case 3: return new Vector2(cut.x, -1f);
                case 4: return new Vector2(-cut.x, -1f);
                case 5: return new Vector2(-1f, -cut.y);
                case 6: return new Vector2(-1f, cut.y);
                default: return new Vector2(-cut.x, 1f);
            }
        }

        // The way a side faces: the even ones are the edges taken off, then right, back, left, front.
        private static Vector2 Facing(int side) => new[]
        {
            new Vector2(0.707f, 0.707f), new Vector2(1f, 0f), new Vector2(0.707f, -0.707f), new Vector2(0f, -1f),
            new Vector2(-0.707f, -0.707f), new Vector2(-1f, 0f), new Vector2(-0.707f, 0.707f), new Vector2(0f, 1f),
        }[side];

        private static void Side(MeshPart part, Shape s, Swatch swatch, IReadOnlyList<Station> line, float[] run, int side, float edge)
        {
            float wide = Vector3.Distance(line[0].At(Corner(line[0], side, edge)), line[0].At(Corner(line[0], side + 1, edge)));
            Vector2 size = new Vector2(run[run.Length - 1], wide), place = swatch.Place(size.x, wide, s.Random);
            int first = part.Points.Count;
            for (int i = 0; i < line.Count; i++)
            {
                Vector3 facing = line[i].Way(Facing(side));
                Vector3 a = line[i].At(Corner(line[i], side, edge)), b = line[i].At(Corner(line[i], side + 1, edge));
                part.Vertex(a, facing, swatch.At(run[i], 0f, size, place));
                part.Vertex(b, facing, swatch.At(run[i], Vector3.Distance(a, b), size, place));
            }
            for (int i = 0; i + 1 < line.Count; i++)
            {
                int k = first + i * 2;
                part.Triangle(k, k + 1, k + 3);
                part.Triangle(k, k + 3, k + 2);
            }
        }

        private static void End(Shape s, Swatch swatch, Station at, Vector3 way, float edge)
        {
            List<Vector3> corners = new List<Vector3>();
            List<Vector2> map = new List<Vector2>();
            Vector2 size = new Vector2(at.Wide, at.Deep);
            for (int i = 0; i < 8; i++)
            {
                Vector2 share = Corner(at, i, edge);
                corners.Add(at.At(share));
                map.Add(swatch.At((share.x + 1f) * 0.5f * size.x, (share.y + 1f) * 0.5f * size.y, size, Vector2.zero));
            }
            Vector3 normal = Vector3.Cross(at.Across, at.Through).normalized;
            s.Part(swatch.Look).Polygon(corners, map, Vector3.Dot(normal, way) < 0f ? normal * -1f : normal);
        }
    }
}
