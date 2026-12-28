using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// One side's climbable rigging as plain geometry in its mast's kit frame (<see cref="KwShroudFan"/> lays it): two to four
    /// shrouds side by side, fore to aft, from the mast's side down to their deadeyes, and the ratlines across them, rope
    /// rungs every <see cref="Every"/> or so from just over the deadeyes to just under the shrouds' heads. Where a rung is, where
    /// the web's middle is at a height, and the lane a climber goes up on its outboard side (<see cref="Root"/>): what is
    /// drawn, what is climbed and where a climber's hands and feet go are all read from here. Pure.
    /// </summary>
    public sealed class KwRatWeb
    {
        /// <summary>The rungs' spacing up along the web; the first one over the deadeyes; the last one under the shrouds' heads.</summary>
        public const float Every = 0.38f, Above = 0.12f, Under = 0.42f;

        /// <summary>How far outboard of the web a climber's middle is.</summary>
        public const float Off = 0.32f;

        // A climber's feet at the highest under the last rung (his hands on it, at his chest), and under a yard over his head
        private const float Chest = 1.2f, Tallness = 1.95f;

        private readonly List<List<Vector3>> shrouds;

        /// <summary>The shrouds, fore to aft, each from its head down to its foot, on one side (+1 the mast's left).</summary>
        public KwRatWeb(float side, List<List<Vector3>> shrouds)
        {
            (Side, this.shrouds) = (side, shrouds);
            (Foot, Head) = (float.MinValue, float.MaxValue);
            foreach (List<Vector3> shroud in shrouds)
            {
                Foot = Mathf.Max(Foot, shroud[shroud.Count - 1].z);
                Head = Mathf.Min(Head, shroud[0].z);
            }
            Vector3 up = (Middle(Head) - Middle(Foot)).normalized, along = Across(Foot);
            Vector3 outward = Vector3.Cross(up, along).normalized;
            Out = outward.y * side < 0f ? -outward : outward;
            Up = Vector3.Cross(Out, Vector3.Cross(up, Out)).normalized;
            Pitch = Every * Mathf.Max(Up.z, 0.5f);
            Rungs = Mathf.Max(0, Mathf.FloorToInt((Head - Under - Foot - Above) / Pitch) + 1);
        }

        public float Side { get; }

        public int Shrouds => shrouds.Count;

        /// <summary>The highest of the shrouds' feet (their upper deadeyes) and the lowest of their heads.</summary>
        public float Foot { get; }
        public float Head { get; }

        /// <summary>Square out of the web, away from the ship, and up along it.</summary>
        public Vector3 Out { get; }
        public Vector3 Up { get; }

        /// <summary>How far off the centre line its mast's boom may swing before its sail bears on these shrouds (<see cref="KwFanBoom"/>).</summary>
        public float Boom { get; set; } = KwSailTrim.BoomOut;

        /// <summary>The floor it leads up to (<see cref="KwMastTops.Lowest"/>), 0 with none.</summary>
        public float Floor { get; set; }

        public int Rungs { get; }

        /// <summary>How much higher each rung is than the one below it (<see cref="Every"/> up along a slanting web).</summary>
        public float Pitch { get; }

        /// <summary>A rung's height.</summary>
        public float Rung(int k) => Foot + Above + k * Pitch;

        /// <summary>The lowest and the highest a climber's feet are, both where his hands and feet are at rest on rungs (<see cref="KwRatGait"/>).</summary>
        public float Low => Rung(0) + KwRatGait.Still * Pitch;
        public float High => Low + Pitch * Mathf.Max(0f, Mathf.Floor((Mathf.Min(Rung(Rungs - 1) - Chest * Up.z, Ceiling - Tallness) - Low) / Pitch + 0.01f));

        /// <summary>The underside of the yard over its head on a mast with no platform (a climber stops with his head just under it).</summary>
        public float Ceiling { get; set; } = float.MaxValue;

        /// <summary>Whether there is enough of it to be worth climbing.</summary>
        public bool Tall => High - Low > 1.2f;

        /// <summary>A shroud at a height.</summary>
        public Vector3 On(int shroud, float z)
        {
            List<Vector3> run = shrouds[shroud];
            for (int i = 0; i + 1 < run.Count; i++)
            {
                if (z >= run[i + 1].z || i + 2 == run.Count)
                    return Vector3.LerpUnclamped(run[i], run[i + 1], Mathf.Clamp01((run[i].z - z) / Mathf.Max(run[i].z - run[i + 1].z, 1e-4f)));
            }
            return run[0];
        }

        /// <summary>The middle of the web at a height, halfway between its foremost and its aftmost shroud.</summary>
        public Vector3 Middle(float z) => (On(0, z) + On(shrouds.Count - 1, z)) / 2f;

        /// <summary>How wide the web is at a height.</summary>
        public float Width(float z) => (On(0, z) - On(shrouds.Count - 1, z)).magnitude;

        // Along the web, aft to fore.
        private Vector3 Across(float z) => (On(0, z) - On(shrouds.Count - 1, z)).normalized;

        /// <summary>Where a climber's feet are, his height up the web given.</summary>
        public Vector3 Root(float z) => Middle(z) + Out * Off;

        /// <summary>The height of a climber standing at a point.</summary>
        public float HeightOf(Vector3 feet) => Mathf.Clamp(feet.z - Out.z * Off, Low - 0.5f, High + 0.5f);

        /// <summary>A place on a rung to a side of the web's middle (plus toward the bow), as near it as the web is wide there, on the rung as it sags.</summary>
        public Vector3 Hold(int rung, float aside)
        {
            float z = Rung(Mathf.Clamp(rung, 0, Rungs - 1)), most = Mathf.Max(0f, Width(z) / 2f - 0.03f);
            return Middle(z) + Across(z) * Mathf.Clamp(aside, -most, most) - new Vector3(0f, 0f, 0.015f);
        }

        /// <summary>
        /// Where a ray meets the web, a little past its outer shrouds and its end rungs counted; how far along the ray; null
        /// when it passes it by.
        /// </summary>
        public float? Met(Vector3 from, Vector3 way, float margin)
        {
            float facing = Vector3.Dot(way, Out);
            if (Mathf.Abs(facing) < 0.02f)
                return null;
            float along = Vector3.Dot(Middle((Foot + Head) / 2f) - from, Out) / facing;
            Vector3 at = from + way * along;
            if (along < 0f || at.z < Foot - margin || at.z > Rung(Rungs - 1) + margin)
                return null;
            return Mathf.Abs(Vector3.Dot(at - Middle(at.z), Across(at.z))) < Width(at.z) / 2f + margin ? along : (float?)null;
        }

        /// <summary>
        /// The ratlines as one rope: up the web rung by rung, each hitched once round every shroud it crosses and sagging a
        /// little between them, the way across turned at each rung (its run up to the next lies along the outer shroud).
        /// </summary>
        public List<Vector3> Ratlines(float round)
        {
            List<Vector3> rope = new List<Vector3>();
            for (int k = 0; k < Rungs; k++)
            {
                float z = Rung(k);
                Vector3 way = Across(z) * (k % 2 == 0 ? -1f : 1f);
                for (int i = 0; i < shrouds.Count; i++)
                {
                    int s = k % 2 == 0 ? i : shrouds.Count - 1 - i;
                    Vector3 at = On(s, z);
                    if (i > 0)
                        rope.Add(Sagging(rope[rope.Count - 1], at));
                    rope.Add(at - way * round);
                    rope.Add(at + Out * round);
                    rope.Add(at + way * round);
                    rope.Add(at - Out * round);
                }
            }
            return rope;
        }

        // The middle of a rung between two shrouds, a twentieth of its run lower.
        private static Vector3 Sagging(Vector3 a, Vector3 c) => (a + c) / 2f - new Vector3(0f, 0f, 0.05f * (a - c).magnitude);
    }
}
