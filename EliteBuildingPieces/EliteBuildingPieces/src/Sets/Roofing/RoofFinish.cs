using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>
    /// What finishes a roof, in any slope and covering: the tip over the last 2 x 2 m of a pyramid, the crest over two slopes
    /// that meet without a ridge (houses 4 and 8 m wide), and the eave that carries the lowest slope out past the wall, with its corner.
    /// Each goes on from the snap points, rows and heights of the pieces beside it.
    /// </summary>
    public static class RoofFinish
    {
        /// <summary>How far an eave's boards reach out over the wall, on the level.</summary>
        public const float Reach = 0.5f;

        // Hang: how far a hip's cap hangs past the covering. Step: how much higher it lies than the one it laps over.
        private const float Long = 0.5f, Hang = 0.09f, Step = 0.012f;

        /// <summary>As the ridge, its feet on all four sides of the tile; what is above the snap points is one cap high.</summary>
        public static void Tip(Shape s, RoofPitch pitch, RoofCover cover)
        {
            float top = pitch.Rise * 0.5f, lap = cover.Lap(pitch.Length);
            Frame front = RoofShapes.Front(pitch, 0.5f, top * 0.5f);
            Vector3 foot = new Vector3(1f, 0f, 1f), point = new Vector3(0f, top, 0f), fall = new Vector3(pitch.Over, -pitch.Up, pitch.Over);
            for (int i = 0; i < 4; i++)
            {
                int turn = i;
                Vector3 Way(Vector3 v) => Quarter(v, turn);
                RoofPlane side = new RoofPlane(s, RoofShapes.Each(front, Way), pitch.Length * 0.5f, Vector3.zero, Way(new Vector3(1f, 0f, -1f)))
                {
                    Peak = true, LeftSide = false, RightSide = false, Reach = 1f + lap * pitch.Over, Back = 1f + lap * pitch.Over, Hair = RoofShapes.Hair,
                };
                cover.Lay(side.Cut(Vector3.zero, Way(new Vector3(-1f, 0f, -1f))), pitch.Length);
                foreach (float share in new[] { 0.25f, 0.75f })
                    s.Collider(side.At.Move(0f, side.Length * (share - 0.5f), RoofShapes.Out), new Vector3(2f * (1f - share), side.Length * 0.5f, RoofShapes.Solid));
                Hip(s, cover, Way(foot), point, Way(front.Z));
                // It lies over the cap of the corner below, and two neighbours have a face in the plane of the side between them.
                Vector3 higher = new Vector3(0f, Step + i % 2 * 0.004f, 0f);
                cover.Cap(new RoofSpine(s, Way(foot + fall * (lap + Hang)) + higher, point + higher, Way(front.Z), false) { Hair = RoofShapes.Hair, Wide = 1.055f });
                s.Snap("bottom", Way(foot).x, 0f, Way(foot).z);
            }
            RoofSpine hip = new RoofSpine(s, foot, point, front.Z, false);
            cover.Knob(s, point, hip.Height(0f, 0.25f), 0.26f);
            s.Snap("top", 0f, top, 0f);
        }

        /// <summary>The last rows of two slopes and the cap over them, 1 m along the line where their heads meet.</summary>
        public static void Crest(Shape s, RoofPitch pitch, RoofCover cover)
        {
            float lap = cover.Lap(pitch.Length);
            Frame front = RoofShapes.Front(pitch, 0f, 0f);
            foreach (float way in new[] { 1f, -1f })
            {
                Frame at = way > 0f ? front : RoofShapes.Turned(front);
                cover.Lay(new RoofPlane(s, at, 0f, Vector3.zero, new Vector3(0f, 0f, -way)) { Peak = true, Half = Long, Hair = RoofShapes.Hair }, pitch.Length);
                s.Collider(at.Move(0f, lap * -0.5f, RoofShapes.Out + 0.1f), new Vector3(1f, lap, RoofShapes.Solid));
            }
            // What lies between the two slopes' heads ends a little inside theirs, each part in a plane of its own. A board on edge joins the beam and the cap.
            Vector3 end = new Vector3(Long, 0f, 0f), inner = new Vector3(Long - RoofShapes.Hair * 3f, 0f, 0f);
            RoofSpine cap = new RoofSpine(s, end * -1f, end, front.Z, false) { Hair = RoofShapes.Hair };
            // The slopes' rafters cross under it: the beam takes them in.
            cover.Beam(new RoofSpine(s, inner * -1f, inner, front.Z, false) { Least = new Vector2(cover.Rafter * pitch.Up + 0.01f, cover.Rafter / pitch.Over + 0.01f) });
            cover.Cap(cap);
            float low = cap.Height(0f, RoofDeck.Bottom) - 0.1f, high = cap.Height(0f, 0.09f);
            cover.Web(s, Frame.At(0f, (low + high) * 0.5f, 0f), new Vector3((inner.x - 0.012f) * 2f, high - low, 0.07f));
            s.Collider(Frame.At(0f, -0.05f, 0f), new Vector3(1f, 0.4f, 0.36f));
            s.Snap("edge", Long, 0f, 0f);
            s.Snap("edge", -Long, 0f, 0f);
        }

        /// <summary>1 m of eave: its line lies on the slope's foot, over the wall, and it falls on from there.</summary>
        public static void Eave(Shape s, RoofPitch pitch, RoofCover cover)
        {
            RoofPlane side = Strip(s, pitch, RoofShapes.Front(pitch, Reach * 0.5f, pitch.Rise * Reach * -0.25f));
            cover.Hang(side, pitch.Length);
            s.Collider(side.At.Move(0f, 0f, RoofShapes.Out), new Vector3(1f, side.Length, RoofShapes.Solid));
            s.Snap("edge", Long, 0f, 0f);
            s.Snap("edge", -Long, 0f, 0f);
        }

        /// <summary>Round a corner of the house: the foot of the hip is its pivot, and it lies 1 m along the wall on either side.</summary>
        public static void EaveCorner(Shape s, RoofPitch pitch, RoofCover cover)
        {
            Frame front = RoofShapes.Front(pitch, Reach * 0.5f, pitch.Rise * Reach * -0.25f).Move(-Long, 0f, 0f), right = RoofShapes.Swapped(front);
            Vector3 fall = new Vector3(pitch.Over, -pitch.Up, pitch.Over);
            float end = Reach / pitch.Over;
            foreach (Frame at in new[] { front, right })
            {
                Vector3 off = at.X.x > 0.5f ? new Vector3(1f, 0f, -1f) : new Vector3(-1f, 0f, 1f);
                RoofPlane side = Strip(s, pitch, at).Cut(Vector3.zero, off), beyond = Strip(s, pitch, at.Move(1f, 0f, 0f)).Cut(Vector3.zero, off);
                (side.RightSide, side.Reach) = (false, Long + Reach + RoofCover.Drip * pitch.Over);
                cover.Hang(side, pitch.Length);
                cover.Deck(beyond);
                s.Collider(side.At.Move(Reach * 0.25f, 0f, RoofShapes.Out), new Vector3(1f + Reach * 0.5f, side.Length, RoofShapes.Solid));
            }
            // Its cap ends under the low end of the one on the corner above.
            Hip(s, cover, fall * end, Vector3.zero, front.Z);
            Vector3 lower = new Vector3(0f, -Step, 0f);
            cover.Cap(new RoofSpine(s, fall * (end + RoofCover.Drip + Hang) + lower, fall * (cover.Lap(pitch.Length) + Hang - 0.2f) + lower, front.Z, false) { Hair = RoofShapes.Hair, Wide = 0.955f });
            s.Snap("bottom $hud_snappoint_center", 0f, 0f, 0f);
            s.Snap("edge", -1f, 0f, 0f);
            s.Snap("edge", 0f, 0f, -1f);
        }

        private static RoofPlane Strip(Shape s, RoofPitch pitch, Frame at)
        {
            float length = Reach / pitch.Over;
            return new RoofPlane(s, at, length) { Half = Long, Hair = RoofShapes.Hair, Sunk = RoofShapes.Hair * 2f, Purlin = length * -0.5f + 0.14f };
        }

        // The beam under a hip.
        private static void Hip(Shape s, RoofCover cover, Vector3 foot, Vector3 head, Vector3 normal)
        {
            RoofSpine under = new RoofSpine(s, foot, head, normal, false);
            cover.Beam(under);
            s.Collider(under.Place(under.Length * 0.5f), new Vector3(0.3f, under.Length, 0.3f));
        }

        // Turned a quarter at a time: the front (+z) goes to +x.
        private static Vector3 Quarter(Vector3 v, int times)
        {
            for (int i = 0; i < times; i++)
                v = new Vector3(v.z, v.y, -v.x);
            return v;
        }
    }
}
