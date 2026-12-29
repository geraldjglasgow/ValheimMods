using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>
    /// How each wood builds a stretch of round wall between two heights, after the game's own straight walls of it: plank
    /// and rail, clean framing, whole logs, tarred framing, thick banded staves, level boards, hewn posts. The inner face
    /// lies on the ring's 3 m, where floors and stairs end; outside it is a third as deep as a stone wall.
    /// </summary>
    public static class WoodRing
    {
        private const float In = TowerRing.Inner, Half = RingWork.Half;

        private static readonly (float, float) all = (-Half, Half);

        private static readonly Dictionary<Tier, Action<RingWork, Timber, float, float>> ways = new Dictionary<Tier, Action<RingWork, Timber, float, float>>
        {
            [Tier.Wood] = Planks,
            [Tier.Finewood] = Framed,
            [Tier.CoreWood] = Logs,
            [Tier.Darkwood] = Tarred,
            [Tier.Yggdrasil] = Banded,
            [Tier.Ashwood] = Level,
            [Tier.Timberwood] = Staves,
        };

        /// <summary>A whole section's wall between two heights.</summary>
        public static void Fill(RingWork ring, Timber t, float low, float high) => ways[t.Tier](ring, t, low, high);

        // The heights of a wall's rails: two on a tall one, one on a low one.
        private static float[] Courses(float low, float high, float in_) =>
            high - low > 1.5f ? new[] { low + in_, high - in_ } : new[] { (low + high) * 0.5f };

        private static void Planks(RingWork ring, Timber t, float low, float high)
        {
            ring.Boards(t.Board, 5, all, (In, In + 0.2f), (low, high));
            foreach (float y in Courses(low, high, 0.42f))
                ring.Rail(t.Frame, 5, all, (In + 0.15f, In + 0.31f), (y - 0.1f, y + 0.1f), 0.03f);
        }

        // Sill, head and posts with a brace in each bay, the boards set back between them.
        private static void Framed(RingWork ring, Timber t, float low, float high)
        {
            const float sill = 0.17f;
            Frame(ring, t, low, high, sill);
            ring.Boards(t.Board, 6, all, (In + 0.03f, In + 0.2f), (low + sill - 0.01f, high - sill + 0.01f), 0.008f, 0.014f);
            foreach (float side in new[] { 1f, -1f })
            {
                (float, float) turn = side > 0f ? (1.4f, Half - 1.4f) : (1.4f - Half, -1.4f);
                float foot = side > 0f ? low + sill : high - sill - 0.2f;
                ring.Rail(t.Frame, 3, turn, (In + 0.12f, In + 0.27f), (foot, foot + 0.2f), 0.02f, side * (high - low - sill * 2f - 0.2f));
            }
        }

        // The frame's timbers; a post at each end is half a post, the next section's makes it whole.
        private static void Frame(RingWork ring, Timber t, float low, float high, float sill)
        {
            const float post = 1.5f;
            (float, float) deep = (In, In + 0.32f);
            ring.Rail(t.Frame, 4, all, deep, (low, low + sill), 0.022f);
            ring.Rail(t.Frame, 4, all, deep, (high - sill, high), 0.022f);
            foreach ((float, float) turn in new[] { (-Half, post - Half), (-post, post), (Half - post, Half) })
                ring.Block(t.Frame, 1, turn, (In + 0.005f, In + 0.31f), (low + sill - 0.01f, high - sill + 0.01f), 0.02f);
        }

        // Whole logs on end, close enough to cut into each other, and bark-covered hoops round them.
        private static void Logs(RingWork ring, Timber t, float low, float high)
        {
            const int count = 6;
            const float thick = 0.25f;
            for (int i = 0; i < count; i++)
            {
                float turn = -Half + TowerRing.Section * (i + 0.5f) / count, out_ = In + thick + ring.Shape.Vary(-0.012f, 0.02f);
                ring.Shape.Log(ring.At(turn, out_, low), ring.At(turn, out_, high), thick, thick, t.Frame, 8);
            }
            foreach (float y in Courses(low, high, 0.4f))
                Hoop(ring, t, In + thick * 2f - 0.02f, y, 0.085f);
        }

        /// <summary>A thin log bent round the section, its two ends sawn.</summary>
        public static void Hoop(RingWork ring, Timber t, float radius, float y, float thick)
        {
            const int lengths = 5;
            Vector3[] path = new Vector3[lengths + 1];
            for (int i = 0; i <= lengths; i++)
                path[i] = ring.At(-Half + TowerRing.Section * i / lengths, radius, y);
            ring.Shape.Sweep(path, _ => thick, t.Frame, 6);
            foreach (float side in new[] { 1f, -1f })
            {
                Frame end = Kit.Frame.Between(Vector3.zero, ring.At(side * Half + side * 90f, 1f, 0f) - ring.At(0f, 0f, 0f), new Vector3(0f, 1f, 0f));
                ring.Shape.Disc(new Frame(side > 0f ? path[lengths] : path[0], end.X, end.Y, end.Z), thick, t.Frame.End, 6);
            }
        }

        private static void Tarred(RingWork ring, Timber t, float low, float high)
        {
            const float sill = 0.2f;
            Frame(ring, t, low, high, sill);
            ring.Boards(t.Board, 6, all, (In + 0.03f, In + 0.23f), (low + sill - 0.01f, high - sill + 0.01f), 0.015f);
        }

        // Thick uneven staves with the dvergr's metal band round them, a stud on each.
        private static void Banded(RingWork ring, Timber t, float low, float high)
        {
            const int count = 5;
            const float band = 0.13f;
            ring.Boards(t.Board, count, all, (In, In + 0.3f), (low, high), 0.03f, 0.04f);
            float y = high - low > 1.5f ? low + (high - low) * 0.68f : (low + high) * 0.5f;
            ring.Rail(SpiralBand.Metal, count, all, (In + 0.25f, In + 0.35f), (y - band, y + band), 0.01f);
            foreach (float lip in new[] { y - band, y + band })
                ring.Rail(SpiralBand.Metal, count, all, (In + 0.25f, In + 0.385f), (lip - 0.03f, lip + 0.03f), 0.015f);
            for (int i = 0; i < count; i++)
                Stud(ring, -Half + TowerRing.Section * (i + 0.5f) / count, In + 0.345f, y, 0.075f);
        }

        // A four-sided point on the band.
        private static void Stud(RingWork ring, float turn, float radius, float y, float half)
        {
            Solid stud = Solid.Box(new Vector3(-half, -half, 0f), new Vector3(half, half, half));
            foreach (Vector3 way in new[] { new Vector3(1f, 1f, 1f), new Vector3(-1f, 1f, 1f), new Vector3(1f, -1f, 1f), new Vector3(-1f, -1f, 1f) })
                stud.Cut(new Vector3(0f, 0f, half * 0.8f), new Vector3(way.x, way.y, 1.1f));
            Vector3 middle = ring.At(turn, radius, y), out_ = ring.At(turn, radius + 1f, y) - middle, up = new Vector3(0f, 1f, 0f);
            ring.Shape.Add(stud, new Frame(middle, Vector3.Cross(up, out_), up, out_), SpiralBand.Metal);
        }

        // Boards laid level like the game's ashwood wall, posts over their joints outside.
        private static void Level(RingWork ring, Timber t, float low, float high)
        {
            int courses = Mathf.RoundToInt((high - low) * 2f);
            for (int i = 0; i < courses; i++)
            {
                float y = low + (high - low) * i / courses;
                ring.Rail(t.Board, 3, all, (In, In + 0.2f + ring.Shape.Vary(-0.012f, 0.012f)), (y, y + (high - low) / courses), 0.028f);
            }
            foreach ((float, float) turn in new[] { (-Half, 1.5f - Half), (-9f, -6f), (6f, 9f), (Half - 1.5f, Half) })
                ring.Block(t.Frame, 1, turn, (In + 0.16f, In + 0.32f), (low, high), 0.02f);
        }

        // The stave wall bent: broad boards, the hewn post in the middle, a rail stub or two on each side of it.
        private static void Staves(RingWork ring, Timber t, float low, float high)
        {
            const float post = 0.5f, deep = 0.44f;
            foreach (float side in new[] { 1f, -1f })
            {
                (float, float) turn = side > 0f ? (3f, Half) : (-Half, -3f);
                ring.Boards(t.Board, 3, turn, (In + 0.02f, In + 0.23f), (low, high), 0.012f, 0.022f);
                foreach (float y in Courses(low, high, 0.45f))
                    ring.Rail(t.Board, 3, turn, (In + 0.19f, In + 0.31f), (y + side * 0.03f - 0.075f, y + side * 0.03f + 0.075f), 0.03f);
            }
            ring.Shape.Borrow("stave_pole_2m", "New/default", Kit.Frame.At(ring.At(0f, In + deep * 0.5f - 0.01f, low + 0.005f)), new Vector3(post / 0.705f, (high - low) / 2.03f, deep / 0.705f));
        }
    }
}
