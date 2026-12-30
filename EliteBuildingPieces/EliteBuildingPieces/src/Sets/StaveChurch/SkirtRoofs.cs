using System;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood;
using EliteBuildingPieces.Sets.Roofing;
using EliteBuildingPieces.Sets.WoodBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StaveChurch
{
    /// <summary>
    /// The roof that leans on a wall all along and ends in the air a metre before it, while the wall goes on above: with it roofs
    /// stand over each other in tiers. It lies on the wall's snap line and runs into the wall, so it fits walls of any wood; a board
    /// sheds the rain where the two meet, and struts from the wall carry its foot.
    /// </summary>
    public static class SkirtRoofs
    {
        /// <summary>How far its foot lies before the wall, on the level.</summary>
        public const float Reach = 1f;

        // Along the wall from a corner. The covering ends this far behind the wall's middle.
        private const float Along = 1f, Behind = 0.02f;

        // Where what runs along the wall ends: between the planes of its boards' sides and its covering's.
        private const float End = 1f - 0.002f;

        // It is laid this much aside, the same way in every piece, so neighbours meet and none ends in the plane of a wall that ends there
        // too; its covering stops a hair inside its boards.
        private const float Aside = 0.0051f, Hair = 0.004f;

        // Its purlin lies so far before the wall, and the struts meet it there.
        private const float Purlin = 0.8f, Beam = 0.16f, Strut = 0.13f, Down = 0.68f;

        // The board along the wall: so high over the roof's line, so thick before the wall's face, from the face of the thinnest walls on.
        private const float FlashLow = -0.12f, FlashHigh = 0.36f, Flash = 0.075f, FlashIn = 0.152f;

        // The two walls of a corner: one looks to +z, the other to +x.
        private static readonly Frame[] Walls = { Frame.Identity, new Frame(Vector3.zero, new Vector3(0f, 0f, 1f), new Vector3(0f, 1f, 0f), new Vector3(1f, 0f, 0f)) };

        public static void Straight(Shape s, RoofPitch pitch, Timber t)
        {
            RoofCover cover = RoofCovers.Of(t.Tier);
            RoofPlane side = Side(s, pitch, cover, RoofShapes.Front(pitch, Reach * 0.5f, Fall(pitch) * -0.5f), 1f);
            Lay(cover, pitch, side);
            Flashing(s, t, Frame.Identity, -End, End, 0f);
            Carry(s, t, pitch, Frame.Identity, -End, End, -0.5f, 0.5f);
            s.Collider(side.At.Move(0f, 0f, RoofShapes.Out), new Vector3(2f, side.Length, RoofShapes.Solid));
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top", x, 0f, 0f);
                s.Snap("bottom", x, -Fall(pitch), Reach);
            }
        }

        /// <summary>Round the corner of a house, 1 m along the wall on either side.</summary>
        public static void Outer(Shape s, RoofPitch pitch, Timber t)
        {
            RoofCover cover = RoofCovers.Of(t.Tier);
            Frame front = RoofShapes.Front(pitch, Reach * 0.5f, Fall(pitch) * -0.5f).Move(Along * -0.5f, 0f, 0f);
            float drip = Drip(cover, pitch);
            foreach (Frame at in new[] { front, RoofShapes.Swapped(front) })
            {
                Vector3 off = at.X.x > 0.5f ? new Vector3(1f, 0f, -1f) : new Vector3(-1f, 0f, 1f);
                RoofPlane side = Side(s, pitch, cover, at, Along * 0.5f).Cut(Vector3.zero, off);
                (side.RightSide, side.Reach) = (false, Along * 0.5f + Reach + drip * pitch.Over);
                Lay(cover, pitch, side);
                Deck(cover, pitch, s, at.Move(Along, 0f, 0f), off);
                s.Collider(side.At.Move(Reach * 0.25f, 0f, RoofShapes.Out), new Vector3(Along + Reach * 0.5f, side.Length, RoofShapes.Solid));
            }
            Hip(s, pitch, cover, front.Z, drip);
            foreach (Frame wall in Walls)
            {
                Flashing(s, t, wall, -End, Wall(t) + Flash, 1f);
                Carry(s, t, pitch, wall, -End, Purlin, -0.5f);
            }
            Ends(s, pitch);
        }

        private static void Ends(Shape s, RoofPitch pitch)
        {
            s.Snap("top $hud_snappoint_center", 0f, 0f, 0f);
            s.Snap("top", -Along, 0f, 0f);
            s.Snap("top", 0f, 0f, -Along);
            s.Snap("bottom $hud_snappoint_center", Reach, -Fall(pitch), Reach);
            s.Snap("bottom", -Along, -Fall(pitch), Reach);
            s.Snap("bottom", Reach, -Fall(pitch), -Along);
        }

        /// <summary>In the corner between two walls that run on along +x and +z, 1 m along either.</summary>
        public static void Inner(Shape s, RoofPitch pitch, Timber t)
        {
            RoofCover cover = RoofCovers.Of(t.Tier);
            Frame front = RoofShapes.Front(pitch, Reach * 0.5f, Fall(pitch) * -0.5f).Move(Along * 0.5f, 0f, 0f);
            foreach (Frame at in new[] { front, RoofShapes.Swapped(front) })
            {
                Vector3 off = at.X.x > 0.5f ? new Vector3(-1f, 0f, 1f) : new Vector3(1f, 0f, -1f);
                RoofPlane side = Side(s, pitch, cover, at, Along * 0.5f).Cut(Vector3.zero, off);
                side.LeftSide = false;
                Lay(cover, pitch, side);
                s.Collider(side.At.Move(0f, side.Length * 0.25f, RoofShapes.Out), new Vector3(Along, side.Length * 0.5f, RoofShapes.Solid));
            }
            Valley(s, pitch, cover, front.Z);
            foreach (Frame wall in Walls)
            {
                Flashing(s, t, wall, 0f, End, -1f);
                Carry(s, t, pitch, wall, Purlin, End);
            }
            s.Snap("top $hud_snappoint_center", 0f, 0f, 0f);
            s.Snap("top", Along, 0f, 0f);
            s.Snap("top", 0f, 0f, Along);
            s.Snap("bottom $hud_snappoint_center", Reach, -Fall(pitch), Reach);
        }

        // ---- The covering ----

        private static float Fall(RoofPitch pitch) => pitch.Rise * 0.5f * Reach;

        // As many rows as lie close enough on the short slope; the lowest hangs past its boards by its lap.
        private static int Rows(RoofCover cover, RoofPitch pitch) => Mathf.Max(2, Mathf.RoundToInt(Reach / pitch.Over / (cover.Step(pitch.Length) * 0.75f)));

        private static float Share(RoofCover cover, RoofPitch pitch) => Reach / pitch.Over / (Rows(cover, pitch) * cover.Step(pitch.Length));

        private static float Drip(RoofCover cover, RoofPitch pitch) => cover.Lap(pitch.Length) * Share(cover, pitch);

        private static RoofPlane Side(Shape s, RoofPitch pitch, RoofCover cover, Frame at, float half)
        {
            bool front = at.Z.z > at.Z.x;
            Vector3 wall = front ? new Vector3(0f, 0f, 1f) : new Vector3(1f, 0f, 0f);
            return new RoofPlane(s, at.Move(front ? -Aside : Aside, 0f, 0f), Reach / pitch.Over, wall * -Behind, wall * -1f) { Peak = true, Half = half, Hair = Hair, Share = Share(cover, pitch) };
        }

        private static void Lay(RoofCover cover, RoofPitch pitch, RoofPlane side) => cover.Lay(side, pitch.Length);

        private static void Deck(RoofCover cover, RoofPitch pitch, Shape s, Frame at, Vector3 off) =>
            cover.Deck(Side(s, pitch, cover, at, Along * 0.5f).Cut(Vector3.zero, off));

        private static void Hip(Shape s, RoofPitch pitch, RoofCover cover, Vector3 normal, float drip)
        {
            const float hang = 0.09f;
            Vector3 foot = new Vector3(Reach, -Fall(pitch), Reach), fall = new Vector3(pitch.Over, -pitch.Up, pitch.Over);
            RoofSpine under = new RoofSpine(s, foot, Vector3.zero, normal, false);
            cover.Beam(under);
            cover.Cap(new RoofSpine(s, foot + fall * (drip + hang), Vector3.zero, normal, false) { Hair = RoofShapes.Hair });
            s.Collider(under.Place(under.Length * 0.5f), new Vector3(0.3f, under.Length, 0.3f));
        }

        private static void Valley(Shape s, RoofPitch pitch, RoofCover cover, Vector3 normal)
        {
            Vector3 foot = new Vector3(Reach, -Fall(pitch), Reach), fall = new Vector3(pitch.Over, -pitch.Up, pitch.Over);
            RoofSpine under = new RoofSpine(s, foot, Vector3.zero, normal, true);
            cover.Beam(under);
            cover.Valley(new RoofSpine(s, foot + fall * Drip(cover, pitch) * 1.25f, Vector3.zero, normal, true) { Hair = RoofShapes.Hair });
            s.Collider(under.Place(under.Length * 0.5f), new Vector3(0.3f, under.Length, 0.3f));
        }

        // ---- What carries it, along a wall whose face looks to the frame's z ----

        // A purlin under its foot from here to there, and struts to it from the wall.
        private static void Carry(Shape s, Timber t, RoofPitch pitch, Frame wall, float from, float to, params float[] struts)
        {
            wall = Shifted(wall);
            // Where two cross on a corner, one lies a little lower.
            float high = Purlin * pitch.Rise * -0.5f - 0.05f / pitch.Over - Beam * 0.5f - wall.X.z * 0.005f;
            Woodwork.Post(s, t, wall.Point(new Vector3(from, high, Purlin)), wall.Point(new Vector3(to, high, Purlin)), Beam, Beam, wall.Z);
            foreach (float x in struts)
                Woodwork.Post(s, t, wall.Point(new Vector3(x, high - Down, 0.05f)), wall.Point(new Vector3(x, high, Purlin)), Strut, Strut, wall.X);
        }

        // Laid aside with the covering.
        private static Frame Shifted(Frame wall) => wall.Move(wall.X.x > 0.5f ? -Aside : Aside, 0f, 0f);

        // The board where roof and wall meet, its upper edge sloped; mitred with the other wall's round a corner (1) or in one (-1).
        private static void Flashing(Shape s, Timber t, Frame wall, float from, float to, float corner)
        {
            wall = Shifted(wall);
            float face = Wall(t) + Flash;
            Solid board = Solid.Box(new Vector3(from, FlashLow, FlashIn), new Vector3(to, FlashHigh, face));
            board.Cut(new Vector3(0f, FlashHigh - 0.05f, face), new Vector3(0f, 1f, 1f));
            if (corner != 0f)
                board.Cut(Vector3.zero, new Vector3(corner, 0f, -corner));
            s.Add(board, wall, t.Round ? Plain.Under(t) : Woodwork.Heavy(t), 0);
        }

        /// <summary>How far a wall of the wood reaches out from its middle, the deeper of the game's and ours.</summary>
        public static float Wall(Timber t) => t.Tier == Tier.Timberwood ? 0.35f : t.Round ? 0.28f : t.Tier == Tier.Yggdrasil ? 0.24f : t.Tier == Tier.Darkwood ? 0.15f : 0.175f;
    }
}