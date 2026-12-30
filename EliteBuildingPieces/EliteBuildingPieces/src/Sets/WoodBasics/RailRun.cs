using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// The line a stair rail follows. A rail is drawn flat, as a level railing 2 m long (x from -1 to 1 along it, y over
    /// what one walks on, z across), and laid onto the line: what lies stays parallel to the walking line, what stands stays
    /// upright, so its ends are sawn upright and meet a level railing at the same height, at the foot and at the top.
    /// </summary>
    public sealed class RailRun
    {
        /// <summary>A straight stair, 1 m up over its 2 m; the rail rises toward +x.</summary>
        public static readonly RailRun Stair = new RailRun(p => new Vector3(p.x, p.y + (p.x + 1f) * 0.5f, p.z), new float[0]);

        private readonly Func<Vector3, Vector3> map;

        // Where the line turns: what is drawn is sliced there, so it bends.
        private readonly float[] turns;

        public RailRun(Func<Vector3, Vector3> map, float[] turns)
        {
            (this.map, this.turns) = (map, turns);
        }

        /// <summary>
        /// The outer edge of a spiral stair's eighth at this distance from its newel: clockwise going up, as
        /// <see cref="CastleStair"/>, its pivot the newel's foot.
        /// </summary>
        public static RailRun Round(float radius) => new RailRun(
            p => TowerRing.At((p.x + 1f) * 0.5f * TowerRing.Section, radius + p.z, p.y + (p.x + 1f) * 0.5f * CastleStair.Steps * CastleStair.Rise),
            new[] { -0.5f, 0f, 0.5f });

        /// <summary>The place of a point of the flat rail: so far along, so high over what one walks on.</summary>
        public Vector3 At(float along, float high) => map(new Vector3(along, high, 0f));

        /// <summary>A frame standing upright on the line: x along it, level, and z across it.</summary>
        public Frame Upright(float along, float high)
        {
            Vector3 way = At(Mathf.Min(1f, along + 0.01f), 0f) - At(Mathf.Max(-1f, along - 0.01f), 0f);
            Vector3 x = new Vector3(way.x, 0f, way.z).normalized, y = new Vector3(0f, 1f, 0f);
            return new Frame(At(along, high), x, y, Vector3.Cross(x, y));
        }

        /// <summary>Lays what is drawn flat onto the line.</summary>
        public void Lay(Shape s, Action<Shape> flat)
        {
            Shape drawn = new Shape(s.Name, Frame.Identity, s.Random);
            flat(drawn);
            foreach (MeshPart part in drawn.Parts)
                Bend(part, s.Part(part.Look));
        }

        private void Bend(MeshPart from, MeshPart to)
        {
            for (int i = 0; i + 2 < from.Triangles.Count; i += 3)
            {
                List<Corner> corners = new List<Corner>(3);
                for (int k = 0; k < 3; k++)
                {
                    int at = from.Triangles[i + k];
                    corners.Add(new Corner(from.Points[at], from.Normals[at], from.Uvs[at]));
                }
                foreach (List<Corner> slice in Slices(corners))
                    Add(slice, to);
            }
        }

        private void Add(List<Corner> corners, MeshPart to)
        {
            int first = to.Points.Count;
            Vector3 middle = Vector3.zero;
            corners.ForEach(c => middle += c.Point / corners.Count);
            foreach (Corner c in corners)
                to.Vertex(map(c.Point), Facing(c, middle), c.Uv);
            for (int i = 1; i + 1 < corners.Count; i++)
                to.Kept(first, first + i, first + i + 1, false);
        }

        // A normal goes with the sides of the little box the map makes of one: taken a hair into the slice, at a turn.
        private Vector3 Facing(Corner c, Vector3 middle)
        {
            const float hair = 0.002f;
            Vector3 at = Vector3.Lerp(c.Point, middle, 0.01f), foot = map(at);
            // Per metre: Unity takes a vector as short as the hair's own cross products for nothing.
            Vector3 a = (map(at + new Vector3(hair, 0f, 0f)) - foot) / hair, b = (map(at + new Vector3(0f, hair, 0f)) - foot) / hair;
            Vector3 d = (map(at + new Vector3(0f, 0f, hair)) - foot) / hair;
            return (Vector3.Cross(b, d) * c.Normal.x + Vector3.Cross(d, a) * c.Normal.y + Vector3.Cross(a, b) * c.Normal.z).normalized;
        }

        // A triangle cut at every turn it reaches over.
        private IEnumerable<List<Corner>> Slices(List<Corner> corners)
        {
            foreach (float turn in turns)
            {
                List<Corner> before = Side(corners, turn, -1f);
                if (before.Count >= 3)
                    yield return before;
                corners = Side(corners, turn, 1f);
                if (corners.Count < 3)
                    yield break;
            }
            yield return corners;
        }

        private static List<Corner> Side(List<Corner> corners, float turn, float way)
        {
            List<Corner> kept = new List<Corner>();
            for (int i = 0; i < corners.Count; i++)
            {
                Corner a = corners[i], b = corners[(i + 1) % corners.Count];
                float da = (a.Point.x - turn) * way, db = (b.Point.x - turn) * way;
                if (da >= 0f)
                    kept.Add(a);
                if (da * db < 0f)
                    kept.Add(Corner.Between(a, b, da / (da - db)));
            }
            return kept;
        }

        private readonly struct Corner
        {
            public Corner(Vector3 point, Vector3 normal, Vector2 uv)
            {
                (Point, Normal, Uv) = (point, normal, uv);
            }

            public Vector3 Point { get; }
            public Vector3 Normal { get; }
            public Vector2 Uv { get; }

            public static Corner Between(Corner a, Corner b, float share) =>
                new Corner(Vector3.Lerp(a.Point, b.Point, share), Vector3.Lerp(a.Normal, b.Normal, share), Vector2.Lerp(a.Uv, b.Uv, share));
        }

        /// <summary>
        /// What one walks into: upright boxes under the hand rail, their tops stepping up with it, and the hand rail itself
        /// laid along the line.
        /// </summary>
        public void Walls(Shape s, float high, float hand, float deep)
        {
            const int count = 4;
            for (int i = 0; i < count; i++)
            {
                float from = -1f + 2f * i / count, to = from + 2f / count;
                Vector3 a = At(from, 0f), b = At(to, 0f), level = new Vector3(b.x - a.x, 0f, b.z - a.z), x = level.normalized;
                Vector3 up = new Vector3(0f, 1f, 0f), middle = (a + b) * 0.5f, under = new Vector3(middle.x, a.y, middle.z);
                float top = high - hand;
                s.Collider(new Frame(under + up * (top * 0.5f), x, up, Vector3.Cross(x, up)), new Vector3(level.magnitude, top, deep), true);
                Hand(s, At(from, high - hand * 0.5f), At(to, high - hand * 0.5f), hand, deep);
            }
        }

        private static void Hand(Shape s, Vector3 a, Vector3 b, float high, float deep)
        {
            Vector3 x = (b - a).normalized, z = Vector3.Cross(x, new Vector3(0f, 1f, 0f)).normalized;
            s.Collider(new Frame((a + b) * 0.5f, x, Vector3.Cross(z, x), z), new Vector3(Vector3.Distance(a, b), high, deep), true);
        }

        /// <summary>A level railing's snap points at both ends, so level ones go on from the foot and from the top.</summary>
        public void Ends(Shape s, float high)
        {
            foreach (float end in new[] { -1f, 1f })
            {
                Vector3 foot = At(end, 0f), top = At(end, high);
                s.Snap("bottom", foot.x, foot.y, foot.z);
                s.Snap("top", top.x, top.y, top.z);
            }
        }
    }
}
