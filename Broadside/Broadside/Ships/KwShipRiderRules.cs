using System;

namespace Broadside
{
    /// <summary>
    /// Which hammer pieces are built on a launched ship and ride it (<see cref="KwShipRider"/>). First (2026-10-26) any
    /// piece of the game's or another mod's ("I want a way to build things like cannons and the weapon mounts on the ship
    /// after it is built ... I really want the keel guide and keel blocks to create the entirety of the ship"); since the
    /// ship cannons came into Broadside the same day, only those (<see cref="KwArmDef.CannonPrefix"/>; the user's words:
    /// "We also need to not allow building with the vanilla Valheim pieces on the ship, but you should be allowed to build
    /// cannons on your ship"); since 2026-11-02 Broadside's storage crates (<see cref="KwCrates.Prefix"/>) and ammunition piles
    /// (<see cref="KwPiles.Prefix"/>) too, and since 2026-11-03 its hammock (<see cref="KwHammocks.Prefix"/>) and net winch (<see cref="KwTrawl.Prefix"/>). With the .cfg's AllowBuildingOnShips on (<see cref="KwSettings.BuildingOnShips"/>, the
    /// server's value; 2026-11-01) any piece rides again, the game's and every other mod's, but for what moves or floats
    /// itself (a ship, a cart, an item) and what stands in water. Any other piece aimed at a launched ship is refused there
    /// (<see cref="Refused"/>: its ghost stands on the deck, red, and placing it says <see cref="Refusal"/>). Broadside's
    /// ship decorations (<see cref="KwDecoDef.Prefix"/>) and working fittings built aboard (<see cref="FittingPrefix"/>) always
    /// ride, and since 2026-12-25 the game's and other mods' decorations too (<see cref="KwDecorationRules"/>; the user: "I want
    /// to have players have the ability to decorate ships well") while <see cref="KwSettings.DecorationsOnShips"/> is on. Not refused are
    /// Broadside's own dock pieces (its tools work at sea their own way, <see cref="KwSeaTools"/>) nor the hoe's and
    /// cultivator's ground work, which never stand on a ship. Pieces already riding a ship stay: the rule is for building
    /// only, and turning the setting off takes nothing off a ship.
    /// </summary>
    public static class KwShipRiderRules
    {
        /// <summary>How long a parked rider's owner waits for its ship to be anywhere near (with the area loaded) before the piece is made ordinary.</summary>
        public const float Patience = 60f;

        /// <summary>The prefix of the working fittings made to be built aboard.</summary>
        public const string FittingPrefix = KwAboard.Prefix;

        /// <summary>What placing a refused piece on a launched ship says, decorations allowed there and nothing else of the game's.</summary>
        public const string OnlyDecorations = "Only decorations and Broadside's ship pieces (cannons, crates, piles, hammocks, winches, fittings) are built on a launched ship";

        /// <summary>What it says with decorations not allowed either.</summary>
        public const string OnlyCannons = "Only Broadside's ship pieces (cannons, crates, piles, hammocks, winches, fittings, ship decorations) are built on a launched ship";

        /// <summary>What it says with building on ships allowed: only a piece that moves itself or stands in water is refused.</summary>
        public const string NotAboard = "This is not built on a launched ship";

        /// <summary>What placing a refused piece on a launched ship says now.</summary>
        public static string Refusal => KwSettings.BuildingOnShips ? NotAboard : KwSettings.DecorationsOnShips ? OnlyDecorations : OnlyCannons;

        /// <summary>
        /// The rule as plain data, for offline checks: Broadside's own ship pieces (<see cref="Own"/>), with <paramref name="decorations"/>
        /// (AllowDecorationsOnShips) a <paramref name="decoration"/>, or with <paramref name="anyPiece"/> (AllowBuildingOnShips) every piece but Broadside's dock pieces; never one that stands in water, works the ground
        /// or moves itself.
        /// </summary>
        public static bool Rides(string prefab, bool waterPiece, bool groundPiece, bool movesItself, bool anyPiece, bool decoration = false, bool decorations = false) =>
            (Own(prefab) || (anyPiece || decorations && decoration) && !Dock(prefab)) && !waterPiece && !groundPiece && !movesItself;

        // Broadside's pieces made to be built aboard, by the start of their prefabs' names.
        private static readonly string[] OwnPrefixes =
        {
            KwArmDef.CannonPrefix, KwCrates.Prefix, KwPiles.Prefix, KwHammocks.Prefix, KwTrawl.Prefix, KwDecoDef.Prefix, FittingPrefix,
        };

        /// <summary>Whether a piece is one of Broadside's made to be built aboard, whatever the settings.</summary>
        public static bool Own(string prefab)
        {
            foreach (string prefix in OwnPrefixes)
            {
                if (prefab.StartsWith(prefix, StringComparison.Ordinal))
                    return true;
            }
            return false;
        }

        /// <summary>Whether a piece (its prefab or its placement ghost) may be built on a launched ship.</summary>
        public static bool Rides(Piece piece) =>
            Rides(Utils.GetPrefabName(piece.gameObject), piece.m_waterPiece, Ground(piece), Moves(piece), KwSettings.BuildingOnShips,
                KwDecorationRules.Decoration(piece), KwSettings.DecorationsOnShips);

        /// <summary>The refusal as plain data: any piece but Broadside's own and the ground's that does not ride.</summary>
        public static bool Refused(string prefab, bool groundPiece, bool rides) => !rides && !groundPiece && !Dock(prefab);

        /// <summary>Whether a piece aimed at a launched ship is refused there, its ghost standing on the deck to say so.</summary>
        public static bool Refused(Piece piece) => Refused(Utils.GetPrefabName(piece.gameObject), Ground(piece), Rides(piece));

        /// <summary>Whether the placement ray takes a launched ship for this piece: one that rides, or one refused there.</summary>
        public static bool Aimed(Piece piece) => Rides(piece) || Refused(piece);

        /// <summary>
        /// Whether a parked rider (its ship not in this game's scene and no ZDO of its ship near) is made an ordinary piece
        /// by its owner: its ship destroyed (seen by this game), or missing for <see cref="Patience"/> seconds with the area
        /// round the piece loaded. A rider aboard its ship, or near its ship's ZDO, never is.
        /// </summary>
        public static bool Released(bool shipDestroyed, float missingFor, bool areaReady) => shipDestroyed || missingFor > Patience && areaReady;

        // Broadside's own dock pieces and saved ships in the hammer: never riders, never refused.
        private static bool Dock(string prefab) => prefab.StartsWith("KW_", StringComparison.Ordinal);

        private static bool Ground(Piece piece) =>
            piece.m_groundPiece || piece.m_groundOnly || piece.m_cultivatedGroundOnly || piece.m_vegetationGroundOnly;

        private static bool Moves(Piece piece) =>
            piece.GetComponent<Ship>() != null || piece.GetComponent<Vagon>() != null || piece.GetComponent<ItemDrop>() != null;
    }
}
