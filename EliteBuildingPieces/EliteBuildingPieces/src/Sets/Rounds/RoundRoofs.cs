using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>
    /// The cone and the dome over a round tower, an eighth at a time, each material covered as the game covers a roof of it
    /// where it has one: thatch on plain wood, pointed tarred shingles on darkwood, red slabs on grausten. The others:
    /// finewood shakes, whole core wood logs, banded Yggdrasil planks, lapped ashwood boards, rounded Timberwood shingles,
    /// stone slates, and marble slabs between ribs.
    /// </summary>
    public static class RoundRoofs
    {
        private const float Half = RingWork.Half;

        private static readonly Swatch thatch = new Swatch(Look.Of("wood_roof_45", "straw_roof", "straw_roof_worn"), Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 2f, 2f, true);
        private static readonly Swatch redSlab = new Swatch(Look.Of("piece_grausten_roof_45", "Grausten_RoofSlab_mat"), Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 1.3f, 1.3f, true);

        private static readonly Dictionary<Tier, Action<RoofWork, RoofLine, Timber>> woods = new Dictionary<Tier, Action<RoofWork, RoofLine, Timber>>
        {
            [Tier.Wood] = (work, _, _) => work.Courses(new Covering(thatch, 0.85f, 0.85f, 0.13f) { Uneven = 0.035f }),
            [Tier.Finewood] = (work, _, t) => work.Courses(new Covering(t.Board, 0.46f, 0.6f, 0.055f) { Uneven = 0.035f }),
            [Tier.CoreWood] = Logs,
            [Tier.Darkwood] = (work, _, t) => work.Courses(new Covering(t.Frame, 0.55f, 0.6f, 0.07f) { Point = 0.42f }),
            [Tier.Yggdrasil] = Banded,
            [Tier.Ashwood] = Lapped,
            [Tier.Timberwood] = Scales,
        };

        public static void Cone(Shape s, Timber t) => Wooden(s, t, RoofLine.Cone);

        public static void Dome(Shape s, Timber t) => Wooden(s, t, RoofLine.Dome);

        public static void Cone(Shape s, Mason m) => Stone(s, m, RoofLine.Cone);

        public static void Dome(Shape s, Mason m) => Stone(s, m, RoofLine.Dome);

        private static void Wooden(Shape s, Timber t, RoofLine line)
        {
            RoofBody body = new RoofBody(s, line);
            Swatch frame = t.Round ? t.Board : t.Frame;
            body.Plate(frame, line == RoofLine.Dome ? 0.24f : 0.12f, 0.03f);
            body.Ceiling(t.Board, 5);
            body.Rafters(frame, 0.08f, 0.16f, t.Tier == Tier.Wood ? 0.17f : 0.09f);
            body.Boss(frame);
            woods[t.Tier](new RoofWork(s, line), line, t);
            body.Spike(frame, 1.15f);
            body.Close(line == RoofLine.Dome ? 6 : 5, 0.2f);
        }

        private static void Stone(Shape s, Mason m, RoofLine line)
        {
            RoofBody body = new RoofBody(s, line);
            RoofWork work = new RoofWork(s, line);
            body.Plate(m.Face, line == RoofLine.Dome ? 0.26f : 0.2f, 0.05f);
            body.Ceiling(m.Face, 4);
            body.Rafters(m.Face, 0.13f, 0.18f, 0.12f);
            body.Boss(m.Face);
            if (m.Tier == Tier.Grausten)
                work.Courses(new Covering(redSlab, 0.5f, 0.6f, 0.08f) { Uneven = 0.03f, Inset = 0.6f });
            else if (m.Tier == Tier.Marble)
                work.Courses(new Covering(m.Face, 1f, 0.95f, 0.08f) { Columns = 2, Uneven = 0f, Inset = 0.6f });
            else
                work.Courses(new Covering(m.Face, 0.78f, 0.62f, 0.1f) { Uneven = 0.045f });
            if (m.Sawn)
                Ribs(work, line, m.Face, 2f, 0.24f);
            body.Spike(m.Face, 1.35f);
            body.Close(line == RoofLine.Dome ? 6 : 5, 0.26f);
        }

        private static void Logs(RoofWork work, RoofLine line, Timber t)
        {
            work.Logs(t, 7);
            foreach (float share in new[] { 0.24f, 0.62f })
                work.Hoop(t.Board, 7, line.Length * share, 0.13f, (0.1f, 0.14f + line.Radius(line.Length * share) * 0.085f));
        }

        private static void Banded(RoofWork work, RoofLine line, Timber t)
        {
            work.Planks(t.Board, 4, 0.12f, 0.04f);
            foreach (float share in new[] { 0.06f, 0.42f, 0.76f })
            {
                float middle = line.Length * share;
                work.Hoop(SpiralBand.Metal, 4, middle, 0.2f, (0.1f, 0.21f), 0f);
                foreach (float lip in new[] { -0.1f, 0.1f })
                    work.Hoop(SpiralBand.Metal, 4, middle + lip, 0.055f, (0.1f, 0.24f), 0.012f);
            }
        }

        private static void Lapped(RoofWork work, RoofLine line, Timber t)
        {
            work.Courses(new Covering(t.Board, 0f, 0.55f, 0.07f) { Columns = 3, Uneven = 0.012f, Inset = 0.4f });
            Ribs(work, line, t.Frame, 1.3f, 0.21f);
            Rib(work, line, t.Frame, (-8.6f, -6.4f), 0.21f);
            Rib(work, line, t.Frame, (6.4f, 8.6f), 0.21f);
        }

        private static void Scales(RoofWork work, RoofLine line, Timber t)
        {
            work.Courses(new Covering(t.Board, 0.58f, 0.6f, 0.065f) { Point = 0.2f, Flat = 0.4f, Inset = 0.4f });
            Ribs(work, line, t.Frame, 1.4f, 0.2f);
        }

        // Half a rib along each side, this many degrees wide, narrowing with the roof.
        private static void Ribs(RoofWork work, RoofLine line, Swatch swatch, float wide, float high)
        {
            Rib(work, line, swatch, (-Half, wide - Half), high);
            Rib(work, line, swatch, (Half - wide, Half), high);
        }

        private static void Rib(RoofWork work, RoofLine line, Swatch swatch, (float, float) turn, float high) =>
            work.Lengths(-RoofWork.Over, line.Length - 0.1f, (low, top, first, _) =>
                work.Band(swatch, 1, turn, (low, top), (0f, high), 0.02f, n => (n.z < -0.8f && !first) || n.y > 0.8f || (n.y < -0.8f && !first)));
    }
}