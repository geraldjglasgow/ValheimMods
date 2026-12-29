using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crystal;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Glazing.Greenhouse
{
    /// <summary>
    /// The greenhouse in the hammer: ten shapes in each of the game's metals. All let the sun through to the crops below
    /// (<see cref="Glasshouse"/>); the roofs keep the rain out as the skylights do.
    /// </summary>
    public static class GreenhousePieces
    {
        // The part of a gate's health a pane in a frame has.
        private const float Large = 0.4f, Little = 0.2f;

        public static IEnumerable<PieceDef> All() =>
            Wall("GreenhouseWall2x2", 2, 4, Large, GreenhouseShapes.Wall)
                .Concat(Wall("GreenhouseWall1x1", 1, 1, Little, GreenhouseShapes.Small))
                .Concat(Wall("GreenhouseGable26", 2, 2, Large, GreenhouseShapes.Gable26))
                .Concat(Wall("GreenhouseGable45", 2, 3, Large, GreenhouseShapes.Gable45))
                .Concat(Roof("GreenhouseRoof26", 2, 3, GreenhouseShapes.Roof26, RainSheets.Roof26))
                .Concat(Roof("GreenhouseRoof45", 2, 4, GreenhouseShapes.Roof45, RainSheets.Roof45))
                .Concat(Roof("GreenhouseRidge26", 2, 3, GreenhouseShapes.Ridge26, RainSheets.Ridge26))
                .Concat(Roof("GreenhouseRidge45", 2, 4, GreenhouseShapes.Ridge45, RainSheets.Ridge45))
                .Concat(Moving("GreenhouseDoor", "wood_door", 3, 3, Large, GreenhouseDoors.Door))
                .Concat(Moving("GreenhouseCasement", "wood_window", 1, 1, Little, GreenhouseDoors.Window));

        private static IEnumerable<PieceDef> Wall(string shape, int bars, int crystal, float share, Action<Shape, Metal> build) =>
            Make(shape, CrystalSet.Wall, bars, crystal, share, build, piece => piece.Dress = go => Glass(go, false));

        private static IEnumerable<PieceDef> Roof(string shape, int bars, int crystal, Action<Shape, Metal> build, Action<GameObject> rain) =>
            Make(shape, CrystalSet.Wall, bars, crystal, Large, build, piece =>
            {
                (piece.Usage, piece.IconFromBehind) = (Piece.UsageTagFlags.Building | Piece.UsageTagFlags.Roof, true);
                piece.Dress = go =>
                {
                    Glass(go, true);
                    rain(go);
                    RainCover.Roof(go);
                };
            });

        private static IEnumerable<PieceDef> Moving(string shape, string source, int bars, int crystal, float share, Action<Shape, Metal> build) =>
            Make(shape, source, bars, crystal, share, build, piece => piece.Dress = go =>
            {
                Swing.Dress(go);
                Glass(go, false);
            });

        private static IEnumerable<PieceDef> Make(string shape, string source, int bars, int crystal, float share, Action<Shape, Metal> build, Action<PieceDef> dressed) =>
            Shaped.InMetal(shape, source, "ebp_glazing_" + shape.ToLowerInvariant(), bars, share, build, Metal.All, (piece, metal) =>
            {
                piece.Cost = new[] { (metal.Item, bars), ("Crystal", crystal) };
                dressed(piece);
            });

        // Rain and heavy snow do not wear it, as they do not wear the game's crystal wall and its roofs.
        private static void Glass(GameObject piece, bool roof)
        {
            CrystalSet.Framed(piece);
            piece.AddComponent<Glasshouse>().m_roof = roof;
            WearNTear wear = piece.GetComponent<WearNTear>();
            (wear.m_snowDamageImmune, wear.m_noRoofWear) = (true, false);
        }
    }
}
