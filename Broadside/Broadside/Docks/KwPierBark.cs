using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The ancient bark dock (the Swamp's): thick slabs sawn once through the log, their long edges still in the bark, each
    /// tapering its own way, iron dogs driven across their joints; log joists and cap beams with their ends sticking out;
    /// trunks with three roots wound round them for pilings, an iron hoop under each cap beam; and a crooked log for a curb,
    /// held down by iron.
    /// </summary>
    public sealed class KwPierBark : KwPierStyle
    {
        private const float Taper = 0.022f, Lift = 0.006f, Dogs = 0.6f;

        public override KwPierRungs Ladder => new KwPierRungs("log", 0.046f, "stick", 0.027f);

        public override void Dock(KwPierDraft d)
        {
            List<Vector2> rows = d.Rows(d.Kind.Gap, (0.26f, 0.37f));
            for (int i = 0; i < rows.Count; i++)
                Row(d, rows[i], i > 0, i + 1 < rows.Count);
            float radius = d.Kind.Joist.y * 0.5f;
            foreach (float x in d.Joists(0.14f))
                d.Pen.Mesh.Log(new Vector3(x, -d.Kind.Thick - radius, 0f), new Vector3(x, -d.Kind.Thick - radius, d.Length), radius, d.Pen.Uv, true, true);
            foreach (float z in d.Caps(d.Kind.Cap.x * 0.5f))
                Cap(d, z);
            foreach ((Vector3 top, Vector3 foot, _) in d.Pilings())
                Post(d.Pen, d.Random, top + Vector3.up * 0.05f, foot, d.Kind.Post * 0.5f);
            d.Curbs(1.7f, 3.1f, (side, from, to, dice) => Curb(d, side, from, to, dice));
        }

        // One row of slabs across the deck: each end of a slab a little narrower or not (never the edge another section meets),
        // its outer end past the side by a little, flush where the side is open.
        private static void Row(KwPierDraft d, Vector2 row, bool before, bool after)
        {
            List<float> cuts = d.Cuts(-d.Half, d.Half, d.Kind.BoardRun);
            float left = d.Draw(-0.015f, 0.045f), right = d.Draw(-0.015f, 0.045f);
            (left, right) = (d.Open(-1f, row.x, row.y) ? 0f : left, d.Open(1f, row.x, row.y) ? 0f : right);
            for (int i = 0; i + 1 < cuts.Count; i++)
            {
                float a = i == 0 ? cuts[i] - left : cuts[i] + 0.004f, b = i + 2 == cuts.Count ? cuts[i + 1] + right : cuts[i + 1] - 0.004f;
                Slab(d, a, b, row, before, after);
                bool dog = d.Draw(0f, 1f) < Dogs;
                float turn = d.Draw(-0.03f, 0.03f), at = Mathf.Lerp(row.x, row.y, d.Draw(0.35f, 0.65f));
                if (i > 0 && dog)
                    d.Pen.Strap(new Vector3(cuts[i] - 0.1f, 0.011f, at - turn), new Vector3(cuts[i] + 0.1f, 0.011f, at + turn), Vector3.up, 0.036f, 0.014f);
            }
        }

        private static void Slab(KwPierDraft d, float a, float b, Vector2 row, bool before, bool after)
        {
            float lift = d.Draw(-Lift, Lift), tilt = d.Draw(-Lift, Lift), thick = d.Kind.Thick;
            float[] near = { d.Draw(0f, Taper), d.Draw(0f, Taper) }, far = { d.Draw(0f, Taper), d.Draw(0f, Taper) };
            Vector3[] c = new Vector3[8];
            for (int k = 0; k < 4; k++)
            {
                int end = k == 2 || k == 3 ? 1 : 0;
                bool upper = k == 1 || k == 2;
                float z = upper ? row.y - (after ? far[end] : 0f) : row.x + (before ? near[end] : 0f), y = lift + (end == 0 ? -tilt : tilt);
                (c[k], c[k + 4]) = (new Vector3(end == 0 ? a : b, y - thick, z), new Vector3(end == 0 ? a : b, y, z));
            }
            KwPierBlock.Make(d.Pen.Mesh, c, d.Pen.Uv, d.Pen.Uv.Board(b - a, row.y - row.x), 0.005f);
        }

        private static void Cap(KwPierDraft d, float z)
        {
            float radius = d.Kind.Cap.y * 0.5f, y = d.Kind.JoistFoot - radius, left = d.Draw(0.06f, 0.2f), right = d.Draw(0.06f, 0.2f);
            left = d.Open(-1f, z - radius, z + radius) ? 0f : left;
            right = d.Open(1f, z - radius, z + radius) ? 0f : right;
            d.Pen.Mesh.Log(new Vector3(-d.Half - left, y, z), new Vector3(d.Half + right, y, z), radius, d.Pen.Uv, true, true);
        }

        // A trunk with three roots wound up it, spreading a little at its foot, hooped under its top.
        public override void Post(KwPierPen pen, System.Random random, Vector3 top, Vector3 foot, float half)
        {
            float trunk = half * 0.76f, root = half * 0.28f, tall = top.y - foot.y, start = KwPierRough.Draw(random, 0f, 6.28f);
            float turn = KwPierRough.Draw(random, 0.8f, 1.3f) * (random.NextDouble() < 0.5 ? -1f : 1f);
            pen.Mesh.Log(foot, top, trunk, pen.Uv, false, true);
            for (int i = 0; i < 3; i++)
            {
                float from = tall > 1f ? KwPierRough.Draw(random, 0f, 0.12f) * tall : 0f;
                List<Vector3> path = KwPierStem.Wound(foot, top - Vector3.up * from, half - root, start + i * 2.09f, turn * tall, 0.45f, t => 0.07f * Mathf.Pow(1f - t, 5f));
                KwPierStem.Draw(pen, path, n => root * (1.15f - 0.4f * n / (path.Count - 1f)), 5, false);
            }
            if (tall > 0.35f)
                Band(pen, top - Vector3.up * 0.17f, half);
        }

        public override void Band(KwPierPen pen, Vector3 at, float half) => pen.Ring(at, Vector3.up, half, 0.06f);

        // A length of crooked log on the deck, an iron band over it near each end.
        private static void Curb(KwPierDraft d, float side, float from, float to, System.Random dice)
        {
            float radius = KwPierRough.Draw(dice, 0.072f, 0.086f), x = side * (d.Half - 0.092f), bend = KwPierRough.Draw(dice, -0.016f, 0.016f), y = radius - 0.008f;
            Vector3 a = new Vector3(x, y, from), b = new Vector3(x, y, to), m = (a + b) * 0.5f + Vector3.right * bend;
            d.Edge.Mesh.Round(a, m, radius, radius * 0.97f, d.Edge.Uv.Timber, d.Edge.Uv, true, false);
            d.Edge.Mesh.Round(m, b, radius * 0.97f, radius * 0.92f, d.Edge.Uv.Timber, d.Edge.Uv, false, true);
            if (to - from < 0.6f)
                return;
            foreach (float at in new[] { from + 0.24f, to - 0.24f })
                d.Edge.Ring(new Vector3(x, y, at), Vector3.forward, radius, 0.045f);
        }
    }
}
