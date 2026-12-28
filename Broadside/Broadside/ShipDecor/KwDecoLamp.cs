using BundlePrefabs;
using LocalEffects;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A ship lantern's light, as the dock lantern's (<see cref="KwDockLantern"/>): a small flame and a warm light at the
    /// model's <c>light</c> point, lit from dusk to dawn by the game's own night, which every peer shares, so nothing is kept
    /// or sent; its reach, brightness and the flame's room its own. The light casts no shadow and keeps the game's light limit
    /// (<see cref="LightLod"/>), so a ship full of lanterns costs no more light than the game allows. Looked at every two
    /// seconds by a timer, never each frame. Made on each screen as the piece wakes; nothing on a dedicated server or a ghost.
    /// </summary>
    public sealed class KwDecoLamp : MonoBehaviour
    {
        private const string Torch = "piece_walltorch", Flames = "fx_Torch_Basic";
        private const float Every = 2f, Near = 40f, AfterGlass = 1f, TorchRoom = 0.85f;
        private static readonly Color Candle = new Color(1f, 0.72f, 0.42f);
        private static bool warned;

        /// <summary>How far it lights and how brightly, and how wide its flame may be, metres; set on the bench copy.</summary>
        public float Range = 7f, Brightness = 1.3f, Inside = 0.15f;

        private GameObject? flame, lamp;
        private bool lit;

        /// <summary>Put on a lantern's piece (<see cref="KwDecoDef.Fit"/>); one that hangs swings as well.</summary>
        public static void Fit(GameObject piece, float range, float brightness, float inside, bool swings)
        {
            KwDecoLamp made = piece.AddComponent<KwDecoLamp>();
            (made.Range, made.Brightness, made.Inside) = (range, brightness, inside);
            if (swings)
                piece.AddComponent<KwDecoSwing>();
        }

        private void Start()
        {
            ZNetView? view = GetComponent<ZNetView>();
            Transform? point = KwIcons.CanRender ? GameMaterials.Find(transform, KwDecoLampShapes.Light) : null;
            if (point == null || view == null || view.GetZDO() == null)
                return;
            lamp = Lamp(point);
            flame = Guard.Run("Broadside ship lantern flame", static (at, l) => l.Flame(at), point, this);
            // the opposite of now first, so the first look always switches both
            lit = !EnvMan.IsNight();
            InvokeRepeating(nameof(Look), 0f, Every);
        }

        // A throw is reported once and stops this lantern's timer, rather than every two seconds.
        private void Look()
        {
            bool night = EnvMan.IsNight();
            if (night == lit)
                return;
            try
            {
                Guard.Run("Broadside ship lantern", static (l, n) => l.Switch(n), this, night);
            }
            catch (System.Exception)
            {
                CancelInvoke(nameof(Look));
            }
        }

        private void Switch(bool night)
        {
            lit = night;
            lamp!.SetActive(night);
            if (flame == null)
                return;
            flame.SetActive(night);
            ParticleSystem? burning = night ? flame.GetComponentInChildren<ParticleSystem>() : null;
            if (burning != null)
                burning.Play(true);
        }

        // The wall torch's flames made small enough for the glass, switched off, drawn after the glass round them.
        private GameObject? Flame(Transform point)
        {
            GameObject? made = LocalEffect.AttachScaled(Source(), point, point.position, endless: true, Inside / TorchRoom);
            if (made == null)
                return null;
            made.SetActive(false);
            made.transform.localRotation = Quaternion.identity;
            foreach (ParticleSystem system in made.GetComponentsInChildren<ParticleSystem>(true))
                Within(system);
            foreach (ParticleSystemRenderer drawn in made.GetComponentsInChildren<ParticleSystemRenderer>(true))
                drawn.sortingFudge -= AfterGlass;
            return made;
        }

        // The wall torch's flames, under the object its Fireplace shows while lit; null, warned once, without them.
        private static GameObject? Source()
        {
            GameObject? torch = ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(Torch) : null;
            Fireplace? fire = torch != null ? torch.GetComponent<Fireplace>() : null;
            Transform? flames = fire != null && fire.m_enabledObject != null ? fire.m_enabledObject.transform.Find(Flames) : null;
            if (flames == null && !warned)
            {
                warned = true;
                Log.Warn($"Broadside: the game's {Torch} has no {Flames}; ship lanterns light without a flame.");
            }
            return flames != null ? flames.gameObject : null;
        }

        // No particle wider than the lantern's inside.
        private void Within(ParticleSystem system)
        {
            ParticleSystem.MainModule main = system.main;
            ParticleSystem.MinMaxCurve size = main.startSize;
            if (size.mode == ParticleSystemCurveMode.Constant)
                size.constant = Mathf.Min(size.constant, Inside);
            else if (size.mode == ParticleSystemCurveMode.TwoConstants)
                (size.constantMin, size.constantMax) = (Mathf.Min(size.constantMin, Inside), Mathf.Min(size.constantMax, Inside));
            main.startSize = size;
        }

        // The candle's light, made switched off: its LightLod and LightFlicker read it when it first comes on.
        private GameObject Lamp(Transform point)
        {
            GameObject made = new GameObject("lamp_light");
            made.SetActive(false);
            made.transform.SetParent(point, false);
            Light light = made.AddComponent<Light>();
            (light.type, light.color, light.range, light.intensity, light.shadows) = (LightType.Point, Candle, Range, Brightness, LightShadows.None);
            LightLod lod = made.AddComponent<LightLod>();
            (lod.m_lightDistance, lod.m_shadowLod) = (Near, false);
            LightFlicker flicker = made.AddComponent<LightFlicker>();
            (flicker.m_flickerIntensity, flicker.m_flickerSpeed, flicker.m_movement, flicker.m_fadeInDuration) = (0.08f, 6f, 0.004f, 1.5f);
            return made;
        }
    }
}
