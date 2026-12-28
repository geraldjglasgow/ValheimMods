using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A sea chest's ironwork (leather on the wooden one), in kit axes (<see cref="KwChestSpec"/>). On the body: corner irons
    /// at its foot and rim (or iron round the whole rim), the bands down its front and back with their bolt heads, the hinge
    /// barrels, the lock's plate and staple. On the lid, in its own frame and swinging with it: the bands on over the
    /// staves, its corners or its rims, the hasp hanging over the lock. The seam is a thin line of its own look under the
    /// body's rim. Every plate lies on the leaning side it is on and stays inside the plinth's footprint.
    /// </summary>
    public static class KwChestIrons
    {
        private const float Edge = 0.004f, RimTall = 0.032f, Over = 1.25f, Seam = 0.007f;
        private static readonly float[] Sides = { 1f, -1f };

        /// <summary>A point on the front (1) or back (-1) of the body, and on its left (1) or right (-1) end; the ways out of them.</summary>
        public static Vector3 OnSide(KwChestSpec c, float side, float along, float z) => new Vector3(side * c.HalfDeep(z), along, z);
        public static Vector3 OnEnd(KwChestSpec c, float end, float along, float z) => new Vector3(along, end * c.HalfWide(z), z);
        public static Vector3 SideWay(KwChestSpec c, float side) => new Vector3(side, 0f, c.Lean / c.Body).normalized;
        public static Vector3 EndWay(KwChestSpec c, float end) => new Vector3(0f, end, c.Lean / c.Body).normalized;

        public static void Body(KwChestMesh b, KwChestSpec c)
        {
            float foot = KwChestSpec.PlinthTall + Edge, rim = c.Body - Edge;
            Corners(b, c, foot, foot + c.Corner);
            if (c.Rims)
                Round(b, c, rim - RimTall, rim, c.Metal * Over);
            else
                Corners(b, c, rim - 0.8f * c.Corner, rim);
            foreach (float at in c.BandsAt())
            {
                foreach (float side in Sides)
                    Side(b, c, side, at - c.BandWide / 2f, at + c.BandWide / 2f, foot, rim, c.Metal);
                Hinge(b, c, at);
                Bolts(b, c, at, foot, c.Rims ? rim - RimTall : rim);
            }
            Lock(b, c);
        }

        // A band's hinge: its strap on up the lid's back from the body's, and the barrel it turns on.
        private static void Hinge(KwChestMesh b, KwChestSpec c, float at)
        {
            Vector3 across = new Vector3(0f, c.BandWide * 0.42f, 0f), low = new Vector3(-(c.LidDeep + c.Metal * Over), at, c.Body - 0.05f);
            Vector3 high = new Vector3(low.x, at, c.Pivot.z);
            KwChestPen.Plate(b, (low + high) / 2f, across, (high - low) / 2f, new Vector3(-0.005f, 0f, 0f));
            KwChestPen.Tube(b, new[] { c.Pivot + new Vector3(0f, at - c.BandWide * 0.5f, 0f), c.Pivot + new Vector3(0f, at + c.BandWide * 0.5f, 0f) }, KwChestSpec.Hinge, 8);
        }

        // The four corners between two heights: a plate each way round each, the ends' stopping under the sides'.
        private static void Corners(KwChestMesh b, KwChestSpec c, float z0, float z1)
        {
            float z = (z0 + z1) / 2f, wide = c.HalfWide(z), deep = c.HalfDeep(z);
            foreach (float side in Sides)
            {
                foreach (float end in Sides)
                {
                    Side(b, c, side, end * (wide - c.Corner), end * (wide + c.Metal), z0, z1, c.Metal);
                    End(b, c, end, side * (deep - c.Corner), side * (deep - 0.001f), z0, z1, c.Metal);
                }
            }
        }

        // Round all four sides between two heights.
        private static void Round(KwChestMesh b, KwChestSpec c, float z0, float z1, float thick)
        {
            float z = (z0 + z1) / 2f, wide = c.HalfWide(z) + thick, deep = c.HalfDeep(z) - 0.001f;
            foreach (float s in Sides)
            {
                Side(b, c, s, -wide, wide, z0, z1, thick);
                End(b, c, s, -deep, deep, z0, z1, thick);
            }
        }

        private static void Side(KwChestMesh b, KwChestSpec c, float side, float y0, float y1, float z0, float z1, float thick)
        {
            float y = (y0 + y1) / 2f;
            Vector3 low = OnSide(c, side, y, z0), high = OnSide(c, side, y, z1);
            KwChestPen.Plate(b, (low + high) / 2f, new Vector3(0f, Mathf.Abs(y1 - y0) / 2f, 0f), (high - low) / 2f, SideWay(c, side) * thick);
        }

        private static void End(KwChestMesh b, KwChestSpec c, float end, float x0, float x1, float z0, float z1, float thick)
        {
            float x = (x0 + x1) / 2f;
            Vector3 low = OnEnd(c, end, x, z0), high = OnEnd(c, end, x, z1);
            KwChestPen.Plate(b, (low + high) / 2f, new Vector3(Mathf.Abs(x1 - x0) / 2f, 0f, 0f), (high - low) / 2f, EndWay(c, end) * thick);
        }

        // Bolt heads down a band's front, evenly between its foot and the rim.
        private static void Bolts(KwChestMesh b, KwChestSpec c, float at, float z0, float z1)
        {
            float size = Bolt(c);
            for (int i = 0; i < c.Studs; i++)
            {
                float z = Mathf.Lerp(z0, z1, (i + 0.5f) / c.Studs);
                Vector3 up = (OnSide(c, 1f, 0f, z1) - OnSide(c, 1f, 0f, z0)).normalized * size;
                KwChestPen.Plate(b, OnSide(c, 1f, at, z) + SideWay(c, 1f) * c.Metal, new Vector3(0f, size, 0f), up, SideWay(c, 1f) * (size * 0.6f));
            }
        }

        private static float Bolt(KwChestSpec c) => Mathf.Clamp(c.BandWide * 0.16f, 0.007f, 0.013f);

        // The lock: its plate (a diamond behind it on the great chests) and the staple the hasp drops over.
        private static void Lock(KwChestMesh b, KwChestSpec c)
        {
            if (c.Stacks)
                return;
            float tall = Mathf.Min(0.15f, 0.36f * c.Body), z1 = c.Body - 0.012f, z = z1 - tall / 2f;
            Vector3 way = SideWay(c, 1f), up = (OnSide(c, 1f, 0f, z1) - OnSide(c, 1f, 0f, z1 - tall)).normalized, across = new Vector3(0f, 1f, 0f);
            float half = 0.032f + 0.05f * c.BandWide;
            if (c.Studs >= 5)
                KwChestPen.Plate(b, OnSide(c, 1f, 0f, z), (across + up) * (tall * 0.42f), (up - across) * (tall * 0.42f), way * (c.Metal * 0.8f));
            KwChestPen.Plate(b, OnSide(c, 1f, 0f, z), across * half, up * (tall / 2f), way * (c.Metal * 1.5f));
            Vector3 eye = OnSide(c, 1f, 0f, c.Body - 0.058f) + way * (c.Metal * 1.5f);
            KwChestPen.Tube(b, new[] { eye - across * 0.011f - way * 0.004f, eye - across * 0.011f + way * 0.014f, eye + way * 0.021f, eye + across * 0.011f + way * 0.014f, eye + across * 0.011f - way * 0.004f }, 0.0035f, 5);
        }

        /// <summary>The lid's ironwork in its own frame.</summary>
        public static void Lid(KwChestMesh b, KwChestSpec c)
        {
            Vector2[] outer = c.Profile(c.Metal), inner = c.Profile(-Edge);
            foreach (float at in c.BandsAt())
            {
                KwChestPen.Strip(b, Vector3.zero, outer, inner, at - c.BandWide / 2f, at + c.BandWide / 2f);
                LidBolts(b, c, outer, at);
            }
            LidRim(b, c);
            foreach (float end in Sides)
            {
                if (c.Rims)
                    KwChestPen.Strip(b, Vector3.zero, outer, inner, end > 0f ? c.LidWide - 0.028f : -c.LidWide - c.Metal, end > 0f ? c.LidWide + c.Metal : -c.LidWide + 0.028f);
            }
            Hasp(b, c);
        }

        // Round the lid's upright rim, or its corners only.
        private static void LidRim(KwChestMesh b, KwChestSpec c)
        {
            float middle = -c.Pivot.x, wide = c.LidWide, deep = c.LidDeep, z = c.Rim / 2f, thick = c.Metal * Over;
            float along = c.Rims ? (wide + thick) / 2f : c.Corner / 2f, back = c.Rims ? (deep - 0.001f) / 2f : c.Corner / 2f;
            Vector3 up = new Vector3(0f, 0f, c.Rim / 2f - 0.002f);
            foreach (float side in Sides)
            {
                foreach (float end in Sides)
                {
                    KwChestPen.Plate(b, new Vector3(middle + side * deep, end * (c.Rims ? along : wide + c.Metal - along), z), new Vector3(0f, along, 0f), up, new Vector3(side * thick, 0f, 0f));
                    KwChestPen.Plate(b, new Vector3(middle + side * (c.Rims ? back : deep - 0.001f - back), end * wide, z), new Vector3(back, 0f, 0f), up, new Vector3(0f, end * thick, 0f));
                }
            }
        }

        // A bolt head on every other stave of a band, over the front half.
        private static void LidBolts(KwChestMesh b, KwChestSpec c, Vector2[] outer, float at)
        {
            float size = Bolt(c);
            for (int i = outer.Length - 3; c.Studs > 0 && i >= outer.Length / 2; i -= 2)
            {
                Vector2 mid = (outer[i] + outer[i + 1]) / 2f, way = (outer[i + 1] - outer[i]).normalized;
                Vector3 along = new Vector3(way.x, 0f, way.y), outward = new Vector3(-way.y, 0f, way.x);
                KwChestPen.Plate(b, new Vector3(mid.x, at, mid.y), new Vector3(0f, size, 0f), along * size, outward * (size * 0.6f));
            }
        }

        // The hasp from the lid's rim down over the lock (or the leather flap over the toggle), standing clear of the body's plate.
        private static void Hasp(KwChestMesh b, KwChestSpec c)
        {
            float front = -c.Pivot.x + c.LidDeep, proud = c.Metal * 1.5f + 0.006f, foot = -0.078f, half = c.Stacks ? 0.022f : 0.024f;
            float top = c.Rim * 0.9f, lean = c.Lean * -foot / c.Body;
            Vector3 low = new Vector3(front + proud + lean, 0f, foot), high = new Vector3(front + proud, 0f, top);
            Vector3 way = new Vector3(high.z - low.z, 0f, low.x - high.x).normalized;
            KwChestPen.Plate(b, (low + high) / 2f, new Vector3(0f, half, 0f), (high - low) / 2f, way * 0.006f);
            KwChestPen.Plate(b, new Vector3(front, 0f, top * 0.6f), new Vector3(0f, half * 1.4f, 0f), new Vector3(0f, 0f, top * 0.38f), new Vector3(proud + 0.001f, 0f, 0f), 0.3f);
        }

        /// <summary>The seam: a thin line round the body just under its rim band.</summary>
        public static void Line(KwChestMesh b, KwChestSpec c)
        {
            float z = c.Body - Edge - RimTall - 0.003f;
            Round(b, c, z - Seam, z, c.Metal * 0.7f);
        }
    }
}
