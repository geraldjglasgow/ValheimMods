using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// The set "5. Crystal Windows": framed windows in the game's crystal, in darkwood and in plain wood, and two darkwood
    /// skylights. All copy the game's crystal wall, but where that breaks at a touch and carries nothing, these have a
    /// timber frame: they are as strong as a wood wall and hold up what stands on them. The same windows in every other
    /// material are in the set "16. Windows and Greenhouses" (<see cref="Glazing.GlazingSet"/>).
    /// </summary>
    public static class CrystalSet
    {
        public const string Wall = "crystal_wall_1x1";

        public static readonly PieceSet Set = new PieceSet("5. Crystal Windows", "Crystal Window Pieces",
            "Framed crystal windows, a round window and roof skylights.",
            Window("EBP_CrystalWindow1x1Dark", "ebp_crystal_small", CrystalWindows.Small, 1, 1, Tier.Darkwood, "CrystalWindow1x1"),
            Window("EBP_CrystalWindow1x2Dark", "ebp_crystal_tall", CrystalWindows.Tall, 2, 2, Tier.Darkwood, "CrystalWindow1x2"),
            Window("EBP_CrystalWindow2x2Dark", "ebp_crystal_large", CrystalWindows.Large, 4, 2, Tier.Darkwood, "CrystalWindow2x2"),
            Window("EBP_CrystalRoundDark", "ebp_crystal_round", CrystalRoundWindow.Panel, 3, 4, Tier.Darkwood, "CrystalWindowRound"),
            Window("EBP_CrystalWindow1x1Wood", "ebp_crystal_small_wood", CrystalWindows.Small, 1, 1, Tier.Wood, "CrystalWindow1x1"),
            Window("EBP_CrystalWindow1x2Wood", "ebp_crystal_tall_wood", CrystalWindows.Tall, 2, 2, Tier.Wood, "CrystalWindow1x2"),
            Window("EBP_CrystalWindow2x2Wood", "ebp_crystal_large_wood", CrystalWindows.Large, 4, 2, Tier.Wood, "CrystalWindow2x2"),
            Window("EBP_CrystalRoundWood", "ebp_crystal_round_wood", CrystalRoundWindow.Panel, 3, 4, Tier.Wood, "CrystalWindowRound"),
            Skylight("EBP_CrystalSkylight26", "ebp_crystal_skylight_26", CrystalSkylights.Low26, CrystalSkylights.Dress26, "Skylight26"),
            Skylight("EBP_CrystalSkylight45", "ebp_crystal_skylight_45", CrystalSkylights.Steep45, CrystalSkylights.Dress45, "Skylight45"));

        // The first stands after the crystal wall, the rest after one another.
        private static PieceDef Window(string prefab, string word, Action<Shape, Timber> build, int crystal, int wood, Tier tier, string family)
        {
            PieceDef piece = Shaped.Joined(new PieceDef(prefab, Wall, word, s => build(s, Timber.Of(tier))) { Cost = tier.Cost(wood, ("Crystal", crystal)), Dress = Framed }, tier, family);
            (piece.After, piece.Health) = (prefab == "EBP_CrystalWindow1x1Dark" ? Wall : null, Strength(tier, crystal == 1));
            return piece;
        }

        private static PieceDef Skylight(string prefab, string word, Action<Shape, SkylightStuff> build, Action<GameObject> dress, string family) =>
            Shaped.Joined(new PieceDef(prefab, Wall, word, s => build(s, SkylightStuff.Of(Tier.Darkwood)))
            {
                Cost = new[] { ("Crystal", 2), ("Wood", 3), ("Tar", 1) },
                Usage = Piece.UsageTagFlags.Building | Piece.UsageTagFlags.Roof,
                IconFromBehind = true,
                Dress = dress,
            }, Tier.Darkwood, family);

        /// <summary>A window is as strong as its frame's stuff, the 1 m by 1 m one, mostly crystal, half as strong.</summary>
        public static float Strength(Tier tier, bool small) => tier.Health * (small ? 0.5f : 1f);

        /// <summary>What every piece of the set has beyond the crystal wall: it carries, and the sun comes through it.</summary>
        public static void Framed(GameObject piece)
        {
            piece.GetComponent<WearNTear>().m_supports = true;
            CrystalPanes.LetLightIn(piece);
        }
    }
}
