using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Carving
{
    /// <summary>
    /// A straight line across a ground, in the pattern's plane: where the wood turns a corner, or, as an
    /// <see cref="End"/>, where it stops and the carving is cut off (beyond is the way <see cref="Across"/> points).
    /// </summary>
    public readonly struct Edge
    {
        public Edge(Vector2 across, float at, bool end)
        {
            (Across, At, End) = (across, at, end);
        }

        public Vector2 Across { get; }
        public float At { get; }
        public bool End { get; }

        /// <summary>How far beyond the line a point is.</summary>
        public float Beyond(Vector3 point) => Vector2.Dot(point, Across) - At;
    }

    /// <summary>
    /// The wood a pattern is cut into: it takes the pattern's plane (x across, y along, and up out of the wood) onto a
    /// face of a board, round a post or a log, or round an arch. Any of them can be laid at a slant
    /// (<see cref="Turned"/>): that winds a band up a post. Seen from outside, x runs to the right when y runs up.
    /// </summary>
    public abstract class Ground
    {
        /// <summary>
        /// The front (-z) of a frame: x along its x, y along its y, out of the wood against its z. The back of a board is
        /// the same frame turned half round.
        /// </summary>
        public static Ground Face(Frame at) => new FaceGround(at);

        /// <summary>
        /// Round a square post along the frame's y, this thick, its corners taken off by so much: x runs round it from the
        /// middle of its front, y along it from its middle; the carving is cut off at both ends.
        /// </summary>
        public static Ground Post(Frame middle, float length, float thick, float chamfer) => new PostGround(middle, length, thick * 0.5f, chamfer);

        /// <summary>
        /// Round a log along the frame's y, laid as <see cref="Post"/>. It counts as round, which suits ribbons; wide flat faces need
        /// its <see cref="Flats"/>.
        /// </summary>
        public static Ground Log(Frame middle, float length, float radius) => new LogGround(middle, length, radius, false);

        /// <summary>
        /// Round an arch on the front (-z) of a frame whose origin is its middle: y runs from its left foot over the top, at
        /// this radius, x from there toward the middle.
        /// </summary>
        public static Ground Arch(Frame middle, float radius) => new ArchGround(middle, radius);

        /// <summary>
        /// The same wood with the pattern's origin at this place on it and its y leaning so many degrees toward x.
        /// </summary>
        public Ground Turned(Vector2 origin, float degrees) => new TurnedGround(this, origin, degrees);

        /// <summary>How far round the wood is, along x, until the pattern is back where it began; 0 when it is not round.</summary>
        public virtual float Round => 0f;

        /// <summary>How deep under the pattern's plane the wood's own flat sides may lie.</summary>
        public virtual float Hollow => 0f;

        /// <summary>The longest straight length the wood's roundness allows a line that goes this way.</summary>
        public virtual float Step(Vector2 way) => float.MaxValue;

        /// <summary>The corners and ends a part of the pattern between these two corners may meet.</summary>
        public virtual IEnumerable<Edge> Edges(Vector2 min, Vector2 max)
        {
            yield break;
        }

        /// <summary>
        /// The same wood made of flat sides only, a corner between each two: on round wood the faces of a wide flat pattern meet
        /// without slits there.
        /// </summary>
        public virtual Ground Flats => this;

        /// <summary>Which flat side of the wood a point of the pattern lies on.</summary>
        public virtual int Flat(Vector2 at) => 0;

        /// <summary>A point of the pattern (x, y, out of the wood) on that side, in the piece.</summary>
        public abstract Vector3 Point(Vector3 at, int flat);

        /// <summary>A way in the pattern at that point, in the piece.</summary>
        public abstract Vector3 Way(Vector3 at, Vector3 way, int flat);
    }

    internal sealed class FaceGround : Ground
    {
        private readonly Frame at;

        public FaceGround(Frame at)
        {
            this.at = at;
        }

        public override Vector3 Point(Vector3 p, int flat) => at.Point(new Vector3(p.x, p.y, -p.z));
        public override Vector3 Way(Vector3 p, Vector3 way, int flat) => at.Way(new Vector3(way.x, way.y, -way.z));
    }

    internal sealed class TurnedGround : Ground
    {
        private readonly Ground wood;
        private readonly Vector2 origin, x, y;
        private readonly float degrees;

        public TurnedGround(Ground wood, Vector2 origin, float degrees)
        {
            float a = degrees * Mathf.Deg2Rad;
            (this.wood, this.origin, x, y) = (wood, origin, new Vector2(Mathf.Cos(a), -Mathf.Sin(a)), new Vector2(Mathf.Sin(a), Mathf.Cos(a)));
            this.degrees = degrees;
        }

        public override Ground Flats => new TurnedGround(wood.Flats, origin, degrees);

        private Vector2 On(Vector2 way) => x * way.x + y * way.y;
        private Vector3 Lay(Vector3 at) => Up(origin + On(at), at.z);
        private static Vector3 Up(Vector2 at, float up) => new Vector3(at.x, at.y, up);

        public override float Hollow => wood.Hollow;
        public override float Step(Vector2 way) => wood.Step(On(way));
        public override int Flat(Vector2 at) => wood.Flat(origin + On(at));
        public override Vector3 Point(Vector3 at, int flat) => wood.Point(Lay(at), flat);
        public override Vector3 Way(Vector3 at, Vector3 way, int flat) => wood.Way(Lay(at), Up(On(way), way.z), flat);

        public override IEnumerable<Edge> Edges(Vector2 min, Vector2 max)
        {
            (Vector2 low, Vector2 high) = Reach(min, max);
            return wood.Edges(low, high).Select(Back);
        }

        // How far a part of the pattern reaches on the wood.
        private (Vector2 Low, Vector2 High) Reach(Vector2 min, Vector2 max)
        {
            Vector2 low = new Vector2(float.MaxValue, float.MaxValue), high = -low;
            foreach (Vector2 corner in new[] { min, max, new Vector2(min.x, max.y), new Vector2(max.x, min.y) })
                (low, high) = (Vector2.Min(low, origin + On(corner)), Vector2.Max(high, origin + On(corner)));
            return (low, high);
        }

        private Edge Back(Edge edge) =>
            new Edge(new Vector2(Vector2.Dot(x, edge.Across), Vector2.Dot(y, edge.Across)), edge.At - Vector2.Dot(origin, edge.Across), edge.End);
    }

    internal sealed class LogGround : Ground
    {
        /// <summary>How many flat sides a log is made of, a corner of them in the middle of its front.</summary>
        public const int Sides = 12;

        // A bend of this many radians is one straight length on the log.
        private const float Bend = 0.4f, Side = 2f * Mathf.PI / Sides;
        private readonly Frame middle;
        private readonly float length, radius;
        private readonly bool flat;

        public LogGround(Frame middle, float length, float radius, bool flat)
        {
            (this.middle, this.length, this.radius, this.flat) = (middle, length, radius, flat);
        }

        public override Ground Flats => new LogGround(middle, length, radius, true);
        public override int Flat(Vector2 at) => flat ? Mathf.FloorToInt(at.x / (radius * Side)) : 0;

        public override float Round => radius * 2f * Mathf.PI;
        public override float Hollow => flat ? 0f : radius * 0.036f;
        public override float Step(Vector2 way) => radius * Bend / Mathf.Max(0.001f, Mathf.Abs(way.x));

        public override IEnumerable<Edge> Edges(Vector2 min, Vector2 max)
        {
            yield return new Edge(new Vector2(0f, 1f), length * 0.5f, true);
            yield return new Edge(new Vector2(0f, -1f), length * 0.5f, true);
            float pace = radius * Side;
            for (int i = Mathf.CeilToInt(min.x / pace); flat && i * pace < max.x; i++)
                yield return new Edge(new Vector2(1f, 0f), i * pace, false);
        }

        public override Vector3 Point(Vector3 at, int side)
        {
            float a = at.x / radius;
            Vector2 way = flat ? Vector2.LerpUnclamped(Out(side * Side), Out((side + 1) * Side), a / Side - side) : Out(a);
            return middle.Point(new Vector3(way.x * (radius + at.z), at.y, way.y * (radius + at.z)));
        }

        private static Vector2 Out(float a) => new Vector2(Mathf.Sin(a), -Mathf.Cos(a));

        public override Vector3 Way(Vector3 at, Vector3 way, int side)
        {
            float s = Mathf.Sin(at.x / radius), c = Mathf.Cos(at.x / radius);
            return middle.Way(new Vector3(c * way.x + s * way.z, way.y, s * way.x - c * way.z));
        }
    }

    internal sealed class ArchGround : Ground
    {
        private const float Bend = 0.4f;
        private readonly Frame middle;
        private readonly float radius;

        public ArchGround(Frame middle, float radius)
        {
            (this.middle, this.radius) = (middle, radius);
        }

        public override float Step(Vector2 way) => radius * Bend / Mathf.Max(0.001f, Mathf.Abs(way.y));

        public override Vector3 Point(Vector3 at, int flat)
        {
            float a = Mathf.PI - at.y / radius, r = radius - at.x;
            return middle.Point(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, -at.z));
        }

        public override Vector3 Way(Vector3 at, Vector3 way, int flat)
        {
            float s = Mathf.Sin(at.y / radius), c = Mathf.Cos(at.y / radius);
            return middle.Way(new Vector3(c * way.x + s * way.y, c * way.y - s * way.x, -way.z));
        }
    }
}
