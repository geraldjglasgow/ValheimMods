using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A climbable mast's standing rigging (<see cref="KwMastTops.Climb"/>), in place of the one plain shroud a side: on each
    /// side a fan of two to four shrouds (more on a taller mast), the plain one among them, from the mast's side down to
    /// deadeyes on chainplates spread along the ship's side, and ratlines across them (<see cref="KwRatWeb"/>). They come from
    /// the masthead, or, on a mast with a platform, from under its lowest one, where the climber steps through onto it; the
    /// mast above a platform then has its own pair, from its next platform or its head down to the platform's rim. Where the
    /// fan goes is <see cref="KwFanFit"/>'s; a side that cannot take one (no hull's side abreast, a cabin in the way, a mast
    /// too short) keeps its plain shroud (<see cref="KwRigRopes"/>). Kit axes as <see cref="KwSailLayout"/>.
    /// </summary>
    public static class KwShroudFan
    {
        public const string Shroud = "shroud_", Rungs = "ratlines_", Upper = "topshroud";

        /// <summary>The ratlines' width, and how far round a shroud their hitches lie from its middle.</summary>
        public const float Thin = 0.022f, Hitch = (KwSailRigging.Stout + Thin) / 2f;

        // How far under a platform's floor its shrouds' heads are (under its brackets), and under the masthead.
        private const float UnderFloor = 0.95f, UnderHead = 0.32f, UnderSail = 0.15f, LeastUpper = 1.6f;

        /// <summary>One side's fan, its ratlines and the mast's upper shrouds added to a plan's ropes; false when that side cannot take it.</summary>
        public static bool Add(KwRigPlan plan, List<KwRigRope> ropes, List<KwSailLayout> sails, float side)
        {
            KwFan? fan = plan.Ship == null ? null : new KwFanFit(plan.Ship, plan.Taken, sails, side, HeadOf(sails)).Find();
            if (fan == null)
                return false;
            string name = KwRigRopes.Name(side);
            for (int i = 0; i < fan.Ties.Count; i++)
            {
                plan.Take(Shroud + name + i, fan.Ties[i]);
                ropes.Add(new KwRigRope(Shroud + name + i, KwSailRigging.Stout, fan.Shrouds[i], fan.Ties[i]));
            }
            ropes.Add(new KwRigRope(Rungs + name, Thin, fan.Web.Ratlines(Hitch), null));
            fan.Web.Floor = sails[0].Tops.Lowest;
            plan.Webs.Add(fan.Web);
            Uppers(plan, ropes, sails, side);
            return true;
        }

        /// <summary>
        /// How high a mast's lower shrouds' heads are: under its lowest platform, or under its masthead; under the foot of the
        /// lowest square sail where they stand before the mast for a boom behind it.
        /// </summary>
        public static float HeadOf(List<KwSailLayout> sails)
        {
            KwSailLayout m = sails[0];
            if (m.Tops.Any)
                return m.Tops.Lowest - UnderFloor;
            float head = m.Mast - UnderHead;
            if (!sails.Exists(s => !s.Square))
                return head;
            foreach (KwSailLayout s in sails)
                head = s.Square ? Mathf.Min(head, s.At - s.Spar - s.Height - UnderSail) : head;
            return head;
        }

        // Over each platform with enough mast above it, a shroud from the next platform or the masthead to its rim, made fast to
        // the rail's foot there (no fitting of its own: it would be left in the air when the mast falls).
        // None where a boom's sail swings up past the platform.
        private static void Uppers(KwRigPlan plan, List<KwRigRope> ropes, List<KwSailLayout> sails, float side)
        {
            KwSailLayout m = sails[0];
            List<float> floors = m.Tops.Levels();
            for (int i = 1; i < floors.Count; i++)
            {
                float up = i + 1 < floors.Count ? floors[i + 1] - UnderFloor : m.Mast - UnderHead;
                Vector3 head = new Vector3(0f, side * KwMastTops.RadiusAt(m.Mast, up), up), rim = Rim(m, floors[i], side);
                List<Vector3> run = KwSailRigging.Sag(head, rim);
                if (up - floors[i] >= LeastUpper && KwRigClear.Clear(plan.Ship!, head, rim) && !sails.Exists(s => !s.Square && run.Exists(p => KwFanBoom.Sweeps(s, p))))
                    ropes.Add(new KwRigRope($"{Upper}{i}_{KwRigRopes.Name(side)}", KwSailRigging.Stout, run, null));
            }
        }

        // Where a platform's upper shroud is made fast: on its floor just inside its rail, off to the side the sails are not,
        // clear of where a climber is put (KwMastClimb).
        private static Vector3 Rim(KwSailLayout m, float floor, float side)
        {
            float way = m.Square ? -1f : 1f;
            if (m.Tops.Nest && Mathf.Approximately(floor, m.Tops.NestAt))
                return new Vector3(way * 0.6f, side * 0.68f, 0f) * KwMastTops.NestRadius(m.Mast) + new Vector3(0f, 0f, floor);
            float half = KwMastTops.TopHalf(m.Mast);
            return new Vector3(way * 0.15f * half, side * (half - 0.12f), floor);
        }
    }

    /// <summary>One side's fan found (<see cref="KwFanFit"/>): its web, and its shrouds with what holds each, fore to aft.</summary>
    internal sealed class KwFan
    {
        public KwFan(KwRatWeb web, List<List<Vector3>> shrouds, List<KwRigTie> ties) => (Web, Shrouds, Ties) = (web, shrouds, ties);

        public KwRatWeb Web { get; }
        public List<List<Vector3>> Shrouds { get; }
        public List<KwRigTie> Ties { get; }
    }
}
