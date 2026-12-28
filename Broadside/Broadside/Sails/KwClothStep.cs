using System;
using System.Threading;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A sail's cloth at one hoist worked out for one moment (<see cref="KwSailMotion"/>): every point placed by the wind,
    /// bent where it is no longer fastened, kept off the mast, shaded smooth, its box and its bolt rope with it. Asked for on
    /// the main thread (<see cref="Ask"/>), worked out on the cloths' own thread (<see cref="KwClothThread"/>) from plain
    /// data made with it and never changed, and taken there again once done (<see cref="Take"/>), a frame or so late.
    /// Nothing is made as it runs: the arrays are its own, written over each time. A sail set to another hoist has a new
    /// one; what the old one was still at is let go.
    /// </summary>
    public sealed class KwClothStep
    {
        private const int Rests = 0, Out = 1, Finished = 2;
        private readonly KwSailPoint[] points, edge;
        private readonly KwSailWeld weld;
        private readonly KwSailClear? clear;
        private readonly Vector3[] placed;
        private KwSailNow now;
        private IKwClothBend? bend;
        private float at;
        private volatile int state;

        public KwClothStep(KwSailPoint[] points, KwSailPoint[] edge, KwSailWeld weld, KwSailClear? clear, int vertices)
        {
            (this.points, this.edge, this.weld, this.clear) = (points, edge, weld, clear);
            (placed, Edge) = (new Vector3[points.Length], new Vector3[edge.Length]);
            (Vertices, Normals) = (new Vector3[vertices], new Vector3[vertices]);
        }

        /// <summary>The cloth's vertices and normals, the box round them and its bolt rope's points, as last taken.</summary>
        public Vector3[] Vertices { get; }
        public Vector3[] Normals { get; }
        public Vector3[] Edge { get; }
        public Bounds Box { get; private set; }

        /// <summary>What it threw, if it did.</summary>
        public Exception? Error { get; private set; }

        /// <summary>Whether it may be asked again.</summary>
        public bool Free => state == Rests;

        /// <summary>The cloth at a moment asked for (only when <see cref="Free"/>): the wind on it, what bends it, the game's clock.</summary>
        public void Ask(in KwSailNow now, IKwClothBend? bend, float at)
        {
            (this.now, this.bend, this.at) = (now, bend, at);
            state = Out;
            KwClothThread.Work(this);
        }

        /// <summary>The cloth at a moment worked out here and now, on the calling thread.</summary>
        public void Do(in KwSailNow now, IKwClothBend? bend, float at)
        {
            (this.now, this.bend, this.at) = (now, bend, at);
            Place();
        }

        /// <summary>True once, when what was asked for is done.</summary>
        public bool Take()
        {
            if (state != Finished)
                return false;
            state = Rests;
            return true;
        }

        internal void Run()
        {
            long began = KwPerfClock.Begin();
            try
            {
                Place();
            }
            catch (Exception e)
            {
                Error = e;
            }
            KwPerfClock.End(KwPerfClock.Cloth, began);
            state = Finished;
        }

        private void Place()
        {
            for (int k = 0; k < points.Length; k++)
                placed[k] = now.At(points[k]);
            bend?.Bend(points, placed, at);
            clear?.Keep(placed);
            weld.Spread(placed, Vertices);
            weld.Spread(weld.Normals(placed, now.Normal), Normals);
            Box = Round(placed);
            for (int i = 0; i < edge.Length; i++)
                Edge[i] = now.At(edge[i]);
            bend?.Bend(edge, Edge, at);
            clear?.Keep(Edge);
        }

        private static Bounds Round(Vector3[] points)
        {
            Vector3 lo = Vector3.positiveInfinity, hi = Vector3.negativeInfinity;
            foreach (Vector3 p in points)
                (lo, hi) = (Vector3.Min(lo, p), Vector3.Max(hi, p));
            return points.Length > 0 ? new Bounds((lo + hi) / 2f, hi - lo) : new Bounds();
        }
    }

    /// <summary>
    /// The one thread every sail's cloth is worked out on (<see cref="KwClothStep"/>), asleep while none is asked for. Its
    /// own thread rather than the thread pool's (<see cref="KwOffMain"/>), which makes a little garbage for each piece of
    /// work: these come some hundreds a second with a fleet in sight. The main thread alone puts work in and this thread
    /// alone takes it out, through a ring neither ever waits on: with a lock the main thread could stand still while this one,
    /// of a lower priority, was put aside holding it.
    /// </summary>
    public static class KwClothThread
    {
        private const int Room = 512;
        private static readonly KwClothStep?[] ring = new KwClothStep?[Room];
        private static readonly AutoResetEvent wake = new AutoResetEvent(false);
        private static int put, taken;
        private static Thread? thread;

        /// <summary>A cloth handed over, from the main thread; worked out here at once in the unlikely case that there is no room.</summary>
        public static void Work(KwClothStep step)
        {
            if (put - Volatile.Read(ref taken) >= Room)
            {
                step.Run();
                return;
            }
            ring[put % Room] = step;
            Volatile.Write(ref put, put + 1);
            if (thread == null)
            {
                thread = new Thread(Loop) { IsBackground = true, Name = "Broadside sails", Priority = System.Threading.ThreadPriority.BelowNormal };
                thread.Start();
            }
            wake.Set();
        }

        private static void Loop()
        {
            while (true)
            {
                while (taken != Volatile.Read(ref put))
                {
                    KwClothStep step = ring[taken % Room]!;
                    ring[taken % Room] = null;
                    Volatile.Write(ref taken, taken + 1);
                    step.Run();
                }
                wake.WaitOne();
            }
        }
    }
}
