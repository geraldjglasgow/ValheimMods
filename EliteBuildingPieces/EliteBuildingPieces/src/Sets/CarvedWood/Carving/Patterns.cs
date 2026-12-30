using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Carving
{
    /// <summary>
    /// The knotwork of the set, as patterns for <see cref="Interlace"/>: bands that go on along y (a plait, a ring chain) and
    /// the great knot of a panel. In metres, their middle at x = 0.
    /// </summary>
    public static class Patterns
    {
        /// <summary>
        /// A plait of so many strands, swinging this far out to either side, back in step after each <paramref name="swing"/>
        /// metres. It repeats after a whole number of swings divided by its strands.
        /// </summary>
        public static IEnumerable<Strand> Plait(int strands, float half, float swing, float from, float to, float radius, float phase = 0f)
        {
            for (int i = 0; i < strands; i++)
            {
                float shift = (phase + (float)i / strands) * swing;
                int first = Mathf.FloorToInt((from - shift) / swing * 2f) - 1, last = Mathf.CeilToInt((to - shift) / swing * 2f) + 1;
                Vector2[] corners = Enumerable.Range(first, last - first + 1).Select(k => new Vector2(k % 2 == 0 ? -half : half, shift + k * swing * 0.5f)).ToArray();
                yield return Strand.Rounded(corners, radius, false).Between(from, to);
            }
        }

        /// <summary>The Borre ring chain: two strands twisted round each other, a ring laid through every crossing of theirs.</summary>
        public static IEnumerable<Strand> RingChain(float half, float pace, float length, float radius, float ring)
        {
            float low = length * -0.5f;
            foreach (Strand strand in Plait(2, half, pace * 2f, low, length * 0.5f, radius, low / (pace * 2f)))
                yield return strand;
            for (int i = 0; i < Mathf.RoundToInt(length / pace); i++)
                yield return Strand.Ring(new Vector2(0f, low + pace * (i + 0.5f)), ring, ring, 14, 0.8f);
        }

        /// <summary>The border lines of a band, their middles this far from its middle.</summary>
        public static IEnumerable<Strand> Borders(float at, float from, float to, float wide) =>
            new[] { -at, at }.Select(x => Strand.Line(new Vector2(x, from), new Vector2(x, to), wide));

        /// <summary>
        /// The knot of a panel, reaching so far from its middle to every side: the looped square of the picture stones, and a
        /// square on its point laid through its sides and its loops.
        /// </summary>
        public static Knot Great(float reach)
        {
            float side = reach * 0.36f, blunt = reach * 0.22f, point = reach + blunt * 0.414f;
            Vector2[] square = new Vector2[12];
            for (int i = 0; i < 4; i++)
            {
                // Out past the corner, round it, and in again across its own side.
                square[i * 3] = Quarter(new Vector2(side, reach), i);
                square[i * 3 + 1] = Quarter(new Vector2(reach, reach), i);
                square[i * 3 + 2] = Quarter(new Vector2(reach, side), i);
            }
            Vector2[] pointed = Enumerable.Range(0, 4).Select(i => Quarter(new Vector2(0f, point), i)).ToArray();
            return new Knot(Strand.Rounded(square, (reach - side) * 0.5f, true), Strand.Rounded(pointed, blunt, true));
        }

        // Turned left by quarters.
        private static Vector2 Quarter(Vector2 p, int turns)
        {
            for (int i = 0; i < turns; i++)
                p = new Vector2(-p.y, p.x);
            return p;
        }
    }
}
