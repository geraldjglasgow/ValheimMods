using System;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A sea chest's measures (m) and materials, plain data (<see cref="KwSeaChests"/> has the seven), and the figures its
    /// meshes, box and lid are drawn from. Kit axes: x forward (its front), y left along it, z up, the origin on the floor
    /// under its middle. The plinth is the widest part: the sides lean in from it, so the rope beckets, the hinges and the
    /// ironwork all stay inside its footprint, two chests stand plinth to plinth and one stands flush against a wall with
    /// its lid still free to open (<see cref="OpenAngle"/>).
    /// </summary>
    public sealed class KwChestSpec
    {
        public const float Plinth = 0.022f, PlinthTall = 0.055f, Board = 0.022f, Hinge = 0.007f;
        private const float Steepest = 72f, Slack = 0.004f;

        public KwChestSpec(float wide, float deep, float body, float rim, float dome, int staves) =>
            (Wide, Deep, Body, Rim, Dome, Staves) = (wide, deep, body, rim, dome, staves);

        /// <summary>The plinth's length (along the front) and depth; the body's height; the lid's upright rim, its dome over that and the dome's staves.</summary>
        public float Wide { get; }
        public float Deep { get; }
        public float Body { get; }
        public float Rim { get; }
        public float Dome { get; }
        public int Staves { get; }

        /// <summary>How far each side leans in from its foot to its rim, and how many boards tall it is.</summary>
        public float Lean { get; set; } = 0.024f;
        public int Boards { get; set; } = 2;

        /// <summary>The bands over the lid and down the body: how many, how broad and how thick.</summary>
        public int Bands { get; set; } = 2;
        public float BandWide { get; set; } = 0.045f;
        public float Metal { get; set; } = 0.006f;

        /// <summary>The corner irons' reach along each side; the bolt heads down each band (0 for none); whether iron runs round both rims.</summary>
        public float Corner { get; set; } = 0.07f;
        public int Studs { get; set; }
        public bool Rims { get; set; }

        /// <summary>Two battens across a nearly flat lid that another such chest stands on.</summary>
        public bool Stacks { get; set; }

        /// <summary>The wood, the ironwork, and a seam that shows round the rim (null for none).</summary>
        public KwChestLook Wood { get; set; }
        public KwChestLook Iron { get; set; }
        public KwChestLook? Seam { get; set; }

        /// <summary>The body's outer half depth and half length at a height over the floor.</summary>
        public float HalfDeep(float z) => Deep / 2f - Plinth - Lean * z / Body;
        public float HalfWide(float z) => Wide / 2f - Plinth - Lean * z / Body;

        /// <summary>
        /// The lid's half depth and half length (the body's at its rim), and the hinge's line: behind the lid and up its back
        /// (<see cref="HingeUp"/> over the body's rim), so the lid opens well while little of its dome goes back.
        /// </summary>
        public float LidDeep => HalfDeep(Body);
        public float LidWide => HalfWide(Body);
        public float HingeUp => Rim + 0.35f * Dome;
        public Vector3 Pivot => new Vector3(-(LidDeep + Metal + Hinge), 0f, Body + HingeUp);

        /// <summary>The top of it all, lid shut: the dome's bands, or the battens.</summary>
        public float Tall => Body + Rim + Dome + (Stacks ? Batten : Metal);

        /// <summary>How far the battens stand over the dome.</summary>
        public const float Batten = 0.018f;

        /// <summary>
        /// The lid's profile in its own frame (forward of the hinge's line, up from the body's rim): up its back rim, over the
        /// dome and down its front rim, as (forward, up), so far out from the wood (inward when negative).
        /// </summary>
        public Vector2[] Profile(float outward)
        {
            Vector2[] points = new Vector2[Staves + 3];
            float deep = LidDeep, middle = -Pivot.x;
            points[0] = new Vector2(middle - deep - outward, 0f);
            points[points.Length - 1] = new Vector2(middle + deep + outward, 0f);
            for (int i = 0; i <= Staves; i++)
            {
                float a = Mathf.PI * i / Staves;
                // half an ellipse on the rim, a little squarer than round so its staves read
                float across = -Mathf.Cos(a), up = Mathf.Pow(Mathf.Max(Mathf.Sin(a), 0f), 0.8f);
                points[i + 1] = new Vector2(middle + across * (deep + outward), Rim + up * (Dome + outward));
            }
            return points;
        }

        /// <summary>
        /// How far the lid opens (degrees): as far as it can with nothing of it going back past the plinth, so a chest flush
        /// against a cabin wall opens without going through it, and never past <see cref="Steepest"/>.
        /// </summary>
        public float OpenAngle()
        {
            Vector2[] outer = Profile(Metal + (Stacks ? Batten : 0f));
            float back = -Deep / 2f - Slack - Pivot.x, angle = Steepest;
            while (angle > 30f && Backmost(outer, HingeUp, angle) < back)
                angle -= 1f;
            return angle;
        }

        /// <summary>The furthest back any of a profile goes with the lid opened so far, from the hinge's line (so far up it).</summary>
        public static float Backmost(Vector2[] profile, float hinge, float degrees)
        {
            float a = degrees * Mathf.Deg2Rad, sin = (float)Math.Sin(a), cos = (float)Math.Cos(a), least = float.MaxValue;
            foreach (Vector2 p in profile)
                least = Mathf.Min(least, p.x * cos - (p.y - hinge) * sin);
            return least;
        }

        /// <summary>Where the bands run: their middles along the chest, evenly inside its corner irons.</summary>
        public float[] BandsAt()
        {
            float[] at = new float[Bands];
            float reach = LidWide - Mathf.Max(Corner, 0.05f) - BandWide;
            for (int i = 0; i < Bands; i++)
                at[i] = Bands == 1 ? 0f : Mathf.Lerp(-reach, reach, i / (Bands - 1f));
            return at;
        }
    }
}
