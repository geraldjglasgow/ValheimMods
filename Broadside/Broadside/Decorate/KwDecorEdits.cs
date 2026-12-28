using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// One preview of a layout changed by the player (DECORATE.md, "Editing the previews"): taken away, turned 15 degrees (on
    /// to the next turn it fits at), or changed for another in its place (its family's other looks first, then any decoration
    /// that stands in such a place and is no larger, each tried until one fits), with every check the layout makes and the
    /// ground under it settled or levelled anew. Each change can be taken back, newest first, until the layout is placed,
    /// rolled again or let go. Local to this player's layout; nothing is sent.
    /// </summary>
    public static class KwDecorEdits
    {
        public const float Notch = 15f;
        private const float Larger = 0.4f;
        private static readonly Stack<(KwDecorPlan Was, KwDecorPlan? Now, List<KwDecorPad> Pads)> done = new Stack<(KwDecorPlan, KwDecorPlan?, List<KwDecorPad>)>();

        public static bool Any => done.Count > 0;

        public static void Forget() => done.Clear();

        /// <summary>The preview taken away.</summary>
        public static void Away(KwDecorLayout layout, KwDecorPlan plan) => Change(layout, plan, null, new List<KwDecorPad>(layout.Soil.Pads));

        /// <summary>The preview turned on to the next turn it fits at that way; null when it cannot be turned.</summary>
        public static KwDecorPlan? Turn(KwDecorLayout layout, KwDecorPlan plan, int notches)
        {
            if (!Turns(plan))
                return null;
            for (float turned = Notch; turned < 360f; turned += Notch)
            {
                float yaw = plan.Yaw + turned * Mathf.Sign(notches);
                KwDecorPlan? now = Tried(layout, plan, () => Free(layout, plan, plan.Kind, plan.Position, yaw));
                if (now != null)
                    return now;
            }
            return null;
        }

        /// <summary>Whether a preview stands free, so it can be turned (one against a dock's edge, over a piling or on a wall cannot).</summary>
        public static bool Turns(KwDecorPlan plan) => !plan.Slot.Pushed && !plan.Kind.Fit.Hangs;

        /// <summary>The preview changed for the next decoration that fits in its place; null for none.</summary>
        public static KwDecorPlan? Swap(KwDecorLayout layout, KwDecorPlan plan)
        {
            foreach (KwDecorKind kind in Ring(plan))
            {
                KwDecorPlan? now = Tried(layout, plan, () => Instead(layout, plan, kind));
                if (now != null)
                    return now;
            }
            return null;
        }

        /// <summary>The last change taken back; false with none.</summary>
        public static bool Back(KwDecorLayout layout)
        {
            if (done.Count == 0)
                return false;
            (KwDecorPlan was, KwDecorPlan? now, List<KwDecorPad> pads) = done.Pop();
            int at = now != null ? layout.Plans.IndexOf(now) : -1;
            if (at >= 0)
                layout.Plans[at] = was;
            else
                layout.Plans.Add(was);
            KwDecorTiers.Dress(layout, was);
            Pads(layout, pads);
            return true;
        }

        private static void Change(KwDecorLayout layout, KwDecorPlan was, KwDecorPlan? now, List<KwDecorPad> pads)
        {
            int at = layout.Plans.IndexOf(was);
            if (at < 0)
                return;
            if (now != null)
                layout.Plans[at] = now;
            else
                layout.Plans.RemoveAt(at);
            done.Push((was, now, pads));
        }

        private static void Pads(KwDecorLayout layout, List<KwDecorPad> pads)
        {
            layout.Soil.Pads.Clear();
            layout.Soil.Pads.AddRange(pads);
        }

        // A plan tried in a preview's place, its levelled ground let go first; kept when it fits, else all as it was.
        private static KwDecorPlan? Tried(KwDecorLayout layout, KwDecorPlan was, Func<KwDecorPlan?> make)
        {
            List<KwDecorPad> pads = new List<KwDecorPad>(layout.Soil.Pads);
            layout.Soil.Pads.RemoveAll(p => p.Group == was.Group && KwDecorLikes.Flat(p.Box.Centre - was.Box.Centre) < 0.05f);
            KwDecorPlan? now = make();
            List<KwDecorPlan> others = layout.Plans.FindAll(p => p != was);
            if (now != null && !Clashes(was, now, others) && Rests(layout, pads, others) && KwDecorFitCheck.Fits(layout.Area, now, others))
            {
                Change(layout, was, KwDecorTiers.Dress(layout, now), pads);
                return now;
            }
            Pads(layout, pads);
            return null;
        }

        // Every other piece on the ground it was settled on: its levelling let go or made anew moves none of them.
        private static bool Rests(KwDecorLayout layout, List<KwDecorPad> before, List<KwDecorPlan> others)
        {
            KwDecorSoil was = layout.Soil.With(before);
            return others.TrueForAll(p => p.Slot.Pushed || p.Kind.Fit.Hangs || layout.Soil.Same(was, p.Box, p.Level));
        }

        // Into another piece of its own scene that it did not already stand under or on.
        private static bool Clashes(KwDecorPlan was, KwDecorPlan now, List<KwDecorPlan> others) =>
            others.Exists(p => p.Group == now.Group && !p.Kind.Fit.InPath && !now.Kind.Fit.InPath && p.Box.Overlaps(now.Box, 0f) && !p.Box.Overlaps(was.Box, 0f));

        private static KwDecorPlan? Free(KwDecorLayout layout, KwDecorPlan was, KwDecorKind kind, Vector3 at, float yaw)
        {
            KwDecorPlan? plan = KwDecorStand.At(layout, kind, was.Slot.Place, at, yaw, was.Level, was.Group);
            if (plan != null || !layout.GroundWork)
                return plan;
            KwDecorBox box = KwDecorFoot.Box(kind.Fit, at, Quaternion.Euler(0f, yaw, 0f));
            return layout.Soil.Level(box, was.Level, was.Group, layout.Plans.FindAll(p => p != was))
                ? KwDecorStand.At(layout, kind, was.Slot.Place, at, yaw, was.Level, was.Group) : null;
        }

        // Another decoration where one stands: over the same piling, against the same edge or wall, or its middle on the same spot.
        private static KwDecorPlan? Instead(KwDecorLayout layout, KwDecorPlan was, KwDecorKind kind)
        {
            KwDecorFit fit = kind.Fit;
            if (Seated(was))
                return new KwDecorPlan(kind, was.Position, was.Rotation, was.Slot, was.Level, was.Group);
            if (was.Slot.Pushed)
            {
                (Vector3 at, Quaternion turn) = fit.Hangs ? KwDecorPose.Hung(was.Slot, fit) : KwDecorPose.Pushed(was.Slot, fit, layout.Dice);
                return new KwDecorPlan(kind, at, turn, was.Slot, was.Level, was.Group);
            }
            Quaternion yaw = Quaternion.Euler(0f, was.Yaw, 0f);
            return Free(layout, was, kind, was.Box.Centre - yaw * new Vector3((fit.MinX + fit.MaxX) / 2f, 0f, (fit.MinZ + fit.MaxZ) / 2f), was.Yaw);
        }

        // A mooring post or lantern pole over a dock's piling (its slot its own place).
        private static bool Seated(KwDecorPlan plan) => plan.Slot.Pushed && KwDockMooring.OnPiling(plan.Kind.Name) && plan.Slot.At == plan.Position;

        // What may take its place, in turn from the one after it: its family, then what stands in such a place and is no larger.
        private static List<KwDecorKind> Ring(KwDecorPlan plan)
        {
            string id = plan.Kind.Def.Plain;
            string[] family = Array.Find(KwDecorVariety.Families, f => Array.IndexOf(f, id) >= 0) ?? new[] { id };
            List<KwDecorKind> ring = new List<KwDecorKind>();
            foreach (string one in family)
            {
                if (KwDecorKind.Find(one) is KwDecorKind kind)
                    ring.Add(kind);
            }
            KwDecorFit fit = plan.Kind.Fit;
            foreach (KwDecorKind kind in KwDecorKind.All())
            {
                if (!Seated(plan) && kind.Def.Tier == null && !ring.Contains(kind) && kind.Fit.In(plan.Slot.Place) && kind.Fit.Hangs == fit.Hangs
                    && kind.Fit.Width <= fit.Width + Larger && kind.Fit.Depth <= fit.Depth + Larger)
                    ring.Add(kind);
            }
            int at = ring.FindIndex(k => k.Def.Id == id);
            List<KwDecorKind> next = ring.GetRange(at + 1, ring.Count - at - 1);
            next.AddRange(ring.GetRange(0, Mathf.Max(0, at)));
            return next;
        }
    }
}
