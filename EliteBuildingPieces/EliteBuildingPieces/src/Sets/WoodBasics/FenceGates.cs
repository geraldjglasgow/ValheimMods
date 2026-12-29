using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.LogHouse;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// The gate to go between two railings, 2 m wide and as high as they are, its foot 1 m under its pivot like the game's
    /// roundpole gate, whose Door it copies: one leaf (<see cref="Swing.Right"/>) that turns on a wooden heel at the
    /// right post, so it needs no iron.
    /// </summary>
    public static class FenceGates
    {
        private const float Ground = -1f, Post = 0.2f, Hinge = 1f - Post - 0.015f, Wide = Hinge * 2f;
        private const float Bottom = Ground + 0.1f, Top = -0.04f, Stile = 0.13f, Thick = 0.1f;

        public static void Gate(Shape s, Timber t)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 foot = new Vector3(side * (1f - Post * 0.5f), Ground - 0.02f, 0f);
                float high = side > 0f ? 1.5f : 1.42f;
                if (t.Round)
                    Logs.Between(s, foot, foot + new Vector3(0f, high, 0f), 0.38f);
                else
                    // Its band over the leaf, which turns close by the post.
                    Railings.Newel(s, t, foot, Post, high, 1.12f);
                s.Collider(Frame.At(foot.x, Ground + high * 0.5f - 0.02f, 0f), new Vector3(Post, high, Post), true);
                s.Snap("bottom", side, Ground, 0f);
                s.Snap("top", side, 0f, 0f);
            }
            Leaf(s.Node(Swing.Right, Frame.At(Hinge, 0f, 0f)), t);
        }

        // In the heel's frame: the leaf hangs toward -x.
        private static void Leaf(Shape s, Timber t)
        {
            if (t.Round)
                Poles(s);
            else
                Framed(s, t);
            s.Collider(Frame.At(-Wide * 0.5f, (Bottom + Top) * 0.5f, 0f), new Vector3(Wide, Top - Bottom, Thick), true);
        }

        // Log rails between a heel and a head, and one on the slant.
        private static void Poles(Shape s)
        {
            foreach (float x in new[] { -0.07f, -Wide + 0.07f })
                Logs.Between(s, new Vector3(x, Bottom, 0f), new Vector3(x, Top, 0f), 0.24f);
            foreach (float y in new[] { Bottom + 0.14f, (Bottom + Top) * 0.5f, Top - 0.14f })
                Logs.Lay(s, Frame.At(0f, y, 0f), -Wide + 0.07f, -0.07f, 0.2f, 0f);
            Logs.Between(s, new Vector3(-0.14f, Bottom + 0.16f, -0.075f), new Vector3(-Wide + 0.14f, Top - 0.16f, -0.075f), 0.17f);
        }

        private static void Framed(Shape s, Timber t)
        {
            Swatch frame = t.Tier == Tier.Darkwood || t.Tier == Tier.Timberwood ? t.Board : t.Frame, fill = t.Tier == Tier.Darkwood ? t.Frame : t.Board;
            foreach (float x in new[] { -Stile * 0.5f, -Wide + Stile * 0.5f })
                s.Box(Frame.At(x, (Bottom + Top) * 0.5f, 0f), new Vector3(Stile, Top - Bottom, Thick), frame, 1, 0.018f);
            foreach (float y in new[] { Bottom + 0.09f, Top - 0.09f })
                s.Box(Frame.At(-Wide * 0.5f, y, 0f), new Vector3(Wide - Stile * 2f + 0.02f, 0.13f, Thick - 0.014f), frame, 0, 0.018f);
            float low = Bottom + 0.14f, high = Top - 0.14f, left = -Wide + Stile, right = -Stile;
            if (t.Tier == Tier.Finewood)
                Pickets(s, fill, left, right, low, high, 7, 0.085f, 0.07f);
            else
                Pickets(s, fill, left, right, low, high, 6, 0f, 0.055f);
            Brace(s, t, frame, new Vector3(right, low, 0f), new Vector3(left, high, 0f));
        }

        // Upright boards between the rails, side by side unless a width is given.
        private static void Pickets(Shape s, Swatch swatch, float left, float right, float low, float high, int count, float wide, float deep)
        {
            float step = (right - left) / count;
            for (int i = 0; i < count; i++)
            {
                float x = left + step * (i + 0.5f);
                s.Beam(new Vector3(x, low, 0f), new Vector3(x, high, 0f), wide > 0f ? wide : step, deep, swatch, 0.012f);
            }
        }

        // From the heel's foot up to the head: it keeps the leaf from sagging. In ashwood it is crossed, as on its walls.
        private static void Brace(Shape s, Timber t, Swatch swatch, Vector3 foot, Vector3 head)
        {
            Vector3 before = new Vector3(0f, 0f, -0.035f);
            s.Beam(foot + before, head + before, 0.11f, 0.055f, swatch, 0.014f);
            if (t.Tier == Tier.Ashwood)
                s.Beam(new Vector3(foot.x, head.y, 0f) + before, new Vector3(head.x, foot.y, 0f) + before, 0.11f, 0.049f, swatch, 0.014f);
        }
    }
}
