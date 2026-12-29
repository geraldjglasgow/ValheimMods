using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// What the poured tar looks and sounds like where it lands, on this machine only: the burst of the tar blob's shot, then
    /// the flames, sparks and crackle of the game's burning houses, a handful of them round the spot. Only their particles and
    /// sound are borrowed, never the script that burns (what is hurt is decided once, by <see cref="TarHarm"/>) nor the house
    /// fire's glare, which never fades: a light of its own goes out with the flames.
    /// </summary>
    public sealed class TarFire : MonoBehaviour
    {
        private const string Splash = "fx_blobtar_tarball_hit", Fire = "HouseFire", Flames = "Particles/flames (1)", Sparks = "Particles/sparcs (1)", Crackle = "sfx_fire_loop";
        private const float Bright = 1.7f, Fade = 1.5f, Spread = 1.15f;
        private const int Heaps = 5;

        private readonly List<ParticleSystem> particles = new List<ParticleSystem>();
        private Light glow;
        private ZSFX crackle;
        private float dying = -1f;

        /// <summary>The tar bursting on the ground, once.</summary>
        public static void Burst(Vector3 at) => LocalCopy.Make(Splash, at, 9f);

        /// <summary>Burning tar on the ground until <see cref="Die"/>; null where nothing is drawn.</summary>
        public static TarFire Light(Vector3 at)
        {
            GameObject source = LocalCopy.Prefab(Fire);
            if (source == null)
                return null;
            GameObject root = new GameObject("ebp_tar_fire");
            root.transform.position = at;
            TarFire fire = root.AddComponent<TarFire>();
            for (int i = 0; i < Heaps; i++)
            {
                float turn = i * 2f * Mathf.PI / (Heaps - 1);
                Vector3 out_ = i == Heaps - 1 ? Vector3.zero : new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * Spread;
                Lend(source, Flames, root.transform, out_);
            }
            Lend(source, Sparks, root.transform, Vector3.zero);
            root.GetComponentsInChildren(fire.particles);
            Transform sound = Lend(source, Crackle, root.transform, Vector3.zero);
            fire.crackle = sound != null ? sound.GetComponent<ZSFX>() : null;
            fire.Glow();
            return fire;
        }

        private static Transform Lend(GameObject source, string part, Transform to, Vector3 at)
        {
            Transform from = source.transform.Find(part);
            if (from == null)
                return null;
            Transform copy = Instantiate(from.gameObject, to, false).transform;
            copy.localPosition = at + new Vector3(0f, 0.1f, 0f);
            return copy;
        }

        private void Glow()
        {
            GameObject lamp = new GameObject("light");
            lamp.transform.SetParent(transform, false);
            lamp.transform.localPosition = new Vector3(0f, 1.1f, 0f);
            glow = lamp.AddComponent<Light>();
            (glow.type, glow.color, glow.range, glow.intensity, glow.shadows) = (LightType.Point, new Color(1f, 0.55f, 0.22f), 9f, 0f, LightShadows.None);
        }

        private void Update()
        {
            if (dying >= 0f)
                dying += Time.deltaTime;
            float left = dying < 0f ? 1f : Mathf.Clamp01(1f - dying / Fade);
            float wanted = Bright * left * (0.8f + 0.4f * Mathf.PerlinNoise(Time.time * 7f, 0f));
            glow.intensity = Mathf.MoveTowards(glow.intensity, wanted, Time.deltaTime * 6f);
        }

        /// <summary>No new flames: it burns down and is gone.</summary>
        public void Die()
        {
            dying = 0f;
            if (crackle != null)
                crackle.FadeOut();
            foreach (ParticleSystem system in particles)
            {
                if (system != null)
                    system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            Destroy(gameObject, Fade * 2f);
        }
    }
}
