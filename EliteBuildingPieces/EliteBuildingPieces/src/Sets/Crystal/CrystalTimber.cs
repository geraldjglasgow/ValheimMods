using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// The wood round the panes: the timber of the frame and bars, and the boards that fill a wall round an opening. Dark
    /// goes with every wood of the game, plain matches the first wood walls.
    /// </summary>
    public sealed class CrystalTimber
    {
        public static readonly CrystalTimber Dark = new CrystalTimber(Swatches.DarkTimber, Swatches.TimberBoard);
        public static readonly CrystalTimber Plain = new CrystalTimber(Swatches.Plank, Swatches.Plank);

        private CrystalTimber(Swatch frame, Swatch board)
        {
            (Frame, Board) = (frame, board);
        }

        public Swatch Frame { get; }
        public Swatch Board { get; }

        /// <summary>A box with only its four edges along the grain chamfered: a board that shows its joints, cheaply.</summary>
        public static Solid Plank(Vector3 size, int grain, float bevel)
        {
            Solid solid = Solid.Box(size);
            int u = (grain + 1) % 3, v = (grain + 2) % 3;
            for (int i = 0; i < 4; i++)
            {
                Vector3 normal = default, at = default;
                (normal[u], normal[v]) = (i % 2 == 0 ? 1f : -1f, i < 2 ? 1f : -1f);
                (at[u], at[v]) = (normal[u] * (size[u] * 0.5f - bevel), normal[v] * size[v] * 0.5f);
                solid.Cut(at, normal);
            }
            return solid;
        }
    }
}
