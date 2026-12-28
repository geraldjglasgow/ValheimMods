using HarmonyLib;
using Hotkeys;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The keys that change the one preview aimed at (DECORATE.md, "Editing the previews"), read by the driver with the tool
    /// in hand and a layout showing: Shift + wheel turns it, H puts another in its place, Shift + N lays its scene out again,
    /// Ctrl + Z takes the last change back; the hammer's own remove button takes it away (<see cref="KwDecorRemove"/>). None
    /// is a key the game reads there; without a preview under the aim none does anything. Says why when it cannot. Local.
    /// </summary>
    public static class KwDecorEditKeys
    {
        /// <summary>Either Shift held.</summary>
        public static bool Shift => Hotkey.KeyHeld(KeyCode.LeftShift) || Hotkey.KeyHeld(KeyCode.RightShift);

        private static bool Other => Hotkey.KeyHeld(KeyCode.LeftControl) || Hotkey.KeyHeld(KeyCode.RightControl) || KwToolWheel.Alt;

        /// <summary>The keys this frame, with the wheel's notches turned while Shift is held.</summary>
        public static void Read(Player me, KwDecorPlan plan, int notches)
        {
            KwDecorLayout layout = KwDecorSession.Layout!;
            if (notches != 0)
                Say(me, KwDecorEdits.Turn(layout, plan, notches) != null, KwDecorEdits.Turns(plan) ? KwDecorWords.NoTurn : KwDecorWords.Fixed);
            else if (Hotkey.Pressed(KeyCode.H))
                Say(me, KwDecorEdits.Swap(layout, plan) != null, KwDecorWords.NoSwap);
            else if (Input.GetKeyDown(KeyCode.N) && Shift && !Other)
                Say(me, KwDecorSession.Again(plan), KwDecorWords.NoAgain);
        }

        // Shown anew when it was done; else why not.
        private static void Say(Player me, bool did, string why)
        {
            if (did)
                KwDecorSession.Changed(false);
            else
                me.Message(MessageHud.MessageType.Center, why);
        }
    }

    /// <summary>
    /// The hammer's remove button (the middle mouse button) with a preview aimed at takes that preview away and nothing real
    /// behind it (<c>Player.RemovePiece</c> prefix); with none aimed at it is the game's own. Local to this player.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.RemovePiece))]
    public static class KwDecorRemove
    {
        [HarmonyPrefix]
        private static bool Prefix(Player __instance, ref bool __result)
        {
            KwDecorPlan? plan = KwDecorDriver.Picked;
            if (plan == null || __instance != Player.m_localPlayer || !KwDecorTool.Held(__instance) || !KwDecorSession.Ready)
                return true;
            __result = false;
            Guard.Run("Broadside auto-decorate edit", Away, plan);
            return false;
        }

        private static void Away(KwDecorPlan plan)
        {
            KwDecorEdits.Away(KwDecorSession.Layout!, plan);
            KwDecorSession.Changed(false);
        }
    }
}
