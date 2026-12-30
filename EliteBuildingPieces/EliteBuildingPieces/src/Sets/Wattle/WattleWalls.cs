using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Wattle
{
    /// <summary>
    /// The wattle walls on the game's wood walls' pivots, snap points and colliders: the large and half wall round
    /// their middle, the 1 m one on its foot, and one with a window framed in sticks.
    /// </summary>
    internal static class WattleWalls
    {
        public const float Depth = 0.058f, Post = 0.048f, Thick = 0.3f;

        // The window's frame stakes, its sill and its head.
        private const float Jamb = 0.36f, Sill = -0.1f, Head = 0.56f;

        private static readonly float[] Stakes = { -0.75f, -0.25f, 0.25f, 0.75f };
        private static readonly float[] Few = { -0.25f, 0.25f };

        public static void Large(Shape s) => Wall(s, 1f, -1f, 1f, Stakes, 8);

        public static void Half(Shape s) => Wall(s, 1f, -0.5f, 0.5f, Stakes, 4);

        public static void Quarter(Shape s) => Wall(s, 0.5f, 0f, 1f, Few, 2);

        public static void Window(Shape s)
        {
            float[] stakes = { -0.75f, -Jamb, Jamb, 0.75f };
            Weave weave = new Weave(-1f, 1f, Depth, stakes);
            Pierced(s, weave);
            foreach (float x in stakes)
                Weave.Stake(s, x, -1f, 1f, Mathf.Abs(x) < 0.5f ? 0.062f : Post);
            Framing(s);
            Backing(s);
            Sides(s);
            Corners(s, 1f, -1f, 1f);
        }

        private static void Wall(Shape s, float half, float foot, float top, float[] stakes, int stubs)
        {
            Weave weave = new Weave(-half, half, Depth, stakes);
            int rows = Mathf.RoundToInt((top - foot) * Weave.PerMetre);
            for (int row = 0; row < rows; row++)
                weave.Rod(s, row, foot + (row + 0.5f) * Weave.Pitch, -half, half, Ends.Both);
            foreach (float x in stakes)
                Weave.Stake(s, x, foot, top, Post);
            Stubs(s, weave, foot, rows, stakes.Length, stubs);
            for (int row = 0; row <= rows; row++)
                Weave.Shadow(s, -half, half, foot + row * Weave.Pitch, foot, top);
            s.Collider(Frame.At(0f, (foot + top) * 0.5f, 0f), new Vector3(half * 2f, top - foot, Thick));
            Corners(s, half, foot, top);
        }

        // Spread up the wall, a stake apiece in turn.
        private static void Stubs(Shape s, Weave weave, float foot, int rows, int stakes, int count)
        {
            for (int i = 0; i < count; i++)
            {
                int row = Mathf.Min(rows - 2, 1 + (int)((i + s.Vary(0f, 1f)) * (rows - 2) / count));
                weave.Stub(s, (i * 3 + 1) % stakes, row, foot + (row + 0.5f) * Weave.Pitch);
            }
        }

        // Rows beside the opening end just past its frame stakes.
        private static void Pierced(Shape s, Weave weave)
        {
            for (int row = 0; row < 2 * Weave.PerMetre; row++)
            {
                float y = -1f + (row + 0.5f) * Weave.Pitch;
                if (y < Sill - 0.03f || y > Head + 0.03f)
                    weave.Rod(s, row, y, -1f, 1f, Ends.Both);
                else
                {
                    // Their inner ends are buried in the frame stakes.
                    weave.Rod(s, row, y, -1f, -Jamb, new Ends { CapStart = true });
                    weave.Rod(s, row, y, Jamb, 1f, new Ends { CapEnd = true });
                }
            }
            foreach (int row in new[] { 3, 20 })
                weave.Stub(s, row % 2 * 3, row, -1f + (row + 0.5f) * Weave.Pitch);
        }

        // A stick along the sill and the head on each face, over the weave's cut edge.
        private static void Framing(Shape s)
        {
            foreach (float y in new[] { Sill, Head })
            {
                foreach (float z in new[] { -0.072f, 0.072f })
                {
                    float out_ = Jamb + s.Vary(0.11f, 0.17f), sag = s.Vary(-0.012f, 0.012f);
                    Wicker.Rod(s, new[] { new Vector3(-out_, y, z), new Vector3(0f, y + sag, z), new Vector3(out_, y, z) }, _ => 0.056f, 4, Ends.Both);
                }
            }
        }

        private static void Backing(Shape s)
        {
            for (int row = 0; row <= 2 * Weave.PerMetre; row++)
            {
                float y = -1f + row * Weave.Pitch;
                if (y < Sill || y > Head)
                    Weave.Shadow(s, -1f, 1f, y, -1f, 1f);
                else
                {
                    Weave.Shadow(s, -1f, -Jamb, y, -1f, 1f);
                    Weave.Shadow(s, Jamb, 1f, y, -1f, 1f);
                }
            }
        }

        // The wood wall's collider round the opening.
        private static void Sides(Shape s)
        {
            float open = Jamb - 0.06f;
            s.Collider(Frame.At(0f, (Sill - 1f) * 0.5f, 0f), new Vector3(2f, Sill + 1f, Thick));
            s.Collider(Frame.At(0f, (Head + 1f) * 0.5f, 0f), new Vector3(2f, 1f - Head, Thick));
            foreach (float x in new[] { -1f, 1f })
                s.Collider(Frame.At(x * (1f + open) * 0.5f, (Sill + Head) * 0.5f, 0f), new Vector3(1f - open, Head - Sill, Thick));
        }

        private static void Corners(Shape s, float half, float foot, float top)
        {
            s.Snap("top", half, top, 0f);
            s.Snap("top", -half, top, 0f);
            s.Snap("bottom", half, foot, 0f);
            s.Snap("bottom", -half, foot, 0f);
        }
    }
}
