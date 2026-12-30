using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>The bone of the game's dead giants (the Mistlands' ribs), and a paler stretch of it for teeth.</summary>
    public static class BoneLooks
    {
        public static readonly Look Giant = Look.Of("giant_ribs", "giant_skeleton_exterior");

        public static readonly Swatch Bone = new Swatch(Giant, Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 4f, 4f, true);

        public static readonly Swatch Tooth = new Swatch(Giant, Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 2f, 2f, true);
    }
}
