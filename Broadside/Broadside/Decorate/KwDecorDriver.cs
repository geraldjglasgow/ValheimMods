using System.Collections.Generic;
using Hotkeys;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The tool's frame on the player's own game (one hidden object, made the first time the tool is taken in hand, so
    /// never on a dedicated server): the placing queue (<see cref="KwDecorPlacer"/>, which runs on with the tool put
    /// away); with the tool in hand the keys (Alt + wheel and [ ] the size before the click and the density after, N, P,
    /// Ctrl + Z, and those of the one preview aimed at, <see cref="KwDecorEditKeys"/>; never while typing, with a menu or the
    /// build menu open; the plain wheel left to the camera), the reading and layout worked on for at most 4 ms a frame, the
    /// aim, the area's square, the previews and the ground work drawn when the layout or density changes (a few previews made
    /// a frame), the preview aimed at lit, and the lines (four times a second). With the tool put away everything is hidden
    /// and a locked area let go.
    /// </summary>
    public sealed class KwDecorDriver : MonoBehaviour
    {
        private const double Budget = 0.004;
        private const float Lines = 0.25f, PickReach = 40f;
        private static KwDecorDriver? instance;
        private List<KwDecorPlan> shown = new List<KwDecorPlan>();
        private int version = -1;
        private float linesAt;
        private bool held;
        private KwGroundMap? ground;

        /// <summary>The preview aimed at, with a layout showing; null for none.</summary>
        public static KwDecorPlan? Picked { get; private set; }

        /// <summary>Where the tool is aimed this frame; null for nowhere within reach.</summary>
        public static Vector3? Aim { get; private set; }

        /// <summary>The piece aimed at, if any.</summary>
        public static Piece? AimPiece { get; private set; }

        public static void Ensure()
        {
            if (instance != null)
                return;
            GameObject holder = new GameObject("BS_DecorateDriver");
            DontDestroyOnLoad(holder);
            instance = holder.AddComponent<KwDecorDriver>();
        }

        private void Update() => Guard.Run("Broadside auto-decorate", Tick);

        private void Tick()
        {
            KwDecorPlacer.Step();
            Player? me = Player.m_localPlayer;
            if (!KwDecorTool.Held(me))
            {
                Away();
                return;
            }
            held = true;
            Keys(me!);
            KwDecorSession.Work(Time.realtimeSinceStartupAsDouble + Budget);
            if (KwDecorSession.Read is KwDecorRead read)
                Locked(me!, read);
            else
                Aiming(me!);
            KwDecorGhosts.Step();
        }

        private void Away()
        {
            if (!held)
                return;
            KwToolWheel.Own(false);
            held = false;
            KwDecorSession.Cancel();
            KwDecorGhosts.Hide();
            KwGroundShow.Hide();
            KwDecorOutline.Hide();
            KwDecorHud.Hide();
            (version, Aim, AimPiece, Picked) = (-1, null, null, null);
        }

        private static void Keys(Player me)
        {
            bool free = me.TakeInput() && !Typing.Active && !Hud.IsPieceSelectionVisible(), alt = KwToolWheel.Alt;
            KwDecorPlan? plan = KwDecorSession.Ready ? Picked : null;
            bool turns = !alt && plan != null && KwDecorEditKeys.Shift;
            KwToolWheel.Own(free && (alt || turns));
            int notches = free && (alt || turns) ? KwToolWheel.Notches() : 0;
            if (!free)
                return;
            if (notches != 0 && alt)
                KwDecorSession.Turn(notches);
            if (Hotkey.Pressed(KeyCode.LeftBracket) || Hotkey.Pressed(KeyCode.RightBracket))
                KwDecorSession.Turn(Hotkey.Pressed(KeyCode.RightBracket) ? 1 : -1);
            if (Hotkey.Pressed(KeyCode.N))
                KwDecorSession.Reroll();
            if (Hotkey.Pressed(KeyCode.P))
                KwDecorSession.ToggleGround();
            if (Hotkey.Pressed(KeyCode.I) && !KwDecorPlacer.Busy)
                KwDecorSession.NextWood(me);
            if (Input.GetKeyDown(KeyCode.Z) && Ctrl() && !KwDecorPlacer.Busy)
                Undo(me);
            else if (plan != null)
                KwDecorEditKeys.Read(me, plan, alt ? 0 : notches);
        }

        // The last change to a preview while a layout with any shows, else the last batch placed.
        private static void Undo(Player me)
        {
            if (!KwDecorEdits.Any)
                KwDecorUndo.Undo(me);
            else if (KwDecorEdits.Back(KwDecorSession.Layout!))
                KwDecorSession.Changed(false);
        }

        // Either Ctrl held, no Shift or Alt.
        private static bool Ctrl() =>
            (Hotkey.KeyHeld(KeyCode.LeftControl) || Hotkey.KeyHeld(KeyCode.RightControl))
            && !Hotkey.KeyHeld(KeyCode.LeftShift) && !Hotkey.KeyHeld(KeyCode.RightShift) && !Hotkey.KeyHeld(KeyCode.LeftAlt) && !Hotkey.KeyHeld(KeyCode.RightAlt);

        private void Aiming(Player me)
        {
            Look(me);
            if (version != -1)
                (version, shown) = (-1, new List<KwDecorPlan>());
            KwDecorGhosts.Hide();
            KwGroundShow.Hide();
            Picked = null;
            if (Aim is Vector3 at)
                KwDecorOutline.Show(at, KwDecorAim.Quick(AimPiece), KwDecorSession.Half, KwDecorOutline.Aiming);
            else
                KwDecorOutline.Hide();
            Say(me, false);
        }

        private void Locked(Player me, KwDecorRead read)
        {
            Look(me);
            bool ready = KwDecorSession.Ready, done = KwDecorSession.Layout?.Done ?? false;
            Color colour = ready ? KwDecorOutline.Showing : done ? KwDecorOutline.Refused : KwDecorOutline.Working;
            KwDecorOutline.Show(read.Grid.Centre, read.Grid.Yaw, read.Grid.Half, colour);
            bool changed = version != KwDecorSession.Version;
            if (changed)
            {
                version = KwDecorSession.Version;
                shown = KwDecorSession.Shown();
                KwDecorGhosts.Show(shown);
                Ground();
            }
            Say(me, Pick() || changed);
        }

        // The ground work that goes with what shows, drawn.
        private void Ground()
        {
            KwDecorLayout? layout = KwDecorSession.Layout;
            ground = layout != null && layout.Done ? KwDecorWorn.Map(layout, shown) : null;
            if (ground != null)
                KwGroundShow.Show(ground, layout!.Soil);
            else
                KwGroundShow.Hide();
        }

        // The preview under the aim, lit; true when it is another than before.
        private bool Pick()
        {
            Transform? eye = GameCamera.instance != null ? GameCamera.instance.transform : null;
            KwDecorPlan? now = null;
            if (eye != null && KwDecorSession.Ready && KwDecorSession.Layout!.Idle)
                now = KwDecorPick.Under(shown, eye.position, eye.forward, Aim is Vector3 at ? (at - eye.position).magnitude : PickReach);
            KwDecorGhosts.Mark(now);
            if (now == Picked)
                return false;
            Picked = now;
            return true;
        }

        private static void Look(Player me)
        {
            bool found = KwDecorAim.Find(me, KwDecorSession.Read?.Grid.Half ?? KwDecorSession.Half, out Vector3 at, out Piece? piece);
            Aim = found ? at : (Vector3?)null;
            AimPiece = found ? piece : null;
        }

        // The lines, four times a second or when what shows changed.
        private void Say(Player me, bool now)
        {
            if (!now && Time.time < linesAt)
                return;
            linesAt = Time.time + Lines;
            KwDecorRead? read = KwDecorSession.Read;
            KwDecorLayout? layout = KwDecorSession.Layout;
            if (read == null)
                KwDecorHud.Show(KwDecorWords.Aiming(KwDecorSession.Half));
            else if (KwDecorSession.Ready)
                KwDecorHud.Show(KwDecorWords.Ready(me, shown, layout!, ground, Picked));
            else if (layout != null && layout.Done)
                KwDecorHud.Show(KwDecorWords.Nothing());
            else
                KwDecorHud.Show(KwDecorWords.Working(read.Done ? -1f : read.Progress));
        }
    }
}
