using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Darkwood;
using EliteBuildingPieces.Sets.LogHouse;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// The straight stairs, 1 m up over 2 m toward -z, on the wood stairs' snap points and walked on through their ramp
    /// (<see cref="DarkwoodStair.Ramp"/>): split logs on two log bearers, pegged Timberwood slabs on hewn ones, finewood's closed
    /// flight, and the dvergr's timbers with strapped ends.
    /// </summary>
    public static class WoodStairs
    {
        private const float Tread = 0.5f, First = 0.25f, Rise = 0.26f;

        public static void Stair(Shape s, Timber t)
        {
            if (!t.Round && t.Tier != Tier.Timberwood)
            {
                DarkwoodStair.Stair(s, t);
                Finish(s, t);
                return;
            }
            for (int i = 0; i < 4; i++)
                Slab(s, t, First + Rise * i, 1f - Tread * (i + 0.5f));
            foreach (float x in new[] { -0.7f, 0.7f })
                Bearer(s, t, x);
            DarkwoodStair.Ramp(s, t);
            foreach (float x in new[] { -1f, 1f })
                s.Snap("top", x, 1f, -1f);
            foreach (float x in new[] { -1f, 1f })
                s.Snap("bottom", x, 0f, 1f);
        }

        private static void Slab(Shape s, Timber t, float top, float z)
        {
            float back = z - Tread * 0.5f, front = Mathf.Min(1f, z + Tread * 0.5f + 0.03f), middle = (back + front) * 0.5f;
            if (t.Round)
            {
                SplitLogs.Lay(s, Frame.At(0f, top, middle), -1f, 1f, front - back, 0.21f);
                return;
            }
            const float thick = 0.17f;
            s.Box(Frame.At(0f, top - thick * 0.5f, middle), new Vector3(2f, thick, front - back), t.Board, 0, 0.04f);
            foreach (float x in new[] { -0.7f, 0.7f })
                s.Box(Frame.At(x, top, middle).TurnY(35f), new Vector3(0.07f, 0.03f, 0.07f), Swatches.DarkTrim, 0);
        }

        // From the ground at the foot up under the last tread.
        private static void Bearer(Shape s, Timber t, float x)
        {
            Frame at = Frame.At(x, 0.36f, 0f).TurnX(27.5f);
            if (t.Round)
            {
                Logs.Between(s, at.Point(new Vector3(0f, 0f, 1f)), at.Point(new Vector3(0f, -0.02f, -1.06f)), 0.52f);
                return;
            }
            Vector3 size = new Vector3(0.3f, 0.3f, 2.7f);
            Solid beam = Solid.Box(size).Bevel(size, 0.045f);
            // Sawn upright at both ends and level at the foot.
            foreach (Vector3 point in new[] { new Vector3(0f, 0f, 0.97f), new Vector3(0f, 0f, -0.97f), new Vector3(0f, -0.1f, 0f) })
                beam.Cut(Joinery.Into(at, point - at.Origin), Joinery.Into(at, point));
            s.Add(beam, at, t.Board, 2);
        }

        // Finewood's risers close the flight; Yggdrasil wood's treads have the spiral stair's metal shoes.
        private static void Finish(Shape s, Timber t)
        {
            for (int i = 0; i < 4; i++)
            {
                float top = First + Rise * i, z = 1f - Tread * (i + 0.5f);
                if (t.Tier == Tier.Finewood)
                {
                    float low = i == 0 ? 0f : top - Rise - 0.02f;
                    s.Box(Frame.At(0f, (low + top - 0.08f) * 0.5f, z + Tread * 0.5f - 0.07f), new Vector3(1.96f, top - 0.08f - low, 0.06f), t.Frame, 0);
                    continue;
                }
                foreach (float x in new[] { -0.9f, 0.9f })
                    s.Box(Frame.At(x, top - 0.055f, z + 0.015f), new Vector3(0.13f, 0.13f, Tread + (i == 0 ? 0f : 0.05f)), Dvergr.Metal, 0, 0.012f);
            }
        }
    }
}
