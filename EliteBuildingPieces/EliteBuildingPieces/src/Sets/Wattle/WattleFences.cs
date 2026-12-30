using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Wattle
{
    /// <summary>
    /// The low wattle fence, 2 m on our level railings' snap points with sharpened stakes standing above the weave, and
    /// the gate to go in it: a hurdle on a wooden heel, 2 m wide with its foot 1 m under its pivot like the game's
    /// roundpole gate, whose Door it copies.
    /// </summary>
    internal static class WattleFences
    {
        private const float Depth = 0.07f;

        // The fence's weave, and how many rows of it.
        private const float Low = 0.08f;
        private const int Rows = 9;

        // The gate: its ground, its posts and where its leaf hangs.
        private const float Ground = -1f, PostAt = 0.9f, PostGirth = 0.088f, Hinge = 0.785f, Wide = Hinge * 2f;

        public static void Fence(Shape s)
        {
            float[] stakes = { -0.75f, -0.25f, 0.25f, 0.75f };
            Weave weave = new Weave(-1f, 1f, Depth, stakes);
            for (int row = 0; row < Rows; row++)
                weave.Rod(s, row, Low + (row + 0.5f) * Weave.Pitch, -1f, 1f, Ends.Both);
            foreach (float x in stakes)
                Sharpened(s, x, -0.02f, s.Vary(0.99f, 1.12f), 0.052f);
            weave.Stub(s, 1, 2, Low + 2.5f * Weave.Pitch);
            weave.Stub(s, 3, 6, Low + 6.5f * Weave.Pitch);
            s.Collider(Frame.At(0f, 0.5f, 0f), new Vector3(2f, 1f, 0.2f), true);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top", x, 1f, 0f);
                s.Snap("bottom", x, 0f, 0f);
            }
        }

        public static void Gate(Shape s)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                float head = side > 0f ? 0.17f : 0.1f;
                Sharpened(s, side * PostAt, Ground - 0.02f, head, PostGirth);
                s.Collider(Frame.At(side * PostAt, (Ground + head) * 0.5f - 0.01f, 0f), new Vector3(0.2f, head - Ground + 0.02f, 0.2f), true);
                s.Snap("bottom", side, Ground, 0f);
                s.Snap("top", side, 0f, 0f);
            }
            Leaf(s.Node(Swing.Right, Frame.At(Hinge, 0f, 0f)));
        }

        // In the heel's frame: the leaf hangs toward -x.
        private static void Leaf(Shape s)
        {
            float[] stakes = { -Wide + 0.4f, -Wide * 0.5f, -0.4f };
            Weave weave = new Weave(-Wide, 0f, 0.052f, stakes);
            for (int row = 0; row < Rows; row++)
                weave.Rod(s, row, Ground + Low + (row + 0.5f) * Weave.Pitch, -Wide + 0.04f, -0.04f, Ends.Both);
            foreach (float x in stakes)
                Sharpened(s, x, Ground + 0.06f, s.Vary(-0.07f, 0f), 0.038f);
            Sharpened(s, -0.06f, Ground + 0.05f, 0.02f, 0.056f);
            Sharpened(s, -Wide + 0.05f, Ground + 0.05f, -0.02f, 0.05f);
            Vector3 foot = new Vector3(-0.08f, Ground + 0.14f, -0.098f), head = new Vector3(-Wide + 0.08f, -0.17f, -0.098f);
            Wicker.Rod(s, new[] { foot, head }, _ => 0.038f, 5, Ends.Both);
            s.Collider(Frame.At(-Wide * 0.5f, -0.5f, 0f), new Vector3(Wide, 0.94f, 0.14f), true);
        }

        // A stake cut to a point, pale where the axe went.
        private static void Sharpened(Shape s, float x, float foot, float head, float girth)
        {
            float neck = head - girth * 2.4f;
            Vector3 shoulder = new Vector3(x + s.Vary(-0.012f, 0.012f), neck, 0f);
            Wicker.Rod(s, new[] { new Vector3(x, foot, 0f), shoulder }, _ => girth, 6, new Ends { CapStart = true });
            Wicker.Point(s, shoulder, new Vector3(shoulder.x + s.Vary(-0.015f, 0.015f), head, 0f), girth, 6);
        }
    }
}
