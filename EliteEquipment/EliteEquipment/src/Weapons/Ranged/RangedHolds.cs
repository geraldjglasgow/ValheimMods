using System;
using System.Collections.Generic;
using EliteEquipment.Casters;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// Every player with one of our crossbows or throwing knives in hand, on every machine that draws (never a dedicated
    /// server): what they hold is looked up from what the game already shares (the hand items' hashes) and moved after each
    /// pose and before each physics step. A player without either costs two number look-ups a frame. What is put away is let go
    /// the moment the game changes the hand items, before any weapon of another mod's can take the animator over
    /// (EliteCreaturesPack's Bone Crossbow and greataxe put their own controller in).
    /// </summary>
    public static class RangedHolds
    {
        private static readonly bool Headless = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;
        private static readonly Dictionary<Player, IRangedHold> holds = new Dictionary<Player, IRangedHold>();
        private static readonly Action<Player> step = Step;
        private static readonly Action<Player> pace = Pace;
        private static readonly Action<VisEquipment> changed = Changed;

        [HarmonyPatch(typeof(Player), "LateUpdate")]
        private static class Late
        {
            [HarmonyPostfix]
            private static void Postfix(Player __instance)
            {
                if (!Headless)
                    CasterSafe.Run("crossbows and throwing knives", step, __instance);
            }
        }

        [HarmonyPatch(typeof(Player), "FixedUpdate")]
        private static class Fixed
        {
            [HarmonyPostfix]
            private static void Postfix(Player __instance)
            {
                if (!Headless && holds.Count > 0)
                    CasterSafe.Run("crossbow reload", pace, __instance);
            }
        }

        [HarmonyPatch(typeof(VisEquipment), nameof(VisEquipment.CustomUpdate))]
        private static class Worn
        {
            [HarmonyPostfix]
            private static void Postfix(VisEquipment __instance)
            {
                if (holds.Count > 0)
                    CasterSafe.Run("crossbows and throwing knives put away", changed, __instance);
            }
        }

        [HarmonyPatch(typeof(Player), "OnDestroy")]
        private static class Gone
        {
            [HarmonyPostfix]
            private static void Postfix(Player __instance) => holds.Remove(__instance);
        }

        /// <summary>The knives in this player's hand, if any.</summary>
        public static KnifeHold Knives(Player player) => holds.TryGetValue(player, out IRangedHold hold) ? hold as KnifeHold : null;

        private static void Changed(VisEquipment worn)
        {
            foreach (KeyValuePair<Player, IRangedHold> held in holds)
            {
                if (held.Key == null || held.Key.m_visEquipment != worn)
                    continue;
                if (!held.Value.Still())
                {
                    holds.Remove(held.Key);
                    held.Value.End();
                }
                return;
            }
        }

        private static void Step(Player player)
        {
            if (!holds.TryGetValue(player, out IRangedHold hold))
            {
                hold = Held(player);
                if (hold == null)
                    return;
                holds[player] = hold;
            }
            hold.Step();
        }

        private static void Pace(Player player)
        {
            if (holds.TryGetValue(player, out IRangedHold hold))
                hold.Pace(Time.fixedDeltaTime);
        }

        private static IRangedHold Held(Player player)
        {
            VisEquipment vis = player.m_visEquipment;
            if (vis == null || player.m_animator == null || player.m_nview == null || !player.m_nview.IsValid())
                return null;
            CrossbowSet crossbow = CrossbowSets.Find(vis.m_currentLeftItemHash);
            if (crossbow != null)
                return new CrossbowHold(player, crossbow);
            KnifeSet knife = KnifeSets.Find(vis.m_currentRightItemHash);
            return knife != null ? new KnifeHold(player, knife) : null;
        }
    }
}
