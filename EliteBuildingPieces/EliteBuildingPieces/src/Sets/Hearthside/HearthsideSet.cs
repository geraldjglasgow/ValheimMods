using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.Hearthside
{
    /// <summary>
    /// The set "8. Fireplaces": the stone fireplace (the game's hearth in a firebox) and the chimney that carries its smoke
    /// out, in stone or slim iron. No prefab name may begin with another's: the game would refuse to snap the one where
    /// the other stands.
    /// </summary>
    public static class HearthsideSet
    {
        private const Piece.UsageTagFlags Chimney = Piece.UsageTagFlags.Building | Piece.UsageTagFlags.Architecture;

        /// <summary>The burst of added fuel comes from <see cref="LentSparks"/> once the scene knows its prefabs.</summary>
        public static readonly PieceDef Fireplace = new PieceDef("EBP_Fireplace", "hearth", "ebp_hearthside_fireplace", FireplaceShape.Build)
        {
            After = "hearth", Cost = new[] { ("Stone", 25), ("RoundLog", 4) }, Station = PieceDef.Stonecutter, Comfort = 2,
            ComfortGroup = Piece.ComfortGroup.Fire, Keep = FireplaceFire.Kept, Dress = FireplaceFire.Lay,
        };

        public static readonly PieceSet Set = new PieceSet("8. Fireplaces", "Fireplace Pieces",
            "A stone fireplace and chimney sections that carry its smoke out through the roof.",
            Fireplace,
            Flue("EBP_Chimney2m", "chimney", ChimneyShapes.Tall, 6, Vents.Open(2f)),
            Flue("EBP_Chimney1m", "chimney_short", ChimneyShapes.Short, 3, Vents.Open(1f)),
            Flue("EBP_ChimneyRoof26", "chimney_roof26", ChimneyShapes.Roof26, 10, Vents.Open(2f), behind: true),
            Flue("EBP_ChimneyRoof45", "chimney_roof45", ChimneyShapes.Roof45, 10, Vents.Open(2f), behind: true),
            Flue("EBP_ChimneyCap", "chimney_cap", ChimneyShapes.Cap, 6, Vents.Round(ChimneyShapes.LidHalf, ChimneyShapes.CapOpening)),
            Iron("EBP_IronFluePipe", "ironflue", IronFlueShapes.Pipe, 2, Vents.Open(2f)),
            Iron("EBP_IronFlueHat", "ironflue_hat", IronFlueShapes.Hat, 1, Vents.Round(IronFlueShapes.HatHalf, IronFlueShapes.HatOpening)),
            new PieceDef("EBP_LogBasket", "woodwall", "ebp_hearthside_logbasket", HearthDecor.LogBasket)
            {
                Cost = new[] { ("Wood", 10), ("Iron", 1) }, Station = PieceDef.Forge, Category = Piece.PieceCategory.Furniture,
                Usage = Piece.UsageTagFlags.Furniture | Piece.UsageTagFlags.Decor,
            });

        private static PieceDef Flue(string prefab, string word, System.Action<Shape> build, int stone, Vents vents, bool behind = false) =>
            new PieceDef(prefab, "stone_pillar", "ebp_hearthside_" + word, build)
            {
                Cost = new[] { ("Stone", stone) }, Station = PieceDef.Stonecutter, Usage = Chimney, Dress = vents.Cut,
                IconFromBehind = behind,
            };

        private static PieceDef Iron(string prefab, string word, System.Action<Shape> build, int iron, Vents vents) =>
            new PieceDef(prefab, "stone_pillar", "ebp_hearthside_" + word, build)
            {
                Cost = new[] { ("Iron", iron) }, Station = PieceDef.Forge, Usage = Chimney, Holds = WearNTear.MaterialType.Iron, Health = 1000f, Traits = "iron_wall_2x2",
                Dress = vents.Cut,
            };
    }
}