using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The Yggdrasil wood dock (the Mistlands'): narrow boards running out to both sides from a plank down its middle, chitin
    /// plates across that at every station; round joists; cap beams grown to a curve, their thin ends rising past the sides,
    /// ringed in chitin; three stems twisted together for each piling; and two vines winding round each other for a curb.
    /// </summary>
    public sealed class KwPierRooted : KwPierStyle
    {
        private const float Spine = 0.3f, Turn = 7f;

        // A cap beam's end from its tip in: how far past the side, how far it has risen, its thickness against the middle's.
        private static readonly (float Past, float Up, float Share)[] Horn = { (0.2f, 0.15f, 0.34f), (0.13f, 0.06f, 0.56f), (0.03f, 0.008f, 0.8f), (-0.12f, 0f, 0.95f), (-0.35f, 0f, 1f) };
        private static readonly (float Past, float Up, float Share)[] Cut = { (0f, 0f, 1f), (-0.35f, 0f, 1f) };

        public override KwPierRungs Ladder => new KwPierRungs("vine", 0.03f, "stick", 0.022f);

        public override void Dock(KwPierDraft d)
        {
            foreach (Vector2 row in d.Rows(d.Kind.Gap, (0.17f, 0.21f)))
            {
                Boards(d, row, -1f);
                Boards(d, row, 1f);
            }
            Middle(d);
            float radius = d.Kind.Joist.y * 0.5f;
            foreach (float x in d.Joists(0.11f))
                d.Pen.Mesh.Log(new Vector3(x, -d.Kind.Thick - radius, 0f), new Vector3(x, -d.Kind.Thick - radius, d.Length), radius, d.Pen.Uv, true, true);
            foreach (float z in d.Caps(d.Kind.Cap.x * 0.5f))
                Cap(d, z);
            foreach ((Vector3 top, Vector3 foot, _) in d.Pilings())
                Post(d.Pen, d.Random, top + Vector3.up * 0.06f, foot, d.Kind.Post * 0.5f);
            foreach (float side in new[] { -1f, 1f })
            {
                foreach (Vector2 run in d.Runs(side))
                    Vines(d, side, run);
            }
        }

        // A row's boards from the middle plank out to one side.
        private static void Boards(KwPierDraft d, Vector2 row, float side)
        {
            float thick = d.Kind.Thick, z = (row.x + row.y) * 0.5f;
            List<float> cuts = d.Cuts(Spine * 0.5f + 0.004f, d.Half, d.Kind.BoardRun);
            for (int i = 0; i + 1 < cuts.Count; i++)
            {
                float y = d.Draw(-0.004f, 0.001f) - thick * 0.5f;
                d.Pen.Board(new Vector3(side * (cuts[i] + 0.002f), y, z), new Vector3(side * (cuts[i + 1] - 0.002f), y, z), Vector3.up, row.y - row.x, thick, 0.009f);
            }
        }

        // The middle plank in lengths, two boards wide, a plate of chitin over it at each station.
        private static void Middle(KwPierDraft d)
        {
            float half = Spine * 0.25f;
            for (int i = 0; i + 1 < d.Spec.Stations; i++)
            {
                foreach (float x in new[] { -half, half })
                    d.Pen.Board(new Vector3(x, -0.026f, d.Spec.StationZ(i)), new Vector3(x, -0.026f, d.Spec.StationZ(i + 1)), Vector3.up, Spine * 0.5f - 0.004f, 0.066f, 0.008f);
            }
            for (int i = 0; i < d.Spec.Stations; i++)
            {
                float z = Mathf.Clamp(d.Spec.StationZ(i), 0.055f, d.Length - 0.055f);
                d.Pen.Strap(new Vector3(-Spine * 0.58f, 0.01f, z), new Vector3(Spine * 0.58f, 0.01f, z), Vector3.up, 0.11f, 0.014f);
            }
        }

        // A cap beam thickest under the deck, its ends thinning and rising past the sides; cut flush where a side is open.
        private static void Cap(KwPierDraft d, float z)
        {
            float r = d.Kind.Cap.y * 0.5f, y = d.Kind.JoistFoot - r;
            bool left = d.Open(-1f, z - 0.12f, z + 0.12f), right = d.Open(1f, z - 0.12f, z + 0.12f);
            List<Vector3> path = new List<Vector3>();
            List<float> thick = new List<float>();
            void Add((float Past, float Up, float Share) at, float side)
            {
                path.Add(new Vector3(side * (d.Half + at.Past), y + at.Up, z));
                thick.Add(r * at.Share);
            }
            foreach (var at in left ? Cut : Horn)
                Add(at, -1f);
            (float Past, float Up, float Share)[] end = ((float Past, float Up, float Share)[])(right ? Cut : Horn).Clone();
            Array.Reverse(end);
            foreach (var at in end)
                Add(at, 1f);
            KwPierStem.Draw(d.Pen, path, i => thick[i], 7, true);
            foreach ((bool open, float side) in new[] { (left, -1f), (right, 1f) })
            {
                if (!open)
                    d.Edge.Ring(new Vector3(side * (d.Half + 0.11f), y + 0.044f, z), new Vector3(side, 0.62f, 0f), r * 0.6f, 0.05f);
            }
        }

        public override void Post(KwPierPen pen, System.Random random, Vector3 top, Vector3 foot, float half)
        {
            float strand = half * 0.52f, tall = top.y - foot.y, start = KwPierRough.Draw(random, 0f, 6.28f), turn = Turn * 0.42f * tall * (random.NextDouble() < 0.5 ? -1f : 1f);
            for (int i = 0; i < 3; i++)
            {
                List<Vector3> path = KwPierStem.Wound(foot, top, half - strand, start + i * 2.094f, turn, 0.4f, t => 0.05f * Mathf.Pow(1f - t, 6f));
                KwPierStem.Draw(pen, path, _ => strand, 5, true);
            }
            if (tall > 0.35f)
                Band(pen, top - Vector3.up * 0.16f, half);
        }

        public override void Band(KwPierPen pen, Vector3 at, float half) => pen.Ring(at, Vector3.up, half, 0.08f);

        // Two vines winding round each other along a run of the edge, thin at its ends, plates of chitin holding them down.
        private static void Vines(KwPierDraft d, float side, Vector2 run)
        {
            Vector3 a = new Vector3(side * (d.Half - 0.09f), 0.082f, run.x), b = new Vector3(a.x, a.y, run.y);
            float length = run.y - run.x;
            foreach (float start in new[] { 0f, Mathf.PI })
            {
                List<Vector3> path = KwPierStem.Wound(a, b, 0.038f, start, Turn * length, 0.21f);
                KwPierStem.Draw(d.Edge, path, i => 0.045f * Mathf.Clamp01(0.45f + 0.25f * Mathf.Min(i, path.Count - 1 - i)), 5, true);
            }
            int plates = Mathf.Max(1, Mathf.RoundToInt(length / 2f));
            for (int i = 0; i <= plates && length > 0.4f; i++)
                d.Edge.Ring(new Vector3(a.x, a.y, Mathf.Lerp(run.x + 0.12f, run.y - 0.12f, i / (float)plates)), Vector3.forward, 0.084f, 0.07f);
        }
    }
}
