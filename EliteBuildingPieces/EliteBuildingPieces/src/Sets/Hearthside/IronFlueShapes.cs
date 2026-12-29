using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hearthside
{
    /// <summary>The slim dark way out: riveted iron pipe on the same snap points as the stone sections, and its rain hat.</summary>
    public static class IronFlueShapes
    {
        public const float HatHeight = 0.75f, HatHalf = 0.38f, HatOpening = 0.42f;
        private const float Radius = 0.2f;

        /// <summary>Iron for round work: the picture once round, where the tiling swatch would repeat fifty times.</summary>
        public static readonly Swatch Sheet = new Swatch(Looks.Iron, Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 2f, 1.3f);

        public static void Pipe(Shape s) => Pipe(s, Sheet);

        public static void Pipe(Shape s, Swatch sheet)
        {
            Tube(s, 0f, 2f, sheet);
            foreach (float y in new[] { 0.05f, 1f, 1.95f })
                Band(s, y, Radius + 0.045f, 0.1f, sheet);
            s.Disc(Frame.At(0f, 1.994f, 0f), Radius, Masonry.Cinders, 12);
            s.Collider(Frame.At(0f, 1f, 0f), new Vector3(Radius * 1.9f, 2f, Radius * 1.9f));
            Masonry.Stack(s, 0f, 2f);
        }

        public static void Hat(Shape s) => Hat(s, Sheet);

        public static void Hat(Shape s, Swatch sheet)
        {
            Tube(s, 0f, 0.3f, sheet);
            Band(s, 0.05f, Radius + 0.045f, 0.1f, sheet);
            s.Disc(Frame.At(0f, 0.296f, 0f), Radius, Masonry.Cinders, 12);
            foreach (float x in new[] { -1f, 1f })
            {
                foreach (float z in new[] { -1f, 1f })
                    s.Beam(new Vector3(x * 0.13f, 0.2f, z * 0.13f), new Vector3(x * 0.13f, 0.6f, z * 0.13f), 0.04f, 0.04f, sheet, 0f);
            }
            Vector2[] brim = { new Vector2(0f, 0.53f), new Vector2(HatHalf, 0.5f), new Vector2(HatHalf, 0.55f), new Vector2(0.06f, 0.72f), new Vector2(0f, HatHeight) };
            s.Lathe(Frame.Identity, brim, sheet, 12);
            s.Collider(Frame.At(0f, 0.15f, 0f), new Vector3(Radius * 1.9f, 0.3f, Radius * 1.9f));
            s.Collider(Frame.At(0f, 0.58f, 0f), new Vector3(HatHalf * 1.8f, 0.14f, HatHalf * 1.8f));
            s.Snap("bottom", 0f, 0f, 0f);
        }

        private static void Tube(Shape s, float bottom, float top, Swatch sheet) =>
            s.Lathe(Frame.Identity, new[] { new Vector2(Radius, bottom), new Vector2(Radius, top) }, sheet, 12);

        private static void Band(Shape s, float y, float radius, float tall, Swatch sheet)
        {
            float low = y - tall * 0.5f, high = y + tall * 0.5f;
            s.Lathe(Frame.Identity, new[] { new Vector2(Radius, low), new Vector2(radius, low), new Vector2(radius, high), new Vector2(Radius, high) }, sheet, 12);
        }
    }
}