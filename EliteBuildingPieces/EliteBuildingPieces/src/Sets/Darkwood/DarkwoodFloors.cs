using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Darkwood
{
    /// <summary>
    /// The darkwood floors: brown boards on a tarred joist, at the wood floors' height and with their snap points and
    /// colliders (which rain gets past, as past the game's). Seen from below the joists make a beamed ceiling.
    /// </summary>
    public static class DarkwoodFloors
    {
        private const float Top = 0.081f, Thick = 0.1f;

        /// <summary>2 m by 2 m, its middle at the origin.</summary>
        public static void Floor(Shape s, Timber t) => Square(s, t, 1f, 0.34f);

        /// <summary>1 m by 1 m, its middle at the origin.</summary>
        public static void Small(Shape s, Timber t) => Square(s, t, 0.5f, 0.24f);

        private static void Square(Shape s, Timber t, float half, float joist)
        {
            int count = Mathf.RoundToInt(half * 4f);
            float wide = half * 2f / count;
            for (int i = 0; i < count; i++)
            {
                // Lying down: the boards' own y along the piece's z.
                Frame at = Frame.At(-half + wide * (i + 0.5f), Top - Thick * 0.5f - s.Vary(0f, 0.007f), 0f).TurnX(90f);
                Joinery.Board(s, Frame.Identity, at, new Vector3(wide, half * 2f, Thick), t.Board);
            }
            const float deep = 0.14f;
            Joinery.Framed(s, t, Frame.Identity, Frame.At(0f, Top - Thick - deep * 0.5f + 0.02f, 0f), new Vector3(half * 2f, deep, joist), 0);
            s.Collider(Frame.At(0f, 0.032f, 0f), new Vector3(half * 2f, 0.13f, half * 2f), true);
            foreach (float z in new[] { -half, half })
            {
                s.Snap("corner", half, 0f, z);
                s.Snap("corner", -half, 0f, z);
            }
        }
    }
}
