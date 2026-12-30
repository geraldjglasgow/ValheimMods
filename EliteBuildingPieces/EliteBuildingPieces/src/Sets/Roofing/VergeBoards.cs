using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>
    /// The boards on a roof's open end, on the pivots and snap points of the gable walls under it. They stand on the very edge of
    /// the tiles, half outside and half in the covering, so one piece serves both ends of a roof. They lap like the shingles: the
    /// foot of each is longer and thicker than the head of the one below, which it takes in; the lowest covers the end of the row or
    /// the eave that hangs over the wall. Those over the ridge are thicker still and may lie on a ridge as on two slopes that meet.
    /// </summary>
    public static class VergeBoards
    {
        private const float Low = -0.06f, High = 0.035f, Head = 0.05f, Thicker = 0.0175f, Wider = 0.015f;
        private const float TopLow = -0.095f, TopHigh = 0.07f, TopHalf = 0.08f, Over = 0.0135f;

        /// <summary>Up one slope, from the left.</summary>
        public static void Board(Shape s, RoofPitch pitch, RoofCover cover)
        {
            VergeLine line = new VergeLine(pitch, new Vector2(1f, pitch.Rise), 1f, Low, cover.Highest + High, Head);
            float foot = -pitch.Length - Tail(pitch);
            Lay(s, cover, 0f, false, line.Square(foot, Wider, Thicker), line.Plumb(0f));
            Collide(s, pitch, new Vector2(1f, pitch.Rise), 1f, foot, 0f, cover.Highest);
            s.Snap("top", 1f, pitch.Rise, 0f);
            s.Snap("bottom", -1f, 0f, 0f);
        }

        /// <summary>A pair over the ridge that meets in its middle.</summary>
        public static void Peak(Shape s, RoofPitch pitch, RoofCover cover)
        {
            foreach (float side in new[] { 1f, -1f })
            {
                VergeLine line = new VergeLine(pitch, new Vector2(0f, pitch.Rise * 0.5f), side, TopLow, cover.Highest + TopHigh, TopHalf);
                Lay(s, cover, 0f, false, line.Square(pitch.Length * -0.5f - Tail(pitch)), line.Plumb(0f));
            }
            Ends(s, pitch, cover);
        }

        /// <summary>A carved pair that crosses over the ridge, one before the other.</summary>
        public static void Crossed(Shape s, RoofPitch pitch, RoofCover cover)
        {
            foreach (float side in new[] { 1f, -1f })
            {
                VergeLine line = new VergeLine(pitch, new Vector2(0f, pitch.Rise * 0.5f), side, TopLow, cover.Highest + TopHigh, TopHalf + 0.0015f);
                Lay(s, cover, -side * Over, true, new[] { line.Square(pitch.Length * -0.5f - Tail(pitch)) }.Concat(line.Stem()).ToArray());
            }
            Ends(s, pitch, cover);
            float crossing = pitch.Rise * 0.5f + (cover.Highest + TopHigh) / pitch.Over;
            s.Snap("top $hud_snappoint_center", 0f, crossing, 0f);
            foreach (float x in new[] { -0.45f, 0.45f })
                s.Collider(Frame.At(x, crossing + 0.25f, 0f), new Vector3(0.5f, 0.6f, 0.12f), true);
        }

        // How far a board reaches down past the foot of its slope: over the end of an eave and what drips from it.
        private static float Tail(RoofPitch pitch) => RoofFinish.Reach / pitch.Over + RoofCover.Drip + 0.062f;

        private static void Lay(Shape s, RoofCover cover, float middle, bool carved, params PlankRib[] ribs)
        {
            if (cover.Stone == null)
            {
                new Plank(s, cover.Verge, middle, carved).Lay(ribs, true, carved);
                return;
            }
            // The stem is carved of one stone, smooth in any kind.
            new VergeStones(s, cover.Stone, middle).Lay(ribs[0], ribs[1]);
            if (carved)
                new Plank(s, cover.Stone.Face, middle, true).Lay(ribs.Skip(1).ToArray(), false, true);
        }

        private static void Ends(Shape s, RoofPitch pitch, RoofCover cover)
        {
            Vector2 ridge = new Vector2(0f, pitch.Rise * 0.5f);
            foreach (float side in new[] { 1f, -1f })
            {
                Collide(s, pitch, ridge, side, pitch.Length * -0.5f - Tail(pitch), 0f, cover.Highest);
                s.Snap("bottom", -side, 0f, 0f);
            }
            s.Snap("top", 0f, pitch.Rise * 0.5f, 0f);
        }

        private static void Collide(Shape s, RoofPitch pitch, Vector2 ridge, float side, float from, float to, float tall)
        {
            Vector3 way = new Vector3(pitch.Over * side, pitch.Up, 0f), out_ = new Vector3(-pitch.Up * side, pitch.Over, 0f);
            Vector3 middle = new Vector3(ridge.x, ridge.y, 0f) + way * ((from + to) * 0.5f) + out_ * ((tall + Low) * 0.5f);
            s.Collider(new Frame(middle, way, out_, Vector3.Cross(way, out_)), new Vector3(to - from, tall - Low, 0.14f));
        }
    }
}
