using System.Linq;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// What a rib or a moulding looks like cut through: a line of points, each so far across the <see cref="Line"/> it is laid
    /// along (x) and so far out of it (y). The stone's face is on its left hand, going from the first point to the last.
    /// </summary>
    public sealed class Section
    {
        private readonly Vector2[] points;
        private readonly float[] run;

        public Section(params (float Across, float Out)[] points)
        {
            this.points = points.Select(p => new Vector2(p.Across, p.Out)).ToArray();
            run = new float[points.Length];
            for (int i = 1; i < run.Length; i++)
                run[i] = run[i - 1] + Vector2.Distance(this.points[i - 1], this.points[i]);
        }

        public float Length => run[run.Length - 1];

        /// <summary>Its flat sides.</summary>
        public int Sides => points.Length - 1;

        /// <summary>How far along it each corner is, both ends included.</summary>
        public float[] Corners => run;

        public Vector2 Corner(int i) => points[i];

        /// <summary>How wide a side is.</summary>
        public float Wide(int side) => run[side + 1] - run[side];

        /// <summary>The way a side faces: across and out.</summary>
        public Vector2 Facing(int side)
        {
            Vector2 way = (points[side + 1] - points[side]).normalized;
            return new Vector2(-way.y, way.x);
        }

        /// <summary>It ends where it began: a plan, all round.</summary>
        public bool Closed => (points[0] - points[Sides]).sqrMagnitude < 1e-6f;

        /// <summary>The way a corner moves when both sides beside it stand out by one.</summary>
        public Vector2 Mitre(int corner)
        {
            bool turn = Closed && (corner == 0 || corner == Sides);
            Vector2 a = Facing(turn ? Sides - 1 : Mathf.Max(0, corner - 1)), b = Facing(turn ? 0 : Mathf.Min(Sides - 1, corner));
            return (a + b) / (1f + Vector2.Dot(a, b));
        }

        /// <summary>The point so far along it, standing this far out of its face.</summary>
        public Vector2 At(float along, float proud)
        {
            int side = 0;
            while (side < Sides - 1 && along > run[side + 1])
                side++;
            float share = (along - run[side]) / (run[side + 1] - run[side]);
            return Vector2.LerpUnclamped(points[side], points[side + 1], share) + Facing(side) * proud;
        }

        /// <summary>How far a place along it is from the nearest corner or end.</summary>
        public float Off(float along)
        {
            float nearest = float.MaxValue;
            foreach (float corner in run)
                nearest = Mathf.Min(nearest, Mathf.Abs(along - corner));
            return nearest;
        }

        /// <summary>The same drawn from the other end, on the other hand: for the opposite side of a bay.</summary>
        public Section Mirrored() => new Section(points.Reverse().Select(p => (-p.x, p.y)).ToArray());
    }
}
