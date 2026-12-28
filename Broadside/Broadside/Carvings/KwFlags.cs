using System.Collections.Generic;
using BundlePrefabs;
using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Flags (CARVINGS.md, "Flags"): an ensign staff for the stern, a jack staff for the bow and a banner hung from a bar on a
    /// rail or a wall, flying as the masthead's pennant does in the sails' dyes and patterns or with the player's own picture
    /// (<see cref="KwFlagPiece"/>). Working pieces built aboard a launched ship, which they ride, and on land; saved with a
    /// ship's fit-out (<see cref="KwFitOutKeys"/>). Each a copy of the game's wood floor (its network view, wear and build
    /// sounds, a workbench) stripped and given parts made in code (<see cref="KwFlagShapes"/>), solid to nothing
    /// (<c>piece_nonsolid</c>). Made once when the network scene first wakes, on every peer, registered every time it wakes; then
    /// the hammer is refreshed, at their recipes (<see cref="AddTo"/>), given back when removed.
    /// </summary>
    public static class KwFlags
    {
        public const string Prefix = "BS_aboard_flag_", Cloth = "cloth";
        private const string Source = "wood_floor";
        private static readonly List<GameObject> built = new List<GameObject>();

        /// <summary>The flags, once made.</summary>
        public static IReadOnlyList<GameObject> All => built;

        public static void Install(Harmony harmony) => NetPrefabs.OnSceneAwake(harmony, scene => Guard.Run("Broadside flags", () => Build(scene)));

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
            GameObject? floor = scene.GetPrefab(Source);
            if (floor == null || floor.GetComponent<Piece>() == null || floor.GetComponent<ZNetView>() == null)
            {
                Log.Warn($"Broadside: the game's {Source} was not found; no flags.");
                return;
            }
            foreach (KwFlagKind kind in KwFlagKind.All)
                built.Add(Make(floor, kind));
            Log.Info($"Broadside: {built.Count} flags built ({KwIcons.RenderAll(built)} hammer icons rendered).");
        }

        private static GameObject Make(GameObject floor, KwFlagKind kind)
        {
            GameObject copy = PrefabBench.Copy(floor, kind.Prefab);
            KwPrefabs.Strip(copy);
            GameObject model = Part(copy.transform, "model", b => KwFlagShapes.Wood(b, kind), KwPrefabs.Planks);
            Part(model.transform, "irons", b => KwFlagShapes.Irons(b, kind), KwTierMaterials.Of(KwLook.Iron));
            Part(model.transform, "ropes", b => KwFlagShapes.Ropes(b, kind), KwSailCloth.Rope ?? KwPrefabs.Planks);
            KwPrefabs.Anchor(model);
            Hit(model, kind);
            Sheet(copy.transform, kind);
            Configure(copy, model, kind);
            copy.AddComponent<KwFlagPiece>();
            return copy;
        }

        private static GameObject Part(Transform parent, string name, System.Action<MeshBuilder> shape, Material? material)
        {
            GameObject part = new GameObject(name) { layer = parent.gameObject.layer };
            part.transform.SetParent(parent, false);
            MeshBuilder b = new MeshBuilder(Vector3.zero);
            shape(b);
            part.AddComponent<MeshFilter>().sharedMesh = b.ToMesh(name);
            MeshRenderer renderer = part.AddComponent<MeshRenderer>();
            if (material != null)
                renderer.sharedMaterial = material;
            return part;
        }

        // A box to aim at round the staff, or over the banner, that nothing bumps into.
        private static void Hit(GameObject model, KwFlagKind kind)
        {
            GameObject hit = new GameObject("hit") { layer = Mathf.Max(0, LayerMask.NameToLayer("piece_nonsolid")) };
            hit.transform.SetParent(model.transform, false);
            hit.transform.localRotation = Quaternion.Euler(kind.Rake, 0f, 0f);
            BoxCollider box = hit.AddComponent<BoxCollider>();
            (box.center, box.size) = kind.Flies ? (new Vector3(0f, kind.Staff / 2f, 0f), new Vector3(0.16f, kind.Staff, 0.16f))
                : (new Vector3(0f, -kind.High / 2f, KwFlagShapes.Out), new Vector3(kind.Wide, kind.High, 0.1f));
        }

        // The cloth in a light air, its frame at the hoist's head up the staff or on the bar: what a ghost and the icon show.
        private static void Sheet(Transform piece, KwFlagKind kind)
        {
            GameObject cloth = new GameObject(Cloth) { layer = piece.gameObject.layer };
            cloth.transform.SetParent(piece, false);
            Quaternion rake = Quaternion.Euler(kind.Rake, 0f, 0f);
            cloth.transform.localRotation = rake;
            cloth.transform.localPosition = kind.Flies ? rake * new Vector3(0f, kind.Staff - KwFlagShapes.Head, 0f) : new Vector3(0f, 0f, KwFlagShapes.Out);
            Vector3[] points = new Vector3[KwFlagCloth.Count];
            if (kind.Flies)
                KwFlagCloth.Fly(points, kind.Wide, kind.High, new Vector3(0.75f, 0f, 0.6f), Vector3.up, 0.7f, 0.3f);
            else
                KwFlagCloth.Hang(points, kind.Wide, kind.High, Vector3.forward, Vector3.up, 0.25f, 0.3f);
            Mesh mesh = KwFlagCloth.Sheet(kind.Prefab);
            KwFlagCloth.Put(mesh, points);
            cloth.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer renderer = cloth.AddComponent<MeshRenderer>();
            if (KwFlagLooks.Of(KwFlagSpec.Standard, kind.Wide, kind.High) is Material dyed)
                renderer.sharedMaterial = dyed;
        }

        private static void Configure(GameObject copy, GameObject model, KwFlagKind kind)
        {
            Piece piece = copy.GetComponent<Piece>();
            (piece.m_name, piece.m_category, piece.m_enabled) = (kind.Label, Piece.PieceCategory.Misc, true);
            piece.m_description = (kind.Flies ? "Stands on a deck, a rail or the ground, leaning out the way it faces. " : "Hangs from its bar on a wall, a rail or a cabin's side. ")
                + "E on it sets its size, its cloth and what is painted on it, your own picture too.";
            piece.m_usage = Piece.UsageTagFlags.Transport | Piece.UsageTagFlags.Decor;
            // its recipe is set with the hammer (AddTo), once the item database is up
            piece.m_resources = new Piece.Requirement[0];
            WearNTear wear = copy.GetComponent<WearNTear>();
            if (wear == null)
                return;
            (wear.m_noSupportWear, wear.m_noRoofWear) = (false, false);
            wear.m_new = wear.m_worn = wear.m_broken = model;
            (wear.m_wet, wear.m_fragmentRoots) = (null, null);
        }

        /// <summary>The flags in the hammer's pieces at their recipes, an item the game lacks left out. Idempotent.</summary>
        public static void AddTo(ObjectDB database, List<GameObject> pieces)
        {
            foreach (GameObject prefab in built)
            {
                List<Piece.Requirement> cost = new List<Piece.Requirement>();
                foreach ((string item, int amount) in KwFlagKind.Of(prefab.name).Cost)
                {
                    if (database.GetItemPrefab(item)?.GetComponent<ItemDrop>() is ItemDrop drop)
                        cost.Add(new Piece.Requirement { m_resItem = drop, m_amount = amount, m_recover = true });
                }
                prefab.GetComponent<Piece>().m_resources = cost.ToArray();
                if (!pieces.Contains(prefab))
                    pieces.Add(prefab);
            }
        }
    }
}
