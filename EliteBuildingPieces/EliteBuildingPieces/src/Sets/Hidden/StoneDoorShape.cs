using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hidden
{
    /// <summary>
    /// The hidden stone door: two of the game's 2x1 stone walls one on the other, mesh, stone and snap points and all, so
    /// nothing tells it from the wall round it. The whole block moves (<see cref="SecretLeaf"/>).
    /// </summary>
    public static class StoneDoorShape
    {
        public const float Thick = 1f;

        public static void Build(Shape s)
        {
            foreach (float y in new[] { -0.5f, 0.5f })
                s.Borrow("stone_wall_2x1", "new/stone_hgih", Frame.At(0f, y, 0f), Vector3.one);
            SecretMaking.Colliders(s, Frame.Identity, Thick);
            foreach (float x in new[] { 1f, -1f })
            {
                foreach (float z in new[] { Thick * 0.5f, Thick * -0.5f })
                {
                    s.Snap("top", x, 1f, z);
                    s.Snap("mid", x, 0f, z);
                    s.Snap("bottom", x, -1f, z);
                }
            }
        }
    }
}