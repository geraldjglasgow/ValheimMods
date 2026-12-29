using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Darkwood
{
    /// <summary>
    /// The darkwood window: a tarred frame that fills the wood shutter's 1 m by 1 m place (its pivot in the middle of the
    /// right edge, its four snap points), and two boarded shutters that open together, from either side, as its one does.
    /// </summary>
    public static class DarkwoodWindow
    {
        private const float Jamb = 0.11f, Deep = 0.3f, Opening = 1f - Jamb * 2f;

        public static void Window(Shape s)
        {
            foreach (float x in new[] { -Jamb * 0.5f, -1f + Jamb * 0.5f })
                Side(s, Frame.At(x, 0f, 0f), new Vector3(Jamb, 1f, Deep), 1);
            // Let into the uprights, a hair short of their ends.
            const float high = Jamb - DarkwoodTimber.Short;
            foreach (float y in new[] { (Opening + high) * 0.5f, (Opening + high) * -0.5f })
                Side(s, Frame.At(-0.5f, y, 0f), new Vector3(Opening + 0.1f, high, Deep - 0.02f), 0);
            Shutter(s.Node(DarkwoodSwing.Right, Frame.At(-Jamb, 0f, 0f)), -1f);
            Shutter(s.Node(DarkwoodSwing.Left, Frame.At(-1f + Jamb, 0f, 0f)), 1f);
            foreach (float x in new[] { 0f, -1f })
            {
                s.Snap("top", x, 0.5f, 0f);
                s.Snap("bottom", x, -0.5f, 0f);
            }
        }

        private static void Side(Shape s, Frame at, Vector3 size, int grain)
        {
            DarkwoodTimber.Tarred(s, Frame.Identity, at, size, grain);
            s.Collider(at, size, true);
        }

        // In the hinge's frame: the shutter hangs this way along x.
        private static void Shutter(Shape s, float way)
        {
            const float wide = Opening * 0.5f, high = Opening, thick = 0.07f;
            for (int i = 0; i < 2; i++)
            {
                Frame at = Frame.At(way * wide * (i + 0.5f) * 0.5f, 0f, s.Vary(-0.004f, 0.004f));
                DarkwoodTimber.Board(s, Frame.Identity, at, new Vector3(wide * 0.5f, high, thick), Swatches.TimberBoard);
            }
            foreach (float y in new[] { 0.24f, -0.24f })
                s.Box(Frame.At(way * wide * 0.5f, y, 0f), new Vector3(wide - 0.03f, 0.12f, thick + 0.05f), Swatches.DarkTimber, 0, 0.018f);
            s.Collider(Frame.At(way * wide * 0.5f, 0f, 0f), new Vector3(wide, high, thick + 0.04f), true);
        }
    }
}
