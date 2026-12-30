using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Carving
{
    /// <summary>One strand's way through a crossing: how far along it, over or under, and how much of it the other one hides.</summary>
    public sealed class Pass
    {
        public Pass(int strand, float run, float hidden)
        {
            (Strand, Run, Hidden) = (strand, run, hidden);
        }

        public int Strand { get; }
        public float Run { get; }

        /// <summary>Along the strand, from the crossing to the edge of the ribbon it crosses, for a ribbon a metre wide.</summary>
        public float Hidden { get; }

        public bool Over { get; set; }

        /// <summary>The other strand's pass through the same crossing.</summary>
        public Pass Other { get; set; }
    }

    /// <summary>
    /// A carved pattern: strands in a plane (<see cref="Strand"/>). It finds where they cross and leads every one over and
    /// under in turn, as knotwork must; that always works out for lines in a plane. A pattern that goes on (a band along a
    /// beam) repeats after its <see cref="Period"/> along y: a strand that ends at the top goes on as the one that starts at
    /// the bottom there, and the turns carry on through the joint.
    /// </summary>
    public sealed class Knot
    {
        private const float Same = 0.002f;
        private readonly List<Pass>[] passes;

        public Knot(params Strand[] strands) : this(0f, strands)
        {
        }

        public Knot(float period, IEnumerable<Strand> strands)
        {
            (Period, Strands) = (period, strands.ToArray());
            passes = Strands.Select(_ => new List<Pass>()).ToArray();
            for (int a = 0; a < Strands.Count; a++)
            {
                for (int b = a; b < Strands.Count; b++)
                    Cross(a, b);
            }
            foreach (List<Pass> along in passes)
                along.Sort((a, b) => a.Run.CompareTo(b.Run));
            Sound = Weave();
        }

        public IReadOnlyList<Strand> Strands { get; }

        /// <summary>After how many metres along y the pattern repeats; 0 when it stands alone.</summary>
        public float Period { get; }

        /// <summary>Every strand goes over and under in turn, through the joints too.</summary>
        public bool Sound { get; }

        /// <summary>A strand's crossings in order along it.</summary>
        public IReadOnlyList<Pass> Passes(int strand) => passes[strand];

        // ---- Where they cross ----

        private void Cross(int a, int b)
        {
            Strand one = Strands[a], two = Strands[b];
            for (int i = 0; i < one.Spans; i++)
            {
                // A strand crosses itself too, but not where one length joins the next.
                for (int j = a == b ? i + 2 : 0; j < two.Spans; j++)
                {
                    if (a == b && one.Closed && i == 0 && j == one.Spans - 1)
                        continue;
                    Meet(a, i, b, j);
                }
            }
        }

        private void Meet(int a, int i, int b, int j)
        {
            Strand one = Strands[a], two = Strands[b];
            Vector2 p = one.From(i), r = one.To(i) - p, q = two.From(j), s = two.To(j) - q;
            float turn = r.x * s.y - r.y * s.x;
            if (Mathf.Abs(turn) < 1e-7f)
                return;
            Vector2 apart = q - p;
            float t = (apart.x * s.y - apart.y * s.x) / turn, u = (apart.x * r.y - apart.y * r.x) / turn;
            // A half open length: a crossing on a bend's point belongs to one of its two lengths.
            if (t < 0f || t >= 1f || u < 0f || u >= 1f)
                return;
            float sine = Mathf.Abs(turn) / (r.magnitude * s.magnitude);
            float along = one.Run(i) + r.magnitude * t, on = two.Run(j) + s.magnitude * u;
            Pass first = new Pass(a, along, two.WideAt(on) * 0.5f / sine), second = new Pass(b, on, one.WideAt(along) * 0.5f / sine);
            (first.Other, second.Other) = (second, first);
            passes[a].Add(first);
            passes[b].Add(second);
        }

        // ---- Over and under ----

        // Every pass is the opposite of the one before and after it on its strand, and of the other one in its crossing.
        private bool Weave()
        {
            Dictionary<Pass, List<Pass>> turns = passes.SelectMany(p => p).ToDictionary(p => p, p => new List<Pass> { p.Other });
            void Join(Pass a, Pass b)
            {
                turns[a].Add(b);
                turns[b].Add(a);
            }
            for (int s = 0; s < Strands.Count; s++)
            {
                for (int i = 0; i + 1 < passes[s].Count; i++)
                    Join(passes[s][i], passes[s][i + 1]);
                Pass next = Following(s);
                if (passes[s].Count > 0 && next != null && next != passes[s].Last())
                    Join(passes[s].Last(), next);
            }
            return Spread(turns);
        }

        // The first pass after a strand's last: a loop's own first, or that of the strand it goes on as past the joint.
        private Pass Following(int strand)
        {
            Strand s = Strands[strand];
            if (s.Closed || Period <= 0f)
                return s.Closed ? passes[strand].FirstOrDefault() : null;
            Vector2 end = s.Points[s.Points.Count - 1] - new Vector2(0f, Period);
            int on = Strands.ToList().FindIndex(o => !o.Closed && Vector2.Distance(o.Points[0], end) < Same);
            return on < 0 ? null : passes[on].FirstOrDefault();
        }

        private static bool Spread(Dictionary<Pass, List<Pass>> turns)
        {
            HashSet<Pass> done = new HashSet<Pass>();
            bool sound = true;
            foreach (Pass start in turns.Keys)
            {
                if (!done.Contains(start))
                    sound &= Spread(turns, start, done);
            }
            return sound;
        }

        // From one pass, laid over, to all that hang together with it.
        private static bool Spread(Dictionary<Pass, List<Pass>> turns, Pass start, HashSet<Pass> done)
        {
            bool sound = done.Add(start);
            start.Over = true;
            Queue<Pass> open = new Queue<Pass>(new[] { start });
            while (open.Count > 0)
            {
                Pass at = open.Dequeue();
                foreach (Pass near in turns[at])
                {
                    if (done.Add(near))
                    {
                        near.Over = !at.Over;
                        open.Enqueue(near);
                    }
                    sound &= near.Over != at.Over;
                }
            }
            return sound;
        }
    }
}