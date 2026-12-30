using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>
    /// The four pieces of a roof, in any slope and covering, on the pivots, snap points and colliders of the game's thatch
    /// ones: the slope (high at the back, -z), the ridge along x, and the corners, whose two sides look to +z and +x and
    /// meet on the line from the back left to the front right: a valley in the inner corner, a hip in the outer.
    /// </summary>
    public static class RoofShapes
    {
        internal const float Solid = 0.2f, Out = 0.05f, Hair = 0.0015f;

        // Half a tile: a roof of an odd length needs one 1 m wide.
        private const float Narrow = 0.5f;

        public static void Slope(Shape s, RoofPitch pitch, RoofCover cover) => Slope(s, pitch, cover, 1f);

        public static void NarrowSlope(Shape s, RoofPitch pitch, RoofCover cover) => Slope(s, pitch, cover, Narrow);

        public static void Ridge(Shape s, RoofPitch pitch, RoofCover cover) => Ridge(s, pitch, cover, 1f);

        public static void NarrowRidge(Shape s, RoofPitch pitch, RoofCover cover) => Ridge(s, pitch, cover, Narrow);

        private static void Slope(Shape s, RoofPitch pitch, RoofCover cover, float side)
        {
            RoofPlane slope = new RoofPlane(s, Front(pitch, 0f, pitch.Foot + pitch.Rise * 0.5f), pitch.Length) { Half = side, Hair = Hair };
            cover.Lay(slope, pitch.Length);
            s.Collider(slope.At.Move(0f, 0f, Out), new Vector3(side * 2f, pitch.Length, Solid));
            foreach (float x in new[] { side, -side })
            {
                s.Snap("top", x, pitch.Foot + pitch.Rise, -1f);
                s.Snap("bottom", x, pitch.Foot, 1f);
            }
        }

        private static void Ridge(Shape s, RoofPitch pitch, RoofCover cover, float side)
        {
            float half = pitch.Length * 0.5f, top = pitch.Rise * 0.5f;
            foreach (float way in new[] { 1f, -1f })
            {
                Frame front = Front(pitch, 0.5f, top * 0.5f);
                Frame at = way > 0f ? front : Turned(front);
                cover.Lay(new RoofPlane(s, at, half, Vector3.zero, new Vector3(0f, 0f, -way)) { Peak = true, Half = side, Hair = Hair }, pitch.Length);
                s.Collider(at.Move(0f, 0f, Out), new Vector3(side * 2f, half, Solid));
            }
            RoofSpine spine = new RoofSpine(s, new Vector3(-side, top, 0f), new Vector3(side, top, 0f), Front(pitch, 0f, 0f).Z, false) { Hair = Hair };
            cover.Beam(spine);
            cover.Cap(spine);
            s.Collider(Frame.At(0f, top - 0.05f, 0f), new Vector3(side * 2f, 0.4f, 0.36f));
            foreach (float x in new[] { side, -side })
            {
                s.Snap("bottom", x, 0f, -1f);
                s.Snap("bottom", x, 0f, 1f);
                s.Snap("edge", x, top, 0f);
            }
        }

        public static void Inner(Shape s, RoofPitch pitch, RoofCover cover)
        {
            Corner(s, pitch, cover, true);
            s.Snap("top", 1f, pitch.Rise, -1f);
            s.Snap("bottom $hud_snappoint_center", 1f, 0f, 1f);
            s.Snap("top $hud_snappoint_center", -1f, pitch.Rise, -1f);
            s.Snap("top", -1f, pitch.Rise, 1f);
        }

        public static void Outer(Shape s, RoofPitch pitch, RoofCover cover)
        {
            Corner(s, pitch, cover, false);
            s.Snap("bottom", 1f, 0f, -1f);
            s.Snap("bottom $hud_snappoint_center", 1f, 0f, 1f);
            s.Snap("top $hud_snappoint_center", -1f, pitch.Rise, -1f);
            s.Snap("bottom", -1f, 0f, 1f);
        }

        private static void Corner(Shape s, RoofPitch pitch, RoofCover cover, bool inner)
        {
            Frame front = Front(pitch, 0f, pitch.Rise * 0.5f), right = Swapped(front);
            float lap = cover.Lap(pitch.Length);
            foreach (Frame at in new[] { front, right })
            {
                // The front side keeps what lies to the right of the line in a valley, to the left on a hip; the other the rest.
                float keep = (at.X.x > 0.5f ? 1f : -1f) * (inner ? 1f : -1f);
                RoofPlane side = new RoofPlane(s, at, pitch.Length, Vector3.zero, new Vector3(-keep, 0f, keep)) { LeftSide = !inner, RightSide = inner, Reach = inner ? 1f : 1f + lap * pitch.Over, Hair = Hair };
                cover.Lay(side, pitch.Length);
                Colliders(s, side, pitch, inner);
            }
            Vector3 foot = new Vector3(1f, 0f, 1f), head = new Vector3(-1f, pitch.Rise, -1f);
            float hang = lap * (inner ? 1.25f : 1f) + (inner ? 0f : 0.09f);
            Vector3 eave = foot + new Vector3(pitch.Over, -pitch.Up, pitch.Over) * hang;
            RoofSpine under = new RoofSpine(s, foot, head, front.Z, inner), over = new RoofSpine(s, eave, head, front.Z, inner) { Hair = Hair };
            cover.Beam(under);
            if (inner)
                cover.Valley(over);
            else
                cover.Cap(over);
            s.Collider(under.Place(under.Length * 0.5f), new Vector3(0.3f, under.Length, 0.3f));
        }

        // Four boxes side by side on each side of the corner, each as long as the side is at its middle.
        private static void Colliders(Shape s, RoofPlane side, RoofPitch pitch, bool inner)
        {
            for (int i = 0; i < 4; i++)
            {
                float x = -0.75f + 0.5f * i, line = Mathf.Clamp(-x / pitch.Over, side.Low, side.High);
                float low = inner ? line : side.Low, high = inner ? side.High : line;
                s.Collider(side.At.Move(x, (low + high) * 0.5f, Out), new Vector3(0.5f, high - low, Solid));
            }
        }

        // The side that looks to +z: x across it, y up its slope, z out of the roof.
        internal static Frame Front(RoofPitch pitch, float z, float y) =>
            new Frame(new Vector3(0f, y, z), new Vector3(1f, 0f, 0f), new Vector3(0f, pitch.Up, -pitch.Over), new Vector3(0f, pitch.Over, pitch.Up));

        /// <summary>The side opposite, and the one that looks to +x: the front's mirror image in a corner's line.</summary>
        internal static Frame Turned(Frame at) => Each(at, v => new Vector3(-v.x, v.y, -v.z));

        internal static Frame Swapped(Frame at) => Each(at, v => new Vector3(v.z, v.y, v.x));

        internal static Frame Each(Frame at, Func<Vector3, Vector3> way) => new Frame(way(at.Origin), way(at.X), way(at.Y), way(at.Z));
    }
}