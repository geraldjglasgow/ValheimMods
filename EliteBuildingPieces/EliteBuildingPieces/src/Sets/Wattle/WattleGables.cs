using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Rounds;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Wattle
{
    /// <summary>
    /// The wattle gables for the two lower roof slopes, on the game's wood gables' pivots and snap points: the weave
    /// under a pole that follows the slope, sawn upright at both ends so it runs on up a longer roof. The right-hand ones
    /// rise to the right, as the game's; the left-hand ones are their mirror images.
    /// </summary>
    internal static class WattleGables
    {
        // How far the pole stands out above the slope, and how far under it the collider along it reaches.
        private const float Above = 0.07f, Below = 0.24f;

        private static readonly float[] Stakes = { -0.75f, -0.25f, 0.25f, 0.75f };

        public static void Right26(Shape s) => Gable(s, 1f);

        public static void Left26(Shape s) => OtherHand.Of(s, Right26);

        public static void Right45(Shape s) => Gable(s, 2f);

        public static void Left45(Shape s) => OtherHand.Of(s, Right45);

        private static void Gable(Shape s, float rise)
        {
            Weave weave = new Weave(-1f, 1f, WattleWalls.Depth, Stakes);
            Rows(s, weave, rise);
            foreach (float x in Stakes)
            {
                if (Height(x, rise) > 0.1f)
                    Weave.Stake(s, x, 0f, Height(x, rise) - 0.02f, WattleWalls.Post);
            }
            Pole(s, rise);
            for (int row = 0; row * Weave.Pitch < rise - 0.08f; row++)
                Weave.Shadow(s, row * Weave.Pitch * 2f / rise - 1f, 1f, row * Weave.Pitch, 0f, rise);
            Columns(s, rise);
            Slope(s, rise);
            s.Snap("top", 1f, rise, 0f);
            s.Snap("bottom", -1f, 0f, 0f);
            s.Snap("bottom", 1f, 0f, 0f);
        }

        private static float Height(float x, float rise) => (x + 1f) * rise * 0.5f;

        // Each row starts inside the pole and runs to the high end.
        private static void Rows(Shape s, Weave weave, float rise)
        {
            for (int row = 0; (row + 0.5f) * Weave.Pitch < rise - 0.12f; row++)
            {
                float y = (row + 0.5f) * Weave.Pitch;
                // Short of the side, or these ends would lie in one plane with the pole's and the wall's under them.
                weave.Rod(s, row, y, y * 2f / rise - 1f, 0.995f, new Ends { CapEnd = true });
            }
            for (int i = 0; i < 2 * (int)rise + 1; i++)
            {
                int row = 1 + i * 3;
                int stake = 3 - i % 2;
                if (row * Weave.Pitch < Height(Stakes[stake], rise) - 0.2f)
                    weave.Stub(s, stake, row, (row + 0.5f) * Weave.Pitch);
            }
        }

        // Its low end a little inside the piece: flush, it would lie in one plane with the ends of the wall's rods under it.
        private static void Pole(Shape s, float rise) =>
            Wicker.Rod(s, new[] { new Vector3(-1f, 0f, 0f), new Vector3(1f, rise, 0f) }, _ => Above, 6,
                new Ends { CapStart = true, CapEnd = true, StartX = -0.996f, EndX = 1f });

        // Out of the slope, square to it.
        private static Vector3 Up(float rise) => new Vector3(-rise, 2f, 0f).normalized;

        // The box along the slope, shorter by what its corner would stand out past the high end.
        private static void Slope(Shape s, float rise)
        {
            Vector3 up = Up(rise), along = new Vector3(up.y, -up.x, 0f);
            float length = Mathf.Sqrt(4f + rise * rise) - Below * rise * 0.5f;
            Vector3 at = new Vector3(-1f, 0f, 0f) + along * (length * 0.5f) + up * ((Above - Below) * 0.5f);
            s.Collider(new Frame(at, up * -1f, along, new Vector3(0f, 0f, 1f)), new Vector3(Above + Below, length, WattleWalls.Thick));
        }

        // Boxes under the slope, each as high as the pole is at its low side, and a narrow one at the high end.
        private static void Columns(Shape s, float rise)
        {
            const float post = 0.14f;
            int count = Mathf.CeilToInt(rise * Up(rise).y / (Above + Below));
            for (int i = 1; i < count; i++)
                Column(s, rise, 2f * i / count, 2f / count);
            Column(s, rise, 2f - post, post);
        }

        private static void Column(Shape s, float rise, float left, float wide)
        {
            float high = left * rise * 0.5f + Above / Up(rise).y;
            s.Collider(Frame.At(left + wide * 0.5f - 1f, high * 0.5f, 0f), new Vector3(wide, high, WattleWalls.Thick));
        }
    }
}
