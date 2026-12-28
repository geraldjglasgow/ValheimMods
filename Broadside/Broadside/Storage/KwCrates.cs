using System.Collections.Generic;
using System.Linq;
using BundlePrefabs;
using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The storage crates (CLAUDE.md, "Storage crates"): a small (4 x 2 slots) and a large (6 x 3) rope-lashed plank crate,
    /// and a small and a large slatted crate, each slatted crate wearing marks of its own (<see cref="KwCrateCoat"/>),
    /// copies of the game's wood chest (its Container, whose items the game keeps in the ZDO so every player sees the
    /// same, its placement, health, wear and sounds) wearing their workshop models (<see cref="KwCrateModel"/>), the lid
    /// opening while someone has the crate open (<see cref="KwCrateLid"/>). Built on land like any chest and, unlike the
    /// game's pieces, on a launched ship too, which it then rides (<see cref="KwShipRiderRules"/>). A cargo crane lifts it
    /// as it lifts the cargo crate (<see cref="KwCrate"/>, <c>Crane/CRANE.md</c>): off a ship's deck and onto one, which it
    /// then rides as if built there, contents and all; like that crate it comes down when nothing is left under it, rather
    /// than wearing away for want of support. After them the sea chests, a family through the game's stages made in code
    /// (<see cref="KwSeaChests"/>, <c>Storage/STORAGE.md</c>), every one of them all of this with its own perks. Made once when the
    /// network scene first wakes, after the cannons, on every peer (the dedicated server too), registered every time it
    /// wakes; then the hammer is refreshed (<see cref="KwCrateHammer"/>). Every name starts with <c>BS_</c>, never
    /// <c>KW_</c> (a ship part's). Without its bundle a crate keeps the wood chest's look (logged once).
    /// </summary>
    public static class KwCrates
    {
        public const string Prefix = "BS_crate_";
        private const string Source = "piece_chest_wood";
        private static readonly List<GameObject> built = new List<GameObject>();

        /// <summary>The crates, smallest first, then the sea chests, wood to bloodgold: the hammer's order.</summary>
        public static readonly KwCrateDef[] Defs = new[]
        {
            new KwCrateDef("small", "Small storage crate", 4, 2, ("Wood", 8), ("LeatherScraps", 2)),
            new KwCrateDef("large", "Large storage crate", 6, 3, ("FineWood", 10), ("LeatherScraps", 4)),
            new KwCrateDef("slat_small", "Small slatted crate", 4, 2, ("Wood", 10)) { Marked = true },
            new KwCrateDef("slat_large", "Large slatted crate", 6, 3, ("FineWood", 12)) { Marked = true },
        }.Concat(KwSeaChests.Defs).ToArray();

        /// <summary>The crate pieces, once made.</summary>
        public static IReadOnlyList<GameObject> All => built;

        /// <summary>A crate's or sea chest's def from its piece (a placed one, its prefab or its ghost); null for anything else.</summary>
        public static KwCrateDef? Of(GameObject piece)
        {
            string prefab = Utils.GetPrefabName(piece);
            return prefab.StartsWith(Prefix, System.StringComparison.Ordinal) ? System.Array.Find(Defs, d => d.Prefab == prefab) : null;
        }

        /// <summary>Once, from the plugin, after the cannons (<see cref="KwCannonPrefabs.Install"/>).</summary>
        public static void Install(Harmony harmony) =>
            NetPrefabs.OnSceneAwake(harmony, scene => Guard.Run("Broadside storage crates", () => Build(scene)));

        private static void Build(ZNetScene scene)
        {
            if (built.Count == 0)
                Create(scene);
            foreach (GameObject prefab in built)
                NetPrefabs.Register(scene, prefab);
            KwHammer.Refresh();
        }

        private static void Create(ZNetScene scene)
        {
            GameObject? chest = scene.GetPrefab(Source);
            if (chest == null || chest.GetComponent<Container>() == null || chest.GetComponent<Piece>() == null)
            {
                Log.Warn($"Broadside: the game's {Source} was not found; no storage crates.");
                return;
            }
            foreach (KwCrateDef def in Defs)
                KwShipBody.Step("Broadside " + def.Prefab, () => built.Add(Make(chest, def)));
            int icons = KwIcons.RenderAll(built.Where(p => Of(p)?.Chest != null), KwChestModel.Stamp);
            Log.Info($"Broadside: {built.Count} storage crates and sea chests built ({icons} chest icons).");
        }

        private static GameObject Make(GameObject chest, KwCrateDef def)
        {
            GameObject copy = PrefabBench.Copy(chest, def.Prefab);
            Container box = copy.GetComponent<Container>();
            (box.m_name, box.m_width, box.m_height) = (def.Label, def.Width, def.Height);
            Piece piece = copy.GetComponent<Piece>();
            (piece.m_name, piece.m_description) = (def.Label, def.Description);
            // in the Misc tab with Broadside's pieces; in the build menu's Storage filter as the game's chests, and Transportation's
            piece.m_category = Piece.PieceCategory.Misc;
            piece.m_usage |= Piece.UsageTagFlags.Storage | Piece.UsageTagFlags.Transport;
            if (!Worn(copy, chest, def))
                return copy;
            // the model's own lid opens instead of the chest's open and closed states, which went with its children
            (box.m_open, box.m_closed) = (null, null);
            Liftable(copy);
            if (def.Chest != null)
                KwChestPerks.Give(copy, def);
            return copy;
        }

        // The look, its box and its lid: a sea chest's made in code, a crate's from its bundle (none: the wood chest's look kept).
        private static bool Worn(GameObject copy, GameObject chest, KwCrateDef def)
        {
            if (def.Chest != null)
            {
                KwChestModel.Wear(copy, def);
                return true;
            }
            if (!KwCrateModel.Wear(copy, chest, def.Bundle, def.Marked))
                return false;
            copy.AddComponent<KwCrateLid>();
            if (def.Marked)
                copy.AddComponent<KwCrateCoat>().Bundle = def.Bundle;
            return true;
        }

        // The crane's crate parts (its box and lift point read from the model's col_box_body); it hangs in the air and
        // moves, so no wear for want of support (the settle check brings a crate with nothing under it down instead).
        private static void Liftable(GameObject copy)
        {
            if (copy.TryGetComponent(out WearNTear wear))
                wear.m_noSupportWear = false;
            copy.AddComponent<KwCrate>();
            copy.AddComponent<KwCrateLook>();
        }
    }
}
