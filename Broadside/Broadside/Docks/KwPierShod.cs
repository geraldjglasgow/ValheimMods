using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The silver-bound dock (the Mountains'): planed boards, a wide one and a narrow one in turn, lying behind a rim that
    /// covers their ends; square joists; cap beams past the sides with their ends shod in silver; eight-sided posts with two
    /// silver hoops, a brace from each to its cap beam; and a chamfered curb with silver round its ends and joints, silver
    /// straps down over the rim at every station.
    /// </summary>
    public sealed class KwPierShod : KwPierStyle
    {
        private const float Rim = 0.036f, Past = 0.11f, Chamfer = 0.036f;

        public override KwPierRungs Ladder => new KwPierRungs("square", 0.031f, "stick", 0.021f);

        public override void Dock(KwPierDraft d)
        {
            foreach (Vector2 row in d.Rows(d.Kind.Gap, (0.22f, 0.25f), (0.1f, 0.12f)))
                Row(d, row);
            Vector2 joist = d.Kind.Joist, cap = d.Kind.Cap;
            foreach (float x in d.Joists(Rim + joist.x * 0.5f))
                d.Pen.Timber(new Vector3(x, -d.Kind.Thick - joist.y * 0.5f, 0f), new Vector3(x, -d.Kind.Thick - joist.y * 0.5f, d.Length), Vector3.up, joist.x, joist.y);
            foreach (float side in new[] { -1f, 1f })
                d.Pen.Timber(new Vector3(side * (d.Half - Rim * 0.5f), -0.085f, 0f), new Vector3(side * (d.Half - Rim * 0.5f), -0.085f, d.Length), Vector3.up, Rim, 0.17f, 0.006f, 0.006f);
            foreach (float z in d.Caps(cap.x * 0.5f))
                Cap(d, z);
            foreach ((Vector3 top, Vector3 foot, float side) in d.Pilings())
            {
                Post(d.Pen, d.Random, top, foot, d.Kind.Post * 0.5f);
                Brace(d, top, foot, side);
            }
            d.Curbs(3f, 4f, (side, from, to, _) => Curb(d, side, from, to));
            Straps(d);
        }

        private static void Row(KwPierDraft d, Vector2 row)
        {
            float thick = d.Kind.Thick, half = d.Half - Rim, z = (row.x + row.y) * 0.5f;
            List<float> cuts = d.Cuts(-half, half, d.Kind.BoardRun);
            for (int i = 0; i + 1 < cuts.Count; i++)
            {
                float y = d.Draw(-0.003f, 0.001f) - thick * 0.5f;
                d.Pen.Board(new Vector3(cuts[i] + 0.002f, y, z), new Vector3(cuts[i + 1] - 0.002f, y, z), Vector3.up, row.y - row.x, thick, 0.008f);
            }
        }

        // A cap beam past both sides, its ends in silver; cut flush with a side another dock meets.
        private static void Cap(KwPierDraft d, float z)
        {
            Vector2 cap = d.Kind.Cap;
            float y = d.Kind.JoistFoot - cap.y * 0.5f, left = d.Open(-1f, z - 0.1f, z + 0.1f) ? 0f : Past, right = d.Open(1f, z - 0.1f, z + 0.1f) ? 0f : Past;
            Vector3 a = new Vector3(-d.Half - left, y, z), b = new Vector3(d.Half + right, y, z);
            d.Pen.Timber(a, b, Vector3.up, cap.x, cap.y, 0.025f, 0.025f);
            if (left > 0f)
                d.Edge.Hoop(a - Vector3.right * 0.004f, a + Vector3.right * 0.09f, Vector3.up, cap.x, cap.y, 0.025f);
            if (right > 0f)
                d.Edge.Hoop(b - Vector3.right * 0.09f, b + Vector3.right * 0.004f, Vector3.up, cap.x, cap.y, 0.025f);
        }

        public override void Post(KwPierPen pen, System.Random random, Vector3 top, Vector3 foot, float half)
        {
            pen.Timber(foot, top, Vector3.forward, half * 2f, half * 2f, half * 0.42f, half * 0.42f);
            float tall = top.y - foot.y;
            if (tall > 0.3f)
                Band(pen, top - Vector3.up * 0.1f, half);
            if (tall > 1.1f)
                Band(pen, top - Vector3.up * 0.72f, half);
        }

        public override void Band(KwPierPen pen, Vector3 at, float half) =>
            pen.Hoop(at - Vector3.up * 0.035f, at + Vector3.up * 0.035f, Vector3.forward, half * 2f, half * 2f, half * 0.42f);

        // A brace from the post up to the cap beam, inward.
        private static void Brace(KwPierDraft d, Vector3 top, Vector3 foot, float side)
        {
            float reach = Mathf.Min(0.55f, d.Half - 0.3f);
            if (top.y - foot.y < 1f || reach < 0.25f)
                return;
            Vector3 low = top + new Vector3(-side * d.Kind.Post * 0.4f, -reach, 0f), high = top + new Vector3(-side * (d.Kind.Post * 0.4f + reach), 0.01f, 0f);
            d.Pen.Timber(low, high, Vector3.forward, 0.09f, 0.1f, 0.015f, 0.015f);
        }

        // A length of curb, silver round each end.
        private static void Curb(KwPierDraft d, float side, float from, float to)
        {
            Vector2 curb = d.Kind.Curb;
            float x = side * (d.Half - curb.x * 0.5f), y = curb.y * 0.5f;
            d.Edge.Timber(new Vector3(x, y, from), new Vector3(x, y, to), Vector3.up, curb.x, curb.y, Chamfer);
            foreach (float at in to - from > 0.4f ? new[] { from + 0.045f, to - 0.045f } : new[] { (from + to) * 0.5f })
                d.Edge.Hoop(new Vector3(x, y, at - 0.038f), new Vector3(x, y, at + 0.038f), Vector3.up, curb.x, curb.y, Chamfer);
        }

        // A strap down over the rim at each station the side is not open at.
        private static void Straps(KwPierDraft d)
        {
            for (int i = 0; i < d.Spec.Stations; i++)
            {
                float z = Mathf.Clamp(d.Spec.StationZ(i), 0.05f, d.Length - 0.05f);
                foreach (float side in new[] { -1f, 1f })
                {
                    float x = side * (d.Half + 0.004f);
                    if (!d.Open(side, z - 0.05f, z + 0.05f))
                        d.Edge.Strap(new Vector3(x, 0.004f, z), new Vector3(x, -0.2f, z), Vector3.right * side, 0.07f, 0.01f);
                }
            }
        }
    }
}
