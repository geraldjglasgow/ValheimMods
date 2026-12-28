using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A harpoon mount's still parts and its harpoon, in kit axes (x forward, y left, z up, metres; the origin on the deck
    /// under the post): the foot (a bevelled deck plate, a tapered post with four knees, its bands and bolts), the swivel
    /// on the post's head (a collar, two cheeks for the trunnions and the brackets of the line's reel ahead of the post)
    /// and the stock on its trunnions (a grooved beam, its bands, the bow's block and the gunner's crossbar). The bow, its
    /// string and the harpoon on the stock move (<see cref="KwHarpoonWork"/>). The post stands the bow over a ship's
    /// railing (about a metre), so it is built on the deck close behind one and fires over it.
    /// </summary>
    public static class KwHarpoonShape
    {
        /// <summary>The swivel's pivot on the post's head, the trunnions over it, the bow's end, where the gunner stands.</summary>
        public static readonly Vector3 Swivel = new Vector3(0f, 0f, 1f), Trunnions = new Vector3(0f, 0f, 0.32f);
        public static readonly Vector3 Muzzle = new Vector3(1f, 0f, 0.08f), Stand = new Vector3(-0.95f, 0f, 0f);

        /// <summary>The reel's axle on the swivel, and the reel's radius and half width.</summary>
        public static readonly Vector3 Reel = new Vector3(0.24f, 0f, -0.02f);
        public const float ReelRadius = 0.09f, ReelHalf = 0.065f;

        /// <summary>The harpoon's length from its tail (at -<see cref="Tail"/>) to its point (at <see cref="Point"/>) from its middle.</summary>
        public const float Tail = 0.6f, Point = 0.6f;

        private const float Foot = 0.24f, PlateTop = 0.07f, PostTop = 0.95f;
        private static readonly float[] Sides = { 1f, -1f };

        public static void Add(KwArmDef arm, KwAboardTier tier)
        {
            arm.Part(KwJoint.Foot, tier.Band, FootBands).Part(KwJoint.Yaw, tier.Band, Yoke).Part(KwJoint.Pitch, tier.Wood, Stock).Part(KwJoint.Pitch, tier.Band, StockBands);
        }

        /// <summary>The piece's model: the deck plate, the post and its knees, in the tier's timber.</summary>
        public static void Model(MeshBuilder b)
        {
            const float bevel = 0.03f, top = Foot - bevel;
            Solid.Hexa(b, new[]
            {
                new Vector3(-Foot, -Foot, 0f), new Vector3(Foot, -Foot, 0f), new Vector3(Foot, Foot, 0f), new Vector3(-Foot, Foot, 0f),
                new Vector3(-top, -top, PlateTop), new Vector3(top, -top, PlateTop), new Vector3(top, top, PlateTop), new Vector3(-top, top, PlateTop),
            });
            KwRound.Taper(b, new Vector3(0f, 0f, PlateTop), new Vector3(0f, 0f, PostTop), 0.1f, 0.08f, 10);
            foreach (float s in Sides)
            {
                Solid.Log(b, new Vector3(s * 0.19f, 0f, PlateTop), new Vector3(s * 0.07f, 0f, 0.4f), 0.032f, 6);
                Solid.Log(b, new Vector3(0f, s * 0.19f, PlateTop), new Vector3(0f, s * 0.07f, 0.4f), 0.032f, 6);
            }
        }

        // The post's bands at its knees and its head, and a bolt in each corner of the plate.
        private static void FootBands(MeshBuilder b)
        {
            Solid.Log(b, new Vector3(0f, 0f, 0.4f), new Vector3(0f, 0f, 0.45f), 0.1f, 12);
            Solid.Log(b, new Vector3(0f, 0f, PostTop - 0.06f), new Vector3(0f, 0f, PostTop), 0.092f, 12);
            foreach (float x in Sides)
            {
                foreach (float y in Sides)
                    KwRound.Taper(b, new Vector3(x * 0.16f, y * 0.16f, PlateTop), new Vector3(x * 0.16f, y * 0.16f, PlateTop + 0.018f), 0.024f, 0.014f, 6);
            }
        }

        // The collar on the post's head, a cheek each side up to the trunnions with its eye, the reel's brackets and axle.
        private static void Yoke(MeshBuilder b)
        {
            Solid.Log(b, new Vector3(0f, 0f, -0.05f), new Vector3(0f, 0f, 0.03f), 0.105f, 12);
            Solid.Box(b, new Vector3(-0.06f, -0.1f, 0.03f), new Vector3(0.06f, 0.1f, 0.055f));
            foreach (float s in Sides)
            {
                Cheek(b, s);
                KwRound.Ring(b, new Vector3(0f, s * 0.085f, Trunnions.z), new Vector3(0f, 1f, 0f), 0.034f, 0.014f, 10, 4);
                Solid.Box(b, new Vector3(0.05f, Mathf.Min(s * 0.08f, s * 0.095f), Reel.z - 0.02f), new Vector3(Reel.x + 0.03f, Mathf.Max(s * 0.08f, s * 0.095f), Reel.z + 0.02f));
            }
            Solid.Log(b, new Vector3(Reel.x, -0.11f, Reel.z), new Vector3(Reel.x, 0.11f, Reel.z), 0.014f, 6);
        }

        private static void Cheek(MeshBuilder b, float s)
        {
            float y0 = Mathf.Min(s * 0.072f, s * 0.098f), y1 = Mathf.Max(s * 0.072f, s * 0.098f), top = Trunnions.z + 0.03f;
            Solid.Hexa(b, new[]
            {
                new Vector3(-0.06f, y0, 0.03f), new Vector3(0.06f, y0, 0.03f), new Vector3(0.06f, y1, 0.03f), new Vector3(-0.06f, y1, 0.03f),
                new Vector3(-0.035f, y0, top), new Vector3(0.035f, y0, top), new Vector3(0.035f, y1, top), new Vector3(-0.035f, y1, top),
            });
        }

        // The beam, a rail each side of its groove, the block the bow is set in and the crossbar the gunner holds.
        private static void Stock(MeshBuilder b)
        {
            Solid.Box(b, new Vector3(-0.56f, -0.045f, -0.05f), new Vector3(0.74f, 0.045f, 0.035f));
            foreach (float s in Sides)
                Solid.Box(b, new Vector3(-0.2f, Mathf.Min(s * 0.022f, s * 0.045f), 0.035f), new Vector3(0.74f, Mathf.Max(s * 0.022f, s * 0.045f), 0.06f));
            Solid.Box(b, new Vector3(0.56f, -0.07f, -0.065f), new Vector3(0.68f, 0.07f, 0.03f));
            Solid.Log(b, new Vector3(-0.54f, -0.21f, -0.02f), new Vector3(-0.54f, 0.21f, -0.02f), 0.02f, 8);
        }

        // The stock's bands, its trunnions, the bow's straps and the trigger under it.
        private static void StockBands(MeshBuilder b)
        {
            foreach (float x in new[] { -0.44f, -0.08f, 0.4f })
                Solid.Box(b, new Vector3(x, -0.05f, -0.055f), new Vector3(x + 0.035f, 0.05f, 0.04f));
            foreach (float x in new[] { 0.565f, 0.645f })
                Solid.Box(b, new Vector3(x, -0.075f, -0.07f), new Vector3(x + 0.03f, 0.075f, 0.036f));
            Solid.Log(b, new Vector3(0f, -0.105f, 0f), new Vector3(0f, 0.105f, 0f), 0.024f, 10);
            Solid.Log(b, new Vector3(-0.3f, 0f, -0.05f), new Vector3(-0.38f, 0f, -0.14f), 0.01f, 6);
        }

        /// <summary>The reel about its axle: two flanges and a crank on its left; the rope wound on it (<see cref="Rope"/>) apart.</summary>
        public static void Flanges(MeshBuilder b)
        {
            foreach (float s in Sides)
                Solid.Log(b, new Vector3(0f, s * (ReelHalf - 0.01f), 0f), new Vector3(0f, s * ReelHalf, 0f), ReelRadius, 14);
            Solid.Box(b, new Vector3(-0.01f, 0.112f, -0.012f), new Vector3(0.1f, 0.122f, 0.012f));
            Solid.Log(b, new Vector3(0.09f, 0.118f, 0f), new Vector3(0.09f, 0.19f, 0f), 0.012f, 6);
        }

        public static void Rope(MeshBuilder b)
        {
            for (int i = 0; i < 5; i++)
                KwRound.Ring(b, new Vector3(0f, -0.044f + i * 0.022f, 0f), new Vector3(0f, 1f, 0f), 0.062f, 0.012f, 12, 5);
            Solid.Log(b, new Vector3(0f, -ReelHalf, 0f), new Vector3(0f, ReelHalf, 0f), 0.056f, 10);
        }

        /// <summary>The harpoon round a middle point, its point along +x: the shaft, tapering to its tail.</summary>
        public static void Shaft(MeshBuilder b, Vector3 at) =>
            KwRound.Taper(b, at + new Vector3(-Tail, 0f, 0f), at + new Vector3(Point - 0.22f, 0f, 0f), 0.013f, 0.019f, 8);

        /// <summary>Its head: a socket on the shaft and two crossed barbed blades.</summary>
        public static void Head(MeshBuilder b, Vector3 at)
        {
            float neck = Point - 0.27f;
            KwRound.Taper(b, at + new Vector3(neck, 0f, 0f), at + new Vector3(Point - 0.09f, 0f, 0f), 0.026f, 0.01f, 8);
            Blade(b, at, new Vector3(0f, 1f, 0f), new Vector3(0f, 0f, 1f));
            Blade(b, at, new Vector3(0f, 0f, 1f), new Vector3(0f, -1f, 0f));
        }

        // A flat blade: its point, two barbs swept back and the notches behind them; `across` its width, `out` its thickness.
        private static void Blade(MeshBuilder b, Vector3 at, Vector3 across, Vector3 thick)
        {
            foreach (float s in Sides)
            {
                Vector3[] outline =
                {
                    at + new Vector3(Point, 0f, 0f), at + new Vector3(Point - 0.19f, 0f, 0f) + across * (s * 0.055f),
                    at + new Vector3(Point - 0.13f, 0f, 0f) + across * (s * 0.02f), at + new Vector3(Point - 0.13f, 0f, 0f),
                };
                Plate(b, outline, thick * 0.005f);
            }
        }

        private static void Plate(MeshBuilder b, Vector3[] outline, Vector3 half)
        {
            List<Vector3> top = new List<Vector3>(), under = new List<Vector3>();
            foreach (Vector3 p in outline)
            {
                top.Add(p + half);
                under.Add(p - half);
            }
            b.Polygon(top, Solid.Planar(top));
            b.Polygon(under, Solid.Planar(under));
            for (int i = 0; i < outline.Length; i++)
            {
                int j = (i + 1) % outline.Length;
                List<Vector3> side = new List<Vector3> { under[i], under[j], top[j], top[i] };
                b.Polygon(side, Solid.Planar(side));
            }
        }

        /// <summary>The lashing behind the head and the eye at the tail its line is made fast to.</summary>
        public static void Lashing(MeshBuilder b, Vector3 at)
        {
            Solid.Log(b, at + new Vector3(Point - 0.33f, 0f, 0f), at + new Vector3(Point - 0.26f, 0f, 0f), 0.024f, 8);
            KwRound.Ring(b, at + new Vector3(-Tail + 0.03f, 0f, 0f), new Vector3(0f, 1f, 0f), 0.024f, 0.007f, 8, 4);
        }
    }
}
