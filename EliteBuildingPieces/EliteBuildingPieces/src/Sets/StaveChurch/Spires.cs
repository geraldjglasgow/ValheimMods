using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood;
using EliteBuildingPieces.Sets.WoodBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StaveChurch
{
    /// <summary>
    /// What rides on a church's ridge, which runs along x: the spire's shaft, 2 m square, an open belfry over boards sawn to a roof of 45
    /// degrees; the two parts of its steep roof; and the turret, small enough for one tile, with a roof of its own.
    /// </summary>
    public static class Spires
    {
        // The arches are the gallery's, lifted so far over the ridge; their sill and the boards under it.
        private const float Lift = 1f, Sill = 0.13f, Post = 0.28f;

        // How high the sloping boards lie over the roof's line, on its covering, and where all that stands on it ends, inside the covering.
        private const float Saddle = 0.36f, Under = 0.1f;

        /// <summary>The spire's outside: its eave, the bend over it, the head of its foot and the length of its point.</summary>
        private static readonly Vector2 Eave = new Vector2(1.42f, 0.12f), Bend = new Vector2(0.7f, 0.84f), Neck = new Vector2(0.5f, 2f);
        private const float Point = 3f;

        private static readonly float[] Sides = { 0f, 90f, 180f, 270f };

        // ---- The shaft ----

        public static void Shaft(Shape s, Timber t)
        {
            float rail = Galleries.Rail + Lift, plate = Galleries.Plate + Lift, top = Galleries.Top + Lift;
            foreach (float turn in Sides)
            {
                Frame side = Frame.Identity.TurnY(turn).Move(0f, 0f, -1f);
                bool gable = turn == 90f || turn == 270f;
                Belfry(s, t, side.Move(0f, Lift, 0f), new[] { -0.5f, 0.5f });
                Turned.Whole(s, side.Move(0f, rail, 0f), Turned.Column(Galleries.Spring - Galleries.Rail, Galleries.Thick), t.Board, 10);
                Lying(s, t, side, rail - Sill, rail, 1f, 0.24f);
                Lying(s, t, side, plate, top, 1f, 0.24f);
                Boards(s, t, side, 1f, rail - Sill + 0.02f, gable);
                Collide(s, side, 1f, gable, rail, plate, top);
            }
            for (int i = 0; i < 4; i++)
                Corner(s, t, Sides[i], 1f, Post, top + 0.004f);
            s.Box(Frame.At(0f, rail - Sill * 0.5f, 0f), new Vector3(1.98f, 0.06f, 1.98f), t.Board, 0);
            Snaps(s, top);
        }

        private static void Snaps(Shape s, float top)
        {
            s.Snap("bottom $hud_snappoint_center", 0f, 0f, 0f);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("edge", x, 0f, 0f);
                foreach (float z in new[] { 1f, -1f })
                {
                    s.Snap("bottom", x, -1f, z);
                    s.Snap("top", x, top, z);
                }
            }
            s.Snap("top $hud_snappoint_center", 0f, top, 0f);
        }

        // The arches of a side, seen from outside and from inside.
        private static void Belfry(Shape s, Timber t, Frame side, float[] middles)
        {
            foreach (float x in middles)
            {
                foreach (float turn in new[] { 0f, 180f })
                    Galleries.Arch(s, t, side.Move(x, 0f, 0f).TurnY(turn));
            }
        }

        private static void Lying(Shape s, Timber t, Frame side, float bottom, float top, float half, float deep) =>
            s.Add(Joints.Edged(new Vector3(top - bottom, half * 2f, deep), 0.02f), side.Move(0f, (bottom + top) * 0.5f, 0f).TurnZ(90f), Galleries.Heavy(t));

        // A corner's post, sawn off along the roof it stands on: nothing of it shows under the roof's boards.
        private static void Corner(Shape s, Timber t, float turn, float half, float wide, float top)
        {
            float bottom = -half - wide, middle = (bottom + top) * 0.5f;
            Vector3 size = new Vector3(wide, top - bottom, wide), foot = Frame.Identity.TurnY(turn).Point(new Vector3(half, 0f, half));
            Solid post = Solid.Box(size).Bevel(size, 0.03f).Cut(new Vector3(0f, Under - 0.02f - half - middle, 0f), new Vector3(0f, -1f, -Mathf.Sign(foot.z)));
            s.Add(post, Frame.At(foot.x, middle, foot.z), Galleries.Heavy(t));
        }

        // Boards from under the sill to the roof: on the sides across the ridge sawn to its two slopes, under a pair of sloping timbers.
        private static void Boards(Shape s, Timber t, Frame side, float half, float top, bool gable)
        {
            if (!gable)
            {
                Joinery.Boards(s, t, side, 0.006f - half, half - 0.006f, Under - half, top);
                Lying(s, t, side, Saddle - half - 0.24f, Saddle - half - 0.04f, half - 0.01f, 0.31f);
                return;
            }
            foreach (float way in new[] { 1f, -1f })
            {
                Joinery.Boards(s, t, side, way > 0f ? 0f : -half, way > 0f ? half : 0f, -half, top, new Saw(0f, Under, new Vector3(-way, -1f, 0f)));
                Frame slope = Frame.Between(side.Point(new Vector3(0f, Saddle - 0.08f, 0f)), side.Point(new Vector3(way * half, Saddle - 0.08f - half, 0f)), side.Z);
                Solid board = Joints.Edged(new Vector3(0.16f, half * 2.2f, 0.31f), 0.02f);
                board.Cut(Joinery.Into(slope, side.Origin - slope.Origin), Joinery.Into(slope, side.X * -way));
                board.Cut(Joinery.Into(slope, side.Point(new Vector3(way * (half + 0.004f), 0f, 0f)) - slope.Origin), Joinery.Into(slope, side.X * way));
                s.Add(board, slope, Galleries.Heavy(t));
            }
        }

        private static void Collide(Shape s, Frame side, float half, bool gable, float rail, float plate, float top)
        {
            float low = gable ? half * -0.35f : -half;
            s.Collider(side.Move(0f, (low + rail) * 0.5f, 0f), new Vector3(half * 2f, rail - low, 0.2f), true);
            s.Collider(side.Move(0f, (plate + top) * 0.5f, 0f), new Vector3(half * 2f, top - plate, 0.2f), true);
            s.Collider(side.Move(half, (top - half) * 0.5f, 0f), new Vector3(Post, top + half, Post), true);
        }

        // ---- Its roof ----

        /// <summary>The lower part: a broad eave that bends up into the steep, 2 m high, for any tower 2 m square.</summary>
        public static void Foot(Shape s, Timber t)
        {
            SteepRoof roof = new SteepRoof(s, t);
            roof.Stage(Eave, Bend, true, false);
            roof.Stage(Bend, Neck, false, false);
            roof.Hips(Eave, Bend, 0.17f, 0.4f);
            roof.Hips(Bend, Neck, 0.16f, 0.03f);
            s.Box(Frame.At(0f, 0.06f, 0f), new Vector3(2.36f, 0.11f, 2.36f), Galleries.Heavy(t), 0, 0.02f);
            s.Box(Frame.At(0f, Neck.y - 0.03f, 0f), new Vector3(0.56f, 0.06f, 0.56f), t.Board, 0);
            s.Collider(Frame.At(0f, 0.2f, 0f), new Vector3(2.6f, 0.4f, 2.6f));
            s.Collider(Frame.At(0f, 0.7f, 0f), new Vector3(1.6f, 0.6f, 1.6f));
            s.Collider(Frame.At(0f, 1.5f, 0f), new Vector3(1.1f, 1f, 1.1f));
            foreach (float x in new[] { 1f, -1f })
            {
                foreach (float z in new[] { 1f, -1f })
                    s.Snap("bottom", x, 0f, z);
            }
            s.Snap("bottom $hud_snappoint_center", 0f, 0f, 0f);
            s.Snap("top $hud_snappoint_center", 0f, Neck.y, 0f);
        }

        /// <summary>The upper part: 1 m square at its foot, 3 m to the point, a turned finial on it.</summary>
        public static void Tip(Shape s, Timber t)
        {
            SteepRoof roof = new SteepRoof(s, t);
            Vector2 foot = new Vector2(Neck.x, 0f), head = new Vector2(0f, Point);
            roof.Stage(foot, head, false, true);
            roof.Hips(foot, head, 0.15f, 0.03f);
            roof.Finial(Point - 0.5f, 0.13f, 1.15f);
            s.Box(Frame.At(0f, 0.02f, 0f), new Vector3(0.6f, 0.06f, 0.6f), t.Board, 0);
            s.Collider(Frame.At(0f, 0.75f, 0f), new Vector3(0.85f, 1.5f, 0.85f));
            s.Collider(Frame.At(0f, 2.25f, 0f), new Vector3(0.4f, 1.5f, 0.4f));
            s.Snap("bottom $hud_snappoint_center", 0f, 0f, 0f);
            s.Snap("top $hud_snappoint_center", 0f, Point, 0f);
        }

        // ---- The turret ----

        /// <summary>1 m square on the middle of a ridge tile: an arch with sloping slats on every side, a pointed roof.</summary>
        public static void Turret(Shape s, Timber t)
        {
            const float half = 0.46f, lift = 0.4f;
            float plate = Galleries.Plate + lift, top = plate + 0.1f, sill = 0.42f;
            foreach (float turn in Sides)
            {
                Frame side = Frame.Identity.TurnY(turn).Move(0f, 0f, -half);
                bool gable = turn == 90f || turn == 270f;
                Belfry(s, t, side.Move(0f, lift, 0f), new[] { 0f });
                Slats(s, t, side, sill, Galleries.Spring + lift + Galleries.Open - 0.06f);
                Lying(s, t, side, sill, sill + 0.1f, half, 0.23f);
                Lying(s, t, side, plate, top, half, 0.23f);
                Boards(s, t, side, half, sill + 0.02f, gable);
                Corner(s, t, turn, half, 0.25f, top + 0.004f);
            }
            Cap(s, t, top);
            s.Collider(Frame.At(0f, (top - 0.5f) * 0.5f, 0f), new Vector3(1.05f, top + 0.5f, 1.05f));
            s.Snap("bottom $hud_snappoint_center", 0f, 0f, 0f);
            foreach (float x in new[] { 1f, -1f })
                s.Snap("edge", x, 0f, 0f);
        }

        // The turret's own roof, from its plate up.
        private static void Cap(Shape s, Timber t, float top)
        {
            SteepRoof roof = new SteepRoof(s, t);
            Vector2 eave = new Vector2(0.84f, top + 0.03f), bend = new Vector2(0.44f, top + 0.43f), head = new Vector2(0f, top + 2f);
            roof.Stage(eave, bend, true, false);
            roof.Stage(bend, head, false, true);
            roof.Hips(eave, bend, 0.14f, 0.3f);
            roof.Hips(bend, head, 0.13f, 0.03f);
            roof.Finial(head.y - 0.36f, 0.11f, 0.9f);
            s.Collider(Frame.At(0f, top + 0.2f, 0f), new Vector3(1.5f, 0.5f, 1.5f));
            s.Collider(Frame.At(0f, top + 1.1f, 0f), new Vector3(0.6f, 1.3f, 0.6f));
        }

        private static void Slats(Shape s, Timber t, Frame side, float bottom, float top)
        {
            const int count = 4;
            for (int i = 0; i < count; i++)
                s.Box(side.Move(0f, Mathf.Lerp(bottom + 0.16f, top, (float)i / (count - 1)), 0.02f).TurnX(-40f), new Vector3(Galleries.Open * 2f + 0.02f, 0.03f, 0.2f), t.Board, 0);
        }
    }
}
