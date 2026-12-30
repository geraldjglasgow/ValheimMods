using System;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// A line that stones are laid along: an arch, a groin, a straight course, once round a column. It gives the point so many
    /// metres along it, across it and out of the stone's face toward whoever looks at it. A <see cref="Section"/> drawn across
    /// it makes a rib or a moulding.
    /// </summary>
    public sealed class Line
    {
        private readonly Func<float, float, float, Vector3> at;

        private Line(float length, float[] bends, Func<float, float, float, Vector3> at)
        {
            (Length, Bends, this.at) = (length, bends, at);
        }

        public float Length { get; }

        /// <summary>Where a sheet laid along it has to be creased.</summary>
        public float[] Bends { get; }

        public Vector3 At(float along, float across, float out_) => at(along, across, out_);

        /// <summary>The way it runs at a place along it.</summary>
        public Vector3 Way(float along)
        {
            float from = Mathf.Max(0f, along - 0.01f);
            return (at(from + 0.01f, 0f, 0.1f) - at(from, 0f, 0.1f)).normalized;
        }

        /// <summary>Joints that part it into so many even stones, both ends included.</summary>
        public float[] Even(int stones) => Enumerable.Range(0, stones + 1).Select(i => Length * i / stones).ToArray();

        /// <summary>The joints of its first half: an arch from its foot to the middle of the stone on its crown.</summary>
        public float[] Half(int stones) => Even(stones).Where(at => at < Length * 0.499f).Append(Length * 0.5f).ToArray();

        /// <summary>The half round arch over a bay, from its right foot to its left; across it runs the frame's z.</summary>
        public static Line Arch(Frame bay)
        {
            const float turn = 180f - 2f * VaultForm.Start;
            float length = VaultForm.Web * turn * Mathf.Deg2Rad;
            return new Line(length, new float[0], (along, across, out_) => bay.Point(Round(VaultForm.Start + along / length * turn, VaultForm.Web - out_, across)));
        }

        /// <summary>A point of the half round arch: degrees up from its right foot, metres from its middle.</summary>
        public static Vector3 Round(float degrees, float radius, float across)
        {
            float a = degrees * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(a) * radius, VaultForm.Low + Mathf.Sin(a) * radius, across);
        }

        /// <summary>
        /// The line where two such arches cross, from the corner over the frame's x to the crown: a quarter of an ellipse as much
        /// wider as the bay's diagonal is than its side.
        /// </summary>
        public static Line Groin(Frame diagonal)
        {
            const float length = 3.04f, wide = VaultForm.Web * 1.41421356f, high = VaultForm.Web;
            return new Line(length, new float[0], (along, across, out_) =>
            {
                // The ellipse is flatter toward the crown: fewer degrees there make even stones.
                float share = along / length, a = Mathf.LerpUnclamped(VaultForm.Start, 90f, share * (1.2f - 0.2f * share)) * Mathf.Deg2Rad;
                Vector3 normal = new Vector3(Mathf.Cos(a) / wide, Mathf.Sin(a) / high, 0f).normalized;
                return diagonal.Point(new Vector3(Mathf.Cos(a) * wide, VaultForm.Low + Mathf.Sin(a) * high, across) - normal * out_);
            });
        }

        /// <summary>A straight course along the frame's x round its middle: across is up, out is the frame's -z.</summary>
        public static Line Straight(Frame middle, float length) =>
            new Line(length, new float[0], (along, across, out_) => middle.Point(new Vector3(along - length * 0.5f, across, -out_)));

        /// <summary>
        /// The two inner sides of a square that stands with one corner on the frame's origin and reaches toward -x and -z: out
        /// is how far, along goes from one grid line round the corner to the other.
        /// </summary>
        public static Line Corner(Frame corner, float side) =>
            new Line(side * 2f, new[] { side }, (along, across, out_) =>
            {
                float share = along / side;
                return corner.Point(share < 1f ? new Vector3(-share * out_, across, -out_) : new Vector3(-out_, across, -(2f - share) * out_));
            });

        /// <summary>Straight up, so high round its middle: across is the piece's x, out its z. A section along it is a plan, clockwise from above.</summary>
        public static Line Upright(float high) =>
            new Line(high, new float[0], (along, across, out_) => new Vector3(across, along - high * 0.5f, out_));

        /// <summary>Once round a square of this half width: across is up.</summary>
        public static Line Square(float half) =>
            new Line(half * 8f, new[] { half * 2f, half * 4f, half * 6f }, (along, across, out_) =>
            {
                int side = Mathf.Clamp((int)(along / (half * 2f)), 0, 3);
                float share = along / half - side * 2f - 1f, far = half + out_;
                return Frame.Identity.TurnY(-90f * side).Point(new Vector3(share * far, across, -far));
            });

        /// <summary>Once round a circle.</summary>
        public static Line Circle(float radius) =>
            new Line(2f * Mathf.PI * radius, new float[0], (along, across, out_) =>
            {
                float a = along / radius;
                return new Vector3(Mathf.Sin(a) * (radius + out_), across, -Mathf.Cos(a) * (radius + out_));
            });
    }
}
