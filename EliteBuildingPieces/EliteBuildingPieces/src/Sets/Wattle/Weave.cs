using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Wattle
{
    /// <summary>
    /// The weave of one face: rods laid row by row over upright stakes, in front of one and behind the next, the row above
    /// the other way round. A rod's height, girth and bulge wander a little; its ends lie in the middle of the wall at
    /// the row's own height, so pieces in a row carry it on.
    /// </summary>
    internal sealed class Weave
    {
        /// <summary>Rows in a metre of height, and so from one row to the next.</summary>
        public const int PerMetre = 12;
        public const float Pitch = 1f / PerMetre;

        // Half a shadow line's height; how far a rod runs level to each side of a stake, and how near its end a bend may come.
        private const float Deep = 0.031f;
        private const float Wrap = 0.065f, Short = 0.04f;

        private readonly float[] stakes;
        private readonly float left, right, depth;

        /// <summary>A face from left to right with its stakes at these places, the rods passing this far out of its middle.</summary>
        public Weave(float left, float right, float depth, params float[] stakes)
        {
            (this.left, this.right, this.depth, this.stakes) = (left, right, depth, stakes);
        }

        /// <summary>One row's rod at this height between two places across.</summary>
        public void Rod(Shape s, int row, float y, float from, float to, Ends ends)
        {
            float girth = s.Vary(0.044f, 0.050f);
            // Rows overlap a little: every other one is sawn a hair inside, or their ends would lie in one plane.
            float inside = row % 2 * 0.002f;
            ends.StartX = from + inside;
            ends.EndX = to - inside;
            Wicker.Rod(s, Path(s, row, y, from, to), _ => girth, 4, ends);
        }

        /// <summary>
        /// The shadow line at a height between two rows, from one place across to another; thin where it would stand out
        /// of a piece's foot or top.
        /// </summary>
        public static void Shadow(Shape s, float left, float right, float y, float foot, float top) =>
            Wicker.Chink(s, left, right, Mathf.Max(foot, y - Deep), Mathf.Min(top, y + Deep));

        /// <summary>A stake from foot to head, not quite straight.</summary>
        public static void Stake(Shape s, float x, float foot, float head, float radius)
        {
            Vector3[] path =
            {
                new Vector3(x, foot, 0f),
                new Vector3(x + s.Vary(-0.014f, 0.014f), Mathf.Lerp(foot, head, s.Vary(0.4f, 0.6f)), 0f),
                new Vector3(x, head, 0f),
            };
            Wicker.Rod(s, path, _ => radius, 6, Ends.Both);
        }

        /// <summary>A cut rod end standing out of the face beside a stake: where one rod gave out and the next began.</summary>
        public void Stub(Shape s, int stake, int row, float y)
        {
            float face = Side(stake, row), way = s.Random.Next(2) == 0 ? -1f : 1f;
            Vector3 from = new Vector3(stakes[stake] + way * 0.02f, y, face * depth);
            Vector3 to = from + new Vector3(way * s.Vary(0.09f, 0.13f), s.Vary(-0.02f, 0.045f), face * s.Vary(0.05f, 0.07f));
            Wicker.Rod(s, new[] { from, to }, _ => 0.033f, 4, new Ends { CapEnd = true });
        }

        // Which face of the wall a row's rod passes a stake on.
        private float Side(int stake, int row) => (stake + row) % 2 == 0 ? -1f : 1f;

        private List<Vector3> Path(Shape s, int row, float y, float from, float to)
        {
            List<Vector2> wave = Wave(row);
            List<Vector3> path = new List<Vector3> { new Vector3(from, y, At(wave, from)) };
            foreach (Vector2 knot in wave)
            {
                if (knot.x > from + Short && knot.x < to - Short)
                    path.Add(new Vector3(knot.x, y + s.Vary(-0.007f, 0.007f), knot.y * s.Vary(0.86f, 1.14f)));
            }
            path.Add(new Vector3(to, y, At(wave, to)));
            return path;
        }

        // Across and through: the middle of the wall at the ends, level over each stake.
        private List<Vector2> Wave(int row)
        {
            List<Vector2> wave = new List<Vector2> { new Vector2(left, 0f) };
            for (int k = 0; k < stakes.Length; k++)
            {
                wave.Add(new Vector2(stakes[k] - Wrap, Side(k, row) * depth));
                wave.Add(new Vector2(stakes[k] + Wrap, Side(k, row) * depth));
            }
            wave.Add(new Vector2(right, 0f));
            return wave;
        }

        private static float At(List<Vector2> wave, float x)
        {
            for (int i = 1; i < wave.Count; i++)
            {
                if (x <= wave[i].x)
                    return Mathf.Lerp(wave[i - 1].y, wave[i].y, Mathf.InverseLerp(wave[i - 1].x, wave[i].x, x));
            }
            return wave[wave.Count - 1].y;
        }
    }
}
