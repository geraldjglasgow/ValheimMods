using UnityEngine;

namespace Broadside
{
    /// <summary>Why a piece of a fit-out is not placed; <see cref="None"/> when it may be.</summary>
    public enum KwFitOutWhy
    {
        None,
        Unknown,
        NotAboard,
        Away,
        Warded,
        Station,
        Cost,
    }

    /// <summary>
    /// The rules a fit-out's piece is placed by, asked again for each as its turn comes: this game has its prefab, it is a
    /// piece that is built on a launched ship (<see cref="KwShipRiderRules"/>, the server's setting), it lies on or round this
    /// ship (a shared file is anyone's: nothing is built away from the hull), no ward or no-build place refuses it, its
    /// crafting station is near the player, and he has its cost, as when it is built by hand.
    /// </summary>
    public static class KwFitOutRules
    {
        private const float Beside = 4f, Under = 3f, Over = 40f;

        public static KwFitOutWhy Why(Player player, KwBpHull hull, KwBpPiece piece, Vector3 at, Piece? prefab)
        {
            if (prefab == null)
                return KwFitOutWhy.Unknown;
            if (!KwShipRiderRules.Rides(prefab))
                return KwFitOutWhy.NotAboard;
            if (!Near(hull.Length, hull.Beam, piece.Position))
                return KwFitOutWhy.Away;
            if (Location.IsInsideNoBuildLocation(at) || !PrivateArea.CheckAccess(at, 0f, false, false))
                return KwFitOutWhy.Warded;
            if (!StationNear(player, prefab))
                return KwFitOutWhy.Station;
            return KwFitOutCost.Has(player, KwFitOutCost.Of(piece, prefab)) ? KwFitOutWhy.None : KwFitOutWhy.Cost;
        }

        /// <summary>Whether a place in the ship's frame (its origin on the keel line, halfway along) is on or round a hull of this size.</summary>
        public static bool Near(float length, float beam, Vector3 local) =>
            Mathf.Abs(local.z) <= length / 2f + Beside && Mathf.Abs(local.x) <= beam / 2f + Beside && local.y >= -Under && local.y <= Over;

        private static bool StationNear(Player player, Piece prefab) =>
            prefab.m_craftingStation == null || player.NoCostCheat() || ZoneSystem.instance.GetGlobalKey(GlobalKeys.NoWorkbench)
            || CraftingStation.HaveBuildStationInRange(prefab.m_craftingStation.m_name, player.transform.position);
    }
}
