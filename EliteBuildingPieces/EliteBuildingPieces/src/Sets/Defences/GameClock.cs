using System;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// The world's own clock, the same on every peer: when a bell was rung or a cauldron tipped is kept in the ZDO as its
    /// time, so whoever sees it later knows how long ago that was.
    /// </summary>
    public static class GameClock
    {
        public static long Now => ZNet.instance.GetTime().Ticks;

        /// <summary>Seconds since a kept time; endless for one never set (0) or one ahead of the clock, as a copied world may have.</summary>
        public static float Since(long time)
        {
            double seconds = time == 0L ? -1d : TimeSpan.FromTicks(Now - time).TotalSeconds;
            // The owner's clock may run a moment ahead of this one's.
            return seconds < -2d || time == 0L ? float.MaxValue : (float)Math.Max(0d, seconds);
        }
    }
}
