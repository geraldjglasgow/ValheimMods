using System.Linq;
using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.Glazing
{
    /// <summary>
    /// The set "16. Windows and Greenhouses": the crystal windows and skylights in every wood and stone, stained glass, bay
    /// and dormer windows, and glass walls and roofs to build a greenhouse of.
    /// </summary>
    public static class GlazingSet
    {
        public static readonly PieceSet Set = new PieceSet("16. Windows and Greenhouses", "Window Pieces",
            "Crystal windows and skylights in every wood and stone, stained glass, bay and dormer windows, and a greenhouse to build.",
            TierWindows.All().Concat(Built.BuiltPieces.All()).Concat(Stained.StainedPieces.All()).Concat(Greenhouse.GreenhousePieces.All()).ToArray());
    }
}
