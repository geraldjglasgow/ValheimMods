using System.Collections.Generic;
using EliteBuildingPieces.Sets.Crossings;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// Makes the water in a basin (<see cref="Pool"/>) move: the game's water material stands still until it is told the time, which
    /// the game does for its own water only. Each piece has its own copy of the material, set up as the game's hot tub is, and is
    /// told the time while the player is near. Nothing on a dedicated server.
    /// </summary>
    public sealed class WaterLook : MonoBehaviour
    {
        private const string Tub = "piece_bathtub";
        private const float Near = 40f, LookEvery = 1f;
        private static readonly int Clock = Shader.PropertyToID("_WaterTime"), Depth = Shader.PropertyToID("_depth"), Wind = Shader.PropertyToID("_UseGlobalWind");

        private readonly List<Material> water = new List<Material>();
        private float next;
        private bool near;

        private void Start()
        {
            ZNetView view = GetComponent<ZNetView>();
            enabled = !RopeBridge.Headless && view != null && view.IsValid();
            if (!enabled)
                return;
            GameObject tub = ZNetScene.instance.GetPrefab(Tub);
            WaterVolume like = tub != null ? tub.GetComponentInChildren<WaterVolume>(true) : null;
            float deep = like != null && like.m_forceDepth >= 0f ? like.m_forceDepth : 0.1f;
            foreach (Transform part in transform)
            {
                if (!part.name.StartsWith(Pool.Node, System.StringComparison.Ordinal))
                    continue;
                foreach (Renderer renderer in part.GetComponentsInChildren<Renderer>(true))
                    water.Add(Still(renderer.material, deep, like != null && like.m_useGlobalWind));
            }
        }

        private static Material Still(Material own, float deep, bool wind)
        {
            own.SetFloatArray(Depth, new[] { deep, deep, deep, deep });
            own.SetFloat(Wind, wind ? 1f : 0f);
            return own;
        }

        private void Update()
        {
            if (Time.time >= next)
            {
                next = Time.time + LookEvery;
                Camera eye = Utils.GetMainCamera();
                near = eye != null && (eye.transform.position - transform.position).sqrMagnitude < Near * Near;
            }
            if (!near)
                return;
            foreach (Material one in water)
                one.SetFloat(Clock, WaterVolume.s_waterTime);
        }

        private void OnDestroy()
        {
            foreach (Material one in water)
                Destroy(one);
        }
    }
}
