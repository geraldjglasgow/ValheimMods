using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.TurfHouses
{
    /// <summary>
    /// The openings in a turf wall, on its frame and as deep as it, held open by heavy timber. The doorway is the bare frame of a
    /// gap 2 m wide: thinner than the posts of the game's wood door and of ours, which so stand in it. The window leaves a
    /// metre square for a 1 m window or none.
    /// </summary>
    public static class TurfOpenings
    {
        private static readonly Timber timber = Timber.Of(Tier.Wood);

        // How far the timbers stand out of the wall's nominal face, past the fringes beside them.
        private const float Out = 0.625f;

        /// <summary>The doorway: posts outside and in, boards between them, and over its 2 m the lintels with turf on them, which sink into whatever is built on it.</summary>
        public static void Doorway(Shape s)
        {
            const float post = 0.2f, deep = 0.28f, lintel = 0.2f, high = 1f;
            foreach (float z in new[] { 1f, -1f })
            {
                foreach (float x in new[] { 1f, -1f })
                    Joinery.Framed(s, timber, Frame.Identity, Frame.At(x * (high - Joinery.Short - post * 0.5f), 0.005f, z * (Out - deep * 0.5f)), new Vector3(post, 2.01f, deep), 1);
                Joinery.Framed(s, timber, Frame.Identity, Frame.At(0f, high + 0.004f + lintel * 0.5f, z * (Out + 0.03f - deep * 0.5f)), new Vector3(2f - Joinery.Short * 4f, lintel, deep + 0.03f), 0);
            }
            const float gap = Out - deep + 0.02f;
            foreach (float x in new[] { 1f, -1f })
            {
                foreach (float z in new[] { 0.5f, -0.5f })
                    s.Box(Frame.At(x * (0.95f + s.Vary(-0.006f, 0.006f)), 0.003f, z * gap), new Vector3(0.07f, 2.002f, gap), timber.Board);
                s.Collider(Frame.At(x * (high - post * 0.5f), 0f, 0f), new Vector3(post, 2f, 1f));
            }
            foreach (float z in new[] { 0.5f, -0.5f })
                s.Box(Frame.At(0f, high + 0.05f + s.Vary(-0.006f, 0.006f), z * gap), new Vector3(1.98f, 0.07f, gap), timber.Board, 0);
            s.Collider(Frame.At(0f, high + lintel * 0.5f, 0f), new Vector3(2f, lintel, 1f));
            Sodden(s, high + lintel + 0.08f);
            TurfWalls.Snaps(s, high);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top $hud_snappoint_center", x, high, 0f);
                s.Snap("bottom $hud_snappoint_center", x, -high, 0f);
            }
        }

        // Turf over the lintels: a strip on either side and the grown top between them.
        private static void Sodden(Shape s, float top)
        {
            Vector2 left = new Vector2(-1f, 0f), right = new Vector2(1f, 0f);
            foreach (SodFace side in TurfBody.Sides(s, top))
                side.Strip(left, right, true, true);
            TurfBody.Top(s, top, left, right);
            foreach (float way in new[] { -1f, 1f })
                TurfBody.Outline(TurfBody.Piece(s, top), way * 0.997f, way, -0.16f, 0f);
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
                    side.Strip(new Vector2(-1f, top), new Vector2(1f, top), true, true);
                    continue;
                }
                foreach (float way in new[] { -1f, 1f })
                    side.Within(new Saw(way * hole, 0f, new Vector3(-way, 0f, 0f))).Lay(row, course);
                side.Strip(new Vector2(-1f, top), new Vector2(-hole, top), true, false);
                side.Strip(new Vector2(hole, top), new Vector2(1f, top), false, true);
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