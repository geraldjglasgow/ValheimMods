using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A sea chest's perks put on its prefab from its def (<see cref="KwCrateDef"/>): its health; rain and sea water leaving it
    /// alone; fire, embers, the Ashlands' ash and lava leaving it alone; its floating free of a wreck
    /// (<see cref="KwChestAfloat"/>) and its lock (<see cref="KwCrewLock"/>). How far it may be dropped is read from the def as
    /// a crane lets it go (<see cref="KwCrateBreak"/>). The game's own fields and copies of components, the same on every peer.
    /// </summary>
    public static class KwChestPerks
    {
        public static void Give(GameObject chest, KwCrateDef def)
        {
            if (chest.TryGetComponent(out WearNTear wear))
                Harden(wear, def);
            if (def.Floats)
                chest.AddComponent<KwChestAfloat>();
            if (def.Locks)
                chest.AddComponent<KwCrewLock>();
        }

        private static void Harden(WearNTear wear, KwCrateDef def)
        {
            if (def.Health > 0f)
                wear.m_health = def.Health;
            if (def.Weatherproof)
                wear.m_noRoofWear = false;
            if (!def.Fireproof)
                return;
            (wear.m_burnable, wear.m_ashDamageImmune) = (false, true);
            wear.m_damages.m_fire = HitData.DamageModifier.Immune;
        }
    }
}
