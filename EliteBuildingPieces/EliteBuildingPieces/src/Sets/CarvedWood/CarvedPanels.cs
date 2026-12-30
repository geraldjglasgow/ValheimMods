using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood.Carving;
using EliteBuildingPieces.Sets.WoodBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood
{
    /// <summary>
    /// A wall panel 2 m by 2 m on the wood wall's frame: a sunk field between four timbers (logs in core wood), the great knot cut
    /// into it on both sides.
    /// </summary>
    public static class CarvedPanels
    {
        private const float Sill = 0.17f, Field = 0.16f;

        public static void Great(Shape s, Timber t)
        {
            Framing(s, t);
            float room = 1f - Sill;
            s.Box(Frame.Identity, new Vector3(room * 2f + 0.04f, room * 2f + 0.04f, Field), Plain.Under(t));
            Ribbon ribbon = new Ribbon { Swatch = Plain.Relief(t), Wide = 0.115f, Proud = 0.034f, Slope = 0.024f, Sunk = 0.012f, Ramp = 0.07f };
            Knot knot = Patterns.Great(room - 0.085f);
            foreach (float side in new[] { 0f, 180f })
                Interlace.Cut(s, knot, Ground.Face(Frame.Identity.TurnY(side).Move(0f, 0f, Field * -0.5f)), ribbon);
            s.Collider(Frame.Identity, new Vector3(2f, 2f, Joinery.FrameDeep), true);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top", x, 1f, 0f);
                s.Snap("bottom", x, -1f, 0f);
            }
        }

        // The sills run through, the stiles stand between them.
        private static void Framing(Shape s, Timber t)
        {
            float middle = 1f - Sill * 0.5f;
            foreach (float way in new[] { 1f, -1f })
            {
                if (t.Round)
                {
                    Plain.Log(s, t, Frame.At(0f, way * middle, 0f).TurnZ(90f), 2f - Joinery.Short * 2f, Sill * 0.62f);
                    Plain.Log(s, t, Frame.At(way * middle, 0f, 0f), 2f - Sill * 2f, Sill * 0.6f);
                    continue;
                }
                Joinery.Squared(s, Frame.Identity, Frame.At(0f, way * middle, 0f), new Vector3(2f - Joinery.Short * 2f, Sill, Joinery.FrameDeep), Woodwork.Heavy(t), 0, Woodwork.Edge(t));
                Joinery.Squared(s, Frame.Identity, Frame.At(way * (middle - 0.002f), 0f, 0f), new Vector3(Sill, 2f - Sill * 2f + 0.02f, Joinery.FrameDeep - 0.02f), Woodwork.Heavy(t), 1, Woodwork.Edge(t));
            }
        }
    }
}