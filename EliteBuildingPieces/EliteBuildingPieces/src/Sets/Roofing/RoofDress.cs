using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>
    /// What makes a piece a roof to the game: the tag on its colliders, and that rain does not wear it, whatever its
    /// material does in a wall, as with the game's own roofs.
    /// </summary>
    public static class RoofDress
    {
        private const string Roof = "roof", Grass = "turfroof_grass";
        private const float GrassCutoff = 0.4f;
        private static readonly int cutoff = Shader.PropertyToID("_Cutoff");
        private static Material grass;

        public static void Dress(GameObject piece)
        {
            foreach (Collider collider in piece.GetComponentsInChildren<Collider>(true))
                collider.gameObject.tag = Roof;
            if (piece.TryGetComponent(out WearNTear wear))
                wear.m_noRoofWear = false;
        }

        /// <summary>
        /// A turf roof's grass wears a copy of the game's material: the game's cuts away all that is not wholly opaque, which
        /// leaves little of the blades, less the further off one stands.
        /// </summary>
        public static void DressTurf(GameObject piece)
        {
            Dress(piece);
            foreach (MeshRenderer renderer in piece.GetComponentsInChildren<MeshRenderer>(true))
            {
                Material own = renderer.sharedMaterial;
                if (own == null || own.name != Grass || !own.HasProperty(cutoff))
                    continue;
                if (grass == null)
                {
                    grass = new Material(own) { name = "ebp_" + Grass };
                    grass.SetFloat(cutoff, GrassCutoff);
                }
                renderer.sharedMaterial = grass;
            }
        }
    }
}