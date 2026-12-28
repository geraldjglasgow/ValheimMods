using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A hatch's ironwork by its tier (<see cref="KwFittedKit"/>), in kit axes, over <see cref="KwHatch"/>'s own timber. The
    /// coaming (the piece's frame): corner irons from the Black Forest on, a band round it from the Mountains, bolts along the
    /// band from the Plains, an inlaid line under it from the Mistlands. Each lid or door (its own frame, swinging with it):
    /// two strap hinges with their knuckles, corner plates and a ring to lift it by; shoes on its battens' ends from the
    /// Swamp; bound along its edges from the Mountains, the binding nailed from the Plains; an inlaid frame from the
    /// Mistlands, with a boss in it from the Ashlands.
    /// </summary>
    public static class KwHatchIrons
    {
        private const float Thin = 0.007f, StrapHalf = 0.03f, StrapThick = 0.008f, Batten = 0.03f, BattenHalf = 0.05f;
        private static readonly float[] Sides = { -1f, 1f };
        private static readonly Vector3 Up = new Vector3(0f, 0f, 1f);

        /// <summary>The coaming's, round its outside, clear of the deck and of the lid on it.</summary>
        public static void Coaming(KwFittedKit k, Vector2 opening)
        {
            float x = opening.x / 2f + KwHatch.Rim, y = opening.y / 2f + KwHatch.Rim;
            foreach (float s in Sides)
            {
                foreach (float t in Sides)
                    Angle(k, new Vector3(s * x, t * y, 0f), s, t);
                Side(k, new Vector3(s * x, -y, 0f), new Vector3(s * x, y, 0f), new Vector3(s, 0f, 0f));
                Side(k, new Vector3(-x, s * y, 0f), new Vector3(x, s * y, 0f), new Vector3(0f, s, 0f));
            }
        }

        // An angle iron round one corner of the coaming, two bolts in each leg.
        private static void Angle(KwFittedKit k, Vector3 corner, float s, float t)
        {
            const float leg = 0.12f, top = KwHatch.Above - 0.012f;
            Vector3 up = Up * top;
            k.Plate(corner + new Vector3(0f, t * Thin, 0f), corner + new Vector3(s * Thin, -t * leg, 0f) + up);
            k.Plate(corner, corner + new Vector3(-s * leg, t * Thin, 0f) + up);
            foreach (float z in new[] { 0.04f, 0.10f })
            {
                k.Stud(corner + new Vector3(s * Thin, -t * 0.08f, z), new Vector3(s, 0f, 0f));
                k.Stud(corner + new Vector3(-s * 0.08f, t * Thin, z), new Vector3(0f, t, 0f));
            }
        }

        // One side of the coaming between two corners, the way out of it: its band, the band's bolts and the line under it.
        private static void Side(KwFittedKit k, Vector3 from, Vector3 to, Vector3 way)
        {
            if (k.Rank < 3)
                return;
            k.Plate(from + Up * 0.095f, to + way * 0.005f + Up * 0.128f);
            Vector3 along = (to - from).normalized, at = way * 0.005f + Up * 0.1115f;
            if (k.Rank >= 4)
                k.Studs(from + along * 0.24f + at, to - along * 0.24f + at, way, Mathf.Max(2, Mathf.RoundToInt((to - from).magnitude / 0.3f)), 0.009f);
            if (k.Rank >= 5)
                k.Inlay(from + along * 0.13f + Up * 0.058f, to - along * 0.13f + way * 0.004f + Up * 0.072f);
        }

        /// <summary>A lid's or door's.</summary>
        public static void Lid(KwFittedKit k, Vector2 opening, int leaf)
        {
            Panel p = new Panel(opening, leaf);
            foreach (float s in Sides)
            {
                Hinge(k, p, s * 0.6f * p.V);
                Corner(k, p, s);
                if (k.Rank >= 2)
                    Shoes(k, p, s);
                if (k.Rank >= 3)
                    Edge(k, p, s);
            }
            Handle(k, p);
            if (k.Rank >= 3)
                Lip(k, p);
            if (k.Rank >= 5)
                Frame(k, p);
        }

        // A strap hinge at a place along the hinge: its knuckle, and the strap over the boards and the batten it crosses (a
        // lid's) or along the batten under it (a door's), ending in a point.
        private static void Hinge(KwFittedKit k, Panel p, float v)
        {
            k.Rod(p.At(-0.012f, v - 0.05f, 0.03f), p.At(-0.012f, v + 0.05f, 0.03f), 0.017f, 8);
            float end = p.Doors ? 0.72f * p.U : 0.62f * p.U, first = p.Doors ? 0.04f : 0.2f * p.U - BattenHalf, last = p.Doors ? end : 0.2f * p.U + BattenHalf;
            Strap(k, p, v, -0.012f, first, KwHatch.Lid);
            Strap(k, p, v, first - StrapThick, last + (p.Doors ? 0f : StrapThick), KwHatch.Lid + Batten);
            k.Plate(p.At(first - StrapThick, v - StrapHalf, KwHatch.Lid), p.At(first, v + StrapHalf, KwHatch.Lid + Batten));
            float top = p.Doors ? KwHatch.Lid + Batten : KwHatch.Lid;
            if (!p.Doors)
            {
                k.Plate(p.At(last, v - StrapHalf, KwHatch.Lid), p.At(last + StrapThick, v + StrapHalf, KwHatch.Lid + Batten));
                Strap(k, p, v, last, end, KwHatch.Lid);
            }
            Point(k, p, v, end, top);
            foreach (float u in new[] { first * 0.5f, end - 0.04f, end - 0.16f })
                k.Stud(p.At(u, v, (u < first ? KwHatch.Lid : top) + StrapThick), Up);
        }

        private static void Strap(KwFittedKit k, Panel p, float v, float from, float to, float z) =>
            k.Plate(p.At(from, v - StrapHalf, z), p.At(to, v + StrapHalf, z + StrapThick));

        // The strap's end drawn out to a point.
        private static void Point(KwFittedKit k, Panel p, float v, float u, float z)
        {
            const float tip = 0.006f, far = 0.07f;
            KwFittedKit.Bar(k.Metal,
                p.At(u, v - StrapHalf, z), p.At(u + far, v - tip, z), p.At(u + far, v + tip, z), p.At(u, v + StrapHalf, z),
                p.At(u, v - StrapHalf, z + StrapThick), p.At(u + far, v - tip, z + StrapThick), p.At(u + far, v + tip, z + StrapThick), p.At(u, v + StrapHalf, z + StrapThick));
        }

        // An L of plate on a free corner, bolted at its ends and its elbow.
        private static void Corner(KwFittedKit k, Panel p, float s)
        {
            const float leg = 0.13f, wide = 0.036f, z = KwHatch.Lid + 0.009f;
            k.Plate(p.At(p.U - leg, s * p.V, KwHatch.Lid), p.At(p.U, s * (p.V - wide), z));
            k.Plate(p.At(p.U - wide, s * p.V, KwHatch.Lid), p.At(p.U, s * (p.V - leg), z));
            foreach ((float u, float v) in new[] { (wide / 2f, wide / 2f), (leg - 0.02f, wide / 2f), (wide / 2f, leg - 0.02f) })
                k.Stud(p.At(p.U - u, s * (p.V - v), z), Up, 0.009f);
        }

        // A metal shoe over a batten's end: both ends of a lid's two, the free end of a door's.
        private static void Shoes(KwFittedKit k, Panel p, float s)
        {
            const float z = KwHatch.Lid + Batten + 0.005f, wide = BattenHalf + 0.005f;
            if (p.Doors)
            {
                k.Plate(p.At(p.U - 0.11f, s * 0.6f * p.V - wide, KwHatch.Lid), p.At(p.U - 0.037f, s * 0.6f * p.V + wide, z));
                return;
            }
            foreach (float u in new[] { 0.2f * p.U, 0.8f * p.U })
                k.Plate(p.At(u - wide, s * (p.V - 0.11f), KwHatch.Lid), p.At(u + wide, s * (p.V - 0.037f), z));
        }

        // Binding along a side edge, over and down it, nailed from the Plains on.
        private static void Edge(KwFittedKit k, Panel p, float s)
        {
            k.Plate(p.At(0.02f, s * p.V, KwHatch.Lid), p.At(p.U, s * (p.V - 0.028f), KwHatch.Lid + 0.005f));
            k.Plate(p.At(0.02f, s * p.V, 0.01f), p.At(p.U, s * (p.V + 0.005f), KwHatch.Lid + 0.005f));
            if (k.Rank >= 4)
                k.Studs(p.At(0.12f, s * (p.V - 0.014f), KwHatch.Lid + 0.005f), p.At(p.U - 0.2f, s * (p.V - 0.014f), KwHatch.Lid + 0.005f), Up, Mathf.Max(3, Mathf.RoundToInt(p.U / 0.2f)), 0.008f);
        }

        // Binding along the free edge; down it too on a lid (two doors meet there).
        private static void Lip(KwFittedKit k, Panel p)
        {
            k.Plate(p.At(p.U - 0.028f, -p.V, KwHatch.Lid), p.At(p.U, p.V, KwHatch.Lid + 0.005f));
            if (!p.Doors)
                k.Plate(p.At(p.U, -p.V, 0.01f), p.At(p.U + 0.005f, p.V, KwHatch.Lid + 0.005f));
        }

        // The ring to lift it by, lying on its plate near the free edge, held by a staple.
        private static void Handle(KwFittedKit k, Panel p)
        {
            float u = p.Doors ? p.U - 0.15f : 0.9f * p.U, z = KwHatch.Lid + 0.006f;
            k.Plate(p.At(u - 0.03f, -0.075f, KwHatch.Lid), p.At(u + 0.03f, 0.075f, z));
            KwFittedKit.Ring(k.Metal, p.At(u + 0.012f, 0f, z + 0.009f), Up, 0.044f, 0.008f, 12, 4);
            k.Plate(p.At(u - 0.045f, -0.014f, z), p.At(u - 0.02f, 0.014f, z + 0.022f));
            foreach (float s in Sides)
                k.Stud(p.At(u, s * 0.062f, z), Up, 0.008f);
        }

        // An inlaid frame between the battens, and a boss in it.
        private static void Frame(KwFittedKit k, Panel p)
        {
            const float wide = 0.016f, z = KwHatch.Lid + 0.005f;
            float u0 = (p.Doors ? 0.2f : 0.33f) * p.U, u1 = (p.Doors ? 0.7f : 0.67f) * p.U, v = (p.Doors ? 0.4f : 0.38f) * p.V;
            foreach (float s in Sides)
                k.Inlay(p.At(u0, s * v, KwHatch.Lid), p.At(u1, s * (v - wide), z));
            foreach (float u in new[] { u0, u1 - wide })
                k.Inlay(p.At(u, -v, KwHatch.Lid), p.At(u + wide, v, z));
            if (k.Rank >= 6)
                k.Boss(p.At((u0 + u1) / 2f, 0f, KwHatch.Lid), Up, 0.05f);
        }

        // A lid or door in its own measures: u out from its hinge to its free edge (U), v along the hinge either way (V).
        private sealed class Panel
        {
            private readonly float way;

            public Panel(Vector2 opening, int leaf)
            {
                float hx = opening.x / 2f + KwHatch.Rim, hy = opening.y / 2f + KwHatch.Rim;
                Doors = KwHatch.TwoDoors(opening);
                (U, V, way) = Doors ? (hy, hx, leaf == 0 ? -1f : 1f) : (2f * hx, hy, 1f);
            }

            public bool Doors { get; }
            public float U { get; }
            public float V { get; }

            public Vector3 At(float u, float v, float z) => Doors ? new Vector3(v, way * u, z) : new Vector3(u, v, z);
        }
    }
}
