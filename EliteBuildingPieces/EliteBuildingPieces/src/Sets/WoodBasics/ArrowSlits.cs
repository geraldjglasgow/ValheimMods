using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// A wall of each wood with a slit to shoot through, 2 m by 2 m on the wood wall's place: two heavy posts a hand apart
    /// with a sill and a head let in between them, as high as the stone arrow slit's, so one archer's stand fits both.
    /// </summary>
    public static class ArrowSlits
    {
        private const float Half = 0.13f, Jamb = 0.18f, Low = -0.5f, High = 0.72f, Outer = Half + Jamb, Hidden = 0.004f;

        public static void Slit(Shape s, Timber t)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Stretch.Wall(s, t, Frame.Identity, side < 0f ? -1f : Outer - 0.03f, side < 0f ? 0.03f - Outer : 1f, -1f, 1f);
                Vector3 foot = new Vector3(side * (Half + Jamb * 0.5f), -1f + Hidden, 0f);
                Upright(s, t, foot, foot + new Vector3(0f, 2f - Hidden * 2f, 0f));
                s.Collider(Frame.At(side * (1f + Half) * 0.5f, 0f, 0f), new Vector3(1f - Half, 2f, Stretch.Solid(t)), true);
                s.Snap("top", side, 1f, 0f);
                s.Snap("bottom", side, -1f, 0f);
            }
            Between(s, t, -1f + Hidden, Low);
            Between(s, t, High, 1f - Hidden);
            Woodwork.Rail(s, t, Frame.Identity, -Outer - 0.05f, Outer + 0.05f, Low - 0.05f, 0f, 0.14f, Deep(t) + 0.1f, Beam(t));
            Woodwork.Rail(s, t, Frame.Identity, -Outer - 0.05f, Outer + 0.05f, High + 0.05f, 0f, 0.14f, Deep(t) + 0.06f, Beam(t));
        }

        private static Swatch Beam(Timber t) => t.Tier == Tier.Yggdrasil ? Dvergr.Metal : t.Round || t.Tier == Tier.Timberwood ? t.Board : t.Frame;

        // Core wood's posts are hewn: a log would leave the slit's sides round.
        private static void Upright(Shape s, Timber t, Vector3 foot, Vector3 head) =>
            Woodwork.Squared(s, t, foot, head, Jamb, Deep(t), t.Round ? t.Board : Woodwork.Heavy(t));

        // Log walls and stave walls are deeper than the others.
        private static float Deep(Timber t) => t.Round || t.Tier == Tier.Timberwood ? 0.6f : 0.4f;

        // Under the sill and over the head.
        private static void Between(Shape s, Timber t, float bottom, float top)
        {
            s.Box(Frame.At(0f, (bottom + top) * 0.5f, 0f), new Vector3(Half * 2f + 0.02f, top - bottom, t.Round ? 0.42f : 0.2f), t.Board, 1);
            s.Collider(Frame.At(0f, (bottom + top) * 0.5f, 0f), new Vector3(Half * 2f, top - bottom, Stretch.Solid(t)), true);
        }
    }
}
