using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Ground levelled under a big piece (DECORATE.md, "On the ground"): the piece's footprint, the height it is brought to,
    /// flat a little past the footprint (the game's ground has a point a metre, so every point whose slope reaches under the
    /// piece is level) and easing out to the ground as it lies. The density and scene it goes with: it is made only when
    /// those are placed. Plain arithmetic.
    /// </summary>
    public sealed class KwDecorPad
    {
        /// <summary>Metres past the footprint that are flat, and then the metres it eases out over.</summary>
        public const float Flat = 1.05f, Soft = 1.9f;

        public KwDecorPad(KwDecorBox box, float y, int level, int group)
        {
            (Box, Y, Level, Group) = (box, y, level, group);
        }

        public KwDecorBox Box { get; }
        public float Y { get; }

        /// <summary>The density that first shows what stands on it.</summary>
        public int Level { get; set; }

        public int Group { get; }

        /// <summary>How much of its height the ground at a point takes: all on its flat, none past its edge.</summary>
        public float Weight(Vector3 at)
        {
            float t = Mathf.Clamp01((Box.Distance(at) - Flat) / Soft);
            return 1f - t * t * (3f - 2f * t);
        }

        /// <summary>Whether it changes the ground within a distance of a point.</summary>
        public bool Reaches(Vector3 at, float within) => Box.Distance(at) < Flat + Soft + within;

        /// <summary>Whether a footprint's flat ground would run into this one's (they then share a height).</summary>
        public bool Meets(KwDecorBox other) => Box.Overlaps(other, 2f * Flat);
    }
}
