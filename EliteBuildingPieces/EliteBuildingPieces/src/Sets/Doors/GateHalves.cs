using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Darkwood;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// Double doors out of the game's own gates. Its wood, darkwood and Timberwood gates are 2 m wide with one post, and the
    /// arch of the last two rises to their open side: each is half of a gateway. Two of them set against each other are
    /// the whole one, in the game's meshes, with leaves that open together.
    /// </summary>
    public static class GateHalves
    {
        // Where each gate has its leaf's hinge, across from its middle.
        private const float Hinge = 0.686f, LeafAt = -0.701f;

        /// <summary>The wood gate, 3 m high. Its pivot is a metre up, like ours. The bronze straps are ours.</summary>
        public static void Wood(Shape s, Timber t, DoorPlan plan)
        {
            const float post = 0.3f;
            foreach (float side in new[] { 1f, -1f })
            {
                Vector3 at = new Vector3(side * (plan.Half - post * 0.5f), (plan.Head + DoorPlan.Foot) * 0.5f, 0f);
                Frame upright = new Frame(at, new Vector3(0f, 0f, -1f), new Vector3(1f, 0f, 0f), new Vector3(0f, -1f, 0f));
                s.Borrow("wood_gate", "New/plank (3)", upright, new Vector3(0.5f, post, plan.Head - DoorPlan.Foot));
            }
            plan.Solid(s, plan.Half - post, plan.Head, 0.5f);
            plan.Hang(s, 1f + Hinge, leaf => WoodLeaf(leaf, t, plan));
            plan.Snaps(s, 0f);
        }

        private static void WoodLeaf(Shape s, Timber t, DoorPlan plan)
        {
            const float wide = 1.68f, thick = 0.09f;
            s.Borrow("wood_gate", "door/plank (1)", Frame.Identity, Vector3.one);
            foreach (int side in new[] { 1, -1 })
            {
                foreach (float y in new[] { -0.89f, 1.88f })
                    DarkwoodIron.Strap(s, t, y, 0.95f, 0.085f, thick, side);
                LeafIron.Ring(s, t.Iron, 0.13f - wide, 0.02f, 0.08f, thick, side);
            }
            DoorPlan.LeafSolid(s, wide, DoorPlan.Foot, plan.Head, 0.2f);
        }

        /// <summary>The darkwood gate, 4 m high under its arch.</summary>
        public static void Darkwood(Shape s, Timber t, DoorPlan plan)
        {
            const float meet = 0.022f;
            foreach (Frame side in Sides(0f))
                s.Borrow("darkwood_gate", "New/high", side, Vector3.one);
            plan.Solid(s, plan.Half - 0.3f, plan.Head - 0.24f, 0.44f);
            Shoulders(s, plan, 2.35f, 0.32f);
            plan.Hang(s, 1f + Hinge + meet, leaf => ArchedLeaf(leaf, "darkwood_gate", 1.3f, 2.4f, 0.17f));
            plan.Snaps(s, 0f);
        }

        /// <summary>The Timberwood gate, 6 m high under its arch. Its posts stand out a little beyond its snap points, as the game's do.</summary>
        public static void Timberwood(Shape s, Timber t, DoorPlan plan)
        {
            const float meet = 0.03f;
            foreach (Frame side in Sides(0.017f))
                s.Borrow("stave_gate", "New/high", side, Vector3.one);
            foreach (float side in new[] { 1f, -1f })
                s.Collider(Frame.At(side * 2.13f, (plan.Head + DoorPlan.Foot) * 0.5f, 0f), new Vector3(0.28f, plan.Head - DoorPlan.Foot, 0.66f), true);
            plan.Solid(s, plan.Half - 0.3f, plan.Head - 0.32f, 0.66f);
            Shoulders(s, plan, 4.2f, 0.32f);
            plan.Hang(s, 1f + Hinge + meet, leaf => ArchedLeaf(leaf, "stave_gate", 3f, 4.1f, 0.2f));
            plan.Snaps(s, 0f);
        }

        // The game's gates stand on their pivots: half a gateway to the right of the middle, and the other half turned round.
        private static Frame[] Sides(float apart) => new[]
        {
            Frame.At(1f + apart, DoorPlan.Foot, 0f), Frame.At(-1f - apart, DoorPlan.Foot, 0f).TurnY(180f),
        };

        // What fills the corners over the arch: a block in each, and one leaning along the arch at this height.
        private static void Shoulders(Shape s, DoorPlan plan, float y, float deep)
        {
            foreach (float side in new[] { 1f, -1f })
            {
                s.Collider(Frame.At(side * 1.25f, y, 0f).TurnZ(side * -41f), new Vector3(1.5f, 0.4f, deep), true);
                s.Collider(Frame.At(side * 1.5f, (y + 0.25f + plan.Head) * 0.5f, 0f), new Vector3(0.5f, plan.Head - y - 0.25f, deep), true);
            }
        }

        // The leaf's box to where its arch springs, and a narrower one under the arch.
        private static void ArchedLeaf(Shape s, string gate, float spring, float top, float thick)
        {
            const float wide = 1.7f, high = 0.95f;
            s.Borrow(gate, "door/high", Frame.At(LeafAt, DoorPlan.Foot, 0f), Vector3.one);
            DoorPlan.LeafSolid(s, wide, DoorPlan.Foot, spring, thick);
            s.Collider(Frame.At(high * 0.5f - wide, (spring + top) * 0.5f, 0f), new Vector3(high, top - spring, thick), true);
        }
    }
}
