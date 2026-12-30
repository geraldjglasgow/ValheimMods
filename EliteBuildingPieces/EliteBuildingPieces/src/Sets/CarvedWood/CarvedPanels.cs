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

        // The sills stop this much short of the panel's top and bottom, or they would lie in one plane with the ends of the posts
        // beside it. Between the posts a tongue goes all the way, so no light comes through between two panels.
        private const float Short = 0.0015f, Tongue = 1.2f;

        public static void Great(Shape s, Timber t)
        {
            Framing(s, t);
            if (t.Tier == Tier.Yggdrasil)
                Studs(s);
            if (!t.Round)
                s.Box(Frame.Identity, new Vector3(Tongue, 2f, Field * 0.5f), Plain.Under(t));
            float room = 1f - Sill;
            s.Box(Frame.Identity, new Vector3(room * 2f + 0.04f, room * 2f + 0.04f, Field), Plain.Under(t));
            Ribbon ribbon = new Ribbon { Swatch = Plain.Relief(t), Wide = 0.13f, Proud = 0.036f, Slope = 0.026f, Sunk = 0.012f, Ramp = 0.07f };
            Knot knot = Patterns.Great(room - 0.09f);
            foreach (float side in new[] { 0f, 180f })
                Interlace.Cut(s, knot, Ground.Face(Frame.Identity.TurnY(side).Move(0f, 0f, Field * -0.5f)), ribbon);
            s.Collider(Frame.Identity, new Vector3(2f, 2f, Joinery.FrameDeep), true);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top", x, 1f, 0f);
                s.Snap("bottom", x, -1f, 0f);
            }
        }

        // The dvergr's plates with a pyramid on them, over the frame's four joints on both sides.
        private static void Studs(Shape s)
        {
            const float plate = 0.15f, middle = 1f - Sill * 0.5f - 0.004f;
            for (int i = 0; i < 8; i++)
            {
                Frame at = Frame.Identity.TurnY(i / 4 * 180f).Move((i % 2 * 2 - 1) * middle, (i / 2 % 2 * 2 - 1) * middle, Joinery.FrameDeep * -0.5f);
                s.Box(at, new Vector3(plate, plate, 0.05f), Dvergr.Metal);
                s.Lathe(at.Move(0f, 0f, -0.024f).TurnX(-90f).TurnY(45f), new[] { new Vector2(0.06f, -0.005f), new Vector2(0f, 0.05f) }, Dvergr.Metal, 4);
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
                Joinery.Squared(s, Frame.Identity, Frame.At(0f, way * (middle - Short * 0.5f), 0f), new Vector3(2f - Joinery.Short * 2f, Sill - Short, Joinery.FrameDeep), Woodwork.Heavy(t), 0, Woodwork.Edge(t));
                Joinery.Squared(s, Frame.Identity, Frame.At(way * (middle - 0.002f), 0f, 0f), new Vector3(Sill, 2f - Sill * 2f + 0.02f, Joinery.FrameDeep - 0.02f), Woodwork.Heavy(t), 1, Woodwork.Edge(t));
            }
        }
    }
}