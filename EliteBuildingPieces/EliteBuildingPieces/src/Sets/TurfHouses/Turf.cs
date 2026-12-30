using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.TurfHouses
{
    /// <summary>
    /// What the turf walls are made of: the game's own turf, the earth of the sods (the same turf dried brown) and tufts of its
    /// tall grass. The game lays both pictures on by where a face stands in the world, so sods are told apart by their
    /// shape and their two colours alone.
    /// </summary>
    public static class Turf
    {
        private static readonly Rect whole = Rect.MinMaxRect(0f, 0f, 1f, 1f);
        private static readonly Look green = Look.Of("turf_roof", "turfroof"), blades = Look.Of("turf_roof", "turfroof_grass");

        /// <summary>The grassy side of a sod.</summary>
        public static readonly Swatch Grass = new Swatch(green, whole, true, 1.5f, 1.5f, true);

        /// <summary>Its cut sides: earth and dead roots.</summary>
        public static readonly Swatch Earth = new Swatch(Look.Tinted("ebp_turf_earth", green, new Color(1.12f, 0.66f, 0.74f), 0f, 0.05f), whole, true, 1.5f, 1.5f, true);

        /// <summary>A stand of tall grass on its foot, leaning the way given: half its width to either side.</summary>
        public static void Tuft(Shape s, Vector3 foot, Vector3 lean, float wide, float high)
        {
            Vector3 up = new Vector3(0f, 1f, 0f), level = new Vector3(lean.x, 0f, lean.z).normalized;
            float turn = s.Vary(-0.5f, 0.5f);
            Vector3 half = (Vector3.Cross(up, level) * Mathf.Cos(turn) + level * Mathf.Sin(turn)) * (wide * 0.5f), rise = (up + lean).normalized * high;
            s.Part(blades).Polygon(new[] { foot - half, foot + half, foot + half + rise, foot - half + rise },
                new[] { Vector2.zero, new Vector2(1f, 0f), Vector2.one, new Vector2(0f, 1f) }, (level + up * 0.6f).normalized);
        }
    }
}
