using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.WoodBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.ShipRoofs
{
    /// <summary>
    /// What shows of how the strakes are held (<see cref="Fastening"/>): rivets along the foot of each, or the dvergr's dark bands
    /// across the hull over its ribs, a plate with a stud on every strake.
    /// </summary>
    public static class HullNails
    {
        // Rivets stand six to a section, so the row runs on over the next one's.
        private const float Pace = 1f / 3f, Head = 0.034f, High = 0.024f;
        private const float Band = 0.19f, Plate = 0.022f, Stud = 0.045f;

        /// <summary>One strake's, on one side, between two places past the gable, whatever boards it is made of.</summary>
        public static void Lay(Hull hull, int strake, float side, float from, float to)
        {
            if (hull.Wood.Fastening == Fastening.Rivets)
                Rivets(hull, strake, side, from, to);
            if (hull.Wood.Fastening == Fastening.Bands)
                Plates(hull, strake, side, from, to);
        }

        private static void Rivets(Hull hull, int strake, float side, float from, float to)
        {
            float end = Mathf.Min(to, HullForm.End(strake) - 0.12f);
            for (float past = (Mathf.Round(from / Pace) + 0.5f) * Pace; past < end; past += Pace)
                hull.Shape.Lathe(hull.On(strake, side, past, 0.11f), new[] { new Vector2(Head, -0.004f), new Vector2(0f, High) }, hull.Wood.Nail, 4);
        }

        // On the ribs, half a metre from either end of a section.
        private static void Plates(Hull hull, int strake, float side, float from, float to)
        {
            float end = Mathf.Min(to, HullForm.End(strake) - 0.35f);
            for (float past = Mathf.Floor(from) + 0.5f; past < end; past += 1f)
            {
                if (past < from + Band)
                    continue;
                Plated(hull, strake, side, past);
                hull.Shape.Lathe(hull.On(strake, side, past, 0.45f).Move(0f, Plate, 0f), new[] { new Vector2(Stud, -0.004f), new Vector2(0f, 0.04f) }, Dvergr.Metal, 4);
            }
        }

        // A plate bent to the board, from its foot to under the next one's.
        private static void Plated(Hull hull, int strake, float side, float past)
        {
            (float Past, float Share)[] round = { (past - Band * 0.5f, -0.012f), (past + Band * 0.5f, -0.012f), (past + Band * 0.5f, 0.92f), (past - Band * 0.5f, 0.92f) };
            Frame[] at = System.Array.ConvertAll(round, r => hull.On(strake, side, r.Past, r.Share));
            Vector3 middle = (at[0].Origin + at[1].Origin + at[2].Origin + at[3].Origin) * 0.25f, out_ = hull.On(strake, side, past, 0.45f).Y;
            Vector3[] top = System.Array.ConvertAll(at, f => f.Point(new Vector3(0f, Plate, 0f))), foot = System.Array.ConvertAll(at, f => f.Point(new Vector3(0f, -0.012f, 0f)));
            Face(hull.Shape, out_, top);
            for (int i = 0; i < 4; i++)
            {
                int next = (i + 1) % 4;
                Face(hull.Shape, (at[i].Origin + at[next].Origin) * 0.5f - middle, foot[i], foot[next], top[next], top[i]);
            }
        }

        private static void Face(Shape s, Vector3 facing, params Vector3[] corners)
        {
            Vector3 u = (corners[1] - corners[0]).normalized, normal = Vector3.Cross(corners[2] - corners[0], corners[3] - corners[1]).normalized, v = Vector3.Cross(normal, u);
            Vector2 size = new Vector2(1f, 1f);
            Vector2[] map = System.Array.ConvertAll(corners, c => Dvergr.Metal.At(Vector3.Dot(c - corners[0], u), Vector3.Dot(c - corners[0], v), size, Vector2.zero));
            s.Part(Dvergr.Metal.Look).Polygon(corners, map, Vector3.Dot(normal, facing) < 0f ? normal * -1f : normal);
        }
    }
}