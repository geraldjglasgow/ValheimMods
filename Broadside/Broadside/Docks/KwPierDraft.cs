using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A later material's dock section being drawn (<see cref="KwPierStyle.Dock"/>): its shape, its material, its draws from its
    /// seed, and the pens. What may change when another dock or a ladder meets a side later (curbs, straps on the edge) is
    /// drawn with <see cref="Edge"/>, whose texture places are its own, so nothing else of the dock moves when it does. And what
    /// every style lays out alike: rows of boards, the joists, the stations and their pilings, a curb in pieces cut to the runs
    /// no other dock opens (<see cref="KwPierGaps"/>). Plain geometry.
    /// </summary>
    public sealed class KwPierDraft
    {
        private const float JoistSpacing = 0.9f, Shortest = 0.1f;
        private readonly KwPierGaps gaps;

        public KwPierDraft(KwPierMesh mesh, KwPierSpec spec, KwPierKind kind, KwPierGaps gaps)
        {
            (Spec, Kind, this.gaps) = (spec, kind, gaps);
            Random = new System.Random(spec.Seed);
            Pen = new KwPierPen(mesh, KwPierUv.For(kind, spec.Seed));
            Edge = new KwPierPen(mesh, KwPierUv.For(kind, unchecked(spec.Seed * 17 + 5)));
        }

        public KwPierSpec Spec { get; }
        public KwPierKind Kind { get; }
        public System.Random Random { get; }

        /// <summary>For all of the dock but its edges.</summary>
        public KwPierPen Pen { get; }

        /// <summary>For what the sides wear, which goes where another dock or a ladder opens one.</summary>
        public KwPierPen Edge { get; }

        public float Half => Spec.Width * 0.5f;
        public float Length => Spec.Length;

        public float Draw(float a, float b) => KwPierRough.Draw(Random, a, b);

        /// <summary>Whether a side (-1 left, 1 right) is open to another dock, a ladder or a post somewhere from one point along it to another.</summary>
        public bool Open(float side, float from, float to) => KwPierRough.Flush(gaps, side < 0f ? KwPierGaps.Left : KwPierGaps.Right, from, to);

        /// <summary>The runs of a side nothing opens.</summary>
        public List<Vector2> Runs(float side) => gaps.Runs(side < 0f ? KwPierGaps.Left : KwPierGaps.Right, Length);

        /// <summary>Rows across the deck from its start to its end, each drawn from one of these widths in turn (least, most) and a gap after it, all scaled to fill it.</summary>
        public List<Vector2> Rows(float gap, params (float Least, float Most)[] widths)
        {
            List<float> sizes = new List<float>();
            float total = -gap;
            while (total < Length - 0.02f)
            {
                (float least, float most) = widths[sizes.Count % widths.Length];
                sizes.Add(Draw(least, most));
                total += sizes[sizes.Count - 1] + gap;
            }
            float scale = (Length + gap) / (total + gap), z = 0f;
            List<Vector2> rows = new List<Vector2>();
            for (int i = 0; i < sizes.Count; i++)
            {
                float next = z + (sizes[i] + gap) * scale;
                rows.Add(new Vector2(z, i + 1 == sizes.Count ? Length : next - gap * scale));
                z = next;
            }
            return rows;
        }

        /// <summary>A length cut into boards of at most a run, the first cut somewhere of its own so rows never line up.</summary>
        public List<float> Cuts(float from, float to, float run)
        {
            const float least = 0.35f;
            List<float> cuts = new List<float> { from };
            for (float cut = from + least + Draw(0f, 1f) * (run - least); cut < to - least; cut += run)
                cuts.Add(cut);
            cuts.Add(to);
            return cuts;
        }

        /// <summary>Where the joists run along under the boards: across, from one side's to the other's.</summary>
        public IEnumerable<float> Joists(float inset)
        {
            int count = Mathf.Max(2, Mathf.RoundToInt(Spec.Width / JoistSpacing) + 1);
            for (int i = 0; i < count; i++)
                yield return Mathf.Lerp(-Half + inset, Half - inset, i / (count - 1f));
        }

        /// <summary>Each station with a cap beam of its own (none at a joined start): how far along, kept this far inside the ends.</summary>
        public IEnumerable<float> Caps(float inside)
        {
            for (int i = Spec.Joined ? 1 : 0; i < Spec.Stations; i++)
                yield return Mathf.Clamp(Spec.StationZ(i), inside, Length - inside);
        }

        /// <summary>Every piling: the point under its cap beam, its foot, and its side.</summary>
        public IEnumerable<(Vector3 Top, Vector3 Foot, float Side)> Pilings()
        {
            float x = KwPierShape.PostX(Spec, Kind);
            for (int i = 0; i < Spec.Stations; i++)
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    float foot = -(side < 0f ? Spec.Depths[i].x : Spec.Depths[i].y), z = KwPierShape.PostZ(Spec, Kind, i);
                    if (Kind.CapFoot - foot >= KwPierShape.MinPiling)
                        yield return (new Vector3(side * x, Kind.CapFoot, z), new Vector3(side * x, foot, z), side);
                }
            }
        }

        /// <summary>
        /// A side's curb: pieces of these lengths laid end to end from draws of the side's own, each cut to the runs nothing opens
        /// and made by the style (its side, from and to along the dock, the draws).
        /// </summary>
        public void Curbs(float least, float most, Action<float, float, float, System.Random> make)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                System.Random dice = new System.Random(unchecked(Spec.Seed * 31 + (side < 0f ? 0 : 977) + 7));
                List<Vector2> runs = Runs(side);
                for (float z = 0f; z < Length - 0.01f;)
                {
                    float end = z + KwPierRough.Draw(dice, least, most);
                    end = Length - end < least * 0.5f ? Length : end;
                    int seed = dice.Next();
                    foreach (Vector2 run in runs)
                    {
                        float from = Mathf.Max(z, run.x), to = Mathf.Min(end, run.y);
                        if (to - from >= Shortest)
                            make(side, from, to, new System.Random(seed));
                    }
                    z = end;
                }
            }
        }
    }
}
