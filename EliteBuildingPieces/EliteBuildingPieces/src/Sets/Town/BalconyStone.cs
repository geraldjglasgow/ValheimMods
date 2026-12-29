using System;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// The stone balconies: slabs 0.3 m thick on corbels, with a breast wall (plain stone) or a balustrade (black marble and
    /// grausten). Laid out as <see cref="BalconyWood"/>, but level with the stone floors, whose top is at their snap points,
    /// and with z 0 on the wall's outer face, where the game's stone walls have theirs (grausten's are on its middle).
    /// </summary>
    public static class BalconyStone
    {
        private const float Thick = 0.3f, Edge = -1.84f, Deep = 0.3f, High = 0.94f, Cap = 0.17f;

        public static void Straight(Shape s, Mason m)
        {
            Slab(s, m);
            foreach (float x in new[] { -0.52f, 0.52f })
                Corbel(s, m, Frame.At(x, -Thick, 0f), 1.15f, 0.42f);
            Parapet(s, m, Frame.At(0f, 0f, Edge), 1f, 1f);
            Snaps(s);
        }

        public static void Corner(Shape s, Mason m)
        {
            Slab(s, m);
            // A little out from the corner: its back stays inside a thin grausten wall.
            Corbel(s, m, Frame.At(-1f, -Thick, 0f).TurnY(-45f).Move(0f, 0f, -0.12f), 1.8f, 0.52f);
            // In the wall's own way too, so the stones under the corner are felt whichever wall it is.
            s.Collider(Frame.At(-0.85f, -0.6f, -0.15f), new Vector3(0.3f, 0.6f, 0.3f));
            Frame side = Frame.At(-Edge - 1f, 0f, -1f).TurnY(-90f);
            Parapet(s, m, Frame.At(0f, 0f, Edge), 1f, 0.7f);
            Parapet(s, m, side, 0.7f, 1f);
            Pier(s, m, Frame.At(-Edge - 1f, 0f, Edge));
            Snaps(s);
        }

        // The paved top of the game's own 2 m floor, cut thin; the sawn stones as four flags.
        private static void Slab(Shape s, Mason m)
        {
            if (!m.Sawn)
                Hewn.From("stone_floor_2x2", "new/high", Looks.StoneFloor).Between(1, 0.5f - Thick, 2f, m.Face).Lay(s, Frame.At(0f, -0.5f, -1f));
            else
            {
                for (int i = 0; i < 4; i++)
                    m.Sized(new Vector3(1f, Thick, 1f), 0.018f).Lay(s, Frame.At(i % 2 - 0.5f, Thick * -0.5f + s.Vary(-0.004f, 0f), -0.5f - i / 2));
            }
            s.Collider(Frame.At(0f, Thick * -0.5f, -1f), new Vector3(2f, Thick, 2f));
        }

        // One stone out of the wall under the slab, its underside rounded away from the wall; out along the frame's -z.
        private static void Corbel(Shape s, Mason m, Frame at, float length, float wide)
        {
            const float tall = 0.66f;
            float Under(float share) => tall * (0.3f + 0.7f * Mathf.Sqrt(Mathf.Max(0f, 1f - share * share)));
            m.Sized(Vector3.one).Score(new Vector3(0f, 0f, -0.2f), Vector3.forward).Score(new Vector3(0f, 0f, 0.15f), Vector3.forward)
                .Map(p => new Vector3(p.x * wide, (p.y - 0.5f) * Under(Mathf.Clamp01(0.5f - p.z)) + 0.02f, (p.z - 0.5f) * length + 0.06f)).Lay(s, at);
            s.Collider(at.Move(0f, tall * -0.5f, length * -0.2f), new Vector3(wide, tall, length * 0.4f));
            s.Collider(at.Move(0f, tall * -0.25f, length * -0.65f), new Vector3(wide, tall * 0.5f, length * 0.6f));
        }

        // The breast wall along the frame's x, from -left to right.
        private static void Parapet(Shape s, Mason m, Frame at, float left, float right)
        {
            float middle = (right - left) * 0.5f, length = left + right;
            if (m.Sawn)
                Balusters(s, m, at, left, length);
            else
                m.Long().Between(1, -0.42f, 0.42f).Scale(length * 0.5f, (High - Cap + 0.06f) / 0.84f, Deep * 0.86f).Lay(s, at.Move(middle, (High - Cap) * 0.5f, 0f));
            CapStone(m, length).Lay(s, at.Move(middle, High - Cap, 0f));
            s.Collider(at.Move(middle, High * 0.5f, 0f), new Vector3(length, High, Deep));
        }

        private static Hewn CapStone(Mason m, float length) => m.Sawn
            ? m.Sized(new Vector3(length, Cap, Deep + 0.08f), 0.03f).Move(0f, Cap * 0.5f, 0f)
            : m.Long().Between(1, 0.2f, 2f, m.Face).Map(p => new Vector3(p.x * length * 0.5f, (p.y - 0.2f) / 0.3f * Cap, p.z * (Deep + 0.1f)));

        // Stout little pillars on a plinth course.
        private static void Balusters(Shape s, Mason m, Frame at, float left, float length)
        {
            const float foot = 0.13f, high = High - Cap - foot;
            int count = Mathf.RoundToInt(length / 0.4f);
            m.Sized(new Vector3(length, foot + 0.02f, Deep), 0.02f).Lay(s, at.Move(length * 0.5f - left, foot * 0.5f - 0.01f, 0f));
            for (int i = 0; i < count; i++)
            {
                Frame foot_ = at.Move(length * (i + 0.5f) / count - left, foot - 0.005f, 0f);
                s.Lathe(foot_, new[] { new Vector2(0.075f, 0f), new Vector2(0.12f, high * 0.32f), new Vector2(0.06f, high * 0.78f), new Vector2(0.1f, high + 0.01f) }, m.Face, 8);
            }
        }

        // The corner's pier, a little higher than the wall it ends.
        private static void Pier(Shape s, Mason m, Frame at)
        {
            m.Sized(new Vector3(0.4f, High + 0.06f, 0.4f), 0.03f).Lay(s, at.Move(-0.02f, (High + 0.06f) * 0.5f - 0.02f, 0.02f));
            m.Sized(new Vector3(0.48f, 0.13f, 0.48f), 0.04f).Lay(s, at.Move(-0.02f, High + 0.09f, 0.02f));
            s.Collider(at.Move(-0.02f, High * 0.5f + 0.05f, 0.02f), new Vector3(0.38f, High + 0.1f, 0.38f));
        }

        private static void Snaps(Shape s)
        {
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top", x, 0f, 0f);
                s.Snap("top", x, 0f, -2f);
            }
        }

        /// <summary>
        /// Stone holds nothing sideways, so its weight lies in the wall, just above the floor's height: the wall's stones under
        /// that point carry it as they carry the wall. The corner's lies behind its inner corner, in the wall from either side.
        /// </summary>
        public static Action<GameObject> Weight(Tier tier, bool corner)
        {
            float inside = tier == Tier.Grausten ? 0f : 0.35f;
            return CastleStone.Weight(corner ? -1f - inside : 0f, 0.1f, inside);
        }
    }
}
