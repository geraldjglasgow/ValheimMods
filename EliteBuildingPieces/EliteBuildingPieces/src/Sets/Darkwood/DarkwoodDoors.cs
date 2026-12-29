using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Darkwood
{
    /// <summary>
    /// The darkwood door, a small sister of the game's darkwood gate: brown stiles and rails round tarred diagonal boards,
    /// on pointed strap hinges, between carved posts. 2 m by 2 m on the wood door's snap points. The lintel has no
    /// collider: a player is 1.85 m tall and stands on the floor's boards, so it would stop them, and the wood door has
    /// nothing there either. The leaf (<see cref="Swing.Right"/>) hangs at the right post.
    /// </summary>
    public static class DarkwoodDoors
    {
        private const float Post = 0.26f, Inside = 1f - Post, PostDeep = 0.34f;
        private const float Wide = Inside * 2f, Bottom = -0.91f, Top = 0.87f, Rail = 0.2f, Thick = 0.13f;

        public static void Door(Shape s, Timber t)
        {
            foreach (float side in new[] { -1f, 1f })
                Jamb(s, t, side * (1f - Post * 0.5f));
            Across(s, t, Top, 1f - Joinery.Short);
            Across(s, t, -1f + Joinery.Short, Bottom);
            // Under the boards of a floor laid at its foot: for its hold on what it stands on, not to step over.
            s.Collider(Frame.At(0f, -0.99f, 0f), new Vector3(2f, 0.02f, PostDeep), true);
            Leaf(s.Node(Swing.Right, Frame.At(Inside, 0f, 0f)), t);
            Snaps(s, t);
        }

        // The lintel and the sill, let into the posts, a hair short of their ends.
        private static void Across(Shape s, Timber t, float bottom, float top) =>
            Joinery.Framed(s, t, Frame.Identity, Frame.At(0f, (bottom + top) * 0.5f, 0f), new Vector3(Inside * 2f + 0.12f, top - bottom, Joinery.FrameDeep), 0);

        private static void Jamb(Shape s, Timber t, float x)
        {
            Joinery.Framed(s, t, Frame.Identity, Frame.At(x, 0f, 0f), new Vector3(Post, 2f, PostDeep), 1);
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 face = new Vector3(0f, 0f, side), foot = new Vector3(x, -1f, side * PostDeep * 0.5f);
                DarkwoodVine.Carve(s, t, foot, foot + new Vector3(0f, 2f, 0f), face, new Vector3(1f, 0f, 0f), 2, 0.055f);
            }
            s.Collider(Frame.At(x, 0f, 0f), new Vector3(Post, 2f, PostDeep), true);
        }

        private static void Snaps(Shape s, Timber t)
        {
            foreach (float x in new[] { 1f, -1f })
                s.Snap("top", x, 1f, 0f);
            foreach (float z in new[] { 0f, 0.264f, -0.264f })
            {
                s.Snap("bottom", 1f, -1f, z);
                s.Snap("bottom", -1f, -1f, z);
            }
        }

        // In the hinge's frame: the leaf hangs toward -x.
        private static void Leaf(Shape s, Timber t)
        {
            const float middle = -0.06f;
            foreach (float x in new[] { -Rail * 0.5f, -Wide + Rail * 0.5f })
                Timber(s, t, Frame.At(x, (Bottom + Top) * 0.5f, 0f), new Vector3(Rail, Top - Bottom, Thick), 1);
            foreach (float y in new[] { Bottom + Rail * 0.5f, middle, Top - Rail * 0.5f })
                Timber(s, t, Frame.At(-Wide * 0.5f, y, 0f), new Vector3(Wide - Rail * 2f, Rail, Thick - 0.02f), 0);
            Panel(s, t, Bottom + Rail, middle - Rail * 0.5f);
            Panel(s, t, middle + Rail * 0.5f, Top - Rail);
            foreach (int side in new[] { -1, 1 })
            {
                foreach (float y in new[] { Bottom + Rail * 0.5f, Top - Rail * 0.5f })
                {
                    DarkwoodIron.Strap(s, t, y, 1.02f, 0.085f, Thick * 0.5f, side);
                    DarkwoodIron.Plate(s, t, -0.085f, y, new Vector2(0.13f, 0.19f), Thick * 0.5f, side);
                }
                DarkwoodIron.Ring(s, t, -Wide + Rail * 0.5f, middle - 0.03f, 0.075f, Thick * 0.5f, side);
            }
            s.Collider(Frame.At(-Wide * 0.5f, (Bottom + Top) * 0.5f, 0f), new Vector3(Wide, Top - Bottom, Thick), true);
        }

        private static void Timber(Shape s, Timber t, Frame at, Vector3 size, int grain) =>
            Joinery.Squared(s, Frame.Identity, at, size, t.Board, grain, 0.02f);

        // Tarred boards on the slant between two rails, their sawn ends sunk in the frame round them.
        private static void Panel(Shape s, Timber t, float bottom, float top)
        {
            const float left = -Wide + Rail - 0.03f, right = -Rail + 0.03f, sunk = 0.03f, board = 0.235f;
            Frame turned = Frame.At((left + right) * 0.5f, (bottom + top) * 0.5f, 0f).TurnZ(45f);
            Saw[] round =
            {
                new Saw(left, 0f, new Vector3(-1f, 0f, 0f)), new Saw(right, 0f, new Vector3(1f, 0f, 0f)),
                new Saw(0f, bottom - sunk, new Vector3(0f, -1f, 0f)), new Saw(0f, top + sunk, new Vector3(0f, 1f, 0f)),
            };
            for (int i = -3; i <= 3; i++)
                Joinery.Board(s, Frame.Identity, turned.Move(board * i, 0f, s.Vary(-0.006f, 0.006f)), new Vector3(board, 2f, 0.075f), t.Frame, round);
        }
    }
}
