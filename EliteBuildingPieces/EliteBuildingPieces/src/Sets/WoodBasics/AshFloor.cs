using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Rounds;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// The ashwood floor's 2 m square after the game's (<c>ashwood_floor_2x2</c>, whose mesh cannot be read, so it is not
    /// borrowed): black boards laid cornerwise, half a metre apart along each edge, on one joist, at the wood floors' height.
    /// </summary>
    public static class AshFloor
    {
        private const float Top = 0.081f, Thick = 0.1f, Apart = 0.5f;

        public static void Floor(Shape s, Timber t)
        {
            // Each board lies between two lines on which x and z add up to the same.
            for (int i = -4; i < 4; i++)
                Board(s, t, (i + 0.5f) * Apart);
            s.Box(Frame.At(0f, Top - Thick - 0.04f, 0f), new Vector3(0.3f, 0.1f, 2f - Joinery.Short), t.Frame, 2, 0.015f);
            s.Collider(Frame.At(0f, 0.032f, 0f), new Vector3(2f, 0.13f, 2f), true);
        }

        private static void Board(Shape s, Timber t, float line)
        {
            float wide = Apart / Mathf.Sqrt(2f);
            // Its length along the frame's y, its thickness along x.
            Frame at = Frame.At(line * 0.5f, Top - Thick * 0.5f - s.Vary(0f, 0.006f), line * 0.5f).TurnY(45f).TurnZ(90f);
            Solid board = Bent.Timber(new Vector3(-Thick * 0.5f, -1.5f, -wide * 0.5f), new Vector3(Thick * 0.5f, 1.5f, wide * 0.5f), 1, 0.012f);
            foreach (Vector3 way in new[] { new Vector3(1f, 0f, 0f), new Vector3(-1f, 0f, 0f), new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, -1f) })
                board.Cut(Joinery.Into(at, way - at.Origin), Joinery.Into(at, way));
            s.Add(board, at, t.Board);
        }
    }
}
