using UnityEngine;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// What a turning waterwheel sounds and looks like: the raft's creaking timber at the axle, its lapping water and its
    /// foam rings where the paddles go in, all borrowed from the game's raft, quieter and smaller. Made the first time the
    /// wheel turns, on each player's own game, and switched on and off with it. A part the raft no longer has is left out.
    /// </summary>
    public sealed class WheelEffects : MonoBehaviour
    {
        private const string Raft = "Raft", Creak = "WaterEffects/InWaterSounds/Decksound", Lapping = "WaterEffects/WakeSounds/speedo", Foam = "WaterEffects/WaterSurface/vfx_water_surface";
        private const float OverWater = 0.04f;
        private Transform foam;

        public static WheelEffects Make(Transform wheel)
        {
            GameObject root = new GameObject("ebp_wheel_effects");
            root.SetActive(false);
            root.transform.SetParent(wheel, false);
            WheelEffects effects = root.AddComponent<WheelEffects>();
            GameObject raft = ZNetScene.instance.GetPrefab(Raft);
            if (raft == null)
                return effects;
            Sound(raft, Creak, root.transform, WheelShape.Axle, 0.35f, 0.75f);
            Sound(raft, Lapping, root.transform, 0.6f, 0.3f, 0.9f);
            effects.foam = Rings(raft, root.transform);
            return effects;
        }

        /// <summary>Keeps the foam on the water as the waves go by.</summary>
        public void Float(float surface)
        {
            if (foam != null)
                foam.position = new Vector3(foam.position.x, surface + OverWater, foam.position.z);
        }

        private static void Sound(GameObject raft, string part, Transform parent, float height, float volume, float pitch)
        {
            GameObject copy = Borrow(raft, part, parent, height);
            if (copy == null || !copy.TryGetComponent(out AudioSource source))
                return;
            (source.volume, source.pitch, source.minDistance, source.maxDistance) = (volume, pitch, 2f, 16f);
            (source.loop, source.playOnAwake) = (true, true);
        }

        private static Transform Rings(GameObject raft, Transform parent)
        {
            GameObject copy = Borrow(raft, Foam, parent, 0.5f);
            if (copy == null || !copy.TryGetComponent(out ParticleSystem rings))
                return null;
            ParticleSystem.MainModule main = rings.main;
            main.startSizeMultiplier = 2.4f;
            ParticleSystem.EmissionModule emission = rings.emission;
            emission.rateOverTimeMultiplier = 4f;
            return copy.transform;
        }

        private static GameObject Borrow(GameObject raft, string part, Transform parent, float height)
        {
            Transform source = raft.transform.Find(part);
            if (source == null)
                return null;
            GameObject copy = Instantiate(source.gameObject, parent, false);
            copy.transform.localPosition = new Vector3(0f, height, 0f);
            copy.SetActive(true);
            return copy;
        }
    }
}
