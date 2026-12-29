using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using BundlePrefabs;
using HarmonyLib;
using PieceIcons;
using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// Makes every piece of every set (<see cref="PieceSets"/>): a copy of its game piece wearing its own shape, named and
    /// built as its own. Made once per process on every peer, dedicated server included, under BundlePrefabs' inactive
    /// bench (no Awake, no ZDO), and added to the scene's prefab list before ZNetScene.Awake registers it, whether its
    /// set is switched on or not, so pieces already built always load. One piece failing never stops the others.
    /// </summary>
    [HarmonyPatch(typeof(ZNetScene), nameof(ZNetScene.Awake))]
    public static class PiecePrefabs
    {
        /// <summary>Where the rendered icons are kept between launches.</summary>
        private static string IconFolder => Path.Combine(Paths.CachePath, "EliteBuildingPieces.Icons");

        [HarmonyPrefix]
        private static void Prefix(ZNetScene __instance)
        {
            try
            {
                AddTo(__instance.m_prefabs);
            }
            catch (Exception e)
            {
                // Never out of ZNetScene.Awake: a throw there leaves the world loading for ever.
                Plugin.Log.LogError($"EliteBuildingPieces: the pieces could not be made: {e}");
            }
        }

        private static void AddTo(List<GameObject> prefabs)
        {
            ScenePrefabs scene = new ScenePrefabs(prefabs);
            GameMeshes.Read = (prefab, child) => GameMeshes.FromScene(scene, prefab, child);
            LookMaterials materials = new LookMaterials(scene);
            List<IconRequest> made = new List<IconRequest>();
            foreach (PieceDef piece in PieceSets.All.SelectMany(set => set.Pieces))
            {
                if (piece.Built == null && (piece.Built = Build(scene, piece, materials)) != null)
                    made.Add(new IconRequest(piece.Built, piece.IconFromBehind, piece.Stamp));
                if (piece.Built != null && scene.Add(piece.Built))
                    prefabs.Add(piece.Built);
            }
            GameMeshes.Clear();
            Families.Learn();
            FamilyKey.Describe();
            IconRenderer.RenderAll(made, IconFolder, message => Plugin.Log.LogWarning($"EliteBuildingPieces: {message}"));
        }

        private static GameObject Build(ScenePrefabs scene, PieceDef piece, LookMaterials materials)
        {
            GameObject copy = null;
            try
            {
                GameObject source = scene.Find(piece.Source);
                if (source == null || source.GetComponent<Piece>() == null)
                {
                    Plugin.Log.LogWarning($"EliteBuildingPieces: the game's {piece.Source} was not found: there is no {piece.Prefab}");
                    return null;
                }
                copy = PrefabBench.Copy(source, piece.Prefab);
                Make(copy, piece, materials, scene);
            }
            catch (Exception e)
            {
                // Registered as far as it came: a server deletes placed pieces, and what they hold, whose prefab is missing.
                Plugin.Log.LogError($"EliteBuildingPieces: {piece.Prefab} could not be made whole: {e}");
            }
            return copy;
        }

        private static void Make(GameObject copy, PieceDef piece, LookMaterials materials, ScenePrefabs scene)
        {
            Shape shape = piece.Shaped();
            PieceModel.Wear(copy, shape, materials, piece.Keep);
            piece.Stamp = PieceStamp.Of(shape, piece.IconFromBehind);
            Configure(copy, piece);
            if (piece.Traits != null)
                Traits.Give(copy, scene, piece.Traits);
            piece.Dress?.Invoke(copy);
            PieceModel.Loosen(copy.transform, shape);
            piece.Whole = true;
        }

        private static void Configure(GameObject copy, PieceDef piece)
        {
            Piece own = copy.GetComponent<Piece>();
            (own.m_name, own.m_description, own.m_enabled, own.m_dlc) = (piece.NameToken, piece.DescriptionToken, true, "");
            (own.m_comfort, own.m_comfortGroup) = (piece.Comfort, piece.ComfortGroup);
            own.m_category = piece.Category ?? own.m_category;
            own.m_usage = piece.Usage ?? own.m_usage;
            if (copy.TryGetComponent(out Door door))
                door.m_name = piece.NameToken;
            if (!copy.TryGetComponent(out WearNTear wear))
                return;
            wear.m_health = piece.Health ?? wear.m_health;
            wear.m_materialType = piece.Holds ?? wear.m_materialType;
        }
    }
}
