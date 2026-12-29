using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crystal;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Glazing.Built
{
    /// <summary>
    /// The dormer window: one 45 degree roof tile with a small gabled window standing up out of it, so one can stand under the
    /// slope and look out (+z, down the roof). Its own roof runs back into the tile, below the next tile's edge. The tile
    /// round it is the skylight's (<see cref="RoofOpening"/>), in the covering of its material.
    /// </summary>
    public static class DormerWindow
    {
        private const float Half = RoofOpening.Half, Face = 0.72f, Eave = 0.5f, Ridge = 0.97f, Post = 0.13f, Sill = -0.56f, Over = 0.17f, Side = 0.17f;

        private static readonly float root = Mathf.Sqrt(2f);
        private static readonly RoofOpening tile = new RoofOpening(45f, 0f, 1.414f, -Face * root, Eave * root, -1.79f);

        /// <summary>The way out of the main roof.</summary>
        private static readonly Vector3 outward = new Vector3(0f, 1f, 1f).normalized;

        public static void Build(Shape s, Timber t)
        {
            SkylightStuff stuff = SkylightStuff.Of(t.Tier);
            tile.Deck(s, stuff);
            tile.Covering(s, stuff, 0.06f);
            foreach (float y in new[] { tile.Low, tile.High })
                s.Add(TimberCasing.Plank(new Vector3(1.98f, 0.12f, 0.15f), 0, 0.02f), tile.At.Move(0f, y, -0.1f), stuff.Beam, 0);
            Window(s, t);
            foreach (float side in new[] { -1f, 1f })
            {
                Cheek(s, t, side);
                Slope(s, t, stuff, side);
            }
            Timber(s, t, new Vector3(0f, Ridge + 0.1f, (Face + Over - 1.2f) * 0.5f), new Vector3(0.15f, 0.08f, Face + Over + 1.2f), 2, true);
            RoofOpening.Snaps(s, -1f);
            Colliders(s);
        }

        // The window's wall: two posts, a deep sill down to the roof, the head, the bars, and boards in the gable.
        private static void Window(Shape s, Timber t)
        {
            Swatch wood = TimberCasing.Bars(t);
            const float inner = Half - Post * 0.5f, foot = -Face - 0.12f;
            foreach (float side in new[] { -1f, 1f })
                t.Post(s, new Vector3(side * Half, foot, Face), new Vector3(side * Half, Eave, Face), Post, Post + 0.03f);
            Timber(s, t, new Vector3(0f, (foot + Sill) * 0.5f, Face), new Vector3(inner * 2f + 0.04f, Sill - foot, 0.2f), 0, false);
            Timber(s, t, new Vector3(0f, Eave - 0.06f, Face), new Vector3(inner * 2f + 0.04f, 0.12f, 0.14f), 0, false);
            Frame at = Frame.At(0f, 0f, Face);
            Fretwork.Lattice(s, at, Rect.MinMaxRect(-inner, Sill, inner, Eave - 0.12f), 3, 2, new Fretwork.Cut(wood, 0.1f, 0.06f, 0.03f, 0.014f),
                pane => CrystalPanes.Pane(s, at.Move(0f, 0f, s.Vary(-0.008f, 0.008f)), pane.xMin, pane.xMax, pane.yMin, pane.yMax));
            const int boards = 4;
            for (int i = 0; i < boards; i++)
            {
                float left = Half * (2f * i / boards - 1f), wide = Half * 2f / boards;
                Frame board = Frame.At(left + wide * 0.5f, (Eave + Ridge) * 0.5f - 0.01f, Face + s.Vary(-0.005f, 0.005f));
                Solid solid = TimberCasing.Plank(new Vector3(wide, Ridge - Eave + 0.02f, 0.08f), 1, 0.012f);
                foreach (float side in new[] { -1f, 1f })
                    solid.Cut(new Vector3(0f, Ridge + 0.02f, Face) - board.Origin, Up(side));
                s.Add(solid, board, t.Board);
            }
        }

        // Out of one side of the dormer's own roof.
        private static Vector3 Up(float side) => new Vector3(side * (Ridge - Eave), Half, 0f).normalized;

        // A timber or board of the dormer; one that runs back into the main roof ends under its covering.
        private static void Timber(Shape s, Timber t, Vector3 middle, Vector3 size, int grain, bool sawn)
        {
            Solid solid = TimberCasing.Plank(size, grain, 0.018f);
            if (sawn)
                solid.Cut(outward * -0.02f - middle, outward * -1f);
            s.Add(solid, Frame.At(middle), TimberCasing.Bars(t), grain);
        }

        // The upright side: boards one over another, sawn along the main roof.
        private static void Cheek(Shape s, Timber t, float side)
        {
            const int boards = 3;
            const float high = (Eave + Face) / boards, deep = Eave + Face;
            for (int i = 0; i < boards; i++)
            {
                Vector3 middle = new Vector3(side * (Half + s.Vary(-0.006f, 0.006f)), -Face + high * (i + 0.5f), (Face - Eave) * 0.5f);
                Solid board = TimberCasing.Plank(new Vector3(0.09f, high, deep), 2, 0.014f).Cut(outward * -0.05f - middle, outward * -1f);
                s.Add(board, Frame.At(middle), t.Board, 2);
            }
        }

        // One side of the little roof: boards below, the covering in lapped courses on them, and a barge board at the gable.
        private static void Slope(Shape s, Timber t, SkylightStuff stuff, float side)
        {
            float degrees = Mathf.Atan2(Ridge - Eave, Half) * Mathf.Rad2Deg, wide = (Half + Side) / Mathf.Cos(degrees * Mathf.Deg2Rad);
            const float front = Face + Over, back = -1.2f;
            // x down the slope from the ridge, y out of it, z along it.
            Frame at = Frame.At(0f, Ridge, 0f).TurnY(side < 0f ? 180f : 0f).TurnZ(-degrees);
            float way = side < 0f ? -1f : 1f;
            Course(s, at, 0f, wide, 0.03f, 0.06f, 0f, way * back, way * (front - 0.05f), t.Board);
            int courses = stuff.Courses;
            for (int i = 0; i < courses; i++)
                Course(s, at, wide * i / courses, wide * (i + 1) / courses + 0.03f, 0.085f, stuff.Thick * 0.8f, courses > 1 ? 3f : 0f, way * back, way * front, stuff.Skin);
            Course(s, at, 0f, wide + 0.02f, -0.01f, 0.14f, 0f, way * (front - 0.05f), way * (front + 0.015f), TimberCasing.Bars(t));
        }

        // A board along the ridge, from one distance down the slope to another, ended by the main roof.
        private static void Course(Shape s, Frame slope, float from, float to, float lift, float thick, float lean, float zBack, float zFront, Swatch swatch)
        {
            Frame at = slope.Move((from + to) * 0.5f, lift, (zBack + zFront) * 0.5f).TurnZ(lean);
            Vector3 size = new Vector3(to - from, thick, Mathf.Abs(zFront - zBack));
            Solid solid = TimberCasing.Plank(size, 2, Mathf.Min(0.014f, thick * 0.3f)).Cut(Joinery.Into(at, outward * -0.02f - at.Origin), Joinery.Into(at, outward * -1f));
            // The two sides meet on the ridge.
            solid.Cut(Joinery.Into(at, slope.Origin - at.Origin), Joinery.Into(at, new Vector3(-Mathf.Sign(slope.X.x), 0f, 0f)));
            s.Add(solid, at, swatch, size.z > 0.2f ? 2 : 0);
        }

        // The tile round the opening, the window's wall, its sides in steps and its roof: the room under it stays free.
        private static void Colliders(Shape s)
        {
            const float thick = 0.15f;
            float length = tile.Top * 2f;
            foreach (float side in new[] { -1f, 1f })
            {
                s.Collider(tile.At.Move(side * 0.9f, 0f, 0.02f), new Vector3(0.2f, length, thick));
                // Each step ends at the main roof on its upper side, so none stands down into the room.
                foreach ((float back, float front) in new[] { (0.35f, Face), (-0.05f, 0.35f), (-0.35f, -0.05f) })
                    s.Collider(Frame.At(side * Half, (Eave - back) * 0.5f, (back + front) * 0.5f), new Vector3(0.1f, Eave + back, front - back));
                float degrees = Mathf.Atan2(Ridge - Eave, Half) * Mathf.Rad2Deg, wide = (Half + Side) / Mathf.Cos(degrees * Mathf.Deg2Rad);
                Frame slope = Frame.At(0f, Ridge, 0f).TurnY(side < 0f ? 180f : 0f).TurnZ(-degrees);
                s.Collider(slope.Move(wide * 0.5f, 0.05f, side * 0.1f), new Vector3(wide, 0.12f, 1.55f));
            }
            s.Collider(tile.At.Move(0f, (tile.High + tile.Top) * 0.5f, 0.02f), new Vector3(1.6f, tile.Top - tile.High, thick));
            s.Collider(tile.At.Move(0f, (tile.Bottom + tile.Low) * 0.5f, 0.02f), new Vector3(1.6f, tile.Low - tile.Bottom, thick));
            s.Collider(Frame.At(0f, (Ridge - Face) * 0.5f, Face), new Vector3(Half * 2f, Ridge + Face, 0.12f));
        }
    }
}
