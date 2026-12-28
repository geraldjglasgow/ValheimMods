using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Broadside
{
    /// <summary>
    /// What a deck fitting wears in its tier (<see cref="KwFitted"/>): its own timber meshes in the tier's timber
    /// (<see cref="KwTimber"/>, whose texture their UVs are made for), and over them ironwork in the tier's metal and accent
    /// (<see cref="KwFittedKit"/>; <see cref="KwHatchIrons"/>, <see cref="KwWheelIrons"/>, <see cref="KwWindlassIrons"/>,
    /// <see cref="KwBoardIrons"/>), each part's a child of that part, so a lid, a door or the wheel takes it along as it
    /// moves. The windlass's anchor is of the metal, its cable stays rope; the name board's frame is the timber stained dark,
    /// of metal from the Mountains on. Meadows, and a fitting that saves no tier, wear what the prefab does, untouched. One
    /// table for the dock and the ghost (<see cref="Dress"/>, a launched ship's copies too) and for the looks combined from a
    /// blueprint (<see cref="Drawn"/>). Every mesh is made once a tier and shared; nothing on a dedicated server.
    /// </summary>
    public static class KwFittedLooks
    {
        private const string Trim = "fitted";

        // The tier's place from which a name board's frame is of metal.
        private const int Framed = 3;

        // Each tier's metal, and what its richest work is picked out in.
        private static readonly Dictionary<string, (KwLook Metal, KwLook Accent)> Metals = new Dictionary<string, (KwLook Metal, KwLook Accent)>
        {
            ["blackforest"] = (KwLook.Bronze, KwLook.Bronze), ["swamp"] = (KwLook.Iron, KwLook.Iron), ["mountains"] = (KwLook.Silver, KwLook.Silver),
            ["plains"] = (KwLook.BlackMetal, KwLook.BlackMetal), ["mistlands"] = (KwLook.BlackMetal, KwLook.Eitr),
            ["ashlands"] = (KwLook.Flametal, KwLook.Ember), ["deepnorth"] = (KwLook.Bloodgold, KwLook.Silver),
        };

        private static readonly Dictionary<string, List<(KwLook Look, Mesh Mesh)>> trims = new Dictionary<string, List<(KwLook Look, Mesh Mesh)>>();
        private static readonly Dictionary<string, Material> stains = new Dictionary<string, Material>();

        /// <summary>A tier's metal and accent.</summary>
        public static (KwLook Metal, KwLook Accent) Of(KwBiomeTier tier) => Metals.TryGetValue(tier.Id, out (KwLook, KwLook) looks) ? looks : (KwLook.Iron, KwLook.Iron);

        /// <summary>
        /// A fitting, its ghost or a ship's copy of its parts dressed in a tier, from its prefab's own looks whatever it wore
        /// before; a ghost's in the moving copies of its materials (<see cref="KwShipMaterials"/>), as it is carried about.
        /// </summary>
        public static void Dress(Transform piece, string prefab, KwBiomeTier? tier, bool ghost = false)
        {
            GameObject? source = KwShipBody.Drawn && ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(prefab) : null;
            if (source == null)
                return;
            foreach (Transform part in source.transform)
            {
                Transform? worn = part.TryGetComponent(out MeshRenderer own) ? piece.Find(part.name) : null;
                if (worn == null || !worn.TryGetComponent(out MeshRenderer renderer))
                    continue;
                Undress(worn);
                if (Worn(part.name, own.sharedMaterial, tier) is Material look)
                    renderer.sharedMaterial = ghost ? KwShipMaterials.Ship(look) : look;
                foreach ((KwLook metal, Mesh mesh) in Trims(prefab, part.name, tier))
                {
                    if (KwTierMaterials.Of(metal) is Material material)
                        Add(worn, mesh, ghost ? KwShipMaterials.Ship(material) : material);
                }
            }
        }

        // The ironwork a part wore before; renamed first, so it is not found again before it goes at the frame's end.
        private static void Undress(Transform part)
        {
            for (int i = part.childCount - 1; i >= 0; i--)
            {
                GameObject child = part.GetChild(i).gameObject;
                if (child.name != Trim)
                    continue;
                child.name = Trim + "_old";
                child.SetActive(false);
                Object.Destroy(child);
            }
        }

        private static void Add(Transform part, Mesh mesh, Material material)
        {
            GameObject trim = new GameObject(Trim) { layer = part.gameObject.layer };
            trim.transform.SetParent(part, false);
            trim.AddComponent<MeshFilter>().sharedMesh = mesh;
            trim.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        /// <summary>
        /// A blueprint's fitting as it is drawn combined with the rest (<see cref="KwBpMeshSet"/>): each part's mesh and
        /// ironwork, its material and its place in the piece; null for any other piece and for a plain fitting, which draw
        /// as their prefabs do.
        /// </summary>
        public static List<(Mesh Mesh, Material Material, Matrix4x4 At)>? Drawn(KwBpPiece piece)
        {
            KwBiomeTier? tier = KwFitted.Is(piece.Prefab) ? KwFitted.Saved(piece.Data) : null;
            GameObject? source = KwFitted.Rank(tier) > 0 && ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(piece.Prefab) : null;
            if (source == null)
                return null;
            List<(Mesh, Material, Matrix4x4)> drawn = new List<(Mesh, Material, Matrix4x4)>();
            foreach (Transform part in source.transform)
            {
                Mesh? mesh = part.TryGetComponent(out MeshFilter filter) ? filter.sharedMesh : null;
                if (mesh == null || !part.TryGetComponent(out MeshRenderer renderer))
                    continue;
                Matrix4x4 at = source.transform.worldToLocalMatrix * part.localToWorldMatrix;
                if (Worn(part.name, renderer.sharedMaterial, tier) is Material look)
                    drawn.Add((mesh, look, at));
                foreach ((KwLook metal, Mesh trim) in Trims(piece.Prefab, part.name, tier))
                {
                    if (KwTierMaterials.Of(metal) is Material material)
                        drawn.Add((trim, material, at));
                }
            }
            return drawn;
        }

        // What a part's own mesh wears in a tier: the timber, but the cable its rope, the anchor the metal, a board's frame its own.
        private static Material? Worn(string part, Material? own, KwBiomeTier? tier)
        {
            if (tier == null || KwFitted.Rank(tier) == 0 || part == KwAnchor.CoilName)
                return own;
            if (part == KwAnchor.AnchorName || (part == KwNameBoard.FrameName && KwFitted.Rank(tier) >= Framed))
                return KwTierMaterials.Of(Of(tier).Metal) ?? own;
            Material? timber = KwTimber.For(tier) ?? own;
            return part == KwNameBoard.FrameName && timber != null ? Stain(timber, tier) : timber;
        }

        // A tier's timber stained dark, for a name board's frame (made once a tier).
        private static Material Stain(Material timber, KwBiomeTier tier)
        {
            if (stains.TryGetValue(tier.Id, out Material stain) && stain != null)
                return stain;
            Color own = timber.color;
            return stains[tier.Id] = new Material(timber) { name = "kw_nameboard_frame_" + tier.Id, color = new Color(own.r * 0.5f, own.g * 0.45f, own.b * 0.42f, own.a) };
        }

        // A part's ironwork in a tier, made once: the metal's mesh, and the accent's when the tier has any there.
        private static List<(KwLook Look, Mesh Mesh)> Trims(string prefab, string part, KwBiomeTier? tier)
        {
            string key = prefab + "/" + part + "/" + (tier != null && KwFitted.Rank(tier) > 0 ? tier.Id : "");
            if (trims.TryGetValue(key, out List<(KwLook Look, Mesh Mesh)> made))
                return made;
            made = trims[key] = new List<(KwLook Look, Mesh Mesh)>();
            if (tier == null || KwFitted.Rank(tier) == 0 || Shape(prefab, part) is not Action<KwFittedKit> shape)
                return made;
            KwFittedKit kit = new KwFittedKit(KwFitted.Rank(tier));
            shape(kit);
            (KwLook metal, KwLook accent) = Of(tier);
            foreach ((KwLook look, MeshBuilder builder) in new[] { (metal, kit.Metal), (accent, kit.Accent) })
            {
                Mesh mesh = builder.ToMesh(key);
                if (mesh.vertexCount > 0)
                    made.Add((look, mesh));
                else
                    Object.Destroy(mesh);
            }
            return made;
        }

        /// <summary>The design of a part's ironwork; null for a part that has none (the cable, the anchor, a board's frame).</summary>
        public static Action<KwFittedKit>? Shape(string prefab, string part)
        {
            if (KwHatch.Opening(prefab) is Vector2 opening)
                return part == "model" ? k => KwHatchIrons.Coaming(k, opening) : k => KwHatchIrons.Lid(k, opening, part == "leaf0" ? 0 : 1);
            if (KwWheel.Is(prefab))
                return part == KwWheel.WheelName ? KwWheelIrons.Wheel : KwWheelIrons.Stand;
            if (part != "model")
                return null;
            return KwAnchor.Is(prefab) ? KwWindlassIrons.Windlass : prefab == KwNameBoard.Prefab ? KwBoardIrons.Board : (Action<KwFittedKit>?)null;
        }
    }
}
