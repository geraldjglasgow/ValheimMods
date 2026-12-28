using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Pages from creatures (features/casters.md, "The spellbook", "Where pages come from"): a creature a player killed
    /// (<see cref="ByPlayer"/>) drops a page 5% of the time with two stars or more (the game's level, or Elite
    /// Creatures Reborn's own stars from the key it publishes in the creature's ZDO when higher), else 0.5% of the time, 2%
    /// in the Meadows (no dungeon and few chests there, so a new caster would hardly find a first page); the page from
    /// <see cref="PageDrops"/>. A boss drops its own instead (<see cref="BossPages"/>); a tame or a player none. Added to the
    /// game's drop list (<c>CharacterDrop.GenerateDropList</c>, made once per death on the
    /// creature's owner: dropped at once, or kept in the ragdoll's ZDO and dropped when it goes), so the page drops with the
    /// game's own loot for every player. Only while the switch is on.
    /// </summary>
    [HarmonyPatch(typeof(CharacterDrop), nameof(CharacterDrop.GenerateDropList))]
    public static class CreaturePages
    {
        private const float EliteChance = 0.05f;
        private const float AnyChance = 0.005f;
        private const float MeadowsChance = 0.02f;
        private const int MeadowsTier = 1;
        private const int EliteStars = 2;
        /// <summary>Elite Creatures Reborn's star count in the creature's ZDO (its <c>TraitKeys.Stars</c>), read only.</summary>
        private const string RebornStars = "ecr_stars";

        [HarmonyPostfix]
        private static void Postfix(CharacterDrop __instance, List<KeyValuePair<GameObject, int>> __result)
        {
            if (CastersSettings.On && __result != null)
                CasterSafe.Run("creature pages", () => Add(__instance.m_character, __result));
        }

        private static void Add(Character creature, List<KeyValuePair<GameObject, int>> drops)
        {
            if (creature == null || creature.IsPlayer() || creature.IsTamed())
                return;
            if (creature.IsBoss())
            {
                BossPages.Add(creature, drops);
                return;
            }
            Vector3 at = creature.transform.position;
            if (!ByPlayer(creature) || !PageDrops.Roll(Chance(creature, at)))
                return;
            GameObject page = PageDrops.Pick(at);
            if (page != null)
                drops.Add(new KeyValuePair<GameObject, int>(page, 1));
        }

        private static float Chance(Character creature, Vector3 at)
        {
            if (Stars(creature) >= EliteStars)
                return EliteChance;
            return PageDrops.Tier(at) == MeadowsTier ? MeadowsChance : AnyChance;
        }

        /// <summary>
        /// A player's kill: their hit was the last, or fire, spirit or poison finished what a player had hurt. Those burn on
        /// as hits of their own that name no attacker (<c>SE_Burning</c>, <c>SE_Poison</c>, read 2026-12-25), and half of
        /// every wand's damage is spirit, so without this many of a caster's own kills would count for nobody. The game
        /// counts the players who hurt a creature in its ZDO (<c>ZDOVars.s_attackers</c>).
        /// </summary>
        private static bool ByPlayer(Character creature)
        {
            HitData last = creature.m_lastHit;
            if (last == null)
                return false;
            if (last.GetAttacker() is Player)
                return true;
            bool burning = last.m_hitType == HitData.HitType.Burning || last.m_hitType == HitData.HitType.Poisoned;
            ZDO zdo = burning && creature.m_nview != null ? creature.m_nview.GetZDO() : null;
            return zdo != null && zdo.GetInt(ZDOVars.s_attackers) > 0;
        }

        private static int Stars(Character creature)
        {
            ZDO zdo = creature.m_nview != null ? creature.m_nview.GetZDO() : null;
            return Mathf.Max(creature.GetLevel() - 1, zdo != null ? zdo.GetInt(RebornStars) : 0);
        }
    }
}
