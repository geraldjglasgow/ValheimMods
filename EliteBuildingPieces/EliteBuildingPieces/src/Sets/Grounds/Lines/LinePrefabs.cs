using System;
using System.Collections.Generic;
using BundlePrefabs;
using EliteBuildingPieces.Kit;
using HarmonyLib;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// The prefabs of what hangs between posts, the ferry's raft and the zip line (their names are save keys): copies of the
    /// game's wood floor, registered on every peer. They are no hammer pieces, so not in the set. Their posts hold them, not
    /// what they touch: they ask for no support and give none, so nothing can be built on them.
    /// </summary>
    [HarmonyPatch(typeof(ZNetScene), nameof(ZNetScene.Awake))]
    public static class LinePrefabs
    {
        public const string Raft = "EBP_FerryRaft", Zip = "EBP_ZipLine";
        private const string Source = "wood_floor";
        private static readonly List<GameObject> built = new List<GameObject>();

        /// <summary>The game's materials, for what is made while playing.</summary>
        public static LookMaterials Materials { get; private set; }

        [HarmonyPrefix]
        private static void Prefix(ZNetScene __instance)
        {
            try
            {
                ScenePrefabs scene = new ScenePrefabs(__instance.m_prefabs);
                Materials = new LookMaterials(scene);
                if (built.Count == 0)
                    MakeAll(scene);
                foreach (GameObject prefab in built)
                {
                    if (scene.Add(prefab))
                        __instance.m_prefabs.Add(prefab);
                }
            }
            catch (Exception e)
            {
                // Never out of ZNetScene.Awake: a throw there leaves the world loading for ever.
                Plugin.Log.LogError($"EliteBuildingPieces: the ferry and the zip line could not be made: {e}");
            }
        }

        private static void MakeAll(ScenePrefabs scene)
        {
            GameObject source = scene.Find(Source);
            if (source == null)
            {
                Plugin.Log.LogWarning($"EliteBuildingPieces: the game's {Source} was not found: there are no ferries and zip lines");
                return;
            }
            GameMeshes.Read = (prefab, child) => GameMeshes.FromScene(scene, prefab, child);
            built.Add(Make<FerryRaft>(source, Raft, "ebp_grounds_raft", RaftShape.Build));
            built.Add(Make<ZipLine>(source, Zip, "ebp_grounds_zipline", _ => { }));
            GameMeshes.Clear();
            // Its rope would fall as one stiff piece.
            built[1].GetComponent<WearNTear>().m_autoCreateFragments = false;
            // By this body the game takes the raft for something that moves and carries those who stand on it.
            Rigidbody body = built[0].AddComponent<Rigidbody>();
            (body.isKinematic, body.useGravity, body.interpolation) = (true, false, RigidbodyInterpolation.Interpolate);
        }

        private static GameObject Make<T>(GameObject source, string name, string word, Action<Shape> build) where T : HungLine
        {
            GameObject copy = PrefabBench.Copy(source, name);
            Shape shape = Shape.For(name);
            build(shape);
            PieceModel.Wear(copy, shape, Materials, Array.Empty<string>());
            Piece piece = copy.GetComponent<Piece>();
            (piece.m_name, piece.m_description) = (Lang.Token(word), Lang.Token(word + "_desc"));
            (piece.m_craftingStation, piece.m_resources, piece.m_dlc) = (null, Array.Empty<Piece.Requirement>(), "");
            WearNTear wear = copy.GetComponent<WearNTear>();
            (wear.m_noSupportWear, wear.m_supports, wear.m_noRoofWear, wear.m_autoCreateFragments) = (false, false, false, true);
            copy.AddComponent<T>();
            return copy;
        }
    }
}
