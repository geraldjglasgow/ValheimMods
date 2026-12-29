using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.LogHouse
{
    /// <summary>
    /// Core wood split down the middle: the round side in bark, the flat side pale split wood. Floors, decks and steps are
    /// laid of these, flat side up. Laid along the frame's x with the flat side at its y 0, facing up its y.
    /// </summary>
    public static class SplitLogs
    {
        // The square inside a sawn end's round picture: the end of a squared timber (the corners of the round one are blank).
        private static readonly Swatch SquareEnd = new Swatch(Looks.Log, Rect.MinMaxRect(0.622f, 0.845f, 0.722f, 0.945f), true, 0.1f, 0.1f);

        /// <summary>The pale wood inside a log, from the same picture as its bark; for hewn posts and boards too.</summary>
        public static readonly Swatch Hewn = new Swatch(Looks.Log, Rect.MinMaxRect(0.795f, 0.53f, 0.985f, 0.975f), true, 2f, 0.55f, false, SquareEnd);

        /// <summary>The darkest of the bark, for battens and pegs that should stand out from hewn boards.</summary>
        public static readonly Swatch Dark = new Swatch(Looks.Log, Rect.MinMaxRect(0.38f, 0.04f, 0.55f, 0.42f), true, 0.9f, 0.5f, false, SquareEnd);

        private const float Edge = 0.016f;

        /// <summary>One split log of this width and depth, from one x to another, both ends sawn flush.</summary>
        public static void Lay(Shape s, Frame at, float from, float to, float width, float depth)
        {
            List<Vector2> round = Section(width * 0.5f, depth);
            Bark(s, at, from, to, round, width, depth);
            float half = width * 0.5f - Edge;
            Vector2 size = new Vector2(to - from, width), place = Hewn.Place(size.x, size.y, s.Random);
            Vector3[] flat = { new Vector3(from, 0f, -half), new Vector3(to, 0f, -half), new Vector3(to, 0f, half), new Vector3(from, 0f, half) };
            s.Part(Looks.Log).Polygon(System.Array.ConvertAll(flat, at.Point), System.Array.ConvertAll(flat, p => Hewn.At(p.x - from, p.z + half, size, place)), at.Y);
            foreach (float x in new[] { from, to })
            {
                List<Vector3> corners = round.ConvertAll(p => at.Point(new Vector3(x, p.y, p.x)));
                List<Vector2> rings = round.ConvertAll(p => Swatches.LogEnd.At(p.x / width + 0.5f, p.y / depth * 0.5f + 0.5f, Vector2.one, Vector2.zero));
                s.Part(Looks.Log).Polygon(corners, rings, at.X * (x == from ? -1f : 1f));
            }
        }

        // The round side from edge to edge: the rim eased, a short upright flank where it meets the next log, then the round.
        private static List<Vector2> Section(float half, float depth)
        {
            List<Vector2> points = new List<Vector2> { new Vector2(half - Edge, 0f), new Vector2(half, -Edge), new Vector2(half, -0.3f * depth) };
            foreach (float degrees in new[] { 50f, 90f, 130f })
            {
                float a = degrees * Mathf.Deg2Rad;
                points.Add(new Vector2(Mathf.Cos(a) * half, -depth * (0.3f + 0.7f * Mathf.Sin(a))));
            }
            points.Add(new Vector2(-half, -0.3f * depth));
            points.Add(new Vector2(-half, -Edge));
            points.Add(new Vector2(Edge - half, 0f));
            return points;
        }

        private static void Bark(Shape s, Frame at, float from, float to, List<Vector2> round, float width, float depth)
        {
            MeshPart part = s.Part(Looks.Log);
            Vector2 size = new Vector2(to - from, 100f), place = new Vector2(Swatches.Bark.Place(size.x, 0f, s.Random).x, s.Vary(0f, 0.5f));
            int first = part.Points.Count;
            foreach (float x in new[] { from, to })
            {
                for (int i = 0; i < round.Count; i++)
                {
                    Vector3 way = new Vector3(0f, round[i].y / depth, round[i].x / width * 2f);
                    float around = i * 50f / (round.Count - 1);
                    part.Vertex(at.Point(new Vector3(x, round[i].y, round[i].x)), at.Way(way), Swatches.Bark.At(x - from, around, size, place));
                }
            }
            Logs.Skin(part, first, 2, round.Count);
        }
    }
}
