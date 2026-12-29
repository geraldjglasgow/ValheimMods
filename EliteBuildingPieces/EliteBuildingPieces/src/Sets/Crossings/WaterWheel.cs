using System.Collections.Generic;
using HarmonyLib;
using PatchGuard;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// The waterwheel's work: it turns while its lowest paddles stand in water and its axle is out of it, and while it turns
    /// the windmills near it have at least a good breeze (<see cref="WheelPowerPatch"/>). The water is taken at its calm
    /// level, never the waves', so waves cannot stop and start it; that level and the piece's place are the same on every
    /// peer, so each works out the same answer for itself and nothing is saved or sent. The turning, the sounds and the
    /// foam are each player's own; a dedicated server only knows whether it turns, for the mills it runs.
    /// </summary>
    public sealed class WaterWheel : MonoBehaviour, Hoverable
    {
        /// <summary>How far its power reaches, and the least power it gives a mill (1: a full storm).</summary>
        public const float Reach = 10f, Power = 0.6f;

        // With the clock seen from the front (negative about z): that way the buckets go down with their open sides up.
        private const float Speed = -18f, SpinUp = 6f, LookEvery = 5f, Dip = 0.15f, AxleClear = 0.2f;
        private const float NoWater = -10000f;
        private static readonly List<WaterWheel> loaded = new List<WaterWheel>();
        private static readonly Collider[] found = new Collider[16];
        private static readonly List<Piece> near = new List<Piece>();

        private enum Water { None, Right, Deep }

        private ZNetView view;
        private Transform wheel;
        private WheelEffects effects;
        private WaterVolume volume;
        private Water water;
        private float speed, angle, nextText;
        private string hover = "";

        /// <summary>What the copy of the game's pole gets: the wheel's work, its place on the river bed, no harm from wet.</summary>
        public static void Dress(GameObject piece)
        {
            piece.AddComponent<WaterWheel>();
            Piece own = piece.GetComponent<Piece>();
            (own.m_clipEverything, own.m_extraPlacementDistance) = (true, 3);
            WearNTear wear = piece.GetComponent<WearNTear>();
            (wear.m_noRoofWear, wear.m_autoCreateFragments) = (false, true);
        }

        private void Awake()
        {
            view = GetComponent<ZNetView>();
            wheel = transform.Find(WheelShape.Wheel);
            enabled = view != null && view.IsValid();
            if (!enabled)
                return;
            loaded.Add(this);
            InvokeRepeating(nameof(Look), Random.Range(0.3f, 0.8f), LookEvery);
            enabled = !RopeBridge.Headless;
        }

        private void OnDestroy() => loaded.Remove(this);

        /// <summary>The power the turning wheels near a mill give it; 0 for none.</summary>
        public static float PowerAt(Vector3 mill)
        {
            foreach (WaterWheel one in loaded)
            {
                if (one.water == Water.Right && (one.transform.position - mill).sqrMagnitude <= Reach * Reach)
                    return Power;
            }
            return 0f;
        }

        private void Look()
        {
            water = Judge();
            if (RopeBridge.Headless)
                return;
            if (water == Water.Right && effects == null)
                effects = Guard.Run("Waterwheel", WheelEffects.Make, transform);
            if (effects != null)
                effects.gameObject.SetActive(water == Water.Right);
        }

        private Water Judge()
        {
            Vector3 foot = transform.position, low = foot + Vector3.up * (WheelShape.Axle - WheelShape.Radius + Dip);
            float level = Calm(low);
            if (level < low.y || (Heightmap.GetHeight(low, out float ground) && ground > level))
                return Water.None;
            return level > foot.y + WheelShape.Axle - AxleClear ? Water.Deep : Water.Right;
        }

        // The water's level at a point without its waves.
        private float Calm(Vector3 point)
        {
            float level = NoWater;
            int count = Physics.OverlapSphereNonAlloc(point, 0f, found, LayerMask.GetMask("WaterVolume"));
            for (int i = 0; i < count; i++)
            {
                if (found[i].TryGetComponent(out WaterVolume here) && here.transform.position.y + here.m_surfaceOffset > level)
                    (volume, level) = (here, here.transform.position.y + here.m_surfaceOffset);
            }
            return level;
        }

        private void Update()
        {
            float target = water == Water.Right ? Speed : 0f;
            if (speed == 0f && target == 0f)
                return;
            speed = Mathf.MoveTowards(speed, target, SpinUp * Time.deltaTime);
            angle = Mathf.Repeat(angle + speed * Time.deltaTime, 360f);
            wheel.localRotation = Quaternion.Euler(0f, 0f, angle);
            if (effects != null && volume != null)
                effects.Float(volume.GetWaterSurface(transform.position));
        }

        public string GetHoverName() => Lang.Get("ebp_crossings_wheel");

        public float GetHoverOffset() => 0f;

        public string GetHoverText()
        {
            if (Time.time >= nextText)
            {
                nextText = Time.time + 1f;
                hover = GetHoverName() + "\n" + State();
            }
            return hover;
        }

        private string State()
        {
            if (water != Water.Right)
                return Lang.Get(water == Water.Deep ? "ebp_crossings_wheel_deep" : "ebp_crossings_wheel_dry");
            near.Clear();
            Piece.GetAllPiecesInRadius(transform.position, Reach, near);
            int mills = near.FindAll(p => p.GetComponent<Windmill>() != null).Count;
            near.Clear();
            return mills > 0 ? Lang.Format("ebp_crossings_wheel_drives", mills) : Lang.Format("ebp_crossings_wheel_idle", Reach);
        }
    }

    /// <summary>
    /// A turning waterwheel is wind enough for the windmills near it, however still the air and however they are walled in.
    /// Everything that runs on a windmill (its sails and stones, and the Smelter that names it) asks here.
    /// </summary>
    [HarmonyPatch(typeof(Windmill), nameof(Windmill.GetPowerOutput))]
    public static class WheelPowerPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Windmill __instance, ref float __result)
        {
            if (__result < WaterWheel.Power)
                __result = Mathf.Max(__result, WaterWheel.PowerAt(__instance.transform.position));
        }
    }
}
