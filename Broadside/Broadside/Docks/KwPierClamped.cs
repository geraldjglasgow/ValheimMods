using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The ashwood dock (the Ashlands'): thick, wide charred boards; heavy joists; cap beams in pairs that clamp each post
    /// between them, flametal bolts through both; massive chamfered posts banded in flametal, a strap down each; a flametal
    /// strip along the deck's sides; and a curb with a ridged top, shod and spiked in flametal.
    /// </summary>
    public sealed class KwPierClamped : KwPierStyle
    {
        private const float Beam = 0.1f, Past = 0.15f, Ridge = 0.062f;

        public override KwPierRungs Ladder => new KwPierRungs("square", 0.039f, "tread", 0.015f);

        public override void Dock(KwPierDraft d)
        {
            foreach (Vector2 row in d.Rows(d.Kind.Gap, (0.26f, 0.32f)))
                Row(d, row);
            Vector2 joist = d.Kind.Joist;
            foreach (float x in d.Joists(joist.x * 0.5f + 0.02f))
                d.Pen.Timber(new Vector3(x, -d.Kind.Thick - joist.y * 0.5f, 0f), new Vector3(x, -d.Kind.Thick - joist.y * 0.5f, d.Length), Vector3.up, joist.x, joist.y, 0f, 0.02f);
            float half = d.Kind.Post * 0.5f;
            foreach (float z in d.Caps(half))
            {
                Clamp(d, z, -(half + Beam * 0.5f));
                Clamp(d, z, half + Beam * 0.5f);
            }
            foreach ((Vector3 top, Vector3 foot, _) in d.Pilings())
                Post(d.Pen, d.Random, new Vector3(top.x, d.Kind.JoistFoot, top.z), foot, half);
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * (d.Half + 0.004f);
                foreach (Vector2 run in d.Runs(side))
                    d.Edge.Strap(new Vector3(x, -0.045f, run.x), new Vector3(x, -0.045f, run.y), Vector3.right * side, 0.05f, 0.012f);
            }
            d.Curbs(2.4f, 3.6f, (side, from, to, _) => Curb(d, side, from, to));
        }

        private static void Row(KwPierDraft d, Vector2 row)
        {
            float thick = d.Kind.Thick, z = (row.x + row.y) * 0.5f;
            List<float> cuts = d.Cuts(-d.Half, d.Half, d.Kind.BoardRun);
            for (int i = 0; i + 1 < cuts.Count; i++)
            {
                float y = d.Draw(-0.006f, 0.003f) - thick * 0.5f;
                d.Pen.Board(new Vector3(cuts[i] + 0.004f, y, z), new Vector3(cuts[i + 1] - 0.004f, y, z), Vector3.up, row.y - row.x, thick, 0.016f);
            }
        }

        // One of a station's pair of cap beams, off its posts' middle by so much; at the section's ends the outer one is left
        // out, so nothing stands past them.
        private static void Clamp(KwPierDraft d, float z, float off)
        {
            float at = z + off, tall = d.Kind.Cap.y, y = d.Kind.JoistFoot - tall * 0.5f, x = KwPierShape.PostX(d.Spec, d.Kind), way = Mathf.Sign(off);
            if (at < Beam * 0.5f - 0.001f || at > d.Length - Beam * 0.5f + 0.001f)
                return;
            bool left = d.Open(-1f, at - 0.1f, at + 0.1f), right = d.Open(1f, at - 0.1f, at + 0.1f);
            Vector3 a = new Vector3(-d.Half - (left ? 0f : Past), y, at), b = new Vector3(d.Half + (right ? 0f : Past), y, at);
            d.Pen.Timber(a, b, Vector3.up, Beam, tall, 0.012f, 0.03f);
            foreach (float bolt in new[] { -x, x })
                d.Pen.Stud(new Vector3(bolt, y, at + way * Beam * 0.5f), Vector3.forward * way, 0.04f, 0.028f);
            if (!left)
                d.Edge.Hoop(a - Vector3.right * 0.004f, a + Vector3.right * 0.06f, Vector3.up, Beam, tall, 0.012f);
            if (!right)
                d.Edge.Hoop(b - Vector3.right * 0.06f, b + Vector3.right * 0.004f, Vector3.up, Beam, tall, 0.012f);
        }

        public override void Post(KwPierPen pen, System.Random random, Vector3 top, Vector3 foot, float half)
        {
            pen.Timber(foot, top, Vector3.forward, half * 2f, half * 2f, half * 0.26f, half * 0.26f);
            if (top.y - foot.y < 0.9f)
                return;
            Band(pen, top - Vector3.up * 0.34f, half);
            Band(pen, top - Vector3.up * 0.78f, half);
            foreach (float side in new[] { -1f, 1f })
                pen.Strap(top + new Vector3(side * (half + 0.004f), -0.36f, 0f), top + new Vector3(side * (half + 0.004f), -0.78f, 0f), Vector3.right * side, 0.07f, 0.012f);
        }

        public override void Band(KwPierPen pen, Vector3 at, float half) =>
            pen.Hoop(at - Vector3.up * 0.045f, at + Vector3.up * 0.045f, Vector3.forward, half * 2f, half * 2f, half * 0.26f);

        // A length of ridged curb, a shoe at each end, spikes along its ridge.
        private static void Curb(KwPierDraft d, float side, float from, float to)
        {
            Vector2 curb = d.Kind.Curb;
            float x = side * (d.Half - curb.x * 0.5f), y = curb.y * 0.5f;
            d.Edge.Timber(new Vector3(x, y, from), new Vector3(x, y, to), Vector3.up, curb.x, curb.y, Ridge);
            if (to - from < 0.5f)
                return;
            foreach (float at in new[] { from + 0.05f, to - 0.05f })
                d.Edge.Hoop(new Vector3(x, y, at - 0.045f), new Vector3(x, y, at + 0.045f), Vector3.up, curb.x, curb.y, Ridge);
            foreach (float at in new[] { from + 0.2f, (from + to) * 0.5f, to - 0.2f })
                d.Edge.Stud(new Vector3(x, curb.y - 0.004f, at), Vector3.up, 0.028f, 0.06f);
        }
    }
}
