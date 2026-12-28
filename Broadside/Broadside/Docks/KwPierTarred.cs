using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The tarred dock (the Plains'): wide tarred boards with two black metal runners laid along them; heavy square joists and
    /// caps; square posts hooped in black metal, crossed braces between each pair where the dock stands high enough; and for a
    /// curb a rail raised on blocks, so water runs off under it, a black metal strap over every block.
    /// </summary>
    public sealed class KwPierTarred : KwPierStyle
    {
        private const float Block = 0.07f, Runner = 0.07f, Past = 0.07f, Lengths = 2.4f;

        public override KwPierRungs Ladder => new KwPierRungs("square", 0.034f, "bar", 0.016f);

        public override void Dock(KwPierDraft d)
        {
            foreach (Vector2 row in d.Rows(d.Kind.Gap, (0.24f, 0.29f)))
                Row(d, row);
            Vector2 joist = d.Kind.Joist, cap = d.Kind.Cap;
            foreach (float x in d.Joists(joist.x * 0.5f + 0.03f))
                d.Pen.Timber(new Vector3(x, -d.Kind.Thick - joist.y * 0.5f, 0f), new Vector3(x, -d.Kind.Thick - joist.y * 0.5f, d.Length), Vector3.up, joist.x, joist.y);
            Runners(d);
            foreach (float z in d.Caps(cap.x * 0.5f))
            {
                float left = d.Open(-1f, z - 0.1f, z + 0.1f) ? 0f : Past, right = d.Open(1f, z - 0.1f, z + 0.1f) ? 0f : Past, y = d.Kind.JoistFoot - cap.y * 0.5f;
                d.Pen.Timber(new Vector3(-d.Half - left, y, z), new Vector3(d.Half + right, y, z), Vector3.up, cap.x, cap.y, 0.012f, 0.03f);
            }
            foreach ((Vector3 top, Vector3 foot, _) in d.Pilings())
                Post(d.Pen, d.Random, top, foot, d.Kind.Post * 0.5f);
            Braces(d);
            d.Curbs(3f, 4f, (side, from, to, _) => Rail(d, side, from, to));
        }

        private static void Row(KwPierDraft d, Vector2 row)
        {
            float thick = d.Kind.Thick, z = (row.x + row.y) * 0.5f;
            List<float> cuts = d.Cuts(-d.Half, d.Half, d.Kind.BoardRun);
            for (int i = 0; i + 1 < cuts.Count; i++)
            {
                float y = d.Draw(-0.004f, 0.002f) - thick * 0.5f;
                d.Pen.Board(new Vector3(cuts[i] + 0.003f, y, z), new Vector3(cuts[i + 1] - 0.003f, y, z), Vector3.up, row.y - row.x, thick, 0.01f);
            }
        }

        // Two bars of black metal along the deck, in lengths, a stud's head at each end.
        private static void Runners(KwPierDraft d)
        {
            foreach (float x in new[] { -d.Half * 0.52f, d.Half * 0.52f })
            {
                for (float z = 0f; z < d.Length - 0.01f; z += Lengths)
                {
                    float end = Mathf.Min(d.Length, z + Lengths), gap = end < d.Length ? 0.012f : 0f;
                    d.Pen.Strap(new Vector3(x, 0.004f, z), new Vector3(x, 0.004f, end - gap), Vector3.up, Runner, 0.012f);
                    if (end - z < 0.4f)
                        continue;
                    d.Pen.Stud(new Vector3(x, 0.01f, z + 0.07f), Vector3.up, 0.02f, 0.012f);
                    d.Pen.Stud(new Vector3(x, 0.01f, end - gap - 0.07f), Vector3.up, 0.02f, 0.012f);
                }
            }
        }

        public override void Post(KwPierPen pen, System.Random random, Vector3 top, Vector3 foot, float half)
        {
            pen.Timber(foot, top, Vector3.forward, half * 2f, half * 2f, 0.02f, 0.02f);
            if (top.y - foot.y > 0.3f)
                Band(pen, top - Vector3.up * 0.09f, half);
            if (top.y - foot.y > 0.9f)
                Band(pen, top - Vector3.up * 0.32f, half);
        }

        public override void Band(KwPierPen pen, Vector3 at, float half) =>
            pen.Hoop(at - Vector3.up * 0.04f, at + Vector3.up * 0.04f, Vector3.forward, half * 2f, half * 2f, 0.02f);

        // Two braces crossed between a station's pilings, one against the other on their inner face, where they are long enough.
        private static void Braces(KwPierDraft d)
        {
            float x = KwPierShape.PostX(d.Spec, d.Kind), off = d.Kind.Post * 0.5f + 0.026f;
            for (int i = 0; i < d.Spec.Stations; i++)
            {
                float deep = Mathf.Min(d.Spec.Depths[i].x, d.Spec.Depths[i].y), top = d.Kind.CapFoot - 0.42f, foot = Mathf.Max(-deep + 0.2f, d.Kind.CapFoot - 2.8f);
                if (top - foot < 0.7f)
                    continue;
                float z = KwPierShape.PostZ(d.Spec, d.Kind, i), way = i + 1 == d.Spec.Stations ? -1f : 1f, near = z + off * way, far = z + (off + 0.052f) * way;
                d.Pen.Timber(new Vector3(-x, foot, near), new Vector3(x, top, near), Vector3.forward, 0.15f, 0.05f, 0.006f, 0.006f);
                d.Pen.Timber(new Vector3(x, foot, far), new Vector3(-x, top, far), Vector3.forward, 0.15f, 0.05f, 0.006f, 0.006f);
            }
        }

        // A length of the raised rail on its blocks.
        private static void Rail(KwPierDraft d, float side, float from, float to)
        {
            Vector2 curb = d.Kind.Curb;
            float x = side * (d.Half - curb.x * 0.5f), tall = curb.y - Block, y = Block + tall * 0.5f;
            d.Edge.Timber(new Vector3(x, y, from), new Vector3(x, y, to), Vector3.up, curb.x, tall, 0.022f, 0.008f);
            int blocks = to - from < 0.5f ? 0 : Mathf.Max(1, Mathf.RoundToInt((to - from) / 1.3f));
            for (int i = 0; i <= blocks; i++)
            {
                float at = blocks == 0 ? (from + to) * 0.5f : Mathf.Lerp(from + 0.13f, to - 0.13f, i / (float)blocks), half = Mathf.Min(0.1f, (to - from) * 0.5f);
                d.Edge.Timber(new Vector3(x, Block * 0.5f, at - half), new Vector3(x, Block * 0.5f, at + half), Vector3.up, curb.x - 0.01f, Block);
                d.Edge.Hoop(new Vector3(x, y, at - 0.03f), new Vector3(x, y, at + 0.03f), Vector3.up, curb.x, tall, 0.022f);
            }
        }
    }
}
