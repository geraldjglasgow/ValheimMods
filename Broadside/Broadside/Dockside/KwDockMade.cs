using System;
using System.Collections.Generic;
using BundlePrefabs;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A dockside decoration made in code instead of from a workshop bundle (<see cref="KwDockDef.Made"/>): what is drawn
    /// (<see cref="KwDockPen"/>), and its boxes in its own frame, solid ones people walk round and, for a small thing, one
    /// on the game's non-solid layer that only the hammer and the hover find (<see cref="KwDockModel.HitBox"/>). Its model is
    /// made once, when the decorations are: a child a look on every peer that draws, the boxes on every peer. It is then
    /// worn like a bundle's (<see cref="KwDockModel.Wear"/>), and its icon rendered from it.
    /// </summary>
    public sealed class KwDockMade
    {
        public KwDockMade(Action<KwDockPen> shape, params (Vector3 Min, Vector3 Max)[] boxes)
        {
            (Shape, Boxes) = (shape, boxes);
        }

        public Action<KwDockPen> Shape { get; }

        /// <summary>Its boxes, lowest and highest corner.</summary>
        public (Vector3 Min, Vector3 Max)[] Boxes { get; }

        /// <summary>Whether people walk into it; a small thing they walk through.</summary>
        public bool Solid { get; set; } = true;

        /// <summary>More put on the drawn model than the pen draws (the figurehead's carved head); only where there is a screen.</summary>
        public Action<GameObject>? Dress { get; set; }

        /// <summary>The model as the piece takes it, on the prefab bench.</summary>
        public static GameObject Model(KwDockDef def)
        {
            GameObject root = new GameObject("bs_made_" + def.Id);
            root.transform.SetParent(PrefabBench.Root, false);
            if (!KwIcons.CanRender)
                return root;
            KwDockPen pen = new KwDockPen();
            def.Made!.Shape(pen);
            foreach (KeyValuePair<KwDockLook, MeshBuilder> part in pen.Parts)
            {
                GameObject drawn = new GameObject("made_" + part.Key.ToString().ToLowerInvariant());
                drawn.transform.SetParent(root.transform, false);
                drawn.AddComponent<MeshFilter>().sharedMesh = part.Value.ToMesh(root.name + "_" + part.Key);
                Material? look = KwDockLooks.Of(part.Key, def.Tier);
                MeshRenderer renderer = drawn.AddComponent<MeshRenderer>();
                if (look != null)
                    renderer.sharedMaterial = look;
            }
            def.Made.Dress?.Invoke(root);
            return root;
        }

        /// <summary>Its boxes on the piece's look (part of the def's <see cref="KwDockDef.Fit"/>, on every peer).</summary>
        public void Box(GameObject piece, GameObject look)
        {
            foreach ((Vector3 min, Vector3 max) in Boxes)
            {
                if (!Solid)
                {
                    KwDockModel.HitBox(look.transform, "hit_box", (min + max) / 2f, max - min);
                    continue;
                }
                GameObject box = new GameObject("col_box") { layer = piece.layer };
                box.transform.SetParent(look.transform, false);
                BoxCollider collider = box.AddComponent<BoxCollider>();
                (collider.center, collider.size) = ((min + max) / 2f, max - min);
            }
        }
    }
}
