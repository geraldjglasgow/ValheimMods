using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>One kind of roof covering: how its tiles look, their size, and how much of each the course above leaves open.</summary>
    public sealed class Covering
    {
        public Covering(Swatch swatch, float wide, float shown, float thick)
        {
            (Swatch, Wide, Shown, Thick) = (swatch, wide, shown, thick);
        }

        public Swatch Swatch { get; }
        public float Wide { get; }
        public float Shown { get; }
        public float Thick { get; }

        /// <summary>How far the lower corners are cut off toward a point in the middle (0: a straight edge), and what is left flat of it.</summary>
        public float Point { get; set; }
        public float Flat { get; set; }

        /// <summary>So many tiles in every course, each above the last; 0: as many as fit, the joints passing each other.</summary>
        public int Columns { get; set; }

        /// <summary>How many degrees it stops short of the section's sides, where a rib covers them.</summary>
        public float Inset { get; set; }

        /// <summary>How much a tile's lower edge and its lift differ from the next one's.</summary>
        public float Uneven { get; set; } = 0.02f;
    }

    /// <summary>
    /// The coverings of a round roof's eighth, laid along its <see cref="RoofLine"/>: courses of shingles or tiles, planks
    /// or whole logs from the eave to the point, and hoops round them. Everything ends exactly at the section's two sides,
    /// where the next eighth goes on.
    /// </summary>
    public sealed class RoofWork
    {
        private const float Half = RingWork.Half;

        /// <summary>How far the lowest tiles hang over the eave, and how far from the point the finial covers the last ones.</summary>
        public const float Over = 0.12f, Tip = 0.2f;

        // Tiles lie this much over the ceiling: they are straight, and on a dome would dip through it.
        private const float Bed = 0.03f;

        private readonly Shape s;
        private readonly RoofLine line;

        public RoofWork(Shape s, RoofLine line)
        {
            (this.s, this.line) = (s, line);
        }

        private Vector3 At(float degrees, float along, float out_) => TowerRing.Heart.Point(line.At(degrees, along, out_));

        /// <summary>Courses of tiles from the eave up, each lapping over the one below.</summary>
        public void Courses(Covering kind)
        {
            float whole = line.Length - Tip + Over;
            int rows = Mathf.RoundToInt(whole / kind.Shown);
            for (int row = 0; row < rows; row++)
                Course(kind, whole * row / rows - Over, whole / rows, row % 2 == 1);
        }

        private void Course(Covering kind, float low, float shown, bool shifted)
        {
            float round = line.Radius(low + shown * 0.5f) * TowerRing.Section * Mathf.Deg2Rad;
            int count = kind.Columns > 0 ? kind.Columns : Mathf.Max(1, Mathf.RoundToInt(round / kind.Wide));
            shifted &= kind.Columns == 0;
            for (int i = 0; i < count + (shifted ? 1 : 0); i++)
            {
                float from = shifted ? Mathf.Max(0f, i - 0.5f) : i, to = shifted ? Mathf.Min(count, i + 0.5f) : i + 1f;
                Tile(kind, (from / count * 2f - 1f) * (Half - kind.Inset), (to / count * 2f - 1f) * (Half - kind.Inset), low, shown);
            }
        }

        // One tile: its upper end lies on the roof under the next course, its lower one on the course below.
        private void Tile(Covering kind, float from, float to, float low, float shown)
        {
            float metres = Mathf.Max(0.25f, line.Radius(low + shown * 0.5f)) * Mathf.Deg2Rad, high = Mathf.Min(line.Length - 0.02f, low + shown + Mathf.Max(shown * 0.4f, kind.Point + 0.1f));
            float foot = low + s.Vary(-kind.Uneven, kind.Uneven), lift = kind.Thick * (high - low) / shown + s.Vary(0f, kind.Uneven * 0.7f);
            Vector3 min = new Vector3(from * metres, foot, 0f), max = new Vector3(to * metres, high, kind.Thick);
            Solid tile = Solid.Box(min, max).Cut(new Vector3(0f, foot, kind.Thick * 0.6f), new Vector3(0f, -1f, 1f));
            if (kind.Point > 0f)
            {
                float middle = (min.x + max.x) * 0.5f, flat = (max.x - min.x) * 0.5f * kind.Flat, side = (max.x - min.x) * 0.5f - flat, point = Mathf.Min(kind.Point, shown * 0.8f);
                tile.Cut(new Vector3(middle + flat, foot, 0f), new Vector3(point, -side, 0f)).Cut(new Vector3(middle - flat, foot, 0f), new Vector3(-point, -side, 0f));
            }
            Bent.Lay(s, tile, p => At(p.x / metres, p.y, Bed + p.z + lift * (high - p.y) / (high - foot)), kind.Swatch, 1, n => (n.z < -0.8f && low > 0f) || n.y > 0.8f);
        }

        /// <summary>Planks from the eave to the point, side by side, every other one a little higher.</summary>
        public void Planks(Swatch swatch, int count, float thick, float step)
        {
            for (int i = 0; i < count; i++)
            {
                float out_ = thick + (i % 2 == 0 ? 0f : step) + s.Vary(-0.008f, 0.008f), foot = s.Vary(-0.03f, 0.03f) - Over;
                Lengths(foot, line.Length, (low, high, first, _) => Band(swatch, 1, (-Half + TowerRing.Section * i / count, -Half + TowerRing.Section * (i + 1) / count),
                    (low, high), (0f, out_), 0.025f, n => (n.z < -0.8f && !first) || n.y > 0.8f || (n.y < -0.8f && !first)));
            }
        }

        /// <summary>A stretch of the roof between two angles and two places up it, this far out of its face.</summary>
        public void Band(Swatch swatch, int grain, (float From, float To) turn, (float From, float To) along, (float From, float To) out_, float chamfer, Func<Vector3, bool> hidden = null)
        {
            float metres = Mathf.Max(0.3f, line.Radius(along.From)) * Mathf.Deg2Rad;
            Solid band = Bent.Timber(new Vector3(turn.From * metres, along.From, out_.From), new Vector3(turn.To * metres, along.To, out_.To), grain, chamfer, true);
            Bent.Lay(s, band, p => At(p.x / metres, p.y, p.z), swatch, grain, hidden);
        }

        /// <summary>A hoop round the whole section, in as many lengths as given.</summary>
        public void Hoop(Swatch swatch, int lengths, float middle, float high, (float From, float To) out_, float chamfer = 0.015f)
        {
            for (int i = 0; i < lengths; i++)
            {
                bool first = i == 0, last = i + 1 == lengths;
                Band(swatch, 0, (-Half + TowerRing.Section * i / lengths, -Half + TowerRing.Section * (i + 1) / lengths), (middle - high * 0.5f, middle + high * 0.5f), out_, chamfer,
                    n => (n.x > 0.8f && !last) || (n.x < -0.8f && !first) || n.z < -0.8f);
            }
        }

        /// <summary>Whole logs from the eave to the point, as thick as their share of the roof all the way up.</summary>
        public void Logs(Timber t, int count)
        {
            float each = TowerRing.Section / count, share = each * 0.5f * Mathf.Deg2Rad * 1.2f;
            for (int i = 0; i < count; i++)
            {
                float turn = -Half + each * (i + 0.5f), foot = -Over - s.Vary(0f, 0.06f);
                Vector3[] path = new Vector3[line.Bends.Count];
                for (int k = 0; k < path.Length; k++)
                    path[k] = At(turn, k == 0 ? foot : line.Bends[k], 0.05f);
                float length = line.Length - foot;
                s.Sweep(path, at => 0.03f + share * line.Radius(foot + at * length), t.Frame, 7);
                Frame end = Frame.Between(path[1], path[0], new Vector3(0f, 1f, 0f));
                s.Disc(new Frame(path[0], end.X, end.Y, end.Z), 0.03f + share * line.Radius(foot), t.Frame.End, 7);
            }
        }

        /// <summary>Goes up the roof from one place to another in straight lengths, told which is the first and which the last.</summary>
        public void Lengths(float from, float to, Action<float, float, bool, bool> length)
        {
            float low = from;
            for (int i = 1; i < line.Bends.Count && low < to - 0.01f; i++)
            {
                float high = Mathf.Min(to, line.Bends[i]);
                length(low, high, low == from, high >= to - 0.01f);
                low = high;
            }
        }
    }
}
