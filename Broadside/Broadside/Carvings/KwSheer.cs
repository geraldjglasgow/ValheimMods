using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>One strand of a carved strake at a place along it: across the strake (up from its middle), out of the hull, and half its width and height.</summary>
    public readonly struct KwSheerPoint
    {
        public KwSheerPoint(float across, float lift, float wide, float high) => (Across, Lift, Wide, High) = (across, lift, wide, high);

        public float Across { get; }
        public float Lift { get; }
        public float Wide { get; }
        public float High { get; }
    }

    /// <summary>
    /// A carved strake along the sheer of a planking part, picked in its edit window (<see cref="KwPlankingEdit"/>): a rope, a
    /// plait of three between two beads, or a rolling wave between them. It is one entry of the part's paint segment
    /// (<see cref="KwPaint"/>), "sheer.plait:gold", or "sheer.plait:bare" for unpainted wood, which an older version passes over
    /// as a colour it does not know. A pattern is the paths of its strands over one repeat (<see cref="Strands"/>), the same
    /// at both ends of every part, so it runs on from part to part along the ship. Plain data.
    /// </summary>
    public static class KwSheer
    {
        public static readonly string[] Names = { "", "rope", "plait", "wave" };
        public static readonly string[] Labels = { "None", "Rope", "Plait", "Rolling wave" };
        private const string Tag = "sheer.", Bare = "bare";
        private const float Turn = 2f * Mathf.PI;

        /// <summary>The carved strake a paint segment gives: its place in <see cref="Names"/> (0 for none) and its colour (-1 for bare wood).</summary>
        public static (int Pattern, int Colour) Read(string paint)
        {
            foreach (string part in KwPaint.Entries(paint))
            {
                string[] p = part.Split(':');
                int pattern = p.Length == 2 && p[0].StartsWith(Tag, StringComparison.Ordinal) ? Array.IndexOf(Names, p[0].Substring(Tag.Length)) : 0;
                if (pattern > 0)
                    return (pattern, KwPaint.IndexOf(p[1]));
            }
            return (0, -1);
        }

        /// <summary>A paint segment with a carved strake added (as it is for none).</summary>
        public static string Join(string paint, int pattern, int colour)
        {
            if (pattern <= 0 || pattern >= Names.Length)
                return paint;
            string entry = Tag + Names[pattern] + ":" + (colour >= 0 ? KwPaint.Names[colour] : Bare);
            return paint.Length == 0 ? KwPaint.Tag + entry : paint + "," + entry;
        }

        /// <summary>About how long one repeat of a pattern is, in metres; a part has a whole number of them.</summary>
        public static float Repeat(int pattern) => pattern == 1 ? 0.3f : pattern == 2 ? 0.45f : 0.42f;

        /// <summary>How far under the sheer a pattern's middle runs, in metres.</summary>
        public static float Down(int pattern) => pattern == 1 ? 0.1f : 0.15f;

        /// <summary>A pattern's strands, each its point at a share of the repeat (0 to 1).</summary>
        public static List<Func<float, KwSheerPoint>> Strands(int pattern)
        {
            if (pattern == 1)
                return Three((t, at) => new KwSheerPoint(0.032f * Mathf.Sin(Turn * (t + at)), 0.022f + 0.026f * Mathf.Cos(Turn * (t + at)), 0.028f, 0.026f));
            List<Func<float, KwSheerPoint>> strands = new List<Func<float, KwSheerPoint>>
            {
                _ => new KwSheerPoint(-0.088f, 0.006f, 0.014f, 0.016f), _ => new KwSheerPoint(0.088f, 0.006f, 0.014f, 0.016f),
            };
            if (pattern == 2)
            {
                strands.AddRange(Three((t, at) => new KwSheerPoint(0.046f * Mathf.Sin(Turn * (t + at)), 0.012f + 0.012f * Mathf.Cos(2f * Turn * (t + at)), 0.02f, 0.017f)));
                return strands;
            }
            strands.Add(t => new KwSheerPoint(-0.048f * Mathf.Cos(Turn * t), 0.008f, 0.019f, 0.02f));
            strands.Add(t => new KwSheerPoint(0.034f * Mathf.Cos(Turn * t), 0.004f, 0.012f * (1f + 0.6f * Mathf.Cos(2f * Turn * t)), 0.015f));
            return strands;
        }

        // Three strands alike, each a third of the repeat after the last.
        private static List<Func<float, KwSheerPoint>> Three(Func<float, float, KwSheerPoint> strand) =>
            new List<Func<float, KwSheerPoint>> { t => strand(t, 0f), t => strand(t, 1f / 3f), t => strand(t, 2f / 3f) };
    }
}
