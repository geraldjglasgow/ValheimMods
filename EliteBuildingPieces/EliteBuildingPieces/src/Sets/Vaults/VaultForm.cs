using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// The measures every vault shares, so that all of them meet: bays of 4 m whose sides lie on the grid lines 2 m from the
    /// middle, a half round underside, ribs standing out of it along the bay's sides, and a flat top 2 m over the springing, on
    /// the game's 2 m grid. The pivot is in the middle of that height, as in the game's own walls and pillars.
    /// </summary>
    public static class VaultForm
    {
        /// <summary>From the bay's middle to its grid lines; where the vault springs from its walls or columns; its flat top.</summary>
        public const float Half = 2f, Low = -1f, High = 1f;

        /// <summary>The radius of the underside, how far the ribs stand out of it, and half a side rib's width (two bays make a whole one).</summary>
        public const float Web = 1.72f, Proud = 0.12f, RibHalf = 0.15f;

        /// <summary>The course the vault springs from: its height, and how far it stands in from the grid line.</summary>
        public const float Impost = 0.25f, ImpostIn = 0.45f;

        /// <summary>How thick the paving on top is.</summary>
        public const float Paved = 0.1f;

        /// <summary>The arches start this many degrees up, a little under the impost's top.</summary>
        public const float Start = 7f;

        /// <summary>How high the underside is over the springing, this far from the middle of the arch.</summary>
        public static float Rise(float off) => Mathf.Sqrt(Mathf.Max(0f, Web * Web - off * off));
    }
}
