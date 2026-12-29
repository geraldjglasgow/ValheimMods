using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The doors of the stone tiers: a doorway of the tier's own stone, as thick as its walls, and in the middle of it a leaf
    /// of heavy boards under bands of the tier's metal. The boards are of the wood the player has by then: brown timber in
    /// plain stone, the dvergr's pale boards in black marble, ashwood in grausten.
    /// </summary>
    public static class StoneDoor
    {
        private const float Jamb = 0.26f, Thick = 0.13f, Threshold = 0.07f;

        // The hinge stands this far out from the stone, so the open leaf lies beside the jamb and not in it.
        private const float Off = 0.15f;

        private static readonly Dictionary<Tier, Tier> boards = new Dictionary<Tier, Tier>
        {
            [Tier.Stone] = Tier.Darkwood, [Tier.Marble] = Tier.Yggdrasil, [Tier.Grausten] = Tier.Ashwood,
        };

        /// <summary>The wood its leaves are made of.</summary>
        public static Swatch Boards(Mason m) => Timber.Of(boards[m.Tier]).Board;

        /// <summary>How thick the tier's walls are.</summary>
        public static float Deep(Mason m) => m.Tier == Tier.Grausten ? 0.46f : 1f;

        public static void Build(Shape s, Mason m, DoorPlan plan)
        {
            bool tall = plan.Head > 1.5f;
            float inside = plan.Half - Jamb, lintel = plan.Head - (tall ? 0.45f : 0.2f), deep = Deep(m), floor = DoorPlan.Foot + Threshold;
            foreach (float side in new[] { 1f, -1f })
                StoneWork.Upright(s, m, side, plan.Half, Jamb, DoorPlan.Foot, lintel, deep);
            StoneWork.Lintel(s, m, plan.Half, lintel, plan.Head, deep, tall);
            StoneWork.Slab(s, m, Frame.At(0f, DoorPlan.Foot + Threshold * 0.5f, 0f), new Vector3(inside * 2f + 0.04f, Threshold - 0.004f, deep * 0.92f));
            if (m.Sawn)
                StoneWork.Trim(s, m, inside, DoorPlan.Foot, lintel, deep);
            plan.Solid(s, inside, lintel, deep, false);
            // Rough stone is uneven: there the leaf's edges stand deeper in it.
            float sunk = m.Sawn ? DoorPlan.Lap : 0.03f, free = plan.Pair ? 0f : -inside - sunk;
            plan.Hang(s, inside - Off, leaf => Leaf(leaf, m, free - inside + Off, Off + sunk, floor - DoorPlan.Lap * 2f, lintel + DoorPlan.Lap));
            StoneWork.Snaps(s, m, plan);
        }

        // In the hinge's frame, from its free edge (left) to its heel behind the hinge.
        private static void Leaf(Shape s, Mason m, float left, float right, float bottom, float top)
        {
            Planks(s, m, left, right, bottom, top, Thick);
            int bands = Mathf.Max(2, Mathf.RoundToInt((top - bottom) / 0.75f));
            foreach (int side in new[] { 1, -1 })
            {
                for (int i = 0; i < bands; i++)
                {
                    float y = Mathf.Lerp(bottom + 0.26f, top - 0.32f, i / (bands - 1f));
                    LeafIron.Band(s, m.Iron, left + 0.015f, right - 0.015f, y, 0.12f, Thick * 0.5f, side);
                }
                LeafIron.Ring(s, m.Iron, left + 0.17f, 0f, 0.085f, Thick * 0.5f, side);
            }
            s.Collider(Frame.At((left + right) * 0.5f, (bottom + top) * 0.5f, 0f), new Vector3(right - left, top - bottom, Thick), true);
        }

        /// <summary>Upright boards from left to right.</summary>
        public static void Planks(Shape s, Mason m, float left, float right, float bottom, float top, float thick)
        {
            int count = Mathf.Max(2, Mathf.RoundToInt((right - left) / 0.3f));
            float wide = (right - left) / count;
            for (int i = 0; i < count; i++)
            {
                Frame at = Frame.At(left + wide * (i + 0.5f), (bottom + top) * 0.5f, s.Vary(-0.006f, 0.006f));
                Joinery.Board(s, Frame.Identity, at, new Vector3(wide, top - bottom, thick), Boards(m));
            }
        }
    }
}
