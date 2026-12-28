using UnityEngine;

namespace Broadside
{
    /// <summary>What a ship's oars are called to do, as its owner decides and every peer reads it (<see cref="KwOarCrew"/>).</summary>
    public enum KwOarCall
    {
        Rest, Ahead, Astern,
    }

    /// <summary>
    /// One stroke of an oar, plain numbers, by its phase (0 to 1, from the network clock, so every oar and every screen
    /// keeps time): the blade goes in toward the bow, is drawn aft through the water, comes out and swings forward again
    /// over it, while the rower, facing aft, leans out over his feet and lies back on the pull. Astern it runs backwards.
    /// </summary>
    public static class KwOarStroke
    {
        /// <summary>Strokes a second; the share of a stroke the blade is in the water.</summary>
        public const float Rate = 0.42f, Drive = 0.45f;

        /// <summary>Degrees the oar swings each way; it is lifted between strokes; it is held up at rest.</summary>
        public const float Sweep = 27f, Lift = 13f, Rest = 17f;

        private const float LeanOut = 24f, LeanBack = -10f;

        public static float Phase(double seconds, bool astern)
        {
            float phase = (float)(seconds * Rate % 1.0);
            return astern ? 1f - phase : phase;
        }

        /// <summary>The oar's swing toward the bow and its lift out of the water (degrees), and the rower's lean toward the stern.</summary>
        public static (float Sweep, float Lift, float Lean) At(float phase)
        {
            bool drive = phase < Drive;
            float part = drive ? phase / Drive : (phase - Drive) / (1f - Drive), eased = Mathf.SmoothStep(0f, 1f, part);
            float back = drive ? eased : 1f - eased;
            return (Mathf.Lerp(Sweep, -Sweep, back), drive ? 0f : Lift * Mathf.Sin(Mathf.PI * Mathf.Clamp01(part)), Mathf.Lerp(LeanOut, LeanBack, back));
        }
    }

    /// <summary>
    /// What manned oars add to a ship's rowing, plain numbers, as speed gained a second (the game's own oars push so,
    /// whatever a ship weighs: 0.2): each oar <see cref="Each"/> on a 20 t ship, more on a lighter one and less on a heavier
    /// (by the square root of its weight), all of them together at most <see cref="Most"/>. With the ship's own oars that is
    /// 1.9 times its rowing speed at the very most, 7.0 to 7.6 m/s for the ready-made ships, under the 8.4 to 10.5 the same
    /// ships make under sail with a fair wind.
    /// </summary>
    public static class KwOarPower
    {
        public const float Each = 0.06f, Most = 0.5f, Weight = 20000f;

        /// <summary>The turning push at the stern a hard-over helm gets for each part of push ahead.</summary>
        public const float Turn = 0.6f;

        /// <summary>Sails driving the ship ahead less than this (speed gained a second) leave it becalmed: the crew rows.</summary>
        public const float Becalmed = 0.25f, Windy = 0.4f;

        /// <summary>Stamina a rower spends a second; the share of it back before a spent one takes up his oar again.</summary>
        public const float Stamina = 3f, Rested = 0.4f;

        public static float Push(int oars, float mass) =>
            Mathf.Min(Most, oars * Each * Mathf.Clamp(Mathf.Sqrt(Weight / Mathf.Max(mass, 1f)), 0.25f, 2f));

        /// <summary>
        /// What the oars are called to do: with the helm's own rowing, ahead or astern; under sail only while becalmed
        /// (<paramref name="sail"/>, how hard the sails drive ahead now; a wind that has filled them must drop well off again).
        /// </summary>
        public static KwOarCall Call(Ship.Speed set, float sail, KwOarCall was)
        {
            if (set == Ship.Speed.Slow)
                return KwOarCall.Ahead;
            if (set == Ship.Speed.Back)
                return KwOarCall.Astern;
            if (set == Ship.Speed.Stop)
                return KwOarCall.Rest;
            return sail < (was == KwOarCall.Ahead ? Windy : Becalmed) ? KwOarCall.Ahead : KwOarCall.Rest;
        }
    }
}
