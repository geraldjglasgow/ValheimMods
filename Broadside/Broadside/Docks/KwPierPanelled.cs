using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The timberwood dock (the Deep North's): a deck in panels, long planks laid along it between a cross plank at every
    /// station, bloodgold studs where they meet; joists and cap beams, the caps' ends carved to rise past the sides and tipped
    /// in bloodgold; pilings still in their red-brown bark, squared and planed at the head; and a slim rail on turned blocks
    /// for a curb, shod in bloodgold.
    /// </summary>
    public sealed class KwPierPanelled : KwPierStyle
    {
        private const float Cross = 0.2f, Horn = 0.19f, Block = 0.075f;

        public override KwPierRungs Ladder => new KwPierRungs("square", 0.032f, "tread", 0.013f);

        public override void Dock(KwPierDraft d)
        {
            for (int i = 0; i < d.Spec.Stations; i++)
                CrossPlank(d, i);
            for (int i = 0; i + 1 < d.Spec.Stations; i++)
                Panel(d, Span(d, i).y, Span(d, i + 1).x);
            Vector2 joist = d.Kind.Joist, cap = d.Kind.Cap;
            foreach (float x in d.Joists(joist.x * 0.5f + 0.01f))
                d.Pen.Timber(new Vector3(x, -d.Kind.Thick - joist.y * 0.5f, 0f), new Vector3(x, -d.Kind.Thick - joist.y * 0.5f, d.Length), Vector3.up, joist.x, joist.y, 0f, 0.015f);
            foreach (float z in d.Caps(cap.x * 0.5f))
                Cap(d, z);
            foreach ((Vector3 top, Vector3 foot, _) in d.Pilings())
                Post(d.Pen, d.Random, top, foot, d.Kind.Post * 0.5f);
            d.Curbs(3f, 4f, (side, from, to, _) => Rail(d, side, from, to));
        }

        // A station's cross plank along the dock: half one at the section's ends, so two sections make a whole one between them.
        private static Vector2 Span(KwPierDraft d, int station)
        {
            float z = d.Spec.StationZ(station);
            return new Vector2(Mathf.Max(0f, z - Cross * 0.5f), Mathf.Min(d.Length, z + Cross * 0.5f));
        }

        private static void CrossPlank(KwPierDraft d, int station)
        {
            Vector2 span = Span(d, station);
            float thick = d.Kind.Thick, z = (span.x + span.y) * 0.5f, wide = span.y - span.x;
            List<float> cuts = d.Cuts(-d.Half, d.Half, 3.2f);
            for (int i = 0; i + 1 < cuts.Count; i++)
                d.Pen.Board(new Vector3(cuts[i], -thick * 0.5f, z), new Vector3(cuts[i + 1], -thick * 0.5f, z), Vector3.up, wide - 0.004f, thick, 0.007f);
            int studs = Mathf.Max(2, Mathf.RoundToInt(d.Spec.Width / 0.9f) + 1);
            for (int i = 0; i < studs; i++)
                d.Pen.Stud(new Vector3(Mathf.Lerp(-d.Half + 0.24f, d.Half - 0.24f, i / (studs - 1f)), 0f, z), Vector3.up, 0.026f, 0.009f);
        }

        // Planks side by side along the dock between two cross planks, each a hair higher or lower.
        private static void Panel(KwPierDraft d, float from, float to)
        {
            int count = Mathf.Max(4, Mathf.RoundToInt(d.Spec.Width / (d.Kind.Board + d.Kind.Gap)));
            float pitch = d.Spec.Width / count, thick = d.Kind.Thick;
            for (int i = 0; i < count; i++)
            {
                float x = -d.Half + pitch * (i + 0.5f), y = d.Draw(-0.004f, 0f) - thick * 0.5f;
                d.Pen.Board(new Vector3(x, y, from + 0.002f), new Vector3(x, y, to - 0.002f), Vector3.up, pitch - d.Kind.Gap, thick, 0.007f);
            }
        }

        // A cap beam, a horn carved at each end that is not another dock's.
        private static void Cap(KwPierDraft d, float z)
        {
            Vector2 cap = d.Kind.Cap;
            float y = d.Kind.JoistFoot - cap.y * 0.5f;
            d.Pen.Timber(new Vector3(-d.Half, y, z), new Vector3(d.Half, y, z), Vector3.up, cap.x, cap.y, 0.02f, 0.02f);
            foreach (float side in new[] { -1f, 1f })
            {
                if (d.Open(side, z - 0.12f, z + 0.12f))
                    continue;
                Tip(d, side, y, z);
                d.Edge.Hoop(new Vector3(side * (d.Half - 0.03f), y, z), new Vector3(side * (d.Half + 0.035f), y, z), Vector3.up, cap.x, cap.y, 0.02f);
            }
        }

        // The horn: the beam's end carved to a blunt point that rises, a stud on its tip.
        private static void Tip(KwPierDraft d, float side, float y, float z)
        {
            float w = d.Kind.Cap.x * 0.5f, h = d.Kind.Cap.y * 0.5f, a = side * (d.Half - 0.01f), b = side * (d.Half + Horn);
            Vector3[] c =
            {
                new Vector3(a, y - h, z - w), new Vector3(a, y - h, z + w), new Vector3(b, y + h * 0.35f, z + w * 0.6f), new Vector3(b, y + h * 0.35f, z - w * 0.6f),
                new Vector3(a, y + h, z - w), new Vector3(a, y + h, z + w), new Vector3(b, y + h * 1.45f, z + w * 0.6f), new Vector3(b, y + h * 1.45f, z - w * 0.6f),
            };
            KwPierBlock.Make(d.Edge.Mesh, c, d.Edge.Uv, d.Edge.Uv.Timber(Horn));
            d.Edge.Stud(new Vector3(b, y + h * 0.9f, z), Vector3.right * side, 0.035f, 0.02f);
        }

        // A pole in its bark, its head squared, planed and hooped.
        public override void Post(KwPierPen pen, System.Random random, Vector3 top, Vector3 foot, float half)
        {
            float tall = top.y - foot.y, head = Mathf.Min(0.42f, tall * 0.4f);
            Vector3 neck = top - Vector3.up * head;
            pen.Mesh.Round(foot, neck + Vector3.up * 0.02f, half, half * 0.96f, pen.Uv.Pole, pen.Uv, false, true);
            pen.Timber(neck, top, Vector3.forward, half * 1.72f, half * 1.72f, half * 0.4f, half * 0.4f);
            if (tall > 0.35f)
                Hoop(pen, neck + Vector3.up * 0.05f, half * 0.86f);
        }

        public override void Band(KwPierPen pen, Vector3 at, float half) => pen.Ring(at, Vector3.up, half, 0.07f);

        private static void Hoop(KwPierPen pen, Vector3 at, float half) =>
            pen.Hoop(at - Vector3.up * 0.035f, at + Vector3.up * 0.035f, Vector3.forward, half * 2f, half * 2f, half * 0.46f);

        // A length of rail on turned blocks, its ends shod.
        private static void Rail(KwPierDraft d, float side, float from, float to)
        {
            Vector2 curb = d.Kind.Curb;
            float x = side * (d.Half - curb.x * 0.5f), tall = curb.y - Block, y = Block + tall * 0.5f;
            d.Edge.Timber(new Vector3(x, y, from), new Vector3(x, y, to), Vector3.up, curb.x - 0.01f, tall, 0.024f, 0.01f);
            int blocks = Mathf.Max(1, Mathf.RoundToInt((to - from) / 0.7f));
            for (int i = 0; i <= blocks; i++)
                Turned(d.Edge, new Vector3(x, 0f, Mathf.Lerp(from + 0.07f, to - 0.07f, i / (float)blocks)));
            if (to - from < 0.4f)
                return;
            foreach (float at in new[] { from + 0.035f, to - 0.035f })
                d.Edge.Hoop(new Vector3(x, y, at - 0.032f), new Vector3(x, y, at + 0.032f), Vector3.up, curb.x - 0.01f, tall, 0.024f);
        }

        // A turned block under the rail, narrow at its waist.
        private static void Turned(KwPierPen pen, Vector3 at)
        {
            Vector3 waist = at + Vector3.up * (Block * 0.5f), top = at + Vector3.up * (Block + 0.004f);
            pen.Mesh.Round(at, waist, 0.052f, 0.034f, pen.Uv.Timber, pen.Uv, false, false);
            pen.Mesh.Round(waist, top, 0.034f, 0.052f, pen.Uv.Timber, pen.Uv, false, false);
        }
    }
}
