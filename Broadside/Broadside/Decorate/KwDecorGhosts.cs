using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Broadside
{
    /// <summary>
    /// The layout's see-through previews: each decoration's drawn meshes (the renderers its piece shows, none of its
    /// colliders, lights, fire or sound) copied once into a hidden template in Broadside's see-through look
    /// (<see cref="KwPreview.Glass"/>), a template a decoration and wood, and copies of it stood where the layout puts each one, kept in a pool. When what
    /// shows changes only the difference moves: previews no longer shown go back to the pool at once, new ones are stood
    /// a few a frame (6 made or 24 taken from the pool), so a 64 m yard's hundred never stalls a frame. Only drawn, on this
    /// player's screen; on the ghost layer, so no ray of the reading or the game meets them. The one aimed at is lit
    /// (<see cref="Mark"/>).
    /// </summary>
    public static class KwDecorGhosts
    {
        private const int MakeAFrame = 6, TakeAFrame = 24;
        private static readonly Dictionary<string, GameObject> templates = new Dictionary<string, GameObject>();
        private static readonly Dictionary<string, List<GameObject>> pool = new Dictionary<string, List<GameObject>>();
        private static readonly Dictionary<KwDecorPlan, (GameObject Ghost, string Look)> shown = new Dictionary<KwDecorPlan, (GameObject Ghost, string Look)>();
        private static readonly Queue<KwDecorPlan> waiting = new Queue<KwDecorPlan>();
        private static readonly Dictionary<Material, Material> bright = new Dictionary<Material, Material>(), dull = new Dictionary<Material, Material>();
        private static readonly Color Aimed = new Color(1f, 0.82f, 0.3f, 0.9f);
        private static KwDecorPlan? marked;
        private static GameObject? lit;
        private static int layer = -2;

        private static int Layer => layer != -2 ? layer : layer = Mathf.Max(0, LayerMask.NameToLayer("ghost"));

        /// <summary>These and no others shown: the ones gone put back now, the new ones stood over the next frames.</summary>
        public static void Show(List<KwDecorPlan> plans)
        {
            HashSet<KwDecorPlan> wanted = new HashSet<KwDecorPlan>(plans);
            foreach (KwDecorPlan plan in new List<KwDecorPlan>(shown.Keys))
            {
                if (!wanted.Contains(plan) || shown[plan].Look != Look(plan))
                    Put(plan);
            }
            waiting.Clear();
            foreach (KwDecorPlan plan in plans)
            {
                if (!shown.ContainsKey(plan))
                    waiting.Enqueue(plan);
            }
        }

        // What a preview is a copy of: its decoration in its wood.
        private static string Look(KwDecorPlan plan) => plan.Kind.Name + "|" + plan.Wood.Id;

        /// <summary>A few more of the waiting previews stood, each frame.</summary>
        public static void Step()
        {
            (int made, int taken) = (0, 0);
            while (waiting.Count > 0 && made < MakeAFrame && taken < TakeAFrame)
            {
                KwDecorPlan plan = waiting.Dequeue();
                string look = Look(plan);
                bool pooled = Pool(look).Count > 0;
                GameObject ghost = Take(plan, look);
                ghost.transform.SetPositionAndRotation(plan.Position, plan.Rotation);
                // a lantern pole over a dock's piling drawn without its cairn; a pooled one set back for any other plan
                KwDockTrim.Set(ghost, KwDecorLights.Seated(plan));
                ghost.SetActive(true);
                shown[plan] = (ghost, look);
                (made, taken) = pooled ? (made, taken + 1) : (made + 1, taken);
            }
        }

        /// <summary>The one preview aimed at drawn in a warm bright look (null: none); the one before it as it was.</summary>
        public static void Mark(KwDecorPlan? plan)
        {
            if (plan == marked && (plan == null || lit != null))
                return;
            if (lit != null)
                Light(lit, false);
            marked = plan;
            lit = plan != null && shown.TryGetValue(plan, out var stood) ? stood.Ghost : null;
            if (lit != null)
                Light(lit, true);
        }

        // Its materials to their bright copies, each made once, or back.
        private static void Light(GameObject ghost, bool on)
        {
            foreach (MeshRenderer renderer in ghost.GetComponentsInChildren<MeshRenderer>(true))
            {
                Material[] materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                    materials[i] = on ? Bright(materials[i]) : dull.TryGetValue(materials[i], out Material was) ? was : materials[i];
                renderer.sharedMaterials = materials;
            }
        }

        private static Material Bright(Material look)
        {
            if (bright.TryGetValue(look, out Material made) && made != null)
                return made;
            made = new Material(look) { name = look.name + "_aimed", color = Aimed };
            dull[made] = look;
            return bright[look] = made;
        }

        /// <summary>Every preview put back in the pool.</summary>
        public static void Hide()
        {
            Mark(null);
            foreach (KwDecorPlan plan in new List<KwDecorPlan>(shown.Keys))
                Put(plan);
            waiting.Clear();
        }

        private static void Put(KwDecorPlan plan)
        {
            if (plan == marked)
                Mark(null);
            (GameObject ghost, string look) = shown[plan];
            shown.Remove(plan);
            if (ghost == null)
                return;
            ghost.SetActive(false);
            Pool(look).Add(ghost);
        }

        private static List<GameObject> Pool(string look)
        {
            if (!pool.TryGetValue(look, out List<GameObject> list))
                pool[look] = list = new List<GameObject>();
            return list;
        }

        // A pooled copy, or a new one from the template; a copy the scene took away is passed over.
        private static GameObject Take(KwDecorPlan plan, string look)
        {
            List<GameObject> free = Pool(look);
            while (free.Count > 0)
            {
                GameObject ghost = free[free.Count - 1];
                free.RemoveAt(free.Count - 1);
                if (ghost != null)
                    return ghost;
            }
            return Object.Instantiate(Template(plan.Kind, plan.Wood, look));
        }

        private static GameObject Template(KwDecorKind kind, KwPierKind wood, string look)
        {
            if (templates.TryGetValue(look, out GameObject made) && made != null)
                return made;
            GameObject root = new GameObject("BS_decor_ghost_" + look) { layer = Layer };
            root.SetActive(false);
            Object.DontDestroyOnLoad(root);
            Matrix4x4 toRoot = kind.Prefab.transform.worldToLocalMatrix;
            foreach (MeshRenderer renderer in kind.Prefab.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (Drawn(renderer, kind.Prefab.transform))
                    Copy(root.transform, renderer, toRoot * renderer.transform.localToWorldMatrix, wood);
            }
            return templates[look] = root;
        }

        // A renderer the placed piece shows: enabled, under parts all switched on.
        private static bool Drawn(MeshRenderer renderer, Transform root)
        {
            MeshFilter filter = renderer.GetComponent<MeshFilter>();
            if (!renderer.enabled || filter == null || filter.sharedMesh == null)
                return false;
            for (Transform part = renderer.transform; part != null && part != root; part = part.parent)
            {
                if (!part.gameObject.activeSelf)
                    return false;
            }
            return true;
        }

        private static void Copy(Transform root, MeshRenderer source, Matrix4x4 pose, KwPierKind wood)
        {
            GameObject part = new GameObject(source.name) { layer = Layer };
            part.transform.SetParent(root, false);
            part.transform.localPosition = pose.GetColumn(3);
            part.transform.localRotation = pose.rotation;
            part.transform.localScale = pose.lossyScale;
            part.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
            MeshRenderer drawn = part.AddComponent<MeshRenderer>();
            drawn.sharedMaterials = System.Array.ConvertAll(source.sharedMaterials, m => Glass(m != null ? KwDockWoodLook.In(m, wood) : m!));
            (drawn.shadowCastingMode, drawn.receiveShadows) = (ShadowCastingMode.Off, false);
        }

        // The see-through look of a material that has a main texture; a plain see-through one otherwise.
        private static Material Glass(Material material)
        {
            Material? solid = material != null && material.HasProperty("_MainTex") ? material : null;
            return KwPreview.Glass(solid ?? Plain()) ?? Plain();
        }

        private static Material? plain;

        private static Material Plain()
        {
            if (plain != null)
                return plain;
            Shader shader = Shader.Find("Sprites/Default") ?? Shader.Find("UI/Default");
            plain = new Material(shader) { color = new Color(1f, 1f, 1f, 0.4f), renderQueue = 3000 };
            return plain;
        }
    }
}
