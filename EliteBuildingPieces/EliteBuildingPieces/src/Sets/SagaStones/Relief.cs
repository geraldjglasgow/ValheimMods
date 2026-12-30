using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// Cuts a picture into stone: every outline becomes a flat top with a sloping edge that goes down into the cut back
    /// ground, every slit a thin patch of the ground's colour on the figure it lies on.
    /// </summary>
    public static class Relief
    {
        /// <summary>
        /// Lays the picture on the front (-z) of the frame, whose origin is the middle of the picture's foot on the cut back
        /// ground: x across, y up. The figures are of the stone, the slits of the ground's.
        /// </summary>
        public static void Cut(Shape s, Picture picture, Frame ground, Vector2 field, Swatch stone, Swatch dark)
        {
        }
    }
}
