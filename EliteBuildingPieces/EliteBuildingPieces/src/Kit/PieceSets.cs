using System.Collections.Generic;
using SyncedConfig;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// Every set built on the kit, in the order of their .cfg sections. The core wood walls and doors
    /// (<see cref="CoreWood.CoreWoodPieces"/>, section 1) came first and keep their own code and bundles.
    /// </summary>
    public static class PieceSets
    {
        public static readonly IReadOnlyList<PieceSet> All = new[]
        {
            Sets.Darkwood.DarkwoodSet.Set,
            Sets.LogHouse.LogHouseSet.Set,
            Sets.Castle.CastleSet.Set,
            Sets.Crystal.CrystalSet.Set,
            Sets.Timberwood.TimberwoodSet.Set,
            Sets.Crossings.CrossingsSet.Set,
            Sets.Hearthside.HearthsideSet.Set,
            Sets.Hidden.HiddenSet.Set,
            Sets.Furnishing.FurnishingSet.Set,
            Sets.Monuments.MonumentsSet.Set,
            Sets.WoodBasics.WoodBasicsSet.Set,
            Sets.StoneBasics.StoneBasicsSet.Set,
            Sets.Rounds.RoundsSet.Set,
            Sets.Doors.DoorsSet.Set,
            Sets.Glazing.GlazingSet.Set,
            Sets.Roofing.RoofingSet.Set,
            Sets.Metalwork.MetalworkSet.Set,
            Sets.Defences.DefencesSet.Set,
            Sets.Grounds.GroundsSet.Set,
            Sets.Town.TownSet.Set,
            Sets.Diagonals.DiagonalsSet.Set,
            Sets.Garden.GardenSet.Set,
            Sets.TurfHouses.TurfHousesSet.Set,
            Sets.ShipRoofs.ShipRoofsSet.Set,
            Sets.CarvedWood.CarvedWoodSet.Set,
            Sets.StaveChurch.StaveChurchSet.Set,
            Sets.Wattle.WattleSet.Set,
            Sets.Foundations.FoundationsSet.Set,
            Sets.Vaults.VaultsSet.Set,
            Sets.RibArches.RibArchesSet.Set,
            Sets.SagaStones.SagaStonesSet.Set,
        };

        public static void Initialize(SyncedConfiguration synced)
        {
            foreach (PieceSet set in All)
                set.Bind(synced);
        }
    }
}