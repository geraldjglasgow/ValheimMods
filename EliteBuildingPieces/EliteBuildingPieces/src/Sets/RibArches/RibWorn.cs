using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// The giants' bone has no worn look of its own, so a damaged rib would look whole: its worn model gets a darker copy
    /// of each material, one for all pieces.
    /// </summary>
    public static class RibWorn
    {
        private const float Shade = 0.68f;
        private static readonly int colour = Shader.PropertyToID("_Color");
        private static readonly Dictionary<Material, Material> darker = new Dictionary<Material, Material>();

        public static void Dress(GameObject piece)
        {
            Transform worn = piece.transform.Find(PieceModel.WornName);
            if (worn == null)
                return;
            foreach (MeshRenderer renderer in worn.GetComponentsInChildren<MeshRenderer>(true))
                renderer.sharedMaterial = Darker(renderer.sharedMaterial);
        }

        private static Material Darker(Material own)
        {
            if (own == null || !own.HasProperty(colour))
                return own;
            if (darker.TryGetValue(own, out Material made) && made != null)
                return made;
            made = new Material(own) { name = own.name + "_ebp_worn" };
            Color c = own.GetColor(colour);
            made.SetColor(colour, new Color(c.r * Shade, c.g * Shade, c.b * Shade, c.a));
            return darker[own] = made;
        }
    }
}