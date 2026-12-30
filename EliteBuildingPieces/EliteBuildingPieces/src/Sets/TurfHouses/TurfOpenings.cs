using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.TurfHouses
{
    /// <summary>
    /// The openings in a turf wall, on its frame and as deep as it, held open by heavy timber. The doorway is the bare frame of a
    /// gap 2 m wide, in whose depth the game's wood door and ours stand. The window leaves a metre square for a 1 m window or
    /// none.
    /// </summary>
    public static class TurfOpenings
    {
        private static readonly Timber timber = Timber.Of(Tier.Wood);

        // How far the timbers stand out of the wall's nominal face, past the fringes beside them.
        private const float Out = 0.625f;

        /// <summary>
        /// The doorway: posts and a lintel outside and in, boards between them, and turf over it all. Posts and lintels reach over
        /// the walls beside it, so 1.78 m stay free, enough for the widest of our open leaves; the lintels lie over the 2 m, in
        /// whatever is built on it. The two halves are each other turned half round.
        /// </summary>
        public static void Doorway(Shape s)
        {
            const float free = 0.89f, high = 1f, lintel = 0.2f;
            foreach (float turn in new[] { 0f, 180f })
                Timbers(s, Frame.Identity.TurnY(turn), free, high, lintel);
            const float gap = 0.36f;
            foreach (float x in new[] { 1f, -1f })
            {
                foreach (float z in new[] { 0.5f, -0.5f })
                    s.Box(Frame.At(x * (0.944f + s.Vary(-0.006f, 0.006f)), 0.0175f, z * gap), new Vector3(0.07f, 2.025f, gap), timber.Board);
                s.Collider(Frame.At(x * (high + free) * 0.5f, 0f, 0f), new Vector3(high - free, 2f, 1f));
            }
            // The ceiling's boards, their joint beside that of the side ones, whose tops stand in them.
            foreach (float z in new[] { 0.5f, -0.5f })
                s.Box(Frame.At(0f, high + 0.05f + s.Vary(-0.006f, 0.006f), z * (gap + 0.01f) + 0.008f), new Vector3(1.98f, 0.07f, gap + 0.01f), timber.Board, 0);
            s.Collider(Frame.At(0f, high + lintel * 0.5f, 0f), new Vector3(2f, lintel, 1f));
            Sodden(s, high + lintel + 0.02f);
            TurfWalls.Snaps(s, high);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top $hud_snappoint_center", x, high, 0f);
                s.Snap("bottom $hud_snappoint_center", x, -high, 0f);
            }
        }

        // One side's two posts and lintel. The posts differ by a few millimetres and the lintel lies a hair askew: in two doorways
        // side by side they run into each other, and no two faces may lie in one plane.
        private static void Timbers(Shape s, Frame side, float free, float high, float lintel)
        {
            const float wide = 0.21f, deep = 0.3f, foot = -1.03f;
            float top = high + 0.035f;
            foreach (float x in new[] { 1f, -1f })
            {
                float more = x > 0f ? 0.006f : 0f;
                Joinery.Framed(s, timber, side, Frame.At(x * (free + (wide + more) * 0.5f), (top + foot) * 0.5f, Out + 0.02f + more - deep * 0.5f), new Vector3(wide + more, top - foot - more * 4f, deep), 1);
            }
            // Hewn off at 45 degrees, as askew as it lies: a roof whose eave lies on the wall's edge goes over it.
            Saw roof = new Saw(0f, high + 0.5f + lintel - 0.03f, new Vector3(0.006f, 1f, 1f));
            Joinery.Framed(s, timber, side, Frame.At(0f, high + 0.012f + lintel * 0.5f, Out + 0.04f - deep * 0.5f).TurnY(0.3f).TurnZ(0.25f), new Vector3((free + wide) * 2f + 0.06f, lintel, deep + 0.02f), 0, roof);
        }

        // Turf over the lintels: a strip on either side and the grown top between them, all of it inside whatever is built on the
        // doorway, or under the roof.
        private static void Sodden(Shape s, float top)
        {
            const float end = 0.985f;
            Vector2 left = new Vector2(-end, 0f), right = new Vector2(end, 0f);
            foreach (SodFace side in TurfBody.Sides(s, top))
                side.Strip(left, right, true, true, 0f);
            TurfBody.Top(s, top, left, right);
            foreach (float way in new[] { -1f, 1f })
                TurfBody.Crowned(TurfBody.Piece(s, top), way * (end - 0.003f), way, 0f, -0.16f);
            TurfBody.Tufts(s, top, left, right, 2);
        }

        /// <summary>The window: a wall 2 m square with a metre left open in its middle, lined with boards between two frames.</summary>
        public static void Window(Shape s)
        {
            const float foot = -1f, hole = 0.5f;
            foreach (SodFace side in TurfBody.Sides(s, foot))
                Round(s, side, hole);
            foreach (float way in new[] { -1f, 1f })
                TurfBody.End(s, foot, 2f, way);
            Vector2 left = new Vector2(-1f, 2f), right = new Vector2(1f, 2f);
            TurfBody.Top(s, foot, left, right);
            TurfBody.Underside(s, foot, SodFace.StripOut);
            TurfBody.Tufts(s, foot, left, right, 3);
            TurfBody.Ledges(s, foot + SodFace.Course);
            Frames(s);
            const float open = 0.4f;
            foreach (float way in new[] { 1f, -1f })
            {
                s.Collider(Frame.At(way * (1f + open) * 0.5f, 0f, 0f), new Vector3(1f - open, 2f, 1f));
                s.Collider(Frame.At(0f, way * (1f + open) * 0.5f, 0f), new Vector3(open * 2f, 1f - open, 1f));
                s.Snap("center", way * hole, hole, 0f);
                s.Snap("center", way * hole, -hole, 0f);
            }
            TurfWalls.Snaps(s, 1f);
        }

        // The courses round the hole: whole ones under and over it, beside it what it leaves of two.
        private static void Round(Shape s, SodFace side, float hole)
        {
            for (int course = 0; course < 4; course++)
            {
                Sod[] row = Sod.Row(s, course);
                float top = (course + 1) * SodFace.Course;
                if (course == 0 || course == 3)
                {
                    side.Lay(row, course);
                    side.Strip(new Vector2(-TurfBody.Reach, top), new Vector2(TurfBody.Reach, top), true, true);
                    continue;
                }
                foreach (float way in new[] { -1f, 1f })
                    side.Within(new Saw(way * hole, 0f, new Vector3(-way, 0f, 0f))).Lay(row, course);
                side.Strip(new Vector2(-TurfBody.Reach, top), new Vector2(-hole, top), true, false);
                side.Strip(new Vector2(hole, top), new Vector2(TurfBody.Reach, top), false, true);
            }
        }

        // A frame outside and one inside, and the boards that line the depth between them: only their faces show.
        private static void Frames(Shape s)
        {
            const float open = 0.4f, thick = 0.13f, deep = 0.15f, z = Out - deep * 0.5f, on = open + thick * 0.5f, back = open + 0.02f, inner = Out - deep + 0.01f;
            SodFace lining = TurfBody.Piece(s, 0f);
            foreach (float way in new[] { 1f, -1f })
            {
                foreach (float side in new[] { 1f, -1f })
                {
                    s.Box(Frame.At(side * on, 0f, way * z), new Vector3(thick, open * 2f + 0.01f, deep), timber.Frame);
                    Joinery.Framed(s, timber, Frame.Identity, Frame.At(0f, side * on, way * (z + 0.015f)), new Vector3((open + thick) * 2f + 0.05f, thick, deep + 0.03f), 0);
                }
                lining.Flat(timber.Board, new Vector3(-way, 0f, 0f), new Vector3(way * back, -back, -inner), new Vector3(way * back, back, -inner), new Vector3(way * back, back, inner), new Vector3(way * back, -back, inner));
                lining.Flat(timber.Board, new Vector3(0f, -way, 0f), new Vector3(-back, way * back, -inner), new Vector3(back, way * back, -inner), new Vector3(back, way * back, inner), new Vector3(-back, way * back, inner));
            }
        }
    }
}