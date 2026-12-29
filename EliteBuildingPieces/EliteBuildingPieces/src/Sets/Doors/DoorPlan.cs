using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// How big a door is and where its parts go, whatever it is made of: 2 m wide with one leaf or 4 m with two, its foot a
    /// metre under the pivot as the game's wood door and wood gate have it. It gives the snap points, the still colliders and
    /// the hinges, so every material of a size stands in the same place and mixes with the others.
    /// </summary>
    public readonly struct DoorPlan
    {
        public const float Foot = -1f;

        /// <summary>How far a shut leaf's edge stands in the frame round it: no light comes through.</summary>
        public const float Lap = 0.004f;

        // A player is 1.85 m tall and stands on a floor's boards: a lower lintel would stop them, so it only looks solid.
        private const float Walkable = 1f;

        private DoorPlan(float half, float high)
        {
            (Half, Head) = (half, high + Foot);
        }

        /// <summary>Half its width, and the height of its top.</summary>
        public float Half { get; }
        public float Head { get; }

        /// <summary>It has two leaves that meet in its middle.</summary>
        public bool Pair => Half > 1.5f;

        public static DoorPlan Small => new DoorPlan(1f, 2f);
        public static DoorPlan Large(float high) => new DoorPlan(1f, high);
        public static DoorPlan Double(float high) => new DoorPlan(2f, high);

        /// <summary>How wide a leaf is that hangs this far from the middle: to the other side, or to the middle.</summary>
        public float LeafWide(float hinge) => Pair ? hinge : hinge * 2f;

        /// <summary>
        /// Hangs the leaf (shaped in its hinge's own frame, reaching toward -x) at the right side, and in a double door a
        /// second one turned round at the left, as a player would set two gates against each other.
        /// </summary>
        public void Hang(Shape s, float hinge, Action<Shape> leaf)
        {
            leaf(s.Node(Swing.Right, Frame.At(hinge, 0f, 0f)));
            if (Pair)
                leaf(s.Node("left_side", Frame.At(-hinge, 0f, 0f).TurnY(180f)).Node(Swing.Left, Frame.Identity));
        }

        /// <summary>Snap points at both ends, every 2 m up and at the top, on these depths.</summary>
        public void Snaps(Shape s, params float[] depths)
        {
            foreach (float x in new[] { Half, -Half })
            {
                foreach (float z in depths)
                {
                    s.Snap("top", x, Head, z);
                    for (float y = Foot + 2f; y < Head - 0.5f; y += 2f)
                        s.Snap("mid", x, y, z);
                    s.Snap("bottom", x, Foot, z);
                }
            }
        }

        /// <summary>
        /// What of the frame one bumps into: the posts from here outward, the lintel where nobody's head reaches it, and a
        /// strip under the threshold, too low to step over, for the door's hold on what it stands on.
        /// </summary>
        public void Solid(Shape s, float inside, float lintel, float deep, bool leaky = true)
        {
            foreach (float side in new[] { 1f, -1f })
                s.Collider(Frame.At(side * (Half + inside) * 0.5f, (Head + Foot) * 0.5f, 0f), new Vector3(Half - inside, Head - Foot, deep), leaky);
            if (lintel > Walkable && lintel < Head)
                s.Collider(Frame.At(0f, (Head + lintel) * 0.5f, 0f), new Vector3(Half * 2f, Head - lintel, deep), leaky);
            s.Collider(Frame.At(0f, Foot + 0.01f, 0f), new Vector3(Half * 2f, 0.02f, deep), leaky);
        }

        /// <summary>A leaf's collider, in its hinge's frame.</summary>
        public static void LeafSolid(Shape leaf, float wide, float bottom, float top, float thick) =>
            leaf.Collider(Frame.At(-wide * 0.5f, (bottom + top) * 0.5f, 0f), new Vector3(wide, top - bottom, thick), true);
    }
}
