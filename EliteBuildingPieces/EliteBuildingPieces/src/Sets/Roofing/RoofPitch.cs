using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>
    /// One of the game's three roof slopes. A roof tile covers 2 m of floor each way and climbs 1, 2 or 4 m over it; its
    /// snap points lie on the line this describes, and every height here is off that line, so our roofs run on into the
    /// game's own.
    /// </summary>
    public sealed class RoofPitch
    {
        public static readonly RoofPitch Low = new RoofPitch("26", 1f, 0f, "wood_roof", "wood_roof_top", "wood_roof_icorner", "wood_roof_ocorner");
        public static readonly RoofPitch Mid = new RoofPitch("45", 2f, -1f, "wood_roof_45", "wood_roof_top_45", "wood_roof_icorner_45", "wood_roof_ocorner_45");
        public static readonly RoofPitch Steep = new RoofPitch("67", 4f, -1f, "wood_roof_67", "wood_roof_top_67", "wood_roof_icorner_67", "wood_roof_ocorner_67");

        public static readonly RoofPitch[] All = { Low, Mid, Steep };

        private RoofPitch(string name, float rise, float foot, string slope, string ridge, string inner, string outer)
        {
            (Name, Rise, Foot, Slope, Ridge, Inner, Outer) = (name, rise, foot, slope, ridge, inner, outer);
        }

        /// <summary>Its part of a prefab name, in whole degrees.</summary>
        public string Name { get; }

        /// <summary>How far it climbs over the 2 m of a tile.</summary>
        public float Rise { get; }

        /// <summary>How high the slope's eave lies over its pivot (the ridge and the corners have it at 0).</summary>
        public float Foot { get; }

        /// <summary>The game's thatch pieces of this slope: what ours copy.</summary>
        public string Slope { get; }
        public string Ridge { get; }
        public string Inner { get; }
        public string Outer { get; }

        public float Degrees => Mathf.Atan2(Rise, 2f) * Mathf.Rad2Deg;

        /// <summary>A tile's length up the slope.</summary>
        public float Length => Mathf.Sqrt(4f + Rise * Rise);

        /// <summary>The parts of a metre up the slope that go up and across.</summary>
        public float Up => Rise / Length;
        public float Over => 2f / Length;
    }
}
