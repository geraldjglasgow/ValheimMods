using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hearthside
{
    /// <summary>
    /// The stone fireplace: 2 m wide and 2 m tall, its foot on the floor and its back to the wall (+z). A hearthstone, two
    /// stone cheeks round a sooty firebox, a heavy tarred mantel on stone corbels that runs on round both sides, and a hood of
    /// ever narrower courses that ends in the flue the chimney stands on. Its left half is its right half mirrored, stone for
    /// stone, so it looks the same from either side.
    /// </summary>
    public static class FireplaceShape
    {
        /// <summary>The firebox: half its width, its floor and its top, and how deep it goes back.</summary>
        public const float Half = 0.6f, Floor = 0.14f, Top = 1.06f, Back = 0.27f;
        public const float Height = 2f;
        private const float Front = -0.52f, Rear = 0.44f, MantelTop = 1.42f;

        public static void Build(Shape s)
        {
            Hearthstone(s);
            Cheeks(s);
            Firebox(s);
            Mantel(s);
            Hood(s);
            Logs(s);
            Colliders(s);
            foreach (float x in new[] { -1f, 1f })
            {
                s.Snap("bottom", x, 0f, 0.5f);
                s.Snap("bottom", x, 0f, -0.5f);
            }
            Masonry.Stack(s, 0f, Height);
        }

        private static void Hearthstone(Shape s) => Masonry.Slab(s, Frame.At(0f, 0.06f, -0.22f), new Vector3(2.02f, 0.14f, 1.36f));

        private static void Cheeks(Shape s)
        {
            float wide = 0.98f - Half, deep = Rear - Front, tall = Top * 0.5f;
            foreach (float side in new[] { -1f, 1f })
            {
                for (int i = 0; i < 2; i++)
                {
                    // Turned end for end from one course to the next, and mirrored from one side to the other.
                    Frame at = Frame.At(side * (Half + wide * 0.5f), 0.1f + tall * (i + 0.5f), (Front + Rear) * 0.5f);
                    Masonry.Block(s, at, new Vector3(side * wide, tall, i == 0 ? deep : -deep));
                }
            }
        }

        // The dark lining: the back, the two inner sides and the lintel's underside, a finger proud of the stones behind.
        private static void Firebox(Shape s)
        {
            float tall = Top - 0.05f, y = 0.05f + tall * 0.5f;
            s.Box(Frame.At(0f, y, Back + 0.08f), new Vector3(Half * 2f + 0.1f, tall, 0.16f), Masonry.Lining, 0);
            foreach (float side in new[] { -1f, 1f })
                s.Box(Frame.At(side * (Half + 0.02f), y, -0.03f), new Vector3(0.1f, tall, 0.78f), Masonry.Lining, 2, 0.02f);
            s.Box(Frame.At(0f, Top + 0.05f, -0.02f), new Vector3(Half * 2f + 0.1f, 0.1f, 0.86f), Masonry.Lining, 0);
            s.Box(Frame.At(0f, Floor, -0.05f), new Vector3(Half * 2f - 0.06f, 0.05f, 0.62f), Masonry.Cinders, 0, 0.02f);
        }

        private static void Mantel(Shape s)
        {
            foreach (float side in new[] { -1f, 1f })
                s.Box(Frame.At(side * 0.8f, 1.05f, -0.58f), new Vector3(0.26f, 0.2f, 0.26f), Swatches.Stone, 0, 0.05f);
            // A beam across the front between two that run back along the sides, as far out all round.
            const float out_ = 1.08f, front = -0.72f, thick = 0.3f, y = MantelTop - 0.14f;
            s.Beam(new Vector3(-out_, y, front + 0.23f), new Vector3(out_, y, front + 0.23f), 0.28f, 0.46f, Swatches.DarkTimber, 0.035f);
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * (out_ - thick * 0.5f);
                s.Beam(new Vector3(x, y - 0.006f, front + 0.4f), new Vector3(x, y - 0.006f, Rear + 0.03f), thick - 0.012f, 0.268f, Swatches.DarkTimber, 0.035f);
                Masonry.Block(s, Frame.At(side * 0.4f, MantelTop - 0.15f, 0.08f), new Vector3(side * 0.8f, 0.29f, 0.7f));
            }
        }

        // Two courses of leaning blocks, from the mantel's width in to the flue's: a pair with the joint in the middle, and
        // over the joint a middle stone between two sides.
        private static void Hood(Shape s)
        {
            const float top = Height - Masonry.CollarTall;
            float half = MantelTop + (top - MantelTop) * 0.52f;
            const float middle = 0.24f;
            Course(s, MantelTop - 0.02f, half, 0f);
            Course(s, half, top, middle);
            foreach (float side in new[] { -1f, 1f })
                Masonry.Tapered(s, new Vector4(0f, side * middle, HoodFront(half) - 0.01f, Rear), half, new Vector4(0f, side * middle, HoodFront(top) - 0.01f, Rear), top);
            Masonry.Mouth(s, Height);
        }

        private static void Course(Shape s, float low, float high, float joint)
        {
            float a = Lean(low), b = Lean(high);
            foreach (float side in new[] { -1f, 1f })
                Masonry.Tapered(s, new Vector4(side * joint, side * a, HoodFront(low), Rear), low, new Vector4(side * joint, side * b, HoodFront(high), Rear), high);
        }

        private static float Along(float y) => (y - MantelTop) / (Height - Masonry.CollarTall - MantelTop);

        private static float Lean(float y) => Mathf.Lerp(0.92f, 0.46f, Along(y));

        private static float HoodFront(float y) => Mathf.Lerp(-0.56f, -0.44f, Along(y));
        // Charred logs that lie there lit or not.
        private static void Logs(Shape s)
        {
            float y = Floor + 0.1f;
            foreach ((float half, float up, float z, float thick) in new[] { (0.42f, 0f, 0.06f, 0.085f), (0.42f, 0f, -0.14f, 0.085f), (0.32f, 0.135f, -0.04f, 0.075f) })
                s.Log(new Vector3(-half, y + up, z), new Vector3(half, y + up, z), thick, thick, Swatches.Bark, 8);
        }

        // Hollow where the fire burns: the game asks for half a metre of air over it, and a roof somewhere above that.
        private static void Colliders(Shape s)
        {
            float wide = 1f - Half, deep = Rear - Front, z = (Front + Rear) * 0.5f;
            s.Collider(Frame.At(0f, 0.065f, -0.2f), new Vector3(2f, 0.13f, 1.3f));
            foreach (float side in new[] { -1f, 1f })
                s.Collider(Frame.At(side * (Half + wide * 0.5f), 0.63f, z), new Vector3(wide, 1f, deep));
            s.Collider(Frame.At(0f, 0.63f, Back + 0.09f), new Vector3(Half * 2f, 1f, 0.17f));
            s.Collider(Frame.At(0f, 1.27f, -0.14f), new Vector3(2f, 0.3f, 1.16f));
            s.Collider(Frame.At(0f, 1.56f, -0.03f), new Vector3(1.7f, 0.3f, 0.94f));
            s.Collider(Frame.At(0f, 1.85f, -0.01f), new Vector3(1.1f, 0.3f, 0.9f));
        }
    }
}