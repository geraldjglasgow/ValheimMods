using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Timberwood;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The livestock gate's shape: two posts and a pair of low barred leaves between them, on the roundpole gate's height and
    /// snap points, so it stands in any fence. All wood, no metal: it is for the first boar pen. The leaves are only looks;
    /// one still collider between the posts is what <see cref="LivestockGate"/> works with.
    /// </summary>
    public static class LivestockShape
    {
        /// <summary>The leaves: their nodes' names.</summary>
        public const string Left = "leaf_left", Right = "leaf_right";

        /// <summary>Half the way through between the posts.</summary>
        public const float Inside = 0.84f;

        private const float Post = 0.16f, High = 0.62f, Top = 0.4f, Low = -0.82f, Thick = 0.08f;

        public static void Build(Shape s, Timber t)
        {
            foreach (float side in new[] { 1f, -1f })
            {
                float x = side * (Inside + Post * 0.5f);
                if (t.Tier == Tier.Timberwood)
                    Staves.Post(s, x, DoorPlan.Foot - 0.12f, Post, High - DoorPlan.Foot + 0.12f, Post + 0.04f);
                else
                    t.Post(s, new Vector3(x, DoorPlan.Foot - 0.12f, 0f), new Vector3(x, High, 0f), Post, Post + 0.04f, 0.022f);
                s.Collider(Frame.At(x, (High + DoorPlan.Foot) * 0.5f, 0f), new Vector3(Post, High - DoorPlan.Foot, Post + 0.04f), true);
                s.Snap("top", side, 1f, 0f);
                s.Snap("bottom", side, DoorPlan.Foot, 0f);
            }
            s.Collider(Frame.At(0f, (Top + DoorPlan.Foot) * 0.5f, 0f), new Vector3(Inside * 2f, Top - DoorPlan.Foot, 0.18f), true);
            Leaf(s.Node(Right, Frame.At(Inside, 0f, 0f)), t, -1f);
            Leaf(s.Node("left_side", Frame.At(-Inside, 0f, 0f).TurnY(180f)).Node(Left, Frame.Identity), t, 1f);
        }

        // In its hinge's frame, reaching toward -x: an upright at each end, four bars, and on the front (this way along z) the
        // brace that carries the free end.
        private static void Leaf(Shape s, Timber t, float front)
        {
            const float wide = Inside - 0.012f, heel = -0.055f, free = 0.05f - wide;
            Upright(s, t, heel, Low - 0.06f, Top + 0.05f);
            Upright(s, t, free, Low, Top);
            for (int i = 0; i < 4; i++)
            {
                float y = Mathf.Lerp(Low + 0.12f, Top - 0.1f, i / 3f) + s.Vary(-0.012f, 0.012f);
                Bar(s, t, new Vector3(heel, y, 0f), new Vector3(free, y + s.Vary(-0.01f, 0.01f), 0f), 0.1f, Thick * 0.72f);
            }
            float z = front * (Thick * 0.5f + 0.012f);
            Bar(s, t, new Vector3(heel - 0.02f, Low + 0.13f, z), new Vector3(free + 0.02f, Top - 0.11f, z), 0.09f, 0.04f);
        }

        private static void Upright(Shape s, Timber t, float x, float bottom, float top) =>
            t.Post(s, new Vector3(x, bottom, 0f), new Vector3(x, top, 0f), t.Round ? 0.1f : 0.095f, t.Round ? 0.1f : Thick + 0.02f, 0.016f);

        private static void Bar(Shape s, Timber t, Vector3 a, Vector3 b, float high, float deep)
        {
            if (t.Round)
                s.Log(a, b, high * 0.52f, high * 0.46f, t.Frame, 7);
            else
                s.Beam(a, b, high, deep, t.Board, 0.013f);
        }
    }
}
