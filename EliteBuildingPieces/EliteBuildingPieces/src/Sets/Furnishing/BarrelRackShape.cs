using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// The mead barrel rack's look: three of the game's hooped barrels lying in a timber cradle 2 m wide, two below and
    /// one in the hollow between them, their tapped ends toward -z, and a bucket under a tap.
    /// </summary>
    public static class BarrelRackShape
    {
        private const float Apart = 0.44f, Low = 0.68f, High = 1.38f, Lid = -0.5f, Cradle = 0.3f;

        public static void Rack(Shape s)
        {
            Barrel(s, -Apart, Low, 20f);
            Barrel(s, Apart, Low, 140f);
            Barrel(s, 0f, High, 260f);
            foreach (float z in new[] { -Cradle, Cradle })
                End(s, z);
            foreach (float x in new[] { -0.92f, 0.92f })
                s.Beam(new Vector3(x, 0.62f, -Cradle), new Vector3(x, 0.62f, Cradle), 0.09f, 0.1f, FurnishingSwatches.LightOak, 0.015f);
            s.Borrow("bucket", "default", Frame.At(-Apart, 0.165f, Lid - 0.12f).TurnY(35f), new Vector3(0.45f, 0.45f, 0.45f));
            s.Collider(Frame.At(0f, 0.62f, 0f), new Vector3(2f, 1.24f, 1f));
            s.Collider(Frame.At(0f, High, 0f), new Vector3(0.78f, 0.84f, 1f));
        }

        private static void Barrel(Shape s, float x, float y, float turned)
        {
            s.Borrow("barrell", "default", Frame.At(x, y, 0f).TurnX(-90f).TurnY(turned), Vector3.one);
            Tap(s, new Vector3(x, y - 0.24f, Lid));
        }

        // A spout with a cross handle on a plug in the lid.
        private static void Tap(Shape s, Vector3 at)
        {
            s.Log(at + new Vector3(0f, 0f, 0.06f), at + new Vector3(0f, 0f, -0.03f), 0.05f, 0.045f, FurnishingSwatches.DarkOak, 8);
            s.Log(at, at + new Vector3(0f, 0f, -0.15f), 0.024f, 0.024f, FurnishingSwatches.Forged, 6);
            s.Log(at + new Vector3(0f, 0.01f, -0.13f), at + new Vector3(0f, -0.07f, -0.13f), 0.022f, 0.018f, FurnishingSwatches.Forged, 6);
            s.Log(at + new Vector3(0f, 0f, -0.08f), at + new Vector3(0f, 0.08f, -0.08f), 0.014f, 0.014f, FurnishingSwatches.Forged, 6);
            s.Box(Frame.At(at + new Vector3(0f, 0.085f, -0.08f)), new Vector3(0.11f, 0.03f, 0.03f), FurnishingSwatches.LightOak, 0, 0.006f);
        }

        // One end of the cradle: a sill, a post at each side, and wedges that hold the barrels.
        private static void End(Shape s, float z)
        {
            s.Beam(new Vector3(-1f, 0.12f, z), new Vector3(1f, 0.12f, z), 0.24f, 0.16f, FurnishingSwatches.DarkOak, 0.025f);
            foreach (float x in new[] { -0.92f, 0.92f })
                s.Beam(new Vector3(x, 0.2f, z), new Vector3(x, 0.98f, z), 0.13f, 0.13f, FurnishingSwatches.DarkOak, 0.02f);
            Wedge(s, 0f, z, 0.3f, true, true);
            Wedge(s, -0.7f, z, 0.17f, false, true);
            Wedge(s, 0.7f, z, 0.17f, true, false);
        }

        private static void Wedge(Shape s, float x, float z, float half, bool left, bool right)
        {
            Vector3 size = new Vector3(half * 2f, 0.24f, 0.1f);
            Solid block = Solid.Box(size);
            if (left)
                block.Cut(new Vector3(-half * 0.25f, 0.12f, 0f), new Vector3(-1f, 0.95f, 0f));
            if (right)
                block.Cut(new Vector3(half * 0.25f, 0.12f, 0f), new Vector3(1f, 0.95f, 0f));
            s.Add(block, Frame.At(x, 0.35f, z), FurnishingSwatches.LightOak, 0);
        }
    }
}
