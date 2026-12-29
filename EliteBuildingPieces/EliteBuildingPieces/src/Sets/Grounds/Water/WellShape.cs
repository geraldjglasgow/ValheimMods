using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crossings;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// The well: two courses of rough stone and a coping round a dark shaft, two posts that carry a small plank roof, and
    /// between them the windlass (<see cref="Drum"/>, turned by <see cref="WellDraw"/>) whose rope (<see cref="Line"/>) lets
    /// the bucket (<see cref="Bucket"/>) down to the water. Its origin is on the ground in the middle.
    /// </summary>
    public static class WellShape
    {
        public const string Drum = "drum", Line = "line", Bucket = "bucket";

        /// <summary>The windlass's height, how far its rope hangs beside its middle, and the bucket's rest and the water's height.</summary>
        public const float Axle = 1.62f, DrumRadius = 0.12f, Rest = 0.98f, WaterLevel = 0.42f;

        /// <summary>The rope's length as it is drawn; <see cref="WellDraw"/> stretches it to the bucket.</summary>
        public const float LineLong = 1f;

        private const float Inner = 0.66f, Outer = 1f, Course = 0.36f, Coping = 0.15f, PostX = 0.84f, Eaves = 2.02f, Ridge = 2.72f, RoofHalf = 0.98f;
        private static readonly Look Pail = Look.Of("bucket", "buket");

        public static void Build(Shape s)
        {
            Mason stone = Mason.Of(Tier.Stone);
            StoneRing.Course(s, stone, new Vector2(Inner, Outer), -0.12f, Course + 0.12f, 5, 0f, 0f, Unseen.Head | Unseen.Back);
            StoneRing.Course(s, stone, new Vector2(Inner, Outer - 0.02f), Course, Course, 5, 36f, 0f, Unseen.Head);
            StoneRing.Course(s, stone, new Vector2(Inner - 0.04f, Outer + 0.07f), Course * 2f - 0.01f, Coping, 4, 20f);
            Pool.Lay(s, Pool.Node, Inner + 0.06f, WaterLevel, 0.1f);
            foreach (float x in new[] { -PostX, PostX })
                Post(s, x);
            Roof(s);
            Windlass(s.Node(Drum, Frame.At(0f, Axle, 0f)));
            Ropes.Lay(s.Node(Line, Frame.At(0f, Axle, -DrumRadius)), new[] { Vector3.zero, new Vector3(0f, LineLong * -0.5f, 0f), new Vector3(0f, -LineLong, 0f) }, 0.024f, 5);
            Pails(s.Node(Bucket, Frame.At(0f, Rest, -DrumRadius)));
            Solid(s);
        }

        private static void Post(Shape s, float x)
        {
            s.Beam(new Vector3(x, 0.5f, 0f), new Vector3(x, Ridge - 0.12f, 0f), 0.17f, 0.17f, Swatches.Plank, 0.022f);
            foreach (float z in new[] { -1f, 1f })
                s.Beam(new Vector3(x, 1.86f, z * 0.05f), new Vector3(x, 2.24f, z * 0.62f), 0.1f, 0.11f, Swatches.Plank, 0.016f, new Vector3(1f, 0f, 0f));
        }

        // Two slopes of boards on rafters, a ridge board over their joint.
        private static void Roof(Shape s)
        {
            float slope = Mathf.Atan2(Ridge - Eaves, RoofHalf) * Mathf.Rad2Deg, along = Mathf.Sqrt((Ridge - Eaves) * (Ridge - Eaves) + RoofHalf * RoofHalf);
            foreach (float side in new[] { 0f, 180f })
            {
                Frame face = Frame.At(0f, Ridge, 0f).TurnY(side).TurnX(slope).Move(0f, 0f, along * 0.5f);
                foreach (float x in new[] { -PostX, PostX })
                    s.Box(face.Move(x, -0.085f, 0f), new Vector3(0.12f, 0.11f, along - 0.06f), Swatches.Plank, 2, 0.015f);
                const int boards = 6;
                for (int i = 0; i < boards; i++)
                {
                    float x = (i + 0.5f) / boards * 2.36f - 1.18f, longer = s.Vary(-0.05f, 0.04f);
                    s.Box(face.Move(x, s.Vary(-0.008f, 0.008f), longer * 0.5f), new Vector3(2.36f / boards + 0.004f, 0.065f, along + longer), Swatches.Plank, 2, 0.012f);
                }
                s.Collider(face, new Vector3(2.36f, 0.09f, along));
            }
            foreach (float z in new[] { -1f, 1f })
                s.Box(Frame.At(0f, Ridge + 0.025f, 0f).TurnX(z * slope).Move(0f, 0.028f, z * 0.08f), new Vector3(2.44f, 0.05f, 0.18f), Swatches.Plank, 0, 0.012f);
        }

        // The drum round its own middle, along x: the rope wound on it, and the crank outside the right post.
        private static void Windlass(Shape w)
        {
            w.Log(new Vector3(-PostX - 0.16f, 0f, 0f), new Vector3(PostX + 0.2f, 0f, 0f), 0.05f, 0.05f, Swatches.Bark, 7);
            w.Log(new Vector3(-PostX + 0.13f, 0f, 0f), new Vector3(PostX - 0.13f, 0f, 0f), DrumRadius - 0.01f, DrumRadius - 0.01f, Swatches.Bark, 9);
            Ropes.Wind(w, Frame.At(0.05f, 0f, 0f).TurnZ(90f), DrumRadius + 0.018f, 0.03f, 6);
            Vector3 hub = new Vector3(PostX + 0.17f, 0f, 0f), end = hub + new Vector3(0f, -0.32f, 0f);
            w.Beam(hub + new Vector3(0f, 0.05f, 0f), end, 0.05f, 0.05f, Swatches.Iron, 0.01f);
            w.Log(end + new Vector3(-0.03f, 0.03f, 0f), end + new Vector3(0.24f, 0.03f, 0f), 0.034f, 0.03f, Swatches.Bark, 7);
        }

        // The game's own pail, small, its handle up to the rope.
        private static void Pails(Shape b)
        {
            const float size = 0.56f, rim = 0.02f;
            b.Borrow("bucket", "default", Frame.At(0f, rim - 0.3125f * size - 0.14f, 0f), new Vector3(size, size, size), Pail);
            Vector3[] handle = new Vector3[7];
            for (int i = 0; i < handle.Length; i++)
            {
                float a = Mathf.PI * i / (handle.Length - 1);
                handle[i] = new Vector3(Mathf.Cos(a) * 0.185f, Mathf.Sin(a) * 0.17f - 0.16f, 0f);
            }
            b.Sweep(handle, _ => 0.014f, Swatches.Iron, 5);
            Ropes.Knot(b, new Vector3(0f, 0.02f, 0f), new Vector3(0f, 1f, 0f), 0.04f);
        }

        private static void Solid(Shape s)
        {
            StoneRing.Colliders(s, new Vector2(Inner, Outer), 0f, Course * 2f + Coping, 8);
            s.Collider(Frame.At(0f, WaterLevel * 0.5f - 0.02f, 0f), new Vector3(Inner * 1.9f, WaterLevel - 0.06f, Inner * 1.9f));
            foreach (float x in new[] { -PostX, PostX })
                s.Collider(Frame.At(x, 1.7f, 0f), new Vector3(0.17f, 1.8f, 0.17f), true);
            s.Collider(Frame.At(0f, Axle, 0f), new Vector3(PostX * 2f, 0.2f, 0.2f), true);
            foreach (float x in new[] { -1f, 1f })
            {
                s.Snap("bottom", x, 0f, 1f);
                s.Snap("bottom", x, 0f, -1f);
            }
            s.Snap("center", 0f, 0f, 0f);
        }
    }
}
