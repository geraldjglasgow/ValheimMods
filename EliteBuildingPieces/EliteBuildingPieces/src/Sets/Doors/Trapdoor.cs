using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Darkwood;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The trapdoor's shape: a 2 m floor at the wood floor's height and on its snap points, a hole 1.2 m square toward its
    /// back (a player is a metre wide), a hatch that lies level with the boards, and a ladder hung under the floor in front
    /// of the hole, clear of it. <see cref="Hatch"/> lifts the hatch, <see cref="HatchLadder"/> takes a player up and down.
    /// </summary>
    public static class Trapdoor
    {
        /// <summary>The moving hatch and the ladder: their nodes' names.</summary>
        public const string Leaf = "hatch", Ladder = "ladder";

        /// <summary>The ladder's foot, under the floor.</summary>
        public const float LadderFoot = -1.9f;

        // The hole: half its width, its front and its back edge; the back one carries the hinges.
        private const float Half = 0.6f, Front = -0.3f, Back = 0.9f, Curb = 0.1f;
        private const float Top = 0.081f, Thick = 0.1f, Joist = 0.14f;

        public static void Build(Shape s, Timber t)
        {
            Swatch heavy = Heavy.Of(t);
            foreach (float side in new[] { 1f, -1f })
            {
                Boards(s, t, side > 0f ? Half + Curb : -1f, side > 0f ? 1f : -Half - Curb, -1f, 1f, 1);
                Beam(s, heavy, Frame.At(side * (Half + Curb * 0.5f), 0f, (Front + Back) * 0.5f).TurnY(90f), Back - Front + 0.02f);
                s.Collider(Frame.At(side * (1f + Half) * 0.5f, 0.032f, (1f + Front) * 0.5f), new Vector3(1f - Half, 0.13f, 1f - Front), true);
                foreach (float x in new[] { 1f, -1f })
                    s.Snap("corner", x, 0f, side);
            }
            Boards(s, t, -Half - Curb, Half + Curb, -1f, Front - Curb, 5);
            foreach (float z in new[] { Front - Curb * 0.5f, Back + Curb * 0.5f })
                Beam(s, heavy, Frame.At(0f, 0f, z), (Half + Curb) * 2f);
            Beam(s, heavy, Frame.At(0f, -0.1f, -0.94f), 2f - Joinery.Short * 2f);
            s.Collider(Frame.At(0f, 0.032f, (Front - 1f) * 0.5f), new Vector3(2f, 0.13f, 1f + Front), true);
            s.Collider(Frame.At(0f, 0.032f, (Back + 1f) * 0.5f), new Vector3(Half * 2f, 0.13f, 1f - Back), true);
            Lid(s.Node(Leaf, Frame.At(0f, Top, Back)), t, heavy);
            Rungs(s.Node(Ladder, Frame.At(0f, 0f, Front - Curb * 0.5f)), t);
        }

        // Floor boards from front to back, their faces a little uneven.
        private static void Boards(Shape s, Timber t, float left, float right, float front, float back, int count)
        {
            float wide = (right - left) / count;
            for (int i = 0; i < count; i++)
            {
                Frame at = Frame.At(left + wide * (i + 0.5f), Top - Thick * 0.5f - s.Vary(0f, 0.006f), (front + back) * 0.5f).TurnX(90f);
                Joinery.Board(s, Frame.Identity, at, new Vector3(wide, back - front, Thick), t.Board);
            }
        }

        // A timber round the hole, along the frame's x; its top a hair over the boards'.
        private static void Beam(Shape s, Swatch heavy, Frame at, float length) =>
            Joinery.Squared(s, at, Frame.At(0f, Top + 0.004f - Joist * 0.5f, 0f), new Vector3(length, Joist, Curb), heavy, 0, 0.014f);

        // In the hinge's frame, at the floor's face: the hatch lies toward -z, its underside on two battens.
        private static void Lid(Shape s, Timber t, Swatch heavy)
        {
            const float gap = 0.008f, wide = (Half - gap) * 2f, length = Back - Front - gap * 2f, board = wide / 4f, middle = -gap - length * 0.5f;
            for (int i = 0; i < 4; i++)
            {
                Frame at = Frame.At(-wide * 0.5f + board * (i + 0.5f), -0.04f - s.Vary(0f, 0.005f), middle).TurnX(90f);
                Joinery.Board(s, Frame.Identity, at, new Vector3(board, length, 0.08f), t.Board);
            }
            foreach (float z in new[] { -0.2f, 0.2f - length })
                Joinery.Squared(s, Frame.Identity, Frame.At(0f, -0.105f, z), new Vector3(wide - 0.06f, 0.06f, 0.13f), heavy, 0, 0.014f);
            // The doors' straps and ring, laid flat: their own x runs along the hatch from its hinge, their -z faces up.
            Shape iron = s.Node("iron", new Frame(Vector3.zero, new Vector3(0f, 0f, 1f), new Vector3(-1f, 0f, 0f), new Vector3(0f, -1f, 0f)));
            foreach (float x in new[] { 0.36f, -0.36f })
                DarkwoodIron.Strap(iron, t, x, 0.8f, 0.08f, 0f, -1);
            LeafIron.Ring(iron, t.Iron, 0.17f - length, -0.09f, 0.08f, 0f, -1);
            s.Collider(Frame.At(0f, -0.049f, -(Back - Front) * 0.5f), new Vector3(Half * 2f, 0.13f, Back - Front), true);
        }

        // Two rails and their rungs, hanging from the beam in front of the hole.
        private static void Rungs(Shape s, Timber t)
        {
            const float apart = 0.27f, top = -0.04f;
            foreach (float x in new[] { apart, -apart })
                Heavy.Timber(s, t, new Vector3(x, LadderFoot, 0f), new Vector3(x, top, 0f), 0.09f);
            for (float y = -0.27f; y > LadderFoot + 0.1f; y -= 0.31f)
                s.Box(Frame.At(0f, y, 0f), new Vector3(apart * 2f + 0.02f, 0.055f, 0.065f), t.Board, 0, 0.012f);
            s.Collider(Frame.At(0f, (top + LadderFoot) * 0.5f, 0f), new Vector3(apart * 2f + 0.08f, top - LadderFoot, 0.1f), true);
        }
    }
}
