using System.Diagnostics;
using System.Threading;

namespace Broadside
{
    /// <summary>
    /// The time some of the mod's steady work takes, counted only while <c>kwship perf</c> asks (<see cref="KwShipPerf"/>):
    /// one test of a switch otherwise. The cloths' own is counted on their thread.
    /// </summary>
    public static class KwPerfClock
    {
        /// <summary>What is counted: the ships' riders, those parked, the sails on the main thread, the sails' cloth off it.</summary>
        public const int Riders = 0, Parked = 1, Sails = 2, Cloth = 3;
        private static readonly long[] spent = new long[4];
        private static volatile bool on;

        /// <summary>Counting from nothing, or no more.</summary>
        public static void Count(bool from)
        {
            for (int i = 0; from && i < spent.Length; i++)
                Interlocked.Exchange(ref spent[i], 0L);
            on = from;
        }

        /// <summary>Now, for <see cref="End"/>; 0 while nobody counts.</summary>
        public static long Begin() => on ? Stopwatch.GetTimestamp() : 0L;

        public static void End(int what, long began)
        {
            if (began != 0L)
                Interlocked.Add(ref spent[what], Stopwatch.GetTimestamp() - began);
        }

        /// <summary>What was counted, in milliseconds.</summary>
        public static double Ms(int what) => Interlocked.Read(ref spent[what]) * 1000.0 / Stopwatch.Frequency;
    }
}
