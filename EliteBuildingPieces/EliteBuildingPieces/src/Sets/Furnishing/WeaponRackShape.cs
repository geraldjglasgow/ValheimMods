using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// The weapon rack's look: a standing oak frame, 2 m wide, its front toward -z. Weapons stand upright in the
    /// trough and lean back between pegs on two rails. Each place is a node (<c>slot_0</c>..) at the trough, leaning as
    /// the weapons do, with the box a player looks at to use it (<see cref="WeaponRack"/>).
    /// </summary>
    public static class WeaponRackShape
    {
        public const int Slots = 6;
        public const string SlotName = "slot_";

        private const float Pitch = 0.3f, Lean = 5f, Foot = 0.27f, FootZ = -0.07f, Post = 0.93f;

        public static void Rack(Shape s)
        {
            Frame plane = Frame.At(0f, Foot, FootZ).TurnX(Lean);
            foreach (float x in new[] { -Post, Post })
                Side(s, x);
            s.Beam(new Vector3(-0.87f, 0.19f, -0.135f), new Vector3(0.87f, 0.19f, -0.135f), 0.15f, 0.34f, FurnishingSwatches.LightOak, 0.02f);
            s.Beam(new Vector3(-0.87f, 0.26f, -0.285f), new Vector3(0.87f, 0.26f, -0.285f), 0.16f, 0.05f, FurnishingSwatches.DarkOak, 0.015f);
            s.Beam(new Vector3(-0.88f, 1.58f, 0.082f), new Vector3(0.88f, 1.58f, 0.082f), 0.13f, 0.07f, FurnishingSwatches.DarkOak, 0.02f);
            Rail(s, plane, 0.42f);
            Rail(s, plane, 1.1f);
            for (int i = 0; i < Slots; i++)
                Slot(s, plane, i);
            s.Collider(Frame.At(0f, 0.85f, 0.05f), new Vector3(2f, 1.7f, 0.14f));
            s.Collider(Frame.At(0f, 0.15f, -0.025f), new Vector3(2f, 0.3f, 0.65f));
        }

        // A post on a foot, its head cut to a low point, with a brace behind.
        private static void Side(Shape s, float x)
        {
            Vector3 size = new Vector3(0.14f, 1.72f, 0.15f);
            Solid post = Solid.Box(size).Bevel(size, 0.02f);
            post.Cut(new Vector3(0f, 0.86f, 0f), new Vector3(0f, 1f, 0.7f)).Cut(new Vector3(0f, 0.86f, 0f), new Vector3(0f, 1f, -0.7f));
            s.Add(post, Frame.At(x, 0.86f, 0.05f), FurnishingSwatches.DarkOak);
            s.Beam(new Vector3(x, 0.07f, -0.35f), new Vector3(x, 0.07f, 0.3f), 0.139f, 0.14f, FurnishingSwatches.DarkOak, 0.025f);
            s.Beam(new Vector3(x, 0.12f, 0.27f), new Vector3(x, 0.62f, 0.08f), 0.08f, 0.08f, FurnishingSwatches.LightOak, 0.015f);
        }

        // A rail behind the plane the weapons lean on, its pegs reaching out between them.
        private static void Rail(Shape s, Frame plane, float up)
        {
            Frame rail = plane.Move(0f, up, 0.045f);
            s.Box(rail, new Vector3(1.75f, 0.13f, 0.09f), FurnishingSwatches.LightOak, 0, 0.018f);
            for (int i = 0; i < Slots; i++)
            {
                foreach (float side in new[] { -0.08f, 0.08f })
                {
                    Frame peg = rail.Move(Across(i) + side, 0f, 0f);
                    s.Log(peg.Point(new Vector3(0f, 0f, -0.03f)), peg.Point(new Vector3(0f, 0.025f, -0.16f)), 0.019f, 0.016f, FurnishingSwatches.DarkOak, 6);
                }
            }
        }

        private static void Slot(Shape s, Frame plane, int i)
        {
            Shape slot = s.Node(SlotName + i, plane.Move(Across(i), 0f, 0f));
            slot.Collider(Frame.At(0f, 0.72f, -0.12f), new Vector3(Pitch, 1.5f, 0.24f));
        }

        private static float Across(int slot) => (slot - (Slots - 1) * 0.5f) * Pitch;
    }
}
