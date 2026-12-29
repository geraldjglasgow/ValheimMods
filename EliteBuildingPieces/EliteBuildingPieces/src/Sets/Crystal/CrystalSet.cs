using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// The set "5. Crystal Windows": framed windows in the game's crystal, in dark and in plain wood, and two skylights.
    /// All copy the game's crystal wall (its sounds, its shatter, its place in the hammer), but where that breaks at a
    /// touch and carries nothing, these have a timber frame: they are as strong as a wood wall and hold up what stands on them.
    /// </summary>
    public static class CrystalSet
    {
        private const string Wall = "crystal_wall_1x1";

        public static readonly PieceSet Set = new PieceSet("5. Crystal Windows", "Crystal Window Pieces",
            "Framed crystal windows, a round window and roof skylights.",
            Window("EBP_CrystalWindow1x1Dark", "ebp_crystal_small", s => CrystalWindows.Small(s, CrystalTimber.Dark), 1, 1, true),
            Window("EBP_CrystalWindow1x2Dark", "ebp_crystal_tall", s => CrystalWindows.Tall(s, CrystalTimber.Dark), 2, 2, true),
            Window("EBP_CrystalWindow2x2Dark", "ebp_crystal_large", s => CrystalWindows.Large(s, CrystalTimber.Dark), 4, 2, true),
            Window("EBP_CrystalRoundDark", "ebp_crystal_round", s => CrystalRoundWindow.Panel(s, CrystalTimber.Dark), 3, 4, true),
            Window("EBP_CrystalWindow1x1Wood", "ebp_crystal_small_wood", s => CrystalWindows.Small(s, CrystalTimber.Plain), 1, 1, false),
            Window("EBP_CrystalWindow1x2Wood", "ebp_crystal_tall_wood", s => CrystalWindows.Tall(s, CrystalTimber.Plain), 2, 2, false),
            Window("EBP_CrystalWindow2x2Wood", "ebp_crystal_large_wood", s => CrystalWindows.Large(s, CrystalTimber.Plain), 4, 2, false),
            Window("EBP_CrystalRoundWood", "ebp_crystal_round_wood", s => CrystalRoundWindow.Panel(s, CrystalTimber.Plain), 3, 4, false),
            Skylight("EBP_CrystalSkylight26", "ebp_crystal_skylight_26", CrystalSkylights.Low26, CrystalSkylights.Dress26),
            Skylight("EBP_CrystalSkylight45", "ebp_crystal_skylight_45", CrystalSkylights.Steep45, CrystalSkylights.Dress45));

        // The first stands after the crystal wall, the rest after one another.
        private static PieceDef Window(string prefab, string word, Action<Shape> build, int crystal, int wood, bool tarred) =>
            new PieceDef(prefab, Wall, word, build)
            {
                After = prefab == "EBP_CrystalWindow1x1Dark" ? Wall : null,
                Cost = tarred ? new[] { ("Crystal", crystal), ("Wood", wood), ("Tar", 1) } : new[] { ("Crystal", crystal), ("Wood", wood) },
                Health = crystal == 1 ? 200f : 400f,
                Dress = Framed,
            };

        private static PieceDef Skylight(string prefab, string word, Action<Shape> build, Action<GameObject> dress) =>
            new PieceDef(prefab, Wall, word, build)
            {
                Cost = new[] { ("Crystal", 2), ("Wood", 3), ("Tar", 1) },
                Usage = Piece.UsageTagFlags.Building | Piece.UsageTagFlags.Roof,
                Health = 400f,
                IconFromBehind = true,
                Dress = dress,
            };

        /// <summary>What every piece of the set has beyond the crystal wall: it carries, and the sun comes through it.</summary>
        public static void Framed(GameObject piece)
        {
            piece.GetComponent<WearNTear>().m_supports = true;
            CrystalPanes.LetLightIn(piece);
        }
    }
}
