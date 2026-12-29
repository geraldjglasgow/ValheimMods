using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// Keeps the rain one sees out from under a skylight. The game's colliders already say "under a roof", but the rain
    /// and the wet shine on floors are drawn from a depth picture of the world from above (DepthCamera, once a second),
    /// and that camera draws no see-through material, so rain would fall through the crystal. This is an opaque sheet in
    /// the panes' place, drawn only while that picture is taken: no player ever sees it. Each player's own picture,
    /// nothing networked.
    /// </summary>
    public sealed class RainCover : MonoBehaviour
    {
        private const string ChildName = "ebp_rain_cover";
        private static readonly List<RainCover> all = new List<RainCover>();

        private Renderer sheet;

        /// <summary>On the prefab, once: a sheet with these corners (in the piece's frame), facing the way given.</summary>
        public static void Add(GameObject piece, IReadOnlyList<Vector3> corners, Vector3 facing)
        {
            Material wood = null;
            foreach (MeshRenderer renderer in piece.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (renderer.name == Looks.DarkWood.Material)
                    wood = renderer.sharedMaterial;
            }
            MeshPart part = new MeshPart(Looks.DarkWood);
            part.Polygon(corners, new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }, facing);
            GameObject child = new GameObject(ChildName) { layer = piece.layer };
            child.transform.SetParent(piece.transform, false);
            child.AddComponent<MeshFilter>().sharedMesh = part.ToMesh(piece.name + "_rain_cover");
            MeshRenderer drawn = child.AddComponent<MeshRenderer>();
            (drawn.sharedMaterial, drawn.enabled) = (wood, false);
            child.AddComponent<RainCover>();
        }

        /// <summary>Shows or hides every loaded skylight's sheet.</summary>
        public static void Show(bool on)
        {
            foreach (RainCover cover in all)
            {
                if (cover.sheet != null)
                    cover.sheet.enabled = on;
            }
        }

        private void OnEnable()
        {
            sheet = GetComponent<Renderer>();
            all.Add(this);
        }

        private void OnDisable() => all.Remove(this);
    }

    /// <summary>The sheets are there for the game's picture from above, and gone again before anything else is drawn.</summary>
    [HarmonyPatch(typeof(DepthCamera), nameof(DepthCamera.RenderDepth))]
    public static class RainCoverPatch
    {
        [HarmonyPrefix]
        private static void Prefix() => RainCover.Show(true);

        [HarmonyPostfix]
        private static void Postfix() => RainCover.Show(false);
    }
}
