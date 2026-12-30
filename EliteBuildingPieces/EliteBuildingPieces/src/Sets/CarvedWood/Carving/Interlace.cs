using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Carving
{
    /// <summary>How the ribbons of a pattern are cut, in metres.</summary>
    public sealed class Ribbon
    {
        /// <summary>What the ribbons are of; their grain runs along them.</summary>
        public Swatch Swatch { get; set; }

        /// <summary>A strand's width at its foot (a strand's own <see cref="Strand.Wide"/> is a share of it).</summary>
        public float Wide { get; set; } = 0.07f;

        /// <summary>How far it stands out of the wood.</summary>
        public float Proud { get; set; } = 0.025f;

        /// <summary>How wide the slope along either edge is.</summary>
        public float Slope { get; set; } = 0.015f;

        /// <summary>How deep its foot is in the wood.</summary>
        public float Sunk { get; set; } = 0.012f;

        /// <summary>What is left of its height where it goes under another one, and over what length it goes down.</summary>
        public float Low { get; set; } = 0.35f;
        public float Ramp { get; set; } = 0.05f;
    }

    /// <summary>
    /// Cuts knotwork: lays a pattern (<see cref="Knot"/>) as raised ribbons with sloping edges on a piece of wood
    /// (<see cref="Ground"/>). Where two cross, one stays up and the other goes down to it and ends beneath it, so
    /// nothing is drawn that nobody sees. Only the relief is made; the wood under it is the caller's.
    /// </summary>
    public static class Interlace
    {
        public static void Cut(Shape shape, Knot knot, Ground ground, Ribbon ribbon)
        {
            for (int i = 0; i < knot.Strands.Count; i++)
                new Course(shape, knot.Strands[i], knot.Passes(i), ground, ribbon).Lay();
        }
    }

    /// <summary>One strand of a pattern on its way: where it can be seen, how high it stands there, and its cut sides.</summary>
    internal sealed class Course
    {
        // Two places on a strand closer than this are one.
        private const float Near = 0.006f;

        private readonly Strand strand;
        private readonly IReadOnlyList<Pass> passes;
        private readonly Ground ground;
        private readonly Ribbon ribbon;
        private readonly Skin skin;
        private readonly Vector2 place;

        public Course(Shape shape, Strand strand, IReadOnlyList<Pass> passes, Ground ground, Ribbon ribbon)
        {
            (this.strand, this.passes, this.ground, this.ribbon) = (strand, passes, ground, ribbon);
            float half = ribbon.Wide * strand.Wide * 0.5f;
            place = ribbon.Swatch.Place(strand.Length, half * 2f, shape.Random);
            Vector2 min = strand.Points.Aggregate(Vector2.Min), max = strand.Points.Aggregate(Vector2.Max), edge = new Vector2(half, half) * 1.5f;
            skin = new Skin(shape.Part(ribbon.Swatch.Look), ground, ground.Edges(min - edge, max + edge).ToList(), ribbon.Sunk);
        }

        public void Lay()
        {
            foreach (List<Vector2> stretch in Stretches())
                Sides(Stations(stretch));
        }

        // ---- Where it is seen: run and level (a share of its height), from one ribbon it goes under to the next ----

        private IEnumerable<List<Vector2>> Stretches()
        {
            List<Pass> under = passes.Where(p => !p.Over).ToList();
            for (int i = 0; i + 1 < under.Count; i++)
                yield return Stretch(under[i], under[i + 1], 0f);
            if (under.Count == 0)
            {
                yield return Stretch(null, null, 0f);
            }
            else if (strand.Closed)
            {
                yield return Stretch(under[under.Count - 1], under[0], strand.Length);
            }
            else
            {
                yield return Stretch(null, under[0], 0f);
                yield return Stretch(under[under.Count - 1], null, 0f);
            }
        }

        // Up from beneath one ribbon and down to the next; on is what a loop's second one is further along.
        private List<Vector2> Stretch(Pass from, Pass to, float on)
        {
            List<Vector2> line = from == null ? new List<Vector2> { new Vector2(0f, 1f) } : Rise(from, from.Run, 1).ToList();
            line.AddRange(to == null ? new[] { new Vector2(strand.Length, 1f) } : Rise(to, to.Run + on, -1).Reverse());
            return line;
        }

        // From beneath a ribbon it meets at this place up to its full height, on along the strand (1) or back along it (-1).
        private IEnumerable<Vector2> Rise(Pass under, float run, int way)
        {
            float edge = under.Hidden * ribbon.Wide;
            yield return new Vector2(run + way * edge * 0.4f, ribbon.Low);
            yield return new Vector2(run + way * edge, ribbon.Low);
            yield return new Vector2(run + way * (edge + Ramp(under, way)), 1f);
        }
        // How long it takes to come up again: it must be up where it next goes over a ribbon itself.
        private float Ramp(Pass under, int way)
        {
            int at = passes.ToList().IndexOf(under) + way;
            if (!strand.Closed && (at < 0 || at >= passes.Count))
                return ribbon.Ramp;
            Pass next = passes[(at + passes.Count) % passes.Count];
            float apart = Mathf.Repeat((next.Run - under.Run) * way, strand.Length);
            return Mathf.Clamp(apart - (next.Hidden + under.Hidden) * ribbon.Wide, Near, ribbon.Ramp);
        }

        // ---- Its cross cuts: at each change of height, each bend, and as often as the wood is round ----

        private readonly struct Station
        {
            public Station(float run, float on, Vector2 at, Vector2 side, float level)
            {
                (Run, On, At, Side, Level) = (run, on, at, side, level);
            }

            public float Run { get; }

            /// <summary>The same on the strand itself: a loop's run may go past its end.</summary>
            public float On { get; }
            public Vector2 At { get; }

            /// <summary>To its left, as long as the edges are off its middle there for a half width of 1 (more in a bend).</summary>
            public Vector2 Side { get; }
            public float Level { get; }
        }

        private List<Station> Stations(List<Vector2> stretch)
        {
            List<float> runs = stretch.Select(p => p.x).ToList();
            float from = runs[0], to = runs[runs.Count - 1];
            for (int lap = 0; lap < (strand.Closed ? 2 : 1); lap++)
            {
                for (int i = 0; i < strand.Points.Count; i++)
                {
                    float run = strand.Run(i) + lap * strand.Length;
                    if (run > from && run < to && !runs.Exists(r => Mathf.Abs(r - run) < Near))
                        runs.Add(run);
                }
            }
            runs.Sort();
            List<Station> stations = new List<Station>();
            foreach (float run in runs)
            {
                Station next = At(run, stretch);
                if (stations.Count > 0)
                    Between(stations, stations[stations.Count - 1], next, stretch);
                stations.Add(next);
            }
            return stations;
        }

        // Round wood needs more of them on a long straight length.
        private void Between(List<Station> stations, Station a, Station b, List<Vector2> stretch)
        {
            float length = Vector2.Distance(a.At, b.At), step = ground.Step((b.At - a.At).normalized);
            int parts = Mathf.CeilToInt(length / step - 0.05f);
            for (int i = 1; i < parts; i++)
                stations.Add(At(Mathf.Lerp(a.Run, b.Run, (float)i / parts), stretch));
        }

        private Station At(float run, List<Vector2> stretch)
        {
            float on = strand.Closed ? Mathf.Repeat(run, strand.Length) : run;
            int span = 0;
            while (span < strand.Spans - 1 && strand.Run(span + 1) <= on)
                span++;
            Vector2 way = strand.Way(span), left = Left(way), at = strand.From(span) + way * (on - strand.Run(span));
            bool first = on - strand.Run(span) < 1e-4f, last = strand.Run(span + 1) - on < 1e-4f;
            if ((first || last) && (strand.Closed || (first ? span > 0 : span < strand.Spans - 1)))
            {
                Vector2 near = Left(strand.Way((span + (first ? strand.Spans - 1 : 1)) % strand.Spans));
                left = (left + near) / (1f + Vector2.Dot(left, near));
            }
            return new Station(run, on, at, left, Level(run, stretch));
        }

        private static Vector2 Left(Vector2 way) => new Vector2(-way.y, way.x);

        private static float Level(float run, List<Vector2> stretch)
        {
            int i = 1;
            while (i < stretch.Count - 1 && stretch[i].x < run)
                i++;
            Vector2 a = stretch[i - 1], b = stretch[i];
            return Mathf.Lerp(a.y, b.y, (run - a.x) / Mathf.Max(1e-6f, b.x - a.x));
        }

        // ---- Its sides: a slope, the flat top, a slope ----

        private void Sides(List<Station> stations)
        {
            for (int side = 0; side < 3; side++)
            {
                for (int i = 0; i + 1 < stations.Count; i++)
                    skin.Lay(Corner(stations[i], side, side), Corner(stations[i], side + 1, side), Corner(stations[i + 1], side + 1, side), Corner(stations[i + 1], side, side));
            }
            if (strand.Closed)
                return;
            if (stations[0].Run < Near)
                Close(stations[0], -1f);
            if (stations[stations.Count - 1].Run > strand.Length - Near)
                Close(stations[stations.Count - 1], 1f);
        }

        private Corner Corner(Station at, int edge, int side) => new Corner(Place(at, edge), Facing(at, side), Map(at, edge));

        // Half its width there, and the slope along its edges: less where a body tapers off.
        private float Half(Station at) => ribbon.Wide * strand.WideAt(at.On) * 0.5f;

        private float Slope(Station at) => strand.Swell == null ? ribbon.Slope : Mathf.Min(ribbon.Slope, Half(at) * 0.6f);

        // The four edges of its section, from left to right.
        private Vector3 Place(Station at, int edge)
        {
            float off = Half(at) - (edge == 1 || edge == 2 ? Slope(at) : 0f);
            Vector2 p = at.At + at.Side * (edge < 2 ? off : -off);
            return new Vector3(p.x, p.y, edge == 1 || edge == 2 ? ribbon.Proud * at.Level : -ribbon.Sunk);
        }

        private Vector3 Facing(Station at, int side)
        {
            if (side == 1)
                return new Vector3(0f, 0f, 1f);
            Vector2 out_ = at.Side.normalized * ((side == 0 ? 1f : -1f) * (ribbon.Proud * at.Level + ribbon.Sunk));
            return new Vector3(out_.x, out_.y, Slope(at)).normalized;
        }

        private Vector2 Map(Station at, int edge)
        {
            float wide = Half(at) * 2f, across = edge == 0 ? 0f : edge == 3 ? wide : edge == 1 ? Slope(at) : wide - Slope(at);
            return ribbon.Swatch.At(at.Run, across, new Vector2(strand.Length, wide), place);
        }

        // Where an open strand ends.
        private void Close(Station at, float way)
        {
            Vector2 on = new Vector2(at.Side.y, -at.Side.x).normalized * way;
            Corner[] section = Enumerable.Range(0, 4).Select(edge => new Corner(Place(at, edge), new Vector3(on.x, on.y, 0f), Map(at, edge))).ToArray();
            skin.Cap(section);
        }
    }
}
