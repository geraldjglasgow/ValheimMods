using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// Floors of finewood and Yggdrasil wood at the wood floors' height, on their snap points and colliders: finewood's even
    /// boards with oak keys let in across them and pegged, or the dvergr's thick timbers with a dark strap over each end.
    /// </summary>
    public static class WoodFloors
    {
        private const float Top = 0.081f, Thick = 0.1f, Proud = 0.006f;

        /// <summary>2 m by 2 m, its middle at the origin.</summary>
        public static void Large(Shape s, Timber t) => Floor(s, t, 1f, new[] { -0.62f, 0.62f });

        /// <summary>1 m by 1 m, its middle at the origin.</summary>
        public static void Small(Shape s, Timber t) => Floor(s, t, 0.5f, new[] { 0f });

        // The boards run along z; the keys or straps lie across them at these z, a joist under each.
        private static void Floor(Shape s, Timber t, float half, float[] across)
        {
            bool dvergr = t.Tier == Tier.Yggdrasil;
            int count = Mathf.RoundToInt(half * (dvergr ? 5f : 7f));
            float wide = half * 2f / count;
            for (int i = 0; i < count; i++)
            {
                Frame at = Frame.At(-half + wide * (i + 0.5f), Top - Thick * 0.5f - s.Vary(0f, 0.005f), 0f).TurnX(90f);
                Joinery.Board(s, Frame.Identity, at, new Vector3(wide, half * 2f, Thick), t.Board);
            }
            foreach (float z in across)
            {
                Across(s, t, half, z, dvergr, count);
                s.Box(Frame.At(0f, Top - Thick - 0.055f, z), new Vector3(half * 2f - Joinery.Short, 0.13f, dvergr ? 0.34f : 0.22f), dvergr ? t.Board : t.Frame, 0, 0.02f);
            }
            s.Collider(Frame.At(0f, 0.032f, 0f), new Vector3(half * 2f, 0.13f, half * 2f), true);
            foreach (float z in new[] { -half, half })
            {
                s.Snap("corner", half, 0f, z);
                s.Snap("corner", -half, 0f, z);
            }
        }

        // Let into the boards: only its top shows, a hair proud of them.
        private static void Across(Shape s, Timber t, float half, float z, bool dvergr, int boards)
        {
            float deep = dvergr ? 0.15f : 0.12f;
            s.Box(Frame.At(0f, Top + Proud - 0.02f, z), new Vector3(half * 2f, 0.04f, deep), dvergr ? Dvergr.Metal : t.Frame, 0);
            for (int i = 0; i < boards; i++)
            {
                float x = half * 2f * (i + 0.5f) / boards - half;
                if (dvergr)
                    s.Lathe(Frame.At(x, Top + Proud, z), new[] { new Vector2(0.04f, -0.002f), new Vector2(0f, 0.014f) }, Dvergr.Metal, 4);
                else
                    s.Box(Frame.At(x, Top + Proud, z), new Vector3(0.04f, 0.012f, 0.04f), t.Board, 0);
            }
        }
    }
}
