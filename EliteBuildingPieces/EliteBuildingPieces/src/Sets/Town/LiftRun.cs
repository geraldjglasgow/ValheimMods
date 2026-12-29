using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// One run of a lift as it stands in the ZDO: from which height to which, when it set off and which way it was sent. The
    /// height at any moment follows from that and the world's clock alone, so every player, a server that owns the
    /// place and one who comes by later all find the platform in the same spot. It gathers speed and slows down gently
    /// enough that nobody loses their footing.
    /// </summary>
    public readonly struct LiftRun
    {
        private const string WayKey = "ebp_lift_way", StartKey = "ebp_lift_start", UpKey = "ebp_lift_up";
        private const float Speed = 1.5f, Pull = 1.2f;

        public LiftRun(float from, float to, double start, bool up)
        {
            (From, To, Start, Up) = (from, to, start, up);
        }

        /// <summary>Heights above the lift's own floor.</summary>
        public float From { get; }
        public float To { get; }

        /// <summary>The world's clock when it sets off, in seconds.</summary>
        public double Start { get; }

        /// <summary>Which stop it was sent to.</summary>
        public bool Up { get; }

        /// <summary>It was sent down and holds still half way, because something is underneath.</summary>
        public bool Waits => !Up && To > 0f;

        /// <summary>When it arrives.</summary>
        public double End => Start + Lasts(Mathf.Abs(To - From));

        private static float Lasts(float way) => way < Speed * Speed / Pull ? 2f * Mathf.Sqrt(way / Pull) : way / Speed + Speed / Pull;

        public float At(double now)
        {
            float way = Mathf.Abs(To - From), all = Lasts(way), t = Mathf.Clamp((float)(now - Start), 0f, all), left = all - t;
            float ramp = Mathf.Min(Speed / Pull, all * 0.5f), done;
            if (t < ramp)
                done = 0.5f * Pull * t * t;
            else if (left < ramp)
                done = way - 0.5f * Pull * left * left;
            else
                done = 0.5f * Pull * ramp * ramp + Speed * (t - ramp);
            return From + (To - From) * (way > 0f ? Mathf.Clamp01(done / way) : 1f);
        }

        public bool Same(LiftRun other) => From == other.From && To == other.To && Start == other.Start && Up == other.Up;

        /// <summary>The run a lift's ZDO holds; a new one rests below.</summary>
        public static LiftRun Read(ZDO zdo)
        {
            Vector3 way = zdo.GetVec3(WayKey, Vector3.zero);
            return new LiftRun(way.x, way.y, zdo.GetLong(StartKey) / 1000.0, zdo.GetInt(UpKey) != 0);
        }

        /// <summary>On the ZDO's owner.</summary>
        public void Write(ZDO zdo)
        {
            zdo.Set(WayKey, new Vector3(From, To, 0f));
            zdo.Set(StartKey, (long)(Start * 1000.0));
            zdo.Set(UpKey, Up ? 1 : 0);
        }
    }
}
