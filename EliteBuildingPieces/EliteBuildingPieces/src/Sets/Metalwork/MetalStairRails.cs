using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.WoodBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// The metal railing (<see cref="RailingShapes"/>) going up beside a straight stair, on either side. Where the level
    /// panel has a post at each end, this one's stand half a metre in, so beside a level panel there is one post, not two:
    /// the rails run into the level panel's post at the foot and at the top, at its own heights.
    /// </summary>
    public static class MetalStairRails
    {
        // Eight cells over the two metres, so the posts stand between two of them.
        private const int Cells = 8;
        private const float PostAt = 0.5f, Down = 0.14f, Deep = 0.12f;

        public static void Straight(Shape s, Metal m)
        {
            const float top = RailingShapes.Top, low = RailingShapes.Low, hand = RailingShapes.Hand;
            RailRun.Stair.Lay(s, flat =>
            {
                RailingShapes.Rails(flat, m, 0f, 2f - Joinery.Short * 2f);
                Tracery.Row(flat, m, Frame.At(0f, (low + top) * 0.5f, 0f), 2f, top - low, Cells);
            });
            foreach (float along in new[] { -PostAt, PostAt })
                RailingShapes.Post(s, m, RailRun.Stair.Upright(along, -Down), RailingShapes.High + Down);
            for (int i = 0; m == Metal.BlackMetal && i < Cells; i++)
                RailingShapes.Spike(s, m, RailRun.Stair.At((i + 0.5f) * 2f / Cells - 1f, top + hand));
            RailRun.Stair.Walls(s, top + hand, hand, Deep);
            RailRun.Stair.Ends(s, 1f);
        }
    }
}
