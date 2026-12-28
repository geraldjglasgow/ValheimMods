using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The auto-decorate tool's state on the player's own game (DECORATE.md, "How it plays"): the area's size (6 to 64 m
    /// across, 24 to start), the density (1 to 5, 3 to start), and once a click has locked an area, its reading, then its
    /// layout for the current roll (N rolls another; the seed comes from the area's place and size and the roll, so the
    /// same area and roll give the same layout). Alt + wheel or [ ] size the area before the click and set the density
    /// after it (<see cref="Turn"/>). The work runs a few milliseconds a frame from the driver (<see cref="KwDecorDriver"/>).
    /// Nothing here is sent or saved.
    /// </summary>
    public static class KwDecorSession
    {
        public const float MinHalf = 3f, MaxHalf = 32f;
        private static readonly List<KwDecorPlan> none = new List<KwDecorPlan>();
        private static int roll;

        /// <summary>The area's size, metres from its middle to a side.</summary>
        public static float Half { get; private set; } = 12f;

        public static int Density { get; private set; } = 3;
        public static KwDecorRead? Read { get; private set; }
        public static KwDecorLayout? Layout { get; private set; }

        /// <summary>Changes each time what shows changes (the previews and the lines follow it).</summary>
        public static int Version { get; private set; }

        /// <summary>Whether the layouts work the ground: level it under big pieces and wear it where people work and walk (P; kept this session).</summary>
        public static bool GroundWork { get; private set; } = true;

        /// <summary>The wood the decorations are made in, whatever they stand on (I; kept this session); null: each goes with the dock it stands on.</summary>
        public static KwPierKind? Wood { get; private set; }

        public static bool Locked => Read != null;

        /// <summary>A layout worked out with something in it.</summary>
        public static bool Ready => Layout != null && Layout.Done && Layout.Plans.Count > 0;

        /// <summary>An area read from here, turned to a frame, its cells laid out from an anchor (so a floor's edges fall on their sides).</summary>
        public static void Lock(Vector3 centre, float yaw, Vector3 anchor)
        {
            (Read, Layout, roll) = (new KwDecorRead(Snap(centre, yaw, anchor), yaw, Half), null, 0);
            Changed(true);
        }

        // The centre moved to the nearest point a whole number of cells from the anchor along the frame.
        private static Vector3 Snap(Vector3 centre, float yaw, Vector3 anchor)
        {
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            Vector3 right = turn * Vector3.right, forward = turn * Vector3.forward, d = centre - anchor;
            float x = Mathf.Round(Vector3.Dot(d, right) / KwDecorGrid.Step), z = Mathf.Round(Vector3.Dot(d, forward) / KwDecorGrid.Step);
            Vector3 snapped = anchor + (right * x + forward * z) * KwDecorGrid.Step;
            return new Vector3(snapped.x, centre.y, snapped.z);
        }

        public static void Cancel()
        {
            (Read, Layout) = (null, null);
            Changed(true);
        }

        /// <summary>What shows has changed; a new layout forgets the changes made to the one before.</summary>
        public static void Changed(bool anew)
        {
            if (anew)
                KwDecorEdits.Forget();
            Version++;
        }

        /// <summary>The ground worked or left alone from now on; a layout showing is worked out again for it, the same roll.</summary>
        public static void ToggleGround()
        {
            GroundWork = !GroundWork;
            Layout = null;
            Changed(true);
        }

        /// <summary>The next wood the player knows, after the last of them the docks' own again; a layout showing changes at once.</summary>
        public static void NextWood(Player player)
        {
            KwPierKind next = KwDockWoodHand.Next(player, Wood ?? KwPierKinds.All[KwPierKinds.All.Length - 1], 1);
            bool round = Wood != null && Array.IndexOf(KwPierKinds.All, next) <= Array.IndexOf(KwPierKinds.All, Wood);
            Wood = round ? null : next;
            if (Layout == null)
                return;
            Layout.Wood = Wood;
            if (Layout.Idle)
                KwDecorTiers.Apply(Layout);
            Changed(false);
        }

        /// <summary>One scene of the layout laid out again, by a decoration of it; false for the quay's furniture or while one is being worked out.</summary>
        public static bool Again(KwDecorPlan plan)
        {
            KwPlacedScene? scene = Layout != null && Layout.Idle ? Layout.SceneOf(plan.Group) : null;
            if (scene == null)
                return false;
            Layout!.Again(scene);
            Changed(true);
            return true;
        }

        /// <summary>Another layout for the same area.</summary>
        public static void Reroll()
        {
            if (Read == null || !Read.Done)
                return;
            (roll, Layout) = (roll + 1, null);
            Changed(true);
        }

        /// <summary>Alt + wheel or [ ]: the area's size before the click, the density once an area is locked.</summary>
        public static void Turn(int notches)
        {
            if (Locked)
                Denser(notches);
            else
                Resize(notches);
        }

        // The area 2 m a notch wider or narrower.
        private static void Resize(int notches)
        {
            float half = Mathf.Clamp(Half + notches, MinHalf, MaxHalf);
            if (half != Half)
                (Half, Version) = (half, Version + 1);
        }

        private static void Denser(int notches)
        {
            int density = Mathf.Clamp(Density + notches, 1, KwDecorLayout.Densities);
            if (density != Density)
                (Density, Version) = (density, Version + 1);
        }

        /// <summary>The reading, then the layout, worked on until the time (realtime since startup, a double) runs out.</summary>
        public static void Work(double until)
        {
            if (Read == null)
                return;
            if (!Read.Done)
            {
                Read.Step(until);
                return;
            }
            KwDecorLayout layout = Layout ??= new KwDecorLayout(Read.Area, Seed(), GroundWork) { Wood = Wood };
            bool was = layout.Idle;
            layout.Step(until);
            if (!layout.Idle || was)
                return;
            Changed(false);
            if (KwDecorAgain.Tell() && Player.m_localPlayer != null)
                Player.m_localPlayer.Message(MessageHud.MessageType.Center, KwDecorWords.Nowhere);
        }

        /// <summary>The decorations shown at the density, once the layout is worked out.</summary>
        public static List<KwDecorPlan> Shown() => Layout != null && Layout.Done ? Layout.Shown(Density) : none;

        private static int Seed()
        {
            Vector3 at = Read!.Grid.Centre;
            unchecked
            {
                return Mathf.RoundToInt(at.x * 2f) * 73856093 ^ Mathf.RoundToInt(at.z * 2f) * 19349663 ^ Mathf.RoundToInt(Read.Grid.Half) * 83492791 ^ roll * 7919;
            }
        }
    }
}
