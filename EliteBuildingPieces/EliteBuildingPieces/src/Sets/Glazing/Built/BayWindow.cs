using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crystal;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Glazing.Built
{
    /// <summary>
    /// The bay window: takes a 2 m wall's place and stands out of it (+z) on three sides of glass, over a base that slopes back
    /// to the wall, under a low hipped roof. Its sill is a bench at the height of the game's own.
    /// </summary>
    public static class BayWindow
    {
        /// <summary>The seat's top, 47 cm over the floor like the game's bench.</summary>
        public const float Seat = -0.53f;

        private const float Head = 0.62f, Eave = 0.74f, Post = 0.13f, Wall = 0.14f, Out = 0.08f, Far = 0.66f;

        // The glass's plan (x, z) from left to right.
        private static readonly Vector2[] plan = { new Vector2(-0.91f, 0f), new Vector2(-0.56f, Far), new Vector2(0.56f, Far), new Vector2(0.91f, 0f) };

        public static void Build(Shape s, Timber t)
        {
            Front(s, t);
            Base(s, t);
            Roof(s, t);
            for (int i = 0; i < 3; i++)
                Side(s, t, plan[i], plan[i + 1], i == 1 ? 3 : 2);
            foreach (float side in new[] { -1f, 1f })
                Corner(s, t, side);
            CrystalWindows.Corners(s, 1f, -1f, 1f, 0f);
        }

        // In the wall's own plane: a boarded foot up to the seat, a post on either side and the head beam.
        private static void Front(Shape s, Timber t)
        {
            Joinery.Boards(s, t, Frame.Identity, -1f, 1f, -0.996f, Seat - 0.04f);
            Joinery.Level(s, t, Frame.Identity, -1f, 1f, -1f);
            s.Collider(Frame.At(0f, (Seat - 1f) * 0.5f, 0f), new Vector3(2f, Seat + 1f, 0.3f), true);
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * (1f - Wall * 0.5f), low = Seat - 0.06f;
                if (t.Round)
                    s.Log(new Vector3(x, low, 0f), new Vector3(x, 1f, 0f), 0.1f, 0.1f, t.Frame, 8);
                else
                    TimberCasing.Timber(s, new Vector3(x, (low + 1f) * 0.5f, 0f), new Vector3(Wall, 1f - low, 0.3f), 1, TimberCasing.Bars(t));
                s.Collider(Frame.At(x, (Seat + 1f) * 0.5f, 0f), new Vector3(Wall, 1f - Seat, 0.3f), true);
            }
            TimberCasing.Timber(s, new Vector3(0f, (Eave + 1f) * 0.5f, 0f), new Vector3((1f - Wall) * 2f + 0.05f, 1f - Eave, 0.26f), 0, TimberCasing.Bars(t));
            s.Collider(Frame.At(0f, (Eave + 1f) * 0.5f, 0f), new Vector3(2f, 1f - Eave, 0.3f), true);
        }

        private static Frame Along(Vector2 a, Vector2 b)
        {
            Vector2 way = (b - a).normalized, middle = (a + b) * 0.5f;
            return new Frame(new Vector3(middle.x, 0f, middle.y), new Vector3(way.x, 0f, way.y), new Vector3(0f, 1f, 0f), new Vector3(-way.y, 0f, way.x));
        }

        // One side of glass between two posts, under its own piece of the head.
        private static void Side(Shape s, Timber t, Vector2 a, Vector2 b, int columns)
        {
            Frame at = Along(a, b);
            float half = Vector2.Distance(a, b) * 0.5f, inner = half - Post * 0.45f;
            Rect clear = Rect.MinMaxRect(-inner, Seat, inner, Head);
            Fretwork.Lattice(s, at, clear, columns, 3, new Fretwork.Cut(TimberCasing.Bars(t), 0.1f, 0.055f, 0.03f, 0.013f),
                pane => CrystalPanes.Pane(s, at.Move(0f, 0f, s.Vary(-0.008f, 0.008f)), pane.xMin, pane.xMax, pane.yMin, pane.yMax));
            s.Add(TimberCasing.Plank(new Vector3(half * 2f, Eave - Head, Post), 0, 0.018f), at.Move(0f, (Head + Eave) * 0.5f, 0f), TimberCasing.Bars(t), 0);
            s.Collider(at.Move(0f, (Seat + Eave) * 0.5f, 0f), new Vector3(half * 2f, Eave - Seat, 0.1f), true);
        }

        private static void Corner(Shape s, Timber t, float side)
        {
            Vector3 foot = new Vector3(side * plan[2].x, Seat - 0.03f, Far), head = new Vector3(side * plan[2].x, Eave, Far);
            if (t.Round)
                s.Log(foot, head, Post * 0.56f, Post * 0.56f, t.Frame, 8);
            else
                s.Add(TimberCasing.Plank(new Vector3(Post + 0.02f, Eave - Seat + 0.03f, Post + 0.02f), 1, 0.02f), Frame.At((foot + head) * 0.5f).TurnY(side * 31f), TimberCasing.Bars(t));
        }

        // The seat and what carries it, falling back to the wall below.
        private static void Base(Shape s, Timber t)
        {
            const float thick = 0.07f, foot = -0.96f;
            Vector3 low = new Vector3(-0.88f, Seat - thick, -0.2f), high = new Vector3(0.88f, Seat, 1f);
            Lay(s, Planned(Solid.Box(low, high), Out), t.Board);
            Solid under = Planned(Solid.Box(new Vector3(-0.98f, foot, 0f), new Vector3(0.98f, Seat - thick, 1f)), 0.03f);
            for (int i = 0; i < 3; i++)
                Slope(under, i, 0.03f, Seat - thick - 0.07f, foot);
            Lay(s, under, TimberCasing.Bars(t));
            s.Collider(Frame.At(0f, Seat - 0.1f, 0.33f), new Vector3(1.3f, 0.2f, 0.7f), true);
        }

        private static void Roof(Shape s, Timber t)
        {
            Lay(s, Planned(Solid.Box(new Vector3(-0.99f, Eave - 0.005f, 0f), new Vector3(0.99f, Eave + 0.05f, 1.2f)), Out + 0.02f), t.Board);
            Solid hip = Planned(Solid.Box(new Vector3(-0.998f, Eave + 0.05f, 0.1f), new Vector3(0.998f, 0.998f, 1.2f)), Out + 0.05f);
            for (int i = 0; i < 3; i++)
                Slope(hip, i, Out + 0.05f, Eave + 0.1f, 1.04f);
            Lay(s, hip, SkylightStuff.Of(t.Tier).Skin);
            s.Collider(Frame.At(0f, Eave + 0.09f, 0.4f), new Vector3(1.4f, 0.18f, 0.72f));
        }

        private static void Lay(Shape s, Solid solid, Swatch swatch) => s.Add(solid, Frame.Identity, swatch, 0);

        // Cut upright along the plan's three sides, moved out by this much.
        private static Solid Planned(Solid solid, float outward)
        {
            for (int i = 0; i < 3; i++)
            {
                Frame side = Along(plan[i], plan[i + 1]);
                solid.Cut(side.Point(new Vector3(0f, 0f, outward)), side.Z);
            }
            return solid;
        }

        // Cut on a slant along one of the sides: from one height at its edge to another at the wall.
        private static void Slope(Solid solid, int i, float outward, float atEdge, float atWall)
        {
            Frame side = Along(plan[i], plan[i + 1]);
            float run = Far + outward, rise = atWall - atEdge;
            solid.Cut(side.Point(new Vector3(0f, atEdge, outward)), (side.Z * Mathf.Abs(rise) + new Vector3(0f, Mathf.Sign(rise) * run, 0f)).normalized);
        }

        // ---- In the game ----

        /// <summary>Two places to sit on the sill, looking into the room; the player's feet stand on the floor.</summary>
        public static void Dress(GameObject piece)
        {
            CrystalSet.Framed(piece);
            foreach (float x in new[] { -0.36f, 0.36f })
            {
                GameObject seat = new GameObject("ebp_seat") { layer = LayerMask.NameToLayer("piece_nonsolid") };
                seat.transform.SetParent(piece.transform, false);
                seat.transform.localPosition = new Vector3(x, Seat, 0.14f);
                seat.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                seat.AddComponent<BoxCollider>().size = new Vector3(0.6f, 0.1f, 0.6f);
                GameObject at = new GameObject("attachpoint");
                at.transform.SetParent(seat.transform, false);
                at.transform.localPosition = new Vector3(0f, -1f - Seat, 0f);
                Chair chair = seat.AddComponent<Chair>();
                (chair.m_name, chair.m_attachPoint, chair.m_useDistance) = (piece.GetComponent<Piece>().m_name, at.transform, 1.8f);
            }
        }
    }
}
