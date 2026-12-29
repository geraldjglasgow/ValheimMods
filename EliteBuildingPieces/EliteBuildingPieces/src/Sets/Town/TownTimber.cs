using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.LogHouse;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// The carpentry the balconies and the lifts share, each wood worked its own way: a deck of boards (core wood: split
    /// logs, Timberwood: pegged planks) and a breast rail (slats, turned balusters, crosses, round poles or closed staves).
    /// Both are laid along a frame's x, so one piece can carry a rail on several sides.
    /// </summary>
    public static class TownTimber
    {
        /// <summary>The top of the game's wooden floors above their snap points, and how thick the boards are.</summary>
        public const float Top = 0.081f, Thick = 0.1f;

        /// <summary>The top of a rail above the deck's snap points.</summary>
        public const float RailTop = 1.06f;

        private const float Low = 0.26f, Bar = 0.1f;

        /// <summary>
        /// Boards side by side along the frame's x, from x to x, the first one's edge at z near and the last one's at far;
        /// their top at the frame's <see cref="Top"/>.
        /// </summary>
        public static void Deck(Shape s, Timber t, Frame at, float left, float right, float near, float far)
        {
            int count = Mathf.RoundToInt((far - near) * 2f);
            float wide = (far - near) / count;
            for (int i = 0; i < count; i++)
                Plank(s, t, at.Move(0f, 0f, near + wide * (i + 0.5f)), left, right, wide);
        }

        private static void Plank(Shape s, Timber t, Frame at, float left, float right, float wide)
        {
            if (t.Round)
            {
                SplitLogs.Lay(s, at.Move(0f, Top, 0f), left, right, wide, 0.2f + s.Vary(-0.015f, 0.015f));
                return;
            }
            float middle = (left + right) * 0.5f, lift = s.Vary(-0.007f, 0f);
            // Lying down: the board's own y along the frame's x.
            Joinery.Board(s, at, Frame.At(middle, Top - Thick * 0.5f + lift, 0f).TurnZ(-90f), new Vector3(Thick, right - left, wide), t.Board);
            if (t.Tier != Tier.Timberwood)
                return;
            foreach (float x in new[] { left + 0.45f, right - 0.45f })
                s.Box(at.Move(x + s.Vary(-0.03f, 0.03f), Top + lift, s.Vary(-0.05f, 0.05f)).TurnY(s.Vary(20f, 70f)), new Vector3(0.055f, 0.026f, 0.055f), Swatches.DarkTrim, 1);
        }

        /// <summary>A post of the rail, standing on the deck; the frame's origin is its foot on the snap points' height.</summary>
        public static void Post(Shape s, Timber t, Frame at, float bottom, float top, float wide = 0.16f)
        {
            if (t.Tier == Tier.Timberwood)
                s.Borrow("stave_pole_2m", "New/default", at.Move(0f, bottom, 0f), new Vector3(wide * 1.2f / 0.705f, (top - bottom) / 2.03f, wide * 1.2f / 0.705f));
            else if (t.Round)
                s.Log(at.Point(new Vector3(0f, bottom, 0f)), at.Point(new Vector3(0f, top, 0f)), wide * 0.58f, wide * 0.54f, t.Frame, 8);
            else
                s.Box(at.Move(0f, (bottom + top) * 0.5f, 0f), new Vector3(wide, top - bottom, wide), t.Frame, 1, 0.02f);
        }

        /// <summary>A breast rail along the frame's x: its hand rail, its lower rail and what fills it, between the posts given.</summary>
        public static void Rail(Shape s, Timber t, Frame at, float left, float right, float[] posts)
        {
            Bars(s, t, at, left, right, RailTop - 0.055f, 0.19f, 0.11f);
            if (t.Tier == Tier.Timberwood)
            {
                Staves(s, at, left, right);
                return;
            }
            Bars(s, t, at, left, right, Low, Bar, Bar * 0.9f);
            float from = left;
            foreach (float post in posts)
            {
                Fill(s, t, at, from, post);
                from = post;
            }
            Fill(s, t, at, from, right);
        }

        private static void Bars(Shape s, Timber t, Frame at, float left, float right, float y, float deep, float high)
        {
            if (t.Round)
                s.Log(at.Point(new Vector3(left, y, 0f)), at.Point(new Vector3(right, y, 0f)), (deep + high) * 0.27f, (deep + high) * 0.27f, t.Frame, 7);
            else
                s.Box(at.Move((left + right) * 0.5f, y, 0f), new Vector3(right - left, high, deep), t.Frame, 0, 0.018f);
        }

        // Broad staves edge to edge behind the hand rail, as the stave wall's.
        private static void Staves(Shape s, Frame at, float left, float right)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt((right - left) / 0.34f));
            float wide = (right - left) / count;
            for (int i = 0; i < count; i++)
                s.Box(at.Move(left + wide * (i + 0.5f), 0.53f, s.Vary(-0.006f, 0.006f)), new Vector3(wide, 0.94f, 0.09f), Swatches.TimberBoard, 1, 0.014f);
        }

        // Between two posts (or a post and the piece's end).
        private static void Fill(Shape s, Timber t, Frame at, float left, float right)
        {
            if (right - left < 0.2f)
                return;
            if (t.Tier == Tier.Yggdrasil || t.Tier == Tier.Darkwood)
            {
                Cross(s, t, at, left, right);
                return;
            }
            int count = Mathf.Max(1, Mathf.RoundToInt((right - left) / 0.25f));
            for (int i = 0; i < count; i++)
                Upright(s, t, at.Move(left + (right - left) * (i + 0.5f) / count, 0f, 0f));
        }

        private static void Upright(Shape s, Timber t, Frame at)
        {
            const float high = RailTop - 0.09f - Low;
            if (t.Round)
                s.Log(at.Point(new Vector3(0f, Low, 0f)), at.Point(new Vector3(0f, Low + high, 0f)), 0.042f, 0.036f, t.Frame, 6);
            else if (t.Tier == Tier.Finewood)
                s.Lathe(at.Move(0f, Low, 0f), new[] { new Vector2(0.03f, 0f), new Vector2(0.03f, 0.13f), new Vector2(0.056f, 0.27f), new Vector2(0.026f, 0.5f), new Vector2(0.034f, high) }, t.Board, 7);
            else
                s.Box(at.Move(s.Vary(-0.008f, 0.008f), Low + high * 0.5f, 0f), new Vector3(t.Tier == Tier.Ashwood ? 0.15f : 0.12f, high, 0.045f), t.Board, 1);
        }

        // Two braces halved into each other, a stud of the wood's metal where they meet.
        private static void Cross(Shape s, Timber t, Frame at, float left, float right)
        {
            // Short of the piece's end: the next piece's cross starts there.
            float bottom = Low + 0.02f, top = RailTop - 0.12f, middle = (left + right) * 0.5f, half = (right - left) * 0.5f - 0.04f;
            foreach (float way in new[] { 1f, -1f })
            {
                Vector3 a = at.Point(new Vector3(middle - way * half, bottom, way * 0.006f)), b = at.Point(new Vector3(middle + way * half, top, way * 0.006f));
                s.Beam(a, b, 0.09f, 0.06f, t.Frame, 0f, at.Z);
            }
            s.Box(at.Move(middle, (bottom + top) * 0.5f, 0f).TurnZ(45f), new Vector3(0.13f, 0.13f, 0.09f), t.Iron, 1, 0.012f);
        }
    }
}
