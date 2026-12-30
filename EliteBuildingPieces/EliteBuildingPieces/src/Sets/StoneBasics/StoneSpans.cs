using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using EliteBuildingPieces.Sets.WoodBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StoneBasics
{
    /// <summary>
    /// Black marble's wall 4 m by 2 m and floor 4 m by 4 m, the only stone without them: the game's 2 m marble wall twice and
    /// its 2 m marble floor four times over, so they look like the small ones side by side and meet them at every 2 m.
    /// </summary>
    public static class StoneSpans
    {
        /// <summary>4 m wide, 2 m high and 1 m thick, its middle at the origin, on the stone 4 m wall's snap points.</summary>
        public static void Wall(Shape s)
        {
            // The floor's block stood on edge, as the game makes its wall of it.
            Frame onEdge = new Frame(Vector3.zero, new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 1f), new Vector3(0f, -1f, 0f));
            foreach (float x in new[] { -1f, 1f })
                Placed.At(s, new Vector3(x, 0f, 0f), one =>
                {
                    one.Borrow("blackmarble_2x2x1", "new/stone_hgih", onEdge, Vector3.one);
                    one.Collider(Frame.Identity, new Vector3(2f, 2f, 1f));
                });
            foreach (float x in new[] { 2f, 0f, -2f })
            {
                CastleStone.Snaps(s, "top", x, 1f);
                CastleStone.Snaps(s, "bottom", x, -1f);
            }
        }

        /// <summary>4 m by 4 m and 1 m thick like the stone floors, its middle at the origin.</summary>
        public static void Floor(Shape s)
        {
            foreach (float x in new[] { -1f, 1f })
            {
                foreach (float z in new[] { -1f, 1f })
                    Placed.At(s, new Vector3(x, 0f, z), one =>
                    {
                        one.Borrow("blackmarble_floor", "new/stone_high", Frame.Identity, Vector3.one);
                        one.Collider(Frame.Identity, new Vector3(2f, 1f, 2f));
                    });
            }
            Corners(s);
        }

        private static void Corners(Shape s)
        {
            foreach (float z in new[] { -2f, 0f, 2f })
            {
                foreach (float x in new[] { 2f, 0f, -2f })
                {
                    s.Snap("top", x, 0.5f, z);
                    s.Snap("bottom", x, -0.5f, z);
                }
            }
        }
    }
}
