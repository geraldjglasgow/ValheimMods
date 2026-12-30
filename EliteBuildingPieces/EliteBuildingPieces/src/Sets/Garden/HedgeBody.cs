using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Garden
{
    /// <summary>
    /// What every clipped hedge is made of: a dark green inside no one sees through, and leaves over it in rows from the
    /// ground up its sides, round its shoulders and over its top. The sides follow a line on the ground (<see cref="Side"/>), so a
    /// straight hedge, a corner and a rounded end are the same hedge along different lines.
    /// </summary>
    internal static class HedgeBody
    {
        /// <summary>Half as thick as the leaves stand, how high, and the same of the dark inside; it goes a little into the ground.</summary>
        public const float Half = 0.4f, High = 2f, CoreHalf = 0.27f, CoreHigh = 1.83f, Foot = -0.25f;

        /// <summary>Half as thick as what one bumps into, and as high.</summary>
        public const float SolidHalf = 0.36f, SolidHigh = 1.95f;

        // The rows: how far in from the side line, how high, and how far the leaves there look up.
        private static readonly (float In, float Y, float Up)[] rows =
        {
            (0.01f, 0.1f, 0f), (0.03f, 0.27f, -0.1f), (0f, 0.52f, 0f), (0f, 0.8f, 0f), (0f, 1.12f, 0f), (0f, 1.44f, 0.05f), (0.05f, 1.74f, 0.55f), (0.2f, 1.92f, 2.5f),
        };

        private static readonly Leafage.Growth sides = new Leafage.Growth(0.3f, 1f, 20f, 0.09f);

        /// <summary>The garland's dark green cloth, dull: the shade between the leaves.</summary>
        public static readonly Swatch Shade = new Swatch(Look.Tinted("ebp_hedge_shade", Look.Of("piece_xmasgarland", "Yuledeco_mat"), new Color(0.95f, 1f, 0.85f), 0f, 0.05f),
            Rect.MinMaxRect(0.57f, 0.03f, 0.93f, 0.125f), false, 1.6f, 0.45f);

        /// <summary>
        /// A side of a hedge: how long its line is this far in from it, and the line itself: a place on the ground (its height 0)
        /// and the level way out of the hedge, 0 to 1 along it.
        /// </summary>
        public sealed class Side
        {
            public Side(Func<float, float> length, Func<float, float, (Vector3 At, Vector3 Out)> line)
            {
                (Length, Line) = (length, line);
            }

            public Func<float, float> Length { get; }
            public Func<float, float, (Vector3 At, Vector3 Out)> Line { get; }
        }

        /// <summary>Leaves over a side, from the ground to the middle of the top.</summary>
        public static void Clothe(Shape s, Side side)
        {
            foreach ((float inward, float y, float up) in rows)
            {
                Leafage.Row(s, Sprig.Leaves, sides, side.Length(inward), t =>
                {
                    (Vector3 at, Vector3 way) = side.Line(inward, t);
                    return (new Vector3(at.x, y, at.z), (way + new Vector3(0f, up, 0f)).normalized);
                });
            }
        }

        /// <summary>
        /// Leaves over a cut end that the next hedge joins: two columns, just enough that a hedge left open does not show its
        /// inside. In a row they lie hidden in the neighbour.
        /// </summary>
        public static void Close(Shape s, Vector3 middle, Vector3 way)
        {
            Vector3 across = new Vector3(way.z, 0f, -way.x);
            foreach (float side in new[] { -0.17f, 0.17f })
            {
                Leafage.Row(s, Sprig.Leaves, new Leafage.Growth(0.36f, 0.9f, 10f, 0.03f), 1.8f, t =>
                    (middle + across * side + new Vector3(0f, 0.1f + t * 1.75f, 0f) + way * 0.08f, way));
                Edge(s, middle + across * (side * 1.7f) - way * 0.06f, way * 1.6f + across * Mathf.Sign(side), 0.3f, 0.62f);
            }
        }

        /// <summary>Leaves up a hedge's upright edge, where two of its sides meet, looking out between them.</summary>
        public static void Edge(Shape s, Vector3 foot, Vector3 way, float step = 0.28f, float size = 0.95f) =>
            Leafage.Row(s, Sprig.Leaves, new Leafage.Growth(step, size, 14f, 0.03f), 1.8f, t => (foot + new Vector3(0f, 0.08f + t * 1.74f, 0f), way.normalized));

        /// <summary>
        /// A stretch of the dark inside along x: its top falls a little to both sides, so that where two hedges cross no two tops
        /// lie in one plane. Cut to what the caller still takes off it.
        /// </summary>
        public static void Core(Shape s, Frame at, float from, float to, Action<Solid> cut = null)
        {
            Solid core = Solid.Box(new Vector3(from, Foot, -CoreHalf), new Vector3(to, CoreHigh, CoreHalf));
            foreach (float z in new[] { -1f, 1f })
            {
                core.Cut(new Vector3(0f, CoreHigh, 0f), new Vector3(0f, 1f, z * 0.12f));
                core.Cut(new Vector3(0f, CoreHigh - 0.16f, z * CoreHalf), new Vector3(0f, 1f, z * 1.3f));
                // Narrower at the foot, so that no dark edge shows under the lowest leaves.
                core.Cut(new Vector3(0f, 0.4f, z * CoreHalf), new Vector3(0f, -0.35f, z));
            }
            // Its foot draws in from the ends: on top of another hedge its ends are not in one plane with the lower one's.
            core.Cut(new Vector3(to, 0f, 0f), new Vector3(1f, -0.1f, 0f)).Cut(new Vector3(from, 0f, 0f), new Vector3(-1f, -0.1f, 0f));
            cut?.Invoke(core);
            s.Add(core, at, Shade);
        }

        /// <summary>Snap points of a joint: at the foot and at the top, where a second hedge can stand.</summary>
        public static void Joint(Shape s, string place, float x, float z)
        {
            s.Snap(place, x, 0f, z);
            s.Snap("top", x, High, z);
        }
    }
}
