using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// The three chandeliers' looks. The piece's origin is in the middle of the ring that holds the candles; the top of
    /// the chain, where it meets the ceiling, is <see cref="Top"/> above it. Where the flames stand is worked out apart
    /// (<see cref="AntlerFlames"/> ...), for <see cref="ChandelierLight"/>.
    /// </summary>
    public static class ChandelierShapes
    {
        public const float Top = 1.15f;
        private const int AntlerCandles = 6, IronCandles = 8, CrystalCandles = 6;

        // ---- Antlers ----

        /// <summary>Three stags' antlers rooted in a bound wooden hub, sweeping outward and up, a candle on each.</summary>
        public static void Antler(Shape s)
        {
            s.Log(new Vector3(0f, -0.13f, 0f), new Vector3(0f, 0.16f, 0f), 0.085f, 0.07f, FurnishingSwatches.DarkOak, 8);
            foreach (float y in new[] { -0.09f, 0.1f })
                ChandelierParts.Hoop(s, y, 0.092f, 0.045f, 0.02f, FurnishingSwatches.Forged, 8);
            for (int i = 0; i < AntlerCandles; i++)
            {
                AntlerPart.One(s, Frame.At(ChandelierParts.Round(i, AntlerCandles, 0.055f, 0f)).TurnY(-i * 360f / AntlerCandles).TurnZ(-54f), 0.095f);
                ChandelierParts.Candle(s, AntlerFoot(i), AntlerHigh(i), FurnishingSwatches.DarkOak);
            }
            for (int i = 0; i < 3; i++)
                AntlerPart.One(s, Frame.At(ChandelierParts.Round(i, 3, 0.04f, 0.13f)).TurnY(-i * 120f - 30f).TurnZ(-30f), 0.066f);
            Hanger(s, 0.16f, FurnishingSwatches.Forged);
            Body(s, 0.58f, 0.4f);
        }

        private static Vector3 AntlerFoot(int i) => ChandelierParts.Round(i, AntlerCandles, 0.4f, 0.025f, 14f);
        private static float AntlerHigh(int i) => i % 2 == 0 ? 0.14f : 0.11f;

        public static IEnumerable<Vector3> AntlerFlames()
        {
            for (int i = 0; i < AntlerCandles; i++)
                yield return ChandelierParts.Tip(AntlerFoot(i), AntlerHigh(i));
        }

        // ---- Iron ----

        /// <summary>A forged hoop on two crossed bars, hung on four chains, eight candles round it.</summary>
        public static void Iron(Shape s) => Ring(s, FurnishingSwatches.Forged);

        /// <summary>The same in any metal.</summary>
        public static void Ring(Shape s, Swatch metal)
        {
            ChandelierParts.Hoop(s, 0f, 0.5f, 0.085f, 0.028f, metal);
            s.Beam(new Vector3(-0.48f, -0.01f, 0f), new Vector3(0.48f, -0.01f, 0f), 0.045f, 0.03f, metal, 0.006f, new Vector3(0f, 1f, 0f));
            s.Beam(new Vector3(0f, -0.012f, -0.48f), new Vector3(0f, -0.012f, 0.48f), 0.045f, 0.03f, metal, 0.006f);
            for (int i = 0; i < IronCandles; i++)
                ChandelierParts.Candle(s, IronFoot(i), IronHigh(i), metal);
            for (int i = 0; i < 4; i++)
                ChandelierParts.Chain(s, ChandelierParts.Round(i, 4, 0.47f, 0.04f), ChandelierParts.Round(i, 4, 0.03f, 0.72f), metal);
            Hanger(s, 0.72f, metal);
            Body(s, 0.55f, 0.3f);
        }

        private static Vector3 IronFoot(int i) => ChandelierParts.Round(i, IronCandles, 0.486f, 0.035f, 22.5f);
        private static float IronHigh(int i) => i % 3 == 0 ? 0.15f : i % 3 == 1 ? 0.12f : 0.135f;

        public static IEnumerable<Vector3> IronFlames()
        {
            for (int i = 0; i < IronCandles; i++)
                yield return ChandelierParts.Tip(IronFoot(i), IronHigh(i));
        }

        // ---- Crystal ----

        /// <summary>Two steel hoops hung with cut crystals, a great one in the middle, candles on the wide hoop.</summary>
        public static void Crystal(Shape s)
        {
            Swatch steel = FurnishingSwatches.Steel;
            ChandelierParts.Hoop(s, 0f, 0.46f, 0.05f, 0.025f, steel);
            ChandelierParts.Hoop(s, 0.36f, 0.24f, 0.045f, 0.025f, steel, 12);
            for (int i = 0; i < 4; i++)
                Arm(s, i, steel);
            for (int i = 0; i < CrystalCandles; i++)
                ChandelierParts.Candle(s, CrystalFoot(i), CrystalHigh, steel, FurnishingSwatches.Tallow);
            for (int i = 0; i < 12; i++)
                ChandelierParts.Drop(s, ChandelierParts.Round(i, 12, 0.447f, -0.02f, 15f), 0.05f, i % 2 == 0 ? 0.3f : 0.21f, i * 30f + 15f);
            for (int i = 0; i < 8; i++)
                ChandelierParts.Drop(s, ChandelierParts.Round(i, 8, 0.227f, 0.345f, 10f), 0.042f, 0.2f, i * 45f);
            ChandelierParts.Drop(s, new Vector3(0f, 0.2f, 0f), 0.095f, 0.62f, 0f);
            s.Log(new Vector3(0f, 0.14f, 0f), new Vector3(0f, 0.75f, 0f), 0.03f, 0.022f, steel, 8);
            Hanger(s, 0.75f, steel);
            Body(s, 0.52f, 0.5f);
        }

        // From the stem out over the small hoop and down to the wide one.
        private static void Arm(Shape s, int i, Swatch steel)
        {
            Vector3[] path =
            {
                new Vector3(0f, 0.7f, 0f), ChandelierParts.Round(i, 4, 0.12f, 0.6f), ChandelierParts.Round(i, 4, 0.228f, 0.38f),
                ChandelierParts.Round(i, 4, 0.33f, 0.17f), ChandelierParts.Round(i, 4, 0.447f, 0.01f),
            };
            s.Sweep(path, _ => 0.016f, steel, 5);
        }

        private const float CrystalHigh = 0.13f;
        private static Vector3 CrystalFoot(int i) => ChandelierParts.Round(i, CrystalCandles, 0.448f, 0.02f, 30f);

        public static IEnumerable<Vector3> CrystalFlames()
        {
            for (int i = 0; i < CrystalCandles; i++)
                yield return ChandelierParts.Tip(CrystalFoot(i), CrystalHigh);
        }

        // ---- What they share ----

        // The chain from the body up to a plate on the ceiling.
        private static void Hanger(Shape s, float from, Swatch iron)
        {
            ChandelierParts.Chain(s, new Vector3(0f, from, 0f), new Vector3(0f, Top - 0.03f, 0f), iron);
            Vector2[] plate = { new Vector2(0.02f, -0.06f), new Vector2(0.06f, -0.035f), new Vector2(0.075f, 0f), new Vector2(0.001f, 0f) };
            s.Lathe(Frame.At(0f, Top, 0f), plate, iron, 8);
        }

        // Leaky, as the game's hanging brazier: its own chain is no roof over its fire.
        private static void Body(Shape s, float radius, float high)
        {
            s.Collider(Frame.At(0f, high * 0.5f - 0.15f, 0f), new Vector3(radius * 1.7f, high, radius * 1.7f), true);
            s.Collider(Frame.At(0f, (Top + 0.1f) * 0.5f, 0f), new Vector3(0.1f, Top - 0.1f, 0.1f), true);
        }
    }
}
