using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>One shingle of a row: its sides, how much higher or more tilted it lies than its row, and its lower edge.</summary>
    public readonly struct Shingle
    {
        public Shingle(float left, float right, float rise, float tilt, bool still, Vector2[] edge)
        {
            (Left, Right, Rise, Tilt, Still, Edge) = (left, right, rise, tilt, still, edge);
        }

        public float Left { get; }
        public float Right { get; }
        public float Rise { get; }

        /// <summary>How much it climbs a metre to the right.</summary>
        public float Tilt { get; }

        /// <summary>Half of a shingle whose other half is on the next tile: it lies the same way on every tile.</summary>
        public bool Still { get; }

        /// <summary>Its lower edge from left to right: x, and metres up the slope from the row's front.</summary>
        public Vector2[] Edge { get; }
        public float Middle => (Left + Right) * 0.5f;
    }

    /// <summary>
    /// Coverings of flat shingles, each a little apart from the next in height, length and tilt. Joints lie over the middles
    /// of the row below, and in every second row a shingle runs across the line between two tiles, half on each, so the
    /// tiles do not show as a grid. Only faces that can be seen are drawn, about twelve corners a shingle.
    /// </summary>
    public abstract class Shingles : RoofCover
    {

        private static readonly Vector3 up = new Vector3(0f, 1f, 0f), across = new Vector3(1f, 0f, 0f);

        /// <summary>About how wide a shingle is; how thick.</summary>
        protected abstract float Wide { get; }
        protected virtual float Thick => 0.07f;

        /// <summary>How far down its edges are drawn: to the row below, however low that lies. At the eave they show whole.</summary>
        protected virtual float Deep => Thick + Uneven * 2f + Tilted * Wide * 0.5f;

        /// <summary>How much their heights, lower edges, joints and tilt vary.</summary>
        protected virtual float Uneven => 0.009f;
        protected virtual float Ragged => 0.03f;
        protected virtual float Shifted => 0.14f;
        protected virtual float Tilted => 0f;

        /// <summary>Closer than this in height, a shingle is laid flush with the one before it.</summary>
        protected virtual float Slight => 0.009f;

        /// <summary>Neighbours in a row show a step between them.</summary>
        protected virtual bool Stepped => true;

        /// <summary>How far past the row's own end it shows at a tile's side: where the edge of the row above lies there.</summary>
        protected virtual float Above(RoofRow row, float edge) => 0f;

        /// <summary>The lower edge, this much longer than the row; flat at a side where the next tile goes on.</summary>
        protected virtual Vector2[] Edge(RoofPlane p, RoofRow row, float left, float right, float longer, bool flatLeft, bool flatRight) =>
            new[] { new Vector2(left, flatLeft ? 0f : -longer), new Vector2(right, flatRight ? 0f : -longer) };

        protected override void Row(RoofPlane p, RoofRow row)
        {
            List<Shingle> all = Split(p, row);
            for (int i = 0; i < all.Count; i++)
            {
                if (i > 0 && Stepped && !all[i].Still)
                    all[i] = Flush(row, all[i - 1], all[i]);
                One(p, row, all[i]);
                if (i > 0 && Stepped)
                    Joint(p, row, all[i - 1], all[i]);
            }
            if (p.LeftSide)
                Side(p, row, all[0], -1f);
            if (p.RightSide)
                Side(p, row, all[all.Count - 1], 1f);
        }

        // No step worth its corners between the two: the right one takes on the left one's side, and no crack is left.
        private Shingle Flush(RoofRow row, Shingle a, Shingle b)
        {
            float x = b.Left, wide = b.Right - b.Left, step = Surface(row, a, x, row.Front) - Surface(row, b, x, row.Front);
            if (Mathf.Abs(step) > Slight)
                return b;
            Vector2[] edge = (Vector2[])b.Edge.Clone();
            edge[0] = new Vector2(x, a.Edge[a.Edge.Length - 1].y);
            return new Shingle(b.Left, b.Right, b.Rise + step * 0.5f, b.Tilt - step / wide, false, edge);
        }

        private List<Shingle> Split(RoofPlane p, RoofRow row)
        {
            float side = p.Half, wide = p.Even(Wide), left = -side, next = -side + (row.Odd ? wide * 0.5f : wide);
            List<Shingle> all = new List<Shingle>();
            while (left < p.Reach - 0.01f)
            {
                bool first = left == -side, last = Mathf.Abs(next - side) < 0.01f, still = row.Odd && (first || last);
                bool fixedEnd = last || (row.Odd && (first || Mathf.Abs(next + wide * 0.5f - side) < 0.01f));
                float right = last ? side : next + (fixedEnd ? 0f : p.Shape.Vary(-Shifted, Shifted) * wide);
                float high = still ? 0.5f : p.Shape.Vary(0f, 1f), longer = still ? 0f : high * Ragged;
                Vector2[] edge = Edge(p, row, left, right, longer, still || (first && p.LeftSide), still || (last && p.RightSide));
                all.Add(new Shingle(left, right, (high - 0.5f) * 2f * Uneven, still ? 0f : p.Shape.Vary(-Tilted, Tilted), still, edge));
                left = right;
                next += row.Odd && Mathf.Abs(next - side) < wide * 0.6f ? wide * 0.5f : wide;
            }
            Back(p, row, wide, all);
            return all;
        }

        // Past the left side, where a hip begins there too.
        private void Back(RoofPlane p, RoofRow row, float wide, List<Shingle> all)
        {
            for (float right = -p.Half; right > 0.01f - p.Back;)
            {
                float left = right - (row.Odd && right == -p.Half ? wide * 0.5f : wide), high = p.Shape.Vary(0f, 1f);
                all.Insert(0, new Shingle(left, right, (high - 0.5f) * 2f * Uneven, p.Shape.Vary(-Tilted, Tilted), false, Edge(p, row, left, right, high * Ragged, false, false)));
                right = left;
            }
        }

        /// <summary>How far out of the roof a shingle's upper face lies.</summary>
        protected virtual float Surface(RoofRow row, Shingle s, float x, float u) =>
            Lift + s.Rise + s.Tilt * (x - s.Middle) - Thick / row.Step * (u - row.Front);

        private Vector3 On(RoofRow row, Shingle s, float x, float u, float under = 0f) => new Vector3(x, u, Surface(row, s, x, u) - under);

        // Where an eave shingle's underside meets the deck. A scale's shoulder lies right before the deck's foot already.
        private static Vector3 Back(RoofPlane p, Vector3 corner) =>
            p.Hair > 0f && corner.y > p.Low - 0.01f ? corner : new Vector3(corner.x, p.Low, Bed);

        protected virtual void One(RoofPlane p, RoofRow row, Shingle s)
        {
            float deep = row.Eave ? Thick : Deep;
            List<Vector3> top = new List<Vector3> { On(row, s, s.Left, row.Top), On(row, s, s.Right, row.Top) }, under = new List<Vector3>();
            for (int i = s.Edge.Length - 1; i >= 0; i--)
                top.Add(On(row, s, s.Edge[i].x, row.Front + s.Edge[i].y));
            Upper(p, row, s, top.ToArray());
            for (int i = 0; i + 1 < s.Edge.Length; i++)
            {
                Vector2 a = s.Edge[i], b = s.Edge[i + 1], way = b - a;
                float ua = row.Front + a.y, ub = row.Front + b.y;
                p.Face(Skin.End, new Vector3(way.y, -way.x, 0f), across, On(row, s, a.x, ua), On(row, s, b.x, ub), On(row, s, b.x, ub, deep), On(row, s, a.x, ua, deep));
            }
            if (!row.Eave)
                return;
            foreach (Vector2 e in s.Edge)
                under.Add(On(row, s, e.x, row.Front + e.y, Thick));
            under.Add(Back(p, under[under.Count - 1]));
            under.Add(Back(p, under[0]));
            p.Face(Skin, new Vector3(0f, -0.3f, -1f), up, under.ToArray());
        }

        /// <summary>The upper face. The two halves of a shingle that runs on over the next tile share one place in the texture.</summary>
        protected virtual void Upper(RoofPlane p, RoofRow row, Shingle s, Vector3[] corners)
        {
            Vector3 normal = new Vector3(-s.Tilt, Thick / row.Step, 1f);
            if (!s.Still)
            {
                p.Face(Skin, normal, up, corners);
                return;
            }
            float wide = 2f * (s.Right - s.Left), start = s.Left < 0f ? s.Left - wide * 0.5f : s.Left;
            Vector2 size = new Vector2(row.Top - row.Front, wide), place = new Vector2(0.2f, 0.3f);
            p.Face(Skin.Look, normal.normalized, c => Skin.At(c.y - row.Front, c.x - start, size, place), corners);
        }

        // Between two shingles the side of the higher one shows, and of the longer one where it stands out below.
        private void Joint(RoofPlane p, RoofRow row, Shingle a, Shingle b)
        {
            float x = b.Left, middle = row.Front + row.Step * 0.5f, ua = row.Front + a.Edge[a.Edge.Length - 1].y, ub = row.Front + b.Edge[0].y;
            float higher = Surface(row, a, x, middle) - Surface(row, b, x, middle);
            (Shingle high, Shingle low, float uHigh, float uLow, float way) = higher > 0f ? (a, b, ua, ub, 1f) : (b, a, ub, ua, -1f);
            if (Mathf.Abs(higher) < 0.0005f && ua == ub)
                return;
            Flank(p, row, high, x, way, uHigh, row.Shown + 0.02f);
            // At the eave the lower one's side shows from below, all along.
            if (row.Eave)
                Flank(p, row, low, x, -way, uLow, p.Low);
            else if (uLow < uHigh - 0.001f)
                Flank(p, row, low, x, -way, uLow, uHigh);
        }

        private void Flank(RoofPlane p, RoofRow row, Shingle s, float x, float way, float from, float to)
        {
            float deep = row.Eave ? Thick : Deep;
            p.Face(Skin, across * way, up, On(row, s, x, from), On(row, s, x, to), On(row, s, x, to, deep), On(row, s, x, from, deep));
        }

        // At the tile's own side: from the shingle down to the boards, as far up as the row shows.
        private void Side(RoofPlane p, RoofRow row, Shingle s, float way)
        {
            float x = p.Side(way), edge = (way < 0f ? s.Edge[0] : s.Edge[s.Edge.Length - 1]).y, front = row.Front + edge, shown = row.Shown + Above(row, edge);
            // A long row of scales would stand out over the tile's head.
            if (p.Hair > 0f && !p.Peak)
                shown = Mathf.Min(shown, Mathf.Max(p.High, row.Shown));
            List<Vector3> face = new List<Vector3> { On(row, s, x, front), On(row, s, x, shown), new Vector3(x, shown, Bed) };
            if (row.Eave && (p.Hair == 0f || front < p.Low + 0.01f))
                face.AddRange(new[] { new Vector3(x, p.Low, Bed), On(row, s, x, front, Thick) });
            else
                face.Add(new Vector3(x, front, Bed));
            p.Face(Skin, across * way, up, face.ToArray());
        }
    }
}
