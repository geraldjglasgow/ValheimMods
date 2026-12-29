using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hearthside
{
    /// <summary>
    /// The stone fireplace: 2 m wide and 2 m tall, its foot on the floor and its back to the wall (+z). A hearthstone, two
    /// stone cheeks round a sooty firebox, a heavy tarred mantel on stone corbels, and a hood of ever narrower courses
    /// that ends in the flue the chimney stands on.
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
                    Frame at = Frame.At(side * (Half + wide * 0.5f), 0.1f + tall * (i + 0.5f), (Front + Rear) * 0.5f);
                    Masonry.Block(s, i == 0 ? at : at.TurnY(180f), new Vector3(wide, tall, deep));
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
            s.Beam(new Vector3(-1.08f, MantelTop - 0.14f, -0.5f), new Vector3(1.08f, MantelTop - 0.14f, -0.5f), 0.28f, 0.46f, Swatches.DarkTimber, 0.035f);
            Masonry.Block(s, Frame.At(0f, MantelTop - 0.15f, 0.08f), new Vector3(1.84f, 0.3f, 0.72f));
        }

        // Two courses of leaning blocks, from the mantel's width in to the flue's.
        private static void Hood(Shape s)
        {
            const float top = Height - Masonry.CollarTall;
            float half = MantelTop + (top - MantelTop) * 0.52f;
            Course(s, MantelTop - 0.02f, half, 0.14f);
            Course(s, half, top, -0.1f);
            Masonry.Mouth(s, Height);
        }

        private static void Course(Shape s, float low, float high, float joint)
        {
            float a = Lean(low), b = Lean(high);
            Masonry.Tapered(s, new Vector4(-a, joint, HoodFront(low), Rear), low, new Vector4(-b, joint, HoodFront(high), Rear), high);
            Masonry.Tapered(s, new Vector4(joint, a, HoodFront(low), Rear), low, new Vector4(joint, b, HoodFront(high), Rear), high);
        }

        private static float Along(float y) => (y - MantelTop) / (Height - Masonry.CollarTall - MantelTop);

        private static float Lean(float y) => Mathf.Lerp(0.92f, 0.46f, Along(y));

        private static float HoodFront(float y) => Mathf.Lerp(-0.56f, -0.44f, Along(y));
        // Charred logs that lie there lit or not.
        private static void Logs(Shape s)
        {
            float y = Floor + 0.1f;
            s.Log(new Vector3(-0.42f, y, 0.04f), new Vector3(0.40f, y + 0.02f, 0.10f), 0.085f, 0.075f, Swatches.Bark, 7);
            s.Log(new Vector3(-0.38f, y, -0.16f), new Vector3(0.43f, y, -0.11f), 0.08f, 0.085f, Swatches.Bark, 7);
            s.Log(new Vector3(-0.27f, y + 0.13f, -0.12f), new Vector3(0.30f, y + 0.15f, 0.06f), 0.075f, 0.065f, Swatches.Bark, 7);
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