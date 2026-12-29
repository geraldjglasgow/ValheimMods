using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// Makes the copy of the game's hanging brazier burn as a chandelier. The game's Fireplace stays and does the work
    /// (fuel, going out, rain, the state every peer sees); the brazier's coals, great flame, smoke, crackle, heat and
    /// burning touch go. Each candle gets the game's candle flame, and one light in their middle serves them all.
    /// </summary>
    public static class ChandelierLight
    {
        /// <summary>
        /// The brazier's children that stay: what it shows while it burns, in the dry and in the wet, and the mark of a
        /// player's base round it.
        /// </summary>
        public static readonly string[] Keep = { "_enabled", "_enabled_high", "_enabled_low", "PlayerBase" };

        private const string Lamp = "Point light", CandlePrefab = "Candle_resin", CandleFlame = "high/vfx";
        private const string BlueTorch = "piece_groundtorch_blue", BlueFlame = "_enabled/fx_Torch_Blue";
        private static readonly Color warm = new Color(1f, 0.68f, 0.36f), cool = new Color(0.62f, 0.82f, 1f);

        public static void Warm(GameObject piece, IEnumerable<Vector3> flames)
        {
            Burn(piece, "Resin");
            Flames(piece, flames, false);
            Light(piece, warm, 2f, 11f);
        }

        /// <summary>Greydwarf eyes burn blue here, as in the game's blue torches.</summary>
        public static void Cool(GameObject piece, IEnumerable<Vector3> flames)
        {
            Burn(piece, "GreydwarfEye");
            Flames(piece, flames, true);
            Light(piece, cool, 2.4f, 15f);
        }

        // The cover check looks half a metre up for a lid on the fire and would find the chandelier's own chain.
        private static void Burn(GameObject piece, string fuel)
        {
            Fireplace fire = piece.GetComponent<Fireplace>();
            GameObject item = ScenePrefabs.Find(fuel);
            if (item != null)
                fire.m_fuelItem = item.GetComponent<ItemDrop>();
            fire.m_name = piece.GetComponent<Piece>().m_name;
            fire.m_disableCoverCheck = true;
            (fire.m_igniteInterval, fire.m_igniteChance) = (0f, 0f);
            fire.m_smokeSpawner = null;
            // Comfort while it burns bright, like the brazier's: not while it gutters in the wet.
            piece.GetComponent<Piece>().m_comfortObject = fire.m_enabledObjectHigh;
            foreach (string state in new[] { Keep[0], Keep[1], Keep[2] })
                Empty(piece.transform.Find(state));
        }

        // All but the light.
        private static void Empty(Transform state)
        {
            state.localPosition = Vector3.zero;
            for (int i = state.childCount - 1; i >= 0; i--)
            {
                if (state.GetChild(i).name != Lamp)
                    Object.DestroyImmediate(state.GetChild(i).gameObject);
            }
        }

        // A dedicated server has nobody to show flames to.
        private static void Flames(GameObject piece, IEnumerable<Vector3> flames, bool blue)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
                return;
            GameObject candle = ScenePrefabs.Find(CandlePrefab);
            Transform flame = candle != null ? candle.transform.Find(CandleFlame) : null;
            if (flame == null)
            {
                Plugin.Log.LogWarning($"EliteBuildingPieces: the game's {CandlePrefab} has no {CandleFlame}: {piece.name} burns without flames");
                return;
            }
            Transform burning = piece.transform.Find(Keep[0]);
            foreach (Vector3 tip in flames)
            {
                Transform one = Object.Instantiate(flame, burning, false);
                (one.name, one.localPosition, one.localScale) = ("flame", tip, one.localScale * ChandelierParts.FlameScale);
                foreach (ParticleSystem particles in one.GetComponentsInChildren<ParticleSystem>(true))
                {
                    ParticleSystem.MainModule main = particles.main;
                    main.scalingMode = ParticleSystemScalingMode.Hierarchy;
                    if (blue)
                        Blue(particles);
                }
            }
        }

        // The game's flame shader takes its two colours from the particles' custom data: the blue torch's own are used.
        private static void Blue(ParticleSystem particles)
        {
            GameObject torch = ScenePrefabs.Find(BlueTorch);
            Transform flame = torch != null ? torch.transform.Find(BlueFlame) : null;
            if (flame == null || !flame.TryGetComponent(out ParticleSystem from))
                return;
            ParticleSystem.CustomDataModule to = particles.customData, blue = from.customData;
            to.SetColor(ParticleSystemCustomData.Custom1, blue.GetColor(ParticleSystemCustomData.Custom1));
            to.SetColor(ParticleSystemCustomData.Custom2, blue.GetColor(ParticleSystemCustomData.Custom2));
        }

        // The dry light in full; in the wet, a guttering one.
        private static void Light(GameObject piece, Color color, float strength, float reach)
        {
            Shine(piece.transform.Find(Keep[1] + "/" + Lamp), color, strength, reach);
            Shine(piece.transform.Find(Keep[2] + "/" + Lamp), color, strength * 0.6f, reach * 0.4f);
        }

        private static void Shine(Transform lamp, Color color, float strength, float reach)
        {
            if (lamp == null || !lamp.TryGetComponent(out Light light))
                return;
            lamp.localPosition = new Vector3(0f, 0.3f, 0f);
            (light.color, light.intensity, light.range) = (color, strength, reach);
            if (lamp.TryGetComponent(out LightFlicker flicker))
                flicker.m_movement = 0.02f;
        }
    }

    /// <summary>
    /// The scene's prefabs while the pieces are being made, for what a piece takes from another of the game's (its fuel,
    /// a candle's flame). Runs before the pieces are made in the same ZNetScene.Awake.
    /// </summary>
    [HarmonyPatch(typeof(ZNetScene), nameof(ZNetScene.Awake))]
    public static class ScenePrefabs
    {
        private static List<GameObject> all;

        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        private static void Prefix(ZNetScene __instance) => all = __instance.m_prefabs;

        public static GameObject Find(string name) => all?.Find(p => p != null && p.name == name);
    }
}
