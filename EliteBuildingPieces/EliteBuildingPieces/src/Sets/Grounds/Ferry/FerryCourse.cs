using System;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// Where a ferry's raft is, as a movement instead of a place: from where to where it goes and since when, in its ZDO, at one
    /// speed. The raft's owner writes it once a pull; every peer works the place out for itself from the world's clock, so the
    /// raft goes smoothly everywhere without being sent, and whoever comes later finds it where it is. Places are metres
    /// from post A to the raft's middle.
    /// </summary>
    public sealed class FerryCourse
    {
        /// <summary>Metres a second under the pull of one player's arms.</summary>
        public const float Speed = 1.7f;

        private static readonly int LowKey = "ebp_ferry_low".GetStableHashCode(), HighKey = "ebp_ferry_high".GetStableHashCode();
        private static readonly int FromKey = "ebp_ferry_from".GetStableHashCode(), ToKey = "ebp_ferry_to".GetStableHashCode(), SinceKey = "ebp_ferry_since".GetStableHashCode();

        private readonly ZDO zdo;

        public FerryCourse(ZDO zdo)
        {
            this.zdo = zdo;
            (Low, High) = (zdo.GetFloat(LowKey), zdo.GetFloat(HighKey));
        }

        /// <summary>Its two landings.</summary>
        public float Low { get; }
        public float High { get; }

        /// <summary>A new ferry, its raft at the first post.</summary>
        public static void Begin(ZDO zdo, float low, float high)
        {
            zdo.Set(LowKey, low);
            zdo.Set(HighKey, high);
            Write(zdo, low, low);
        }

        /// <summary>Where the raft is now.</summary>
        public float Now()
        {
            float from = zdo.GetFloat(FromKey, Low), to = zdo.GetFloat(ToKey, Low);
            double passed = (ZNet.instance.GetTime().Ticks - zdo.GetLong(SinceKey)) / (double)TimeSpan.TicksPerSecond;
            return Mathf.MoveTowards(from, to, Speed * (float)Math.Max(0.0, Math.Min(passed, 3600.0)));
        }

        /// <summary>Sends it so many metres on from where it is now (its owner only).</summary>
        public void Pull(float metres)
        {
            float now = Now();
            Write(zdo, now, Mathf.Clamp(now + metres, Low, High));
        }

        private static void Write(ZDO zdo, float from, float to)
        {
            zdo.Set(FromKey, from);
            zdo.Set(ToKey, to);
            zdo.Set(SinceKey, ZNet.instance.GetTime().Ticks);
        }
    }
}
