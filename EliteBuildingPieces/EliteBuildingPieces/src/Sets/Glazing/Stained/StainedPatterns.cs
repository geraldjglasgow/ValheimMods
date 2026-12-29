using System;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crystal;
using UnityEngine;
using static EliteBuildingPieces.Sets.Glazing.Stained.StainedColours;

namespace EliteBuildingPieces.Sets.Glazing.Stained
{
    /// <summary>
    /// The frames of the stained glass, the darkwood crystal windows' own (dark wood goes with every house), and the plain
    /// coloured patterns: three for the 2 m window, two for the round one.
    /// </summary>
    public static class StainedPatterns
    {
        private const float Edge = 0.87f, Round = CrystalRoundWindow.RimIn + 0.03f;

        /// <summary>A 2 m by 2 m window filled by a design.</summary>
        public static Action<Shape> Square(Action<LeadedGlass> design) => s =>
        {
            Timber t = Timber.Of(Tier.Darkwood);
            Rect clear = TimberCasing.Round(s, t, 1f, -1f, 1f);
            Fretwork.Lattice(s, Frame.Identity, clear, 1, 1, CrystalWindows.Sheet(t), _ => { });
            design(new LeadedGlass(s, new[] { new Vector2(-Edge, -Edge), new Vector2(Edge, -Edge), new Vector2(Edge, Edge), new Vector2(-Edge, Edge) }));
            CrystalWindows.Body(s, 1f, -1f, 1f);
        };

        /// <summary>A round window in a boarded panel, filled by a design.</summary>
        public static Action<Shape> Wheel(Action<LeadedGlass> design) => s =>
        {
            CrystalRoundWindow.Rim(s, Timber.Of(Tier.Darkwood));
            Vector2[] rim = new Vector2[CrystalRoundWindow.Sides];
            for (int i = 0; i < rim.Length; i++)
                rim[i] = At(360f * i / rim.Length, Round);
            design(new LeadedGlass(s, rim));
        };

        /// <summary>A point by its turn from straight up (to the left) and its distance from the middle.</summary>
        public static Vector2 At(float degrees, float radius) =>
            new Vector2(-Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad)) * radius;

        /// <summary>Lozenges in three colours.</summary>
        public static void Lozenges(LeadedGlass g)
        {
            const float wide = Edge / 2f, high = Edge / 1.5f;
            Look[] colours = { Amber, Clear, Green };
            for (int row = -3; row <= 3; row++)
            {
                for (int i = -4; i <= 4; i++)
                {
                    if ((row + i) % 2 != 0)
                        continue;
                    Vector2 m = new Vector2(i * wide * 0.5f, row * high * 0.5f);
                    g.Ground(colours[((row - i) / 2 % 3 + 3) % 3], m + new Vector2(0f, high * 0.5f), m - new Vector2(wide * 0.5f, 0f), m - new Vector2(0f, high * 0.5f), m + new Vector2(wide * 0.5f, 0f));
                }
            }
            for (int i = -7; i <= 7; i += 2)
            {
                foreach (float way in new[] { -1f, 1f })
                    g.Line(new Vector2(i * wide * 0.5f - way * wide * 2f, -high * 2f), new Vector2(i * wide * 0.5f + way * wide * 2f, high * 2f));
            }
        }

        /// <summary>The sun over a hill, its rays across the window.</summary>
        public static void Sunrise(LeadedGlass g)
        {
            const int rays = 9;
            Vector2 sun = new Vector2(0f, -0.36f);
            Vector2[] disc = Array.ConvertAll(new[] { 90f, 60f, 30f, 0f, -30f, -60f, -90f }, d => sun + At(d, 0.33f));
            g.Sign(Green, new Vector2(-Edge, -Edge), new Vector2(Edge, -Edge), new Vector2(Edge, sun.y - 0.16f), new Vector2(0.45f, sun.y), new Vector2(-0.45f, sun.y), new Vector2(-Edge, sun.y - 0.16f));
            g.Sign(Amber, disc);
            for (int i = 0; i < rays; i++)
            {
                float a = 105f - 210f * i / rays, b = 105f - 210f * (i + 1) / rays;
                g.Ground(i % 2 == 0 ? Blue : Red, sun, sun + At(a, 2f), sun + At(b, 2f));
                if (i > 0)
                    g.Line(sun, sun + At(a, 2f));
            }
        }

        /// <summary>An eight-pointed star.</summary>
        public static void Star(LeadedGlass g)
        {
            const float tip = 0.8f, waist = 0.36f, far = 2f;
            for (int i = 0; i < 8; i++)
            {
                float turn = 45f * i;
                Vector2 point = At(turn, tip), left = At(turn + 22.5f, waist), right = At(turn - 22.5f, waist), next = At(turn + 45f, tip);
                g.Ground(i % 2 == 0 ? Red : Amber, Vector2.zero, left, point, right);
                g.Ground(i % 2 == 0 ? Blue : Violet, left, next, At(turn + 45f, far), At(turn, far), point);
                g.Line(Vector2.zero, left);
                g.Line(left, point);
                g.Line(left, next);
                g.Line(point, At(turn, far));
            }
        }

        /// <summary>A rose of two rings.</summary>
        public static void Rose(LeadedGlass g)
        {
            const float heart = 0.15f, petals = 0.36f, outer = 0.7f;
            for (int i = 0; i < 6; i++)
            {
                float a = 60f * i, b = a + 60f, half = a + 30f;
                g.Ground(Amber, Vector2.zero, At(a, heart), At(b, heart));
                g.Ground(i % 2 == 0 ? Red : Violet, At(a, heart), At(a, petals), At(half, petals * 1.1f), At(b, petals), At(b, heart));
                g.Ground(Blue, At(a, petals), At(a, outer), At(half, outer), At(half, petals * 1.1f));
                g.Ground(Clear, At(half, petals * 1.1f), At(half, outer), At(b, outer), At(b, petals));
                g.Line(At(a, heart), At(b, heart));
                g.Line(At(a, petals), At(half, petals * 1.1f));
                g.Line(At(half, petals * 1.1f), At(b, petals));
                g.Line(At(a, heart), At(a, outer));
                g.Line(At(half, petals * 1.1f), At(half, outer));
            }
        }

        /// <summary>A compass of six points.</summary>
        public static void Compass(LeadedGlass g)
        {
            const float tip = 0.62f, waist = 0.2f, outer = 0.7f;
            for (int i = 0; i < 6; i++)
            {
                float turn = 60f * i;
                Vector2 point = At(turn, tip), waistLeft = At(turn + 30f, waist), waistRight = At(turn - 30f, waist);
                g.Ground(Amber, Vector2.zero, waistLeft, point);
                g.Ground(Red, Vector2.zero, point, waistRight);
                g.Ground(i % 2 == 0 ? Green : Blue, waistLeft, At(turn + 60f, tip), At(turn + 30f, outer), point);
                g.Line(Vector2.zero, point);
                g.Line(Vector2.zero, waistLeft);
                g.Line(waistLeft, point);
                g.Line(waistLeft, At(turn + 60f, tip));
            }
        }
    }
}
