using EliteEquipment.Casters;
using HarmonyLib;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// The throws themselves. The game picks the throw as it picks a sword's swing (a three-level chained attack on the upper
    /// body's cast state, whose own trigger <see cref="WandAnimations"/> holds back), and the clip's <c>Hit</c> throws the
    /// knife: a projectile that uses one up. When a throw starts, the thrower's machine tells every player near which
    /// (<see cref="KnifeHold.Begin"/>). The secondary attack is a fan: the game throws the middle knife, and the two beside it
    /// follow in the same moment, as many as are left, each its own knife. Where the player's animator is not one we can put
    /// clips in (another mod's), the game's own bomb throw plays instead and everything still works.
    /// </summary>
    public static class KnifeAttack
    {
        /// <summary>The upper body's cast state and its trigger.</summary>
        public const string State = "staff_charge_attack";
        private const string GameThrow = "throw_bomb";
        private const string Rpc = "EliteEquipment_KnifeThrow";
        private const int Levels = 3;
        private const float Range = 60f;
        private const float Spread = 7f;

        private static Attack fan;
        private static float turn;

        [HarmonyPatch(typeof(ZNet), nameof(ZNet.Awake))]
        private static class NetAwake
        {
            [HarmonyPostfix]
            private static void Postfix() => ZRoutedRpc.instance?.Register<ZDOID, int>(Rpc, Receive);
        }

        /// <summary>How many knives a fan would throw now: three, or what is left.</summary>
        public static int FanSize(Player player)
        {
            ItemDrop.ItemData held = player == Player.m_localPlayer ? player.m_rightItem : null;
            return held != null ? Mathf.Clamp(held.m_stack, 1, 3) : 3;
        }

        [HarmonyPatch(typeof(Humanoid), nameof(Humanoid.StartAttack))]
        private static class StartPatch
        {
            /// <summary>
            /// Not again while a throw waits for the animator: a held button asks each physics step until the game sees an
            /// attack, and would start the same throw twice.
            /// </summary>
            [HarmonyPrefix]
            private static bool Prefix(Humanoid __instance, ref bool __result)
            {
                Player player = Local(__instance, out ItemDrop.ItemData knives);
                if (player == null)
                    return true;
                KnifeHold hold = RangedHolds.Knives(player);
                if (hold?.Waiting == true)
                {
                    __result = false;
                    return false;
                }
                Choose(knives.m_shared, hold?.Ready == true);
                return true;
            }

            [HarmonyPostfix]
            private static void Postfix(Humanoid __instance, bool secondaryAttack, bool __result)
            {
                Player player = __result ? Local(__instance, out _) : null;
                if (player == null || player.m_currentAttack == null)
                    return;
                fan = secondaryAttack ? player.m_currentAttack : null;
                if (RangedHolds.Knives(player)?.Ready != true)
                    return;
                int index = secondaryAttack ? KnifeThrows.Fan : Mathf.Clamp(player.m_currentAttack.m_currentAttackCainLevel, 0, Levels - 1);
                NearbyCast.Send(player.transform.position, Range, true, Rpc, player.GetZDOID(), index);
            }
        }

        /// <summary>The knives beside the fan's middle one.</summary>
        [HarmonyPatch(typeof(Attack), nameof(Attack.OnAttackTrigger))]
        private static class TriggerPatch
        {
            [HarmonyPostfix]
            private static void Postfix(Attack __instance)
            {
                if (fan == null || __instance != fan)
                    return;
                fan = null;
                if (__instance.m_character is Player player && !player.IsStaggering())
                    CasterSafe.Run("throwing knives' fan", () => Beside(player, __instance));
            }
        }

        [HarmonyPatch(typeof(Attack), "GetProjectileSpawnPoint")]
        private static class AimPatch
        {
            [HarmonyPostfix]
            private static void Postfix(ref Vector3 aimDir)
            {
                if (turn != 0f)
                    aimDir = Quaternion.AngleAxis(turn, Vector3.up) * aimDir;
            }
        }

        private static void Beside(Player player, Attack attack)
        {
            foreach (float side in new[] { -Spread, Spread })
            {
                if (!player.GetInventory().ContainsItem(attack.m_weapon))
                    return;
                turn = side;
                try
                {
                    attack.FireProjectileBurst();
                }
                finally
                {
                    turn = 0f;
                }
                attack.ConsumeItem();
            }
        }

        private static void Choose(ItemDrop.ItemData.SharedData shared, bool ours)
        {
            shared.m_attack.m_attackAnimation = ours ? State : GameThrow;
            shared.m_attack.m_attackChainLevels = ours ? Levels : 0;
            shared.m_secondaryAttack.m_attackAnimation = ours ? State : GameThrow;
        }

        /// <summary>The local player, when it is them and they hold our knives.</summary>
        private static Player Local(Humanoid who, out ItemDrop.ItemData knives)
        {
            knives = who == Player.m_localPlayer ? who.GetCurrentWeapon() : null;
            return knives != null && KnifeSets.Is(knives) ? (Player)who : null;
        }

        private static void Receive(long sender, ZDOID id, int index)
        {
            GameObject found = id.IsNone() || ZNetScene.instance == null ? null : ZNetScene.instance.FindInstance(id);
            Player player = found != null ? found.GetComponent<Player>() : null;
            if (player != null)
                RangedHolds.Knives(player)?.Begin(index);
        }
    }
}
