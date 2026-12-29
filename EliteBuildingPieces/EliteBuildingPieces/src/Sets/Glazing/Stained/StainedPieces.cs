using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crystal;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Glazing.Stained
{
    /// <summary>
    /// The stained glass in the hammer: five plain patterns, coloured with the berries of the wild, and a window for each boss
    /// that takes something of that boss's, so it is known once that was held.
    /// </summary>
    public static class StainedPieces
    {
        public static IEnumerable<PieceDef> All()
        {
            yield return Window("EBP_StainedLozenges", "lozenges", StainedPatterns.Square(StainedPatterns.Lozenges), 4, ("Cloudberry", 2), ("Guck", 1));
            yield return Window("EBP_StainedSunrise", "sunrise", StainedPatterns.Square(StainedPatterns.Sunrise), 4, ("Raspberry", 2), ("Blueberries", 2));
            yield return Window("EBP_StainedStar", "star", StainedPatterns.Square(StainedPatterns.Star), 4, ("Raspberry", 2), ("Blueberries", 2));
            yield return Window("EBP_StainedRose", "rose", StainedPatterns.Wheel(StainedPatterns.Rose), 3, ("Raspberry", 2), ("Blueberries", 2));
            yield return Window("EBP_StainedCompass", "compass", StainedPatterns.Wheel(StainedPatterns.Compass), 3, ("Raspberry", 2), ("Cloudberry", 2));
            yield return Boss("Eikthyr", BossSigns.Eikthyr, ("HardAntler", 1));
            yield return Boss("Elder", BossSigns.Elder, ("ElderBark", 2));
            yield return Boss("Bonemass", BossSigns.Bonemass, ("WitheredBone", 1));
            yield return Boss("Moder", BossSigns.Moder, ("DragonTear", 1));
            yield return Boss("Yagluth", BossSigns.Yagluth, ("YagluthDrop", 1));
            yield return Boss("Queen", BossSigns.Queen, ("QueenDrop", 1));
            yield return Boss("Fader", BossSigns.Fader, ("FaderDrop", 1));
            yield return Boss("FrozenKing", BossSigns.King, ("FrozenKingDrop", 1));
        }

        private static PieceDef Boss(string boss, Action<LeadedGlass> sign, (string, int) token) =>
            Window("EBP_Stained" + boss, boss.ToLowerInvariant(), StainedPatterns.Square(sign), 4, token);

        private static PieceDef Window(string prefab, string word, Action<Shape> build, int crystal, params (string Item, int Amount)[] colour)
        {
            List<(string, int)> cost = new List<(string, int)>(Tier.Darkwood.Cost(2, ("Crystal", crystal), ("Iron", 1)));
            cost.AddRange(colour);
            return Shaped.Made(new PieceDef(prefab, CrystalSet.Wall, "ebp_glazing_stained_" + word, build) { Cost = cost.ToArray(), Dress = StainedColours.Deepen }, Tier.Darkwood);
        }
    }
}
