using System;
using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.Monuments
{
    /// <summary>The set "11. Monuments".</summary>
    public static class MonumentsSet
    {
        public static readonly PieceSet Set = new PieceSet("11. Monuments", "Monument Pieces",
            "A carved runestone with your own words, and a statue of each boss you have beaten.",
            new PieceDef("EBP_Runestone", "sign", "ebp_monuments_runestone", Runestones.Runestone)
            {
                After = "sign", Cost = new[] { ("Stone", 15), ("Coal", 2) }, Station = PieceDef.Stonecutter,
                Holds = WearNTear.MaterialType.Stone, Health = 1500f,
                Keep = new[] { Runestones.TextRoot }, Dress = Runestones.WriteRunestone,
            },
            new PieceDef("EBP_Waystone", "sign", "ebp_monuments_waystone", Runestones.Waystone)
            {
                Cost = new[] { ("Stone", 5), ("Coal", 1) }, Station = PieceDef.Stonecutter,
                Holds = WearNTear.MaterialType.Stone, Health = 750f,
                Keep = new[] { Runestones.TextRoot }, Dress = Runestones.WriteWaystone,
            },
            Stone("EBP_Plinth", "plinth", Plinth.Alone, 0, ("Stone", 8)),
            Statue("EBP_StatueEikthyr", "eikthyr", BossStatues.Eikthyr, ("TrophyEikthyr", 1), ("Stone", 25), ("HardAntler", 1)),
            Statue("EBP_StatueElder", "elder", BossStatues.Elder, ("TrophyTheElder", 1), ("Stone", 25), ("ElderBark", 5)),
            Statue("EBP_StatueBonemass", "bonemass", BossStatues.Bonemass, ("TrophyBonemass", 1), ("Stone", 25), ("BoneFragments", 10)),
            Statue("EBP_StatueModer", "moder", BossStatues.Moder, ("TrophyDragonQueen", 1), ("Stone", 25), ("Crystal", 5)),
            Statue("EBP_StatueYagluth", "yagluth", BossStatues.Yagluth, ("TrophyGoblinKing", 1), ("Stone", 25), ("BlackMetal", 2)),
            In(Tier.Marble, Statue("EBP_StatueQueen", "queen", BossStatues.Queen, ("TrophySeekerQueen", 1), ("BlackMarble", 25))),
            In(Tier.Grausten, Statue("EBP_StatueFader", "fader", BossStatues.Fader, ("TrophyFader", 1), ("Grausten", 25))),
            Statue("EBP_StatueFrozenKing", "frozenking", BossStatues.King, ("FrozenKingDrop", 1), ("Stone", 25), ("Chain", 2)));

        // A statue: known (and so in the hammer) only once its boss's trophy was held.
        private static PieceDef Statue(string prefab, string word, Action<Shape> build, params (string, int)[] cost) =>
            Stone(prefab, word, build, 1, cost);

        // Of another stone than the pillar it copies: as strong as that stone, holding and breaking like it.
        private static PieceDef In(Tier tier, PieceDef piece)
        {
            (piece.Holds, piece.Health, piece.Traits) = (tier.Holds, tier.Health, tier.Traits);
            return piece;
        }

        // A piece of dressed stone: the game's stone pillar does the rest.
        private static PieceDef Stone(string prefab, string word, Action<Shape> build, int comfort, params (string, int)[] cost) =>
            new PieceDef(prefab, "stone_pillar", "ebp_monuments_" + word, build)
            {
                Cost = cost, Station = PieceDef.Stonecutter, Category = Piece.PieceCategory.Furniture, Usage = Piece.UsageTagFlags.Decor,
                Comfort = comfort, ComfortGroup = comfort > 0 ? Piece.ComfortGroup.Decor : Piece.ComfortGroup.None,
            };
    }
}
