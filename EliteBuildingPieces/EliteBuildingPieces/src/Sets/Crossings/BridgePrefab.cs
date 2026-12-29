using System;
using System.Collections.Generic;
using BundlePrefabs;
using EliteBuildingPieces.Kit;
using HarmonyLib;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// The hung bridge's prefab (<see cref="Name"/>, a save key): a copy of the game's wood floor without its look and
    /// colliders, which each bridge makes for itself from its ZDO (<see cref="RopeBridge"/>). It is no hammer piece, so it
    /// is registered here, on every peer, and not through the set. Its ends hold it, not what it touches: it asks for no
    /// support (the game would break it over the gorge) and gives none, so nothing can be built on it.
    /// </summary>
    [HarmonyPatch(typeof(ZNetScene), nameof(ZNetScene.Awake))]
    public static class BridgePrefab
    {
        public const string Name = "EBP_RopeBridge";
        private const string Source = "wood_floor";
        private static GameObject built;

        /// <summary>The game's materials, for the bridges made while playing.</summary>
        public static LookMaterials Materials { get; private set; }

        [HarmonyPrefix]
        private static void Prefix(ZNetScene __instance)
        {
            try
            {
                List<GameObject> prefabs = __instance.m_prefabs;
                Materials = new LookMaterials(new ScenePrefabs(prefabs));
                if (built == null)
                    built = Make(prefabs.Find(p => p != null && p.name == Source));
                if (built != null && !prefabs.Contains(built))
                    prefabs.Add(built);
            }
            catch (Exception e)
            {
                // Never out of ZNetScene.Awake: a throw there leaves the world loading for ever.
                Plugin.Log.LogError($"EliteBuildingPieces: the rope bridge could not be made: {e}");
            }
        }

        private static GameObject Make(GameObject source)
        {
            if (source == null)
            {
                Plugin.Log.LogWarning($"EliteBuildingPieces: the game's {Source} was not found: there are no rope bridges");
                return null;
            }
            GameObject copy = PrefabBench.Copy(source, Name);
            PieceModel.Wear(copy, new Shape(Name, Kit.Frame.Identity, new System.Random(0)), Materials, Array.Empty<string>());
            Piece piece = copy.GetComponent<Piece>();
            (piece.m_name, piece.m_description) = (Lang.Token("ebp_crossings_bridge"), Lang.Token("ebp_crossings_bridge_desc"));
            (piece.m_craftingStation, piece.m_resources, piece.m_dlc) = (null, Array.Empty<Piece.Requirement>(), "");
            WearNTear wear = copy.GetComponent<WearNTear>();
            (wear.m_noSupportWear, wear.m_supports, wear.m_noRoofWear, wear.m_autoCreateFragments) = (false, false, false, true);
            copy.AddComponent<RopeBridge>();
            return copy;
        }
    }
}
