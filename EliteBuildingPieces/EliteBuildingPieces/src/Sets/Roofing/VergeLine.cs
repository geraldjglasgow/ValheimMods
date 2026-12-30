using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>
    /// The line a gable's board follows, in the upright plane of the roof's end: up the slope from its foot, and on past the ridge
    /// as a stem that rises, narrows and rolls up in a spiral, as the stems of the old ships. Metres along it from the point
    /// where the slope's snap line ends at the ridge; negative below that.
    /// </summary>
    public sealed class VergeLine
    {
        // The stem: straight so far past the ridge, then bent up to this steepness, then rolled up over so many degrees.
        private const float Crossing = 0.26f, Bend = 0.5f, Steep = 76f, Roll = 580f, First = 0.215f, Last = 0.032f;
        private const int Turns = 16;

        private readonly RoofPitch pitch;
        private readonly Vector2 ridge;
        private readonly float side, low, high, half;

        /// <summary>
        /// Along the slope that rises to the ridge from the left (side 1) or the right (-1). The board reaches from so far below the
        /// snap line to so far above it, and is this thick by half.
        /// </summary>
        public VergeLine(RoofPitch pitch, Vector2 ridge, float side, float low, float high, float half)
        {
            (this.pitch, this.ridge, this.side, this.low, this.high, this.half) = (pitch, ridge, side, low, high, half);
        }

        /// <summary>A cut square across the board, this much wider on either edge and thicker by half than it is at the ridge.</summary>
        public PlankRib Square(float along, float wider = 0f, float thicker = 0f) =>
            new PlankRib(At(along, low - wider), At(along, high + wider), half + thicker, along);

        /// <summary>A cut straight down, so far from the ridge on the level: where two boards meet.</summary>
        public PlankRib Plumb(float level)
        {
            float Along(float lift) => level / pitch.Over + lift * pitch.Up / pitch.Over;
            return new PlankRib(At(Along(low), low), At(Along(high), high), half, Along((low + high) * 0.5f));
        }

        /// <summary>The cuts of the stem, from the ridge to the heart of its spiral.</summary>
        public List<PlankRib> Stem()
        {
            float wide = high - low, along = Crossing, turn = pitch.Degrees;
            float lift = (low + high) * 0.5f;
            Vector2 at = new Vector2(pitch.Over * Crossing - pitch.Up * lift, pitch.Up * Crossing + pitch.Over * lift);
            List<PlankRib> ribs = new List<PlankRib> { Square(Crossing) };
            void Go(float length, float bend, float width, float thick)
            {
                turn += bend * 0.5f;
                at += Way(turn) * length;
                (turn, along) = (turn + bend * 0.5f, along + length);
                Vector2 across = new Vector2(-Way(turn).y, Way(turn).x) * (width * 0.5f);
                ribs.Add(new PlankRib(Place(at - across), Place(at + across), thick, along));
            }
            for (int i = 1; i <= 4; i++)
                Go(Bend / 4f, (Steep - pitch.Degrees) / 4f, Mathf.Lerp(wide, 0.22f, Smooth(i / 4f)), Mathf.Lerp(half, half * 0.8f, i / 4f));
            for (int i = 1; i <= Turns; i++)
            {
                float share = (float)i / Turns, radius = Mathf.Lerp(First, Last, Mathf.Sqrt(share));
                Go(radius * Roll / Turns * Mathf.Deg2Rad, -Roll / Turns, Mathf.Lerp(0.21f, 0.05f, share), half * Mathf.Lerp(0.8f, 0.62f, share));
            }
            return ribs;
        }

        private static float Smooth(float t) => t * t * (3f - 2f * t);

        private static Vector2 Way(float degrees) => new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

        private Vector2 At(float along, float lift) => Place(new Vector2(pitch.Over * along - pitch.Up * lift, pitch.Up * along + pitch.Over * lift));

        // Given as if the board rose from the left to the origin.
        private Vector2 Place(Vector2 at) => new Vector2(at.x * side, at.y) + ridge;
    }
}
