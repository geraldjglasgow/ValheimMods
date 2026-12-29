using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crystal;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Glazing.Stained
{
    /// <summary>
    /// Coloured crystal: the game's crystal wall material in other colours, each a copy of our own. The copy keeps the way the
    /// crystal is drawn (see-through, after everything solid) and only takes a deeper colour, since a tint as thin as the
    /// clear crystal would hardly show.
    /// </summary>
    public static class StainedColours
    {
        /// <summary>How much of what lies behind a coloured pane it hides; the clear crystal hides 0.38.</summary>
        private const float Depth = 0.62f;

        private const string Colour = "_Color";

        public static readonly Look Red = Tinted("red", 0.78f, 0.05f, 0.05f);
        public static readonly Look Amber = Tinted("amber", 1f, 0.6f, 0.08f);
        public static readonly Look Green = Tinted("green", 0.1f, 0.58f, 0.16f);
        public static readonly Look Blue = Tinted("blue", 0.07f, 0.24f, 0.85f);
        public static readonly Look Violet = Tinted("violet", 0.45f, 0.1f, 0.68f);

        /// <summary>The clear crystal itself.</summary>
        public static readonly Look Clear = Looks.Crystal;

        // Named after the crystal: by that every pane is known (CrystalPanes.IsPane).
        private static Look Tinted(string name, float r, float g, float b) =>
            Look.Tinted(Looks.Crystal.Material + "_ebp_" + name, Looks.Crystal, new Color(r, g, b), 0.15f, 0.85f);

        /// <summary>In the game, on the prefab: the coloured panes' depth, on our own copies of the material.</summary>
        public static void Deepen(GameObject piece)
        {
            CrystalSet.Framed(piece);
            foreach (MeshRenderer renderer in piece.GetComponentsInChildren<MeshRenderer>(true))
            {
                Material material = renderer.sharedMaterial;
                if (material == null || renderer.name == Looks.Crystal.Material || !CrystalPanes.IsPane(renderer.name) || !material.HasProperty(Colour))
                    continue;
                Color colour = material.GetColor(Colour);
                material.SetColor(Colour, new Color(colour.r, colour.g, colour.b, Depth));
            }
        }
    }
}
