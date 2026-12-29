using EliteCreaturesPack.Outlaws.Data;
using UnityEngine;

namespace EliteCreaturesPack.Outlaws
{
    /// <summary>
    /// One thing an outlaw does in a fight, as an attack of the game's: what it is copied from, its clip, when it lands and
    /// the shape it hits in. The shapes were fitted to where the weapon really goes, and the warnings to the game's own
    /// creatures (features/outlaws.md, "How they fight").
    /// </summary>
    public sealed class OutlawStrike
    {
        /// <summary>The clip, and the end of the attack item's name.</summary>
        public string Clip = "";

        /// <summary>The game creature and its attack item this one is a copy of (its sounds and hit effects with it).</summary>
        public string Donor = "", DonorItem = "";

        /// <summary>In the clip's own seconds: where the blow itself starts, and where it lands.</summary>
        public float From, When;

        /// <summary>Seconds from the start of the attack until it lands: the wind-up is played slower to fill them.</summary>
        public float Warn;
        public float Range, Angle, Height, Ray;
        public bool Upright;

        /// <summary>The AI starts it when the target's near side is between these, and not again for <see cref="Every"/> seconds.</summary>
        public float Stand, StandMin, Every;

        /// <summary>Taken before the others whenever it can be.</summary>
        public bool First;
        public float Blunt, Slash, Pierce, Force;

        /// <summary>Metres he springs back between <see cref="HopFrom"/> and <see cref="HopTo"/> of the clip.</summary>
        public float Hop;
        public const float HopFrom = 0.2f, HopTo = 0.5f;

        /// <summary>It wakes the others (the horn, the Chief's bellow) and makes this sound.</summary>
        public bool Calls;
        public string Sound = "";

        /// <summary>The clip's speed until the blow starts; from there on it runs at its own.</summary>
        private float WindUp => From / Mathf.Max(0.01f, Warn - (When - From));

        /// <summary>The clip's time this long after the attack began.</summary>
        public float ClipTime(float since)
        {
            float wound = Warn - (When - From);
            return since < wound ? since * WindUp : From + since - wound;
        }

        public float Length(OutlawMove move) => Warn + move.Length - When;
    }
}
