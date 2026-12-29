using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Furnishing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// The dvergr's copper wall and pole lanterns in the other metals, on their pivots and in their sizes: an arm that holds a
    /// lantern out toward -x. The lantern is an open cage with a cup of oil in it, so the colour of what burns shows.
    /// <see cref="WallFlame"/> and <see cref="PoleFlame"/> say where the flame stands.
    /// </summary>
    public static class LanternShapes
    {
        private const float Out = -0.96f, Hook = 0.3f, Half = 0.15f, High = 0.34f;

        // The cage's floor below the hook the lantern hangs on.
        private const float Drop = 1.12f, Arm = 0.055f;

        public static readonly Vector3 WallFlame = new Vector3(Out, Hook - Drop + 0.15f, 0f);
        public static readonly Vector3 PoleFlame = WallFlame + new Vector3(0f, PoleHook - Hook, 0f);
        private const float PoleHook = 0.4f, PoleX = -0.2f, Ground = -3f;

        /// <summary>The wall is at x 0.</summary>
        public static void OnWall(Shape s, Metal m)
        {
            s.Box(Frame.At(-0.03f, 0.06f, 0f), new Vector3(0.06f, 0.72f, 0.3f), m.Swatch, 1, 0.014f);
            foreach (float y in new[] { 0.35f, -0.23f })
                Smith.Boss(s, m, Frame.At(-0.058f, y, 0f).TurnZ(90f), 0.036f);
            Reach(s, m, 0f, Hook, -0.05f);
            Lantern(s, m, Hook);
            s.Collider(Frame.At(-0.03f, 0.06f, 0f), new Vector3(0.06f, 0.72f, 0.3f), true);
            s.Collider(Frame.At(-0.52f, Hook, 0f), new Vector3(1f, 0.08f, 0.08f), true);
            s.Snap("attach", 0f, 0.31f, 0f);
        }

        public static void OnPole(Shape s, Metal m)
        {
            const float top = 0.52f;
            s.Box(Frame.At(PoleX, Ground + 0.045f, 0f), new Vector3(0.52f, 0.09f, 0.5f), m.Swatch, 0, 0.012f);
            s.Box(Frame.At(PoleX, Ground + 0.12f, 0f), new Vector3(0.32f, 0.08f, 0.3f), m.Swatch, 0, 0.012f);
            Shaft.Pole(s, m, new Vector3(PoleX, Ground + 0.1f, 0f), new Vector3(PoleX, top, 0f), 0.085f, 0.14f);
            Shaft.Knot(s, m, Frame.At(PoleX, Ground + 0.34f, 0f), 0.085f, 0.09f);
            Smith.Tip(s, m, Frame.At(PoleX, top, 0f), 0.07f);
            Reach(s, m, PoleX, PoleHook, PoleHook - 0.36f);
            Lantern(s, m, PoleHook);
            s.Collider(Frame.At(PoleX, (Ground + top) * 0.5f, 0f), new Vector3(0.1f, top - Ground, 0.1f), true);
            s.Collider(Frame.At(PoleX, Ground + 0.07f, 0f), new Vector3(0.52f, 0.14f, 0.5f), true);
            s.Collider(Frame.At((PoleX + Out) * 0.5f, PoleHook, 0f), new Vector3(PoleX - Out + 0.1f, 0.08f, 0.08f), true);
        }

        // The arm from its root out to the hook, and the strut under it, whose foot is at this height.
        private static void Reach(Shape s, Metal m, float root, float y, float strut)
        {
            Vector3 up = new Vector3(0f, 1f, 0f);
            s.Beam(new Vector3(root, y, 0f), new Vector3(Out - 0.06f, y, 0f), Arm, Arm, m.Swatch, 0f, up);
            Smith.Tip(s, m, Frame.At(Out - 0.058f, y, 0f).TurnZ(90f), Arm * 0.8f);
            Vector3 foot = new Vector3(root - 0.03f, strut, 0f), head = new Vector3(root - 0.4f, y - 0.01f, 0f);
            if (m == Metal.Bloodgold)
                Scroll(s, m, foot, head);
            else
                Smith.Bar(s, m, foot, head, 0.04f);
        }

        // The strut as a curl that sags under the arm.
        private static void Scroll(Shape s, Metal m, Vector3 foot, Vector3 head)
        {
            Vector3 sag = new Vector3(foot.x - 0.02f, head.y - 0.06f, 0f);
            Vector3[] path = new Vector3[7];
            for (int i = 0; i < path.Length; i++)
            {
                float t = i / (path.Length - 1f);
                path[i] = Vector3.Lerp(Vector3.Lerp(foot, sag, t), Vector3.Lerp(sag, head, t), t);
            }
            s.Sweep(path, _ => 0.022f, m.Swatch, 6);
            Smith.Boss(s, m, Smith.Facing(path[3].x, path[3].y, -0.018f, -1f), 0.024f);
            Smith.Boss(s, m, Smith.Facing(path[3].x, path[3].y, 0.018f, 1f), 0.024f);
        }

        private static void Lantern(Shape s, Metal m, float hook)
        {
            float floor = hook - Drop, roof = floor + High;
            Swatch sheet = Smith.Sheet(m);
            ChandelierParts.Chain(s, new Vector3(Out, hook + 0.03f, 0f), new Vector3(Out, roof + 0.23f, 0f), sheet);
            s.Box(Frame.At(Out, floor, 0f), new Vector3(Half * 2.35f, 0.045f, Half * 2.35f), m.Swatch, 0, 0.008f);
            s.Box(Frame.At(Out, roof, 0f), new Vector3(Half * 2.35f, 0.04f, Half * 2.35f), m.Swatch, 0, 0.008f);
            s.Lathe(Frame.At(Out, roof, 0f).TurnY(45f), new[] { new Vector2(Half * 1.62f, 0.018f), new Vector2(Half * 0.62f, 0.15f), new Vector2(Half * 0.5f, 0.2f), new Vector2(0f, 0.25f) }, sheet, 4);
            Smith.Tip(s, m, Frame.At(Out, floor - 0.02f, 0f).TurnX(180f), 0.05f);
            for (int i = 0; i < 4; i++)
                Side(s, m, Frame.At(Out, floor, 0f).TurnY(i * 90f));
            Vector2[] cup = { new Vector2(0.03f, 0.02f), new Vector2(0.07f, 0.075f), new Vector2(0.055f, 0.075f), new Vector2(0f, 0.055f) };
            s.Lathe(Frame.At(Out, floor, 0f), cup, sheet, 8);
            s.Collider(Frame.At(Out, floor + High * 0.5f + 0.04f, 0f), new Vector3(0.34f, High + 0.18f, 0.34f), true);
        }

        // One corner post and the bar in the middle of one side.
        private static void Side(Shape s, Metal m, Frame at)
        {
            s.Box(at.Move(-Half, High * 0.5f, -Half), new Vector3(0.036f, High, 0.036f), m.Swatch);
            Smith.Bar(s, m, at.Point(new Vector3(0f, 0.02f, -Half)), at.Point(new Vector3(0f, High - 0.01f, -Half)), 0.022f);
        }
    }
}