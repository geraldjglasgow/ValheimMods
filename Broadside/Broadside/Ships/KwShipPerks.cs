using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What a launched ship's materials earn it besides its health (<see cref="KwShipStats"/>: more for a higher tier), by
    /// the hull's average biome tier (Meadows 0 to Deep North 7):
    /// <list type="bullet">
    /// <item>the Ashlands sea burns it less (<see cref="Burn"/>): all of the game's burning for a Meadows or Black Forest
    /// hull, 90% Swamp, 80% Mountains, 60% Plains, 35% Mistlands, none for an Ashlands or Deep North hull (which is then Ashlands-ready,
    /// as the game's own drakkar: no burning, no flames), in between for a mixed one. The game burns a ship once a second,
    /// 1 to 30 by how far into the Ashlands sea it is (<c>Ship.TakeAshlandsDamage</c>); the ship's step passes it its time
    /// scaled by the share (<see cref="ShareOf"/>), so it burns that much less often.</item>
    /// <item>fire hurts it less (<see cref="Fire"/>, its wear's fire modifier): the karve's own for Meadows and Black Forest,
    /// slightly resistant for Swamp and Mountains, resistant for Plains and Mistlands, very resistant for Ashlands and the Deep North.</item>
    /// <item>frost hurts it less (<see cref="Frost"/>): slightly resistant from the Mountains, resistant from the Mistlands,
    /// very resistant for the Deep North.</item>
    /// </list>
    /// A ship set Ashlands-ready on <c>KW_ship</c> itself (ShipConfig) stays so whatever its hull.
    /// Set from the stats on every peer (the burning and the hits land on the ship's owner); the helm's hover lists them
    /// with the cargo and the anchor (<see cref="KwShipCard"/>).
    /// </summary>
    public sealed class KwShipPerks : MonoBehaviour
    {
        private static ZNetScene? scene;
        private static Ship? prefab;

        private static readonly float[] Burns = { 1f, 1f, 0.9f, 0.8f, 0.6f, 0.35f, 0f, 0f };

        private static readonly HitData.DamageModifier?[] Fires =
        {
            null, null, HitData.DamageModifier.SlightlyResistant, HitData.DamageModifier.SlightlyResistant,
            HitData.DamageModifier.Resistant, HitData.DamageModifier.Resistant, HitData.DamageModifier.VeryResistant, HitData.DamageModifier.VeryResistant,
        };

        private static readonly HitData.DamageModifier?[] Frosts =
        {
            null, null, null, HitData.DamageModifier.SlightlyResistant, HitData.DamageModifier.SlightlyResistant,
            HitData.DamageModifier.Resistant, HitData.DamageModifier.Resistant, HitData.DamageModifier.VeryResistant,
        };

        /// <summary>The share of the Ashlands sea's burning this ship takes.</summary>
        public float Share { get; private set; } = 1f;

        /// <summary>The hull's average tier, its health and its fire modifier, as set.</summary>
        public float Tier { get; private set; }
        public float Health { get; private set; }
        public HitData.DamageModifier FireModifier { get; private set; }

        /// <summary>The share of the Ashlands sea's burning a hull of this average tier takes (between the tiers' shares).</summary>
        public static float Burn(float tier)
        {
            float t = Mathf.Clamp(tier, 0f, Burns.Length - 1);
            int low = Mathf.Min((int)t, Burns.Length - 2);
            return Mathf.Lerp(Burns[low], Burns[low + 1], t - low);
        }

        /// <summary>The fire modifier of a hull of this average tier (its nearest tier's); null keeps the ship's own.</summary>
        public static HitData.DamageModifier? Fire(float tier) => Fires[Mathf.Clamp(Mathf.RoundToInt(tier), 0, Fires.Length - 1)];

        /// <summary>The frost modifier of a hull of this average tier, as <see cref="Fire"/>.</summary>
        public static HitData.DamageModifier? Frost(float tier) => Frosts[Mathf.Clamp(Mathf.RoundToInt(tier), 0, Frosts.Length - 1)];

        /// <summary>The perks onto the game's ship and its wear (from <see cref="KwShipStats.Apply"/>).</summary>
        public static void Apply(Ship ship, WearNTear? wear, KwShipStats stats)
        {
            if (!ship.TryGetComponent(out KwShipPerks perks))
                perks = ship.gameObject.AddComponent<KwShipPerks>();
            (perks.Share, perks.Tier, perks.Health) = (stats.AshlandsBurn, stats.Materials, stats.Health);
            ship.m_ashlandsReady = perks.Share <= 0.001f || PrefabReady();
            if (wear != null && stats.Fire is HitData.DamageModifier fire)
                wear.m_damages.m_fire = fire;
            if (wear != null && Frost(stats.Materials) is HitData.DamageModifier frost)
                wear.m_damages.m_frost = frost;
            perks.FireModifier = wear != null ? wear.m_damages.m_fire : HitData.DamageModifier.Normal;
        }

        // Whether KW_ship's own Ship is Ashlands-ready (ShipConfig's AshlandsOceanDamage off writes it there and on the loaded
        // ships; read again here, as every load and edit at sea sets the field).
        private static bool PrefabReady()
        {
            if (scene != ZNetScene.instance || prefab == null)
            {
                scene = ZNetScene.instance;
                prefab = scene != null ? scene.GetPrefab(KwShipPrefab.Name)?.GetComponent<Ship>() : null;
            }
            return prefab != null && prefab.m_ashlandsReady;
        }

        /// <summary>The share of the Ashlands sea's burning a ship takes: its perks', or all of it.</summary>
        public static float ShareOf(Ship ship) => ship.TryGetComponent(out KwShipPerks perks) ? perks.Share : 1f;
    }
}
