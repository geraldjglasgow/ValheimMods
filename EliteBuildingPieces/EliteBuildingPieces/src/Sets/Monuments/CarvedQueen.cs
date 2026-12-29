using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Monuments
{
    /// <summary>
    /// The Seeker Queen's head, built by hand because the game keeps every seeker mesh unreadable: a low broad skull
    /// between swollen lobes, mandibles, feelers, a ruff of plates, and her two great claws raised and bent inward.
    /// </summary>
    public static class CarvedQueen
    {
        public static void Head(Shape s)
        {
            Sculpt.Lump(s, Frame.At(0f, 1.5f, -0.12f).TurnX(12f), new Vector3(0.31f, 0.22f, 0.36f), Rock.BlackMarbleRound, 12);
            Sculpt.Lump(s, Frame.At(0f, 1.36f, -0.36f).TurnX(20f), new Vector3(0.21f, 0.14f, 0.2f), Rock.BlackMarbleRound);
            foreach (float side in new[] { -1f, 1f })
                Half(s, side);
            for (int i = 0; i < 5; i++)
                Sculpt.Plate(s, Frame.At((i - 2) * 0.17f, 1.3f - Mathf.Abs(i - 2) * 0.02f, -0.2f + (i - 2) * (i - 2) * 0.035f).TurnY((i - 2) * -14f).TurnX(14f), 0.2f, 0.36f, 0.05f, Rock.BlackMarble);
            for (int i = 0; i < 4; i++)
                Sculpt.Plate(s, Frame.At((i - 1.5f) * 0.18f, 1.36f, -0.25f + (i - 1.5f) * (i - 1.5f) * 0.035f).TurnY((i - 1.5f) * -14f).TurnX(24f), 0.2f, 0.26f, 0.05f, Rock.BlackMarble);
        }

        private static void Half(Shape s, float side)
        {
            Vector3 At(float x, float y, float z) => new Vector3(side * x, y, z);
            // The brow over the eyes, the eyes, and the lobe beside the head.
            Sculpt.Lump(s, new Frame(At(0.15f, 1.6f, -0.32f), Vector3.right, Vector3.up, Vector3.forward).TurnZ(side * 24f).TurnX(24f), new Vector3(0.17f, 0.055f, 0.16f), Rock.BlackMarbleRound, 8);
            Sculpt.Lump(s, Frame.At(At(0.17f, 1.5f, -0.41f)), new Vector3(0.06f, 0.055f, 0.05f), Rock.Pigment, 8);
            Sculpt.Lump(s, Frame.At(At(0.43f, 1.33f, 0.02f)).TurnZ(side * 28f), new Vector3(0.17f, 0.27f, 0.2f), Rock.BlackMarbleRound);
            // Mandibles closing under the mouth.
            Sculpt.Horn(s, 0.055f, Rock.BlackMarbleRound, 0, 6, At(0.15f, 1.38f, -0.42f), At(0.24f, 1.27f, -0.56f), At(0.19f, 1.13f, -0.64f), At(0.05f, 1.07f, -0.62f));
            Sculpt.Horn(s, 0.026f, Rock.BlackMarbleRound, 0, 5, At(0.1f, 1.62f, -0.24f), At(0.13f, 1.84f, -0.3f), At(0.25f, 2.04f, -0.3f));
            // The claw: a thick arm up from the lobe, its elbow, and the blade bending inward over the head.
            Sculpt.Horn(s, 0.13f, Rock.BlackMarbleRound, 0, 8, At(0.38f, 1.25f, 0.08f), At(0.56f, 1.5f, 0.05f), At(0.62f, 1.78f, -0.02f), At(0.6f, 2.0f, -0.08f));
            Sculpt.Lump(s, Frame.At(At(0.615f, 1.83f, -0.03f)), new Vector3(0.105f, 0.11f, 0.105f), Rock.BlackMarbleRound, 8);
            Sculpt.Horn(s, 0.1f, Rock.BlackMarbleRound, 0, 7, At(0.62f, 1.8f, -0.02f), At(0.64f, 2.04f, -0.1f), At(0.52f, 2.28f, -0.2f), At(0.26f, 2.42f, -0.32f));
        }
    }
}
