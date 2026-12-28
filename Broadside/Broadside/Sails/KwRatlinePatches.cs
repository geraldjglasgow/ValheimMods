using System;
using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The game's hover (<c>Player.FindHoverObject</c>) given the climbable rigging the local player aims at
    /// (<see cref="KwRatlines.Aimed"/>, worked out against its plain shape: it has no collider) when it found nothing to
    /// hover there, or only the ship as a whole or the dock's hull behind the ropes. Anything of its own seen through the
    /// ratlines, a chest, a cannon, a door, keeps the hover. With no climbable rigging loaded it does nothing.
    /// </summary>
    [HarmonyPatch(typeof(Player), "FindHoverObject")]
    public static class KwRatlineHover
    {
        [HarmonyPostfix, HarmonyPriority(Priority.VeryLow)]
        private static void Postfix(Player __instance, ref GameObject hover)
        {
            if (KwRatlines.All.Count == 0 || __instance != Player.m_localPlayer || GameCamera.instance == null)
                return;
            if (hover != null && hover.GetComponentInParent<Hoverable>() != null)
                return;
            try
            {
                KwRatlines? web = KwRatlines.Aimed(__instance);
                if (web != null)
                    hover = web.gameObject;
            }
            catch (Exception e)
            {
                Guard.Report(e, "Broadside rigging hover");
            }
        }
    }

    /// <summary>
    /// The local player's controls while he climbs the ratlines (<see cref="KwRatClimber"/>): forward and back, run and jump
    /// are the climb's; the rest is put by, since the game lets go of whatever holds a player as soon as he presses
    /// anything. He may still look about.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.SetControls))]
    public static class KwRatlineControls
    {
        [HarmonyPrefix]
        private static void Prefix(Player __instance, ref Vector3 movedir, ref bool attack, ref bool attackHold, ref bool secondaryAttack,
            ref bool secondaryAttackHold, ref bool block, ref bool blockHold, ref bool jump, ref bool crouch, ref bool run, ref bool autoRun, ref bool dodge)
        {
            KwRatClimber? climb = KwRatClimber.Mine;
            if (climb == null || !climb.Climbs(__instance))
                return;
            (Vector3 move, bool running, bool jumped) = (movedir, run, jump);
            (movedir, attack, attackHold, secondaryAttack, secondaryAttackHold) = (Vector3.zero, false, false, false, false);
            (block, blockHold, jump, crouch, run, autoRun, dodge) = (false, false, false, false, false, false, false);
            try
            {
                climb.Steer(move, running, jumped);
            }
            catch (Exception e)
            {
                Guard.Report(e, "Broadside ratline controls");
            }
        }
    }

    /// <summary>
    /// The game holds an attached player's body to the speed of what carries him; a climber's own way up or down the
    /// ratlines is added, so he is drawn moving smoothly between two physics steps, not a step at a time.
    /// </summary>
    [HarmonyPatch(typeof(Player), "UpdateAttach")]
    public static class KwRatlineSpeed
    {
        [HarmonyPostfix]
        private static void Postfix(Player __instance)
        {
            KwRatClimber? climb = KwRatClimber.Mine;
            if (climb != null && climb.Climbs(__instance) && __instance.m_attached)
                __instance.m_body.linearVelocity += climb.Velocity;
        }
    }

    /// <summary>
    /// The game shutting down (logging out, quitting) with the local player on the ratlines: he is put on the deck first, so
    /// the place saved for his return is one he can stand on.
    /// </summary>
    [HarmonyPatch(typeof(Game), "Shutdown")]
    public static class KwRatlineLeave
    {
        [HarmonyPrefix]
        private static void Prefix()
        {
            try
            {
                KwRatClimber.Mine?.Down();
            }
            catch (Exception e)
            {
                Guard.Report(e, "Broadside rigging at logout");
            }
        }
    }
}
