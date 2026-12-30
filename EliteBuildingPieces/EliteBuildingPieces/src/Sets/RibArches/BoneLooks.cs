using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// The bone of the game's dead giants (the Mistlands' ribs, moss and all), and the same made paler for teeth. The
    /// game's material lays its picture twenty times over one unit of texture place.
    /// </summary>
    public static class BoneLooks
    {
        // So a picture is 3 m long on the bone: the giants wear it at 5.5 m, on bones three times as thick.
        private const float Metres = 60f;

        public static readonly Look Giant = Look.Of("giant_ribs", "giant_skeleton_exterior");

        private static readonly Look Ivory = Look.Tinted("ebp_giant_tooth", Giant, new Color(1.75f, 1.7f, 1.5f, 1f), 0f, 0.4f);

        public static readonly Swatch Bone = new Swatch(Giant, Rect.MinMaxRect(0f, 0f, 1f, 1f), true, Metres, Metres, true);

        public static readonly Swatch Tooth = new Swatch(Ivory, Rect.MinMaxRect(0f, 0f, 1f, 1f), true, Metres, Metres, true);
    }
}
