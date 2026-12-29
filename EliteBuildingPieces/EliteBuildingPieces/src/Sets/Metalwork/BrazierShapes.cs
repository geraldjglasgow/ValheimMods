using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Furnishing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// Three braziers round the game's shallow bowl: standing on the game's own crossed legs, hanging from chains, and held out
    /// from a wall. Each keeps the pivot of the game's brazier it copies, so that one's coals, flames and light lie in the
    /// bowl where they are; the wall brazier is smaller, and its fire with it (<see cref="WallSize"/>). What stands on
    /// the rim is the metal's own (<see cref="Crown"/>).
    /// </summary>
    public static class BrazierShapes
    {
        /// <summary>The wall brazier against the hanging one, whose fire it burns.</summary>
        public const float WallSize = 0.72f;

        // The hanging brazier's rim above its pivot, and the bowl's half width there.
        private const float Rim = 0.172f, Wide = 0.5f, Wall = -0.47f, Ceiling = 1.975f;

        public static void Standing(Shape s, Metal m)
        {
            s.Carve("piece_brazierfloor01", "new", Frame.At(0f, -1f, 0f), Vector3.one, Smith.Sheet(m));
            Crown.Lay(s, m, Frame.At(0f, -0.312f, 0f).TurnY(-15f), 0.43f, 0.06f);
            s.Collider(Frame.At(0f, -0.5f, 0f), new Vector3(0.75f, 0.9f, 0.75f), true);
        }

        public static void Hanging(Shape s, Metal m)
        {
            const float join = 0.98f;
            Bowl(s, m, Frame.At(0f, Rim, 0f), 1f);
            for (int i = 0; i < 3; i++)
            {
                Vector3 from = ChandelierParts.Round(i, 3, 0.45f, Rim - 0.005f, 30f), to = ChandelierParts.Round(i, 3, 0.03f, join, 30f);
                if (m == Metal.Flametal)
                    Smith.Bar(s, m, from, to, 0.026f);
                else
                    ChandelierParts.Chain(s, from, to, Smith.Sheet(m));
            }
            ChandelierParts.Chain(s, new Vector3(0f, join - 0.03f, 0f), new Vector3(0f, Ceiling, 0f), Smith.Sheet(m));
            Smith.Tip(s, m, Frame.At(0f, Rim - 0.137f, 0f).TurnX(180f), 0.05f);
            Crown.Lay(s, m, Frame.At(0f, Rim - 0.004f, 0f).TurnY(30f), 0.45f, 0.045f);
            s.Collider(Frame.At(0f, 0.09f, 0f), new Vector3(0.94f, 0.18f, 0.94f), true);
            // Above where the game looks for a lid on the fire.
            s.Collider(Frame.At(0f, (1f + Ceiling) * 0.5f, 0f), new Vector3(0.1f, Ceiling - 1f, 0.1f), true);
        }

        /// <summary>The wall is at -x, as with the game's sconce.</summary>
        public static void OnWall(Shape s, Metal m)
        {
            const float rim = Rim * WallSize, reach = Wide * WallSize;
            Bowl(s, m, Frame.At(0f, rim, 0f), WallSize);
            Crown.Lay(s, m, Frame.At(0f, rim, 0f).TurnY(30f), 0.45f * WallSize, 0.036f);
            s.Box(Frame.At(Wall + 0.02f, -0.06f, 0f), new Vector3(0.04f, 0.56f, 0.26f), m.Swatch, 1, 0.01f);
            foreach (float y in new[] { 0.13f, -0.26f })
                Smith.Boss(s, m, Frame.At(Wall + 0.038f, y, 0f).TurnZ(-90f), 0.034f);
            foreach (float z in new[] { 0.09f, -0.09f })
                s.Beam(new Vector3(Wall + 0.03f, rim - 0.045f, z), new Vector3(-reach + 0.05f, rim - 0.045f, z), 0.035f, 0.045f, m.Swatch, 0f, new Vector3(0f, 1f, 0f));
            Smith.Bar(s, m, new Vector3(Wall + 0.03f, -0.27f, 0f), new Vector3(-0.085f, 0.008f, 0f), 0.05f);
            Smith.Tip(s, m, Frame.At(0f, rim - 0.137f * WallSize, 0f).TurnX(180f), 0.045f);
            s.Collider(Frame.At(Wall + 0.02f, -0.06f, 0f), new Vector3(0.04f, 0.56f, 0.26f), true);
            s.Collider(Frame.At(0f, 0.07f, 0f), new Vector3(0.68f, 0.13f, 0.68f), true);
            s.Collider(Frame.At(-0.25f, -0.08f, 0f), new Vector3(0.42f, 0.24f, 0.06f), true);
        }

        // Beaten sheet, its rim round the frame's origin: outside up, over the rim and down inside.
        private static void Bowl(Shape s, Metal m, Frame rim, float size)
        {
            (float Radius, float Height)[] profile = { (0f, -0.138f), (0.17f, -0.133f), (Wide, -0.012f), (Wide, 0.012f), (0.455f, 0.012f), (0.16f, -0.1f), (0f, -0.103f) };
            s.Lathe(rim.TurnY(11f), System.Array.ConvertAll(profile, p => new Vector2(p.Radius, p.Height) * size), Smith.Sheet(m), 9);
        }
    }
}