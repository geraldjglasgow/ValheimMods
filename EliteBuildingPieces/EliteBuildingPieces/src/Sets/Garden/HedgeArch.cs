using System;
using EliteBuildingPieces.Kit;
using UnityEngine;
using static EliteBuildingPieces.Sets.Garden.HedgeBody;

namespace EliteBuildingPieces.Sets.Garden
{
    /// <summary>
    /// The arch over a path, 4 m wide: two hedge pillars as high as the hedges beside them and a hoop that rises out of them, its
    /// opening 2 m wide (so a gate fits it) and 2.4 m high. Hoop and opening are half ellipses round one middle.
    /// </summary>
    internal static class HedgeArch
    {
        // The middle the hoop turns round, the opening's half width and height above it, and the hoop's.
        private const float Spring = 1.5f;
        private static readonly Vector2 opening = new Vector2(1.02f, 0.92f), hoop = new Vector2(1.66f, 1.62f);

        // Where the hoop comes out of a pillar's top.
        private const float Shoulder = 1.56f;
        private const int Segments = 8, SolidSegments = 5;

        private static readonly Leafage.Growth face = new Leafage.Growth(0.32f, 1f, 20f, 0.09f), rim = new Leafage.Growth(0.3f, 0.95f, 14f, 0.08f);
        private static readonly Vector3 into = new Vector3(0f, 0f, 1f), up = new Vector3(0f, 1f, 0f);

        public static void Arch(Shape s)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Core(s, Frame.At(side * 1.56f, 0f, 0f), -0.44f, 0.44f);
                Pillar(s, side);
                Close(s, new Vector3(side * 2f, 0f, 0f), new Vector3(side, 0f, 0f));
                s.Collider(Frame.At(side * 1.53f, SolidHigh * 0.5f, 0f), new Vector3(0.94f, SolidHigh, SolidHalf * 2f));
                Joint(s, "end", side * 2f, 0f);
                s.Snap("bottom", side, 0f, 0f);
            }
            for (int i = 0; i < Segments; i++)
                Inside(s, Mathf.PI * i / Segments, Mathf.PI * (i + 1) / Segments);
            for (int i = 0; i < SolidSegments; i++)
                Block(s, Mathf.PI * i / SolidSegments, Mathf.PI * (i + 1) / SolidSegments);
            Hoop(s);
        }

        private static Vector3 On(Vector2 radii, float angle, float z = 0f) => new Vector3(Mathf.Cos(angle) * radii.x, Spring + Mathf.Sin(angle) * radii.y, z);

        private static Vector3 Away(Vector2 radii, float angle) => new Vector3(Mathf.Cos(angle) / radii.x, Mathf.Sin(angle) / radii.y, 0f).normalized;

        // A pillar's front and back, the side to the path and the shoulder beside the hoop.
        private static void Pillar(Shape s, float side)
        {
            foreach (float z in new[] { -1f, 1f })
            {
                foreach (float y in new[] { 0.16f, 0.48f, 0.8f, 1.12f, 1.42f })
                    Leafage.Row(s, Sprig.Leaves, face, 0.95f, t => (new Vector3(side * (1.03f + t * 0.95f), y, z * Half), into * z));
                Leafage.Row(s, Sprig.Leaves, face, 0.42f, t => (new Vector3(side * (Shoulder + t * 0.42f), 1.74f, z * (Half - 0.05f)), into * z + up * 0.55f));
                Leafage.Row(s, Sprig.Leaves, face, 0.36f, t => (new Vector3(side * (Shoulder + 0.06f + t * 0.36f), 1.92f, z * 0.17f), up + into * (z * 0.4f)));
                Leafage.Row(s, Sprig.Leaves, rim, 1.5f, t => (new Vector3(side * opening.x, 0.12f + t * 1.4f, z * 0.2f), new Vector3(-side, 0f, z * 0.3f)));
                Edge(s, new Vector3(side * 1.05f, 0f, z * 0.35f), new Vector3(-side, 0f, z), 0.34f);
            }
        }

        // The hoop: rings on its front and back, its top, and the opening's top.
        private static void Hoop(Shape s)
        {
            foreach (float z in new[] { -1f, 1f })
            {
                foreach (float share in new[] { 0.2f, 0.52f, 0.84f })
                {
                    Vector2 ring = Vector2.Lerp(opening, hoop, share);
                    Leafage.Row(s, Sprig.Leaves, face, Mathf.PI * (ring.x + ring.y) * 0.5f, t =>
                        (On(ring, t * Mathf.PI, z * (Half - 0.04f * share)), into * z + Away(ring, t * Mathf.PI) * (share * 0.5f)));
                }
                Leafage.Row(s, Sprig.Leaves, rim, 4.4f, t => (On(hoop, Mathf.Lerp(0.22f, Mathf.PI - 0.22f, t), z * 0.19f), Away(hoop, t * Mathf.PI) + into * (z * 0.4f)));
                Leafage.Row(s, Sprig.Leaves, rim, 3f, t => (On(opening, t * Mathf.PI, z * 0.2f), -Away(opening, t * Mathf.PI) + into * (z * 0.3f)));
            }
        }

        // The dark inside between two angles: a wedge a little thinner than the pillars', so no two faces share a plane.
        private static void Inside(Shape s, float from, float to)
        {
            Vector2 low = opening + new Vector2(0.11f, 0.11f), high = hoop - new Vector2(0.13f, 0.13f);
            float middle = (from + to) * 0.5f;
            Solid wedge = Solid.Box(new Vector3(-2f, Spring - 0.2f, 0.013f - CoreHalf), new Vector3(2f, 3.4f, CoreHalf - 0.013f));
            wedge.Cut(On(high, from), Across(On(high, from), On(high, to), Away(high, middle)));
            wedge.Cut(On(low, from), Across(On(low, from), On(low, to), -Away(low, middle)));
            wedge.Cut(On(low, from), Across(On(low, from), On(high, from), Along(from) * -1f));
            wedge.Cut(On(low, to), Across(On(low, to), On(high, to), Along(to)));
            s.Add(wedge, Frame.Identity, Shade);
        }

        private static Vector3 Along(float angle) => new Vector3(-Mathf.Sin(angle), Mathf.Cos(angle), 0f);

        // The level normal of the line from a to b, on the side of a way.
        private static Vector3 Across(Vector3 a, Vector3 b, Vector3 toward)
        {
            Vector3 normal = Vector3.Cross(b - a, into).normalized;
            return Vector3.Dot(normal, toward) < 0f ? -normal : normal;
        }

        private static void Block(Shape s, float from, float to)
        {
            Vector2 ring = Vector2.Lerp(opening, hoop, 0.53f);
            Vector3 a = On(ring, from), b = On(ring, to);
            float turn = Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg;
            s.Collider(Frame.At((a + b) * 0.5f).TurnZ(turn), new Vector3(Vector3.Distance(a, b) + 0.12f, 0.5f, SolidHalf * 2f - 0.02f));
        }
    }
}
