using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood.Carving;
using UnityEngine;

namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// Cuts a picture into stone: every outline becomes a flat top with a sloping edge that goes down into the cut back
    /// ground, every slit a thin patch of the ground's colour on the figure it lies on.
    /// </summary>
    public static class Relief
    {
        // Two corners of an outline closer than this are one.
        private const float Near = 0.0001f;
        // A corner turning no more than this many degrees shares its ring corners with both its edges.
        private const float Soft = 50f;
        // The ring starts this far in the ground; a slit lies this far above the figure it is cut in.
        private const float Sunk = 0.005f, Above = 0.004f;

        /// <summary>
        /// Lays the picture on the front (-z) of the frame, whose origin is the middle of the picture's foot on the cut back
        /// ground: x across, y up. The figures are of the stone, the slits of the ground's.
        /// </summary>
        public static void Cut(Shape s, Picture picture, Frame ground, Vector2 field, Swatch stone, Swatch dark)
        {
            Vector2 place = stone.Place(field.x, field.y, s.Random);
            Vector2 darkPlace = dark.Place(field.x, field.y, s.Random);
            foreach (Outline o in picture.Outlines)
                Lay(s, ground, o, field, stone, dark, place, darkPlace);
            foreach (Weave w in picture.Weaves)
                Woven(s, ground, w, stone);
        }

        // One outline in order: a raised figure, or a slit's flat face in the ground's colour.
        private static void Lay(Shape s, Frame ground, Outline o, Vector2 field, Swatch stone, Swatch dark, Vector2 place, Vector2 darkPlace)
        {
            Vector2[] points = Order(o.Points);
            if (points.Length < 3)
                return;
            if (o.Slit)
                Face(s.Part(dark.Look), ground, points, o.Up + Above, field, dark, darkPlace);
            else
                Raised(s, ground, points, o, field, stone, place);
        }

        // A raised outline: its flat top, then the ring of its sloping edge down into the ground.
        private static void Raised(Shape s, Frame ground, Vector2[] points, Outline o, Vector2 field, Swatch stone, Vector2 place)
        {
            MeshPart part = s.Part(stone.Look);
            Vector2[] inset = Inset.Of(points, o.Edge);
            Face(part, ground, inset, o.Up, field, stone, place);
            Ring(part, ground, points, inset, o, field, stone, place);
        }

        // A flat face of n corners at one height, its normal straight out, its triangles from Ears over its n corners.
        private static void Face(MeshPart part, Frame ground, IReadOnlyList<Vector2> points, float up, Vector2 field, Swatch swatch, Vector2 place)
        {
            Vector3 facing = ground.Way(new Vector3(0f, 0f, -1f));
            int[] corners = new int[points.Count];
            for (int i = 0; i < points.Count; i++)
                corners[i] = part.Vertex(ground.Point(new Vector3(points[i].x, points[i].y, -up)), facing, Uv(swatch, place, field, points[i]));
            int[] ears = Ears.Of(points);
            for (int i = 0; i + 2 < ears.Length; i += 3)
                part.Triangle(corners[ears[i]], corners[ears[i + 1]], corners[ears[i + 2]]);
        }

        // The ring: one quad per edge, from the outline a little in the ground up to the inset's top corner. A corner
        // turning no more than Soft degrees shares one pair of ring corners with both its edges, with their mean
        // normal; at a sharper corner each edge has a pair of its own.
        private static void Ring(MeshPart part, Frame ground, Vector2[] points, Vector2[] inset, Outline o, Vector2 field, Swatch stone, Vector2 place)
        {
            int n = points.Length;
            Vector3[] ways = new Vector3[n];
            bool[] soft = new bool[n];
            Bends(points, o, ways, soft);
            int[] start = new int[n], end = new int[n];
            for (int j = 0; j < n; j++)
            {
                if (soft[j])
                    start[j] = end[j] = Corner(part, ground, points[j], inset[j], Mean(ways, j), o, field, stone, place);
                else
                {
                    end[j] = Corner(part, ground, points[j], inset[j], ways[(j + n - 1) % n], o, field, stone, place);
                    start[j] = Corner(part, ground, points[j], inset[j], ways[j], o, field, stone, place);
                }
            }
            for (int k = 0; k < n; k++)
            {
                int a = start[k], b = end[(k + 1) % n];
                part.Triangle(a, b, b + 1);
                part.Triangle(a, b + 1, a + 1);
            }
        }

        // Each edge's way out, shaped into the ring's normal (rising with the edge, leaning out by the edge's width),
        // and which corners turn so little that both their edges share one pair of ring corners.
        private static void Bends(Vector2[] points, Outline o, Vector3[] ways, bool[] soft)
        {
            int n = points.Length;
            float rise = o.Up + Sunk;
            for (int j = 0; j < n; j++)
            {
                Vector2 way = Out(points, j);
                ways[j] = new Vector3(way.x * rise, way.y * rise, o.Edge);
                Vector2 before = Along(points, j - 1), after = Along(points, j);
                soft[j] = Mathf.Abs(Mathf.Atan2(before.x * after.y - before.y * after.x, Vector2.Dot(before, after))) <= Soft * Mathf.Deg2Rad;
            }
        }

        // One pair of ring corners at one corner of the outline: its own point sunk a little in the ground, and the
        // inset's top corner, both faced with the way this edge gives there. Its number is the lower one's, the top
        // corner's the one after it.
        private static int Corner(MeshPart part, Frame ground, Vector2 low, Vector2 high, Vector3 way, Outline o, Vector2 field, Swatch stone, Vector2 place)
        {
            Vector3 facing = ground.Way(new Vector3(way.x, way.y, -way.z));
            int bottom = part.Vertex(ground.Point(new Vector3(low.x, low.y, Sunk)), facing, Uv(stone, place, field, low));
            part.Vertex(ground.Point(new Vector3(high.x, high.y, -o.Up)), facing, Uv(stone, place, field, high));
            return bottom;
        }

        // The mean of two edges' normals, for the corners that turn so little that they share one pair.
        private static Vector3 Mean(Vector3[] ways, int j)
        {
            int n = ways.Length;
            return (ways[(j + n - 1) % n] + ways[j]).normalized;
        }

        // An edge's way along it; the outline runs counter-clockwise. Its number may be one before the first.
        private static Vector2 Along(Vector2[] points, int j)
        {
            int n = points.Length;
            int from = ((j % n) + n) % n;
            return (points[(from + 1) % n] - points[from]).normalized;
        }

        // An edge's way out.
        private static Vector2 Out(Vector2[] points, int j)
        {
            Vector2 along = Along(points, j);
            return new Vector2(along.y, -along.x);
        }

        // A corner's texture place: the whole picture's one place, the stone's grain running through it.
        private static Vector2 Uv(Swatch swatch, Vector2 place, Vector2 field, Vector2 at) =>
            swatch.At(at.x + field.x * 0.5f, at.y, field, place);

        // The outline in order: corners closer than Near to the one before dropped, and the whole turned round if it
        // runs the wrong way (its signed area negative).
        private static Vector2[] Order(IReadOnlyList<Vector2> points)
        {
            List<Vector2> kept = new List<Vector2>();
            foreach (Vector2 p in points)
                if (kept.Count == 0 || Vector2.Distance(p, kept[kept.Count - 1]) >= Near)
                    kept.Add(p);
            if (kept.Count > 1 && Vector2.Distance(kept[0], kept[kept.Count - 1]) < Near)
                kept.RemoveAt(kept.Count - 1);
            if (Area(kept) < 0f)
                kept.Reverse();
            return kept.ToArray();
        }

        // The polygon's signed area, positive when it runs counter-clockwise.
        private static float Area(List<Vector2> points)
        {
            float sum = 0f;
            for (int i = 0; i < points.Count; i++)
            {
                Vector2 a = points[i], b = points[(i + 1) % points.Count];
                sum += a.x * b.y - b.x * a.y;
            }
            return sum * 0.5f;
        }

        // The weaves: ribbons over and under each other, as in the carved wood.
        private static void Woven(Shape s, Frame ground, Weave w, Swatch stone)
        {
            Ribbon ribbon = new Ribbon { Swatch = stone, Wide = w.Wide, Proud = w.Up, Slope = Mathf.Min(0.013f, w.Wide * 0.28f), Sunk = 0.005f, Low = 0.5f, Ramp = 0.05f };
            Frame at = ground.Move(w.At.x, w.At.y, 0f).TurnZ(w.Turn);
            Interlace.Cut(s, w.Knot, w.Length > 0f ? new Band(at, w.Length) : Ground.Face(at), ribbon);
        }
    }
}
