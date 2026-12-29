using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>
    /// The round tower's floor slice in wood: 45 degrees from the tower's middle to its wall, boards on joists as thick as
    /// the game's wood floor and with its height over the snap points. It stands on its own middle, 2 m out from the
    /// tower's, like the stone one. Boards lie across the slice in most woods, so a whole floor makes rings; in finewood
    /// and ashwood they run outward and make a star.
    /// </summary>
    public static class WoodSlice
    {
        private const float Out = 2f, Top = 0.081f, Thick = 0.1f, Rim = TowerRing.Inner + 0.03f, Half = RingWork.Half;
        private const int Facets = 5;

        private static readonly Frame heart = Frame.At(0f, 0f, -Out);

        public static void Floor(Shape s, Timber t)
        {
            if (t.Tier == Tier.Finewood || t.Tier == Tier.Ashwood)
                Outward(s, t);
            else
                Across(s, t);
            Joists(s, t);
            for (float r = 0.25f; r < TowerRing.Inner; r += 0.5f)
                s.Collider(heart.Move(0f, 0.016f, r), new Vector3(2f * r * Mathf.Tan(Half * Mathf.Deg2Rad), 0.13f, 0.5f), true);
            s.Snap("center", 0f, 0f, -Out);
            foreach (float side in new[] { Half, -Half })
            {
                Vector3 p = heart.Point(TowerRing.At(side, TowerRing.Inner, 0f));
                s.Snap("edge", p.x, p.y, p.z);
            }
        }

        private static void Across(Shape s, Timber t)
        {
            const float first = 0.62f;
            const int rows = 5;
            float from = 0f, half = Rim * Mathf.Sin(Half * Mathf.Deg2Rad) + 0.05f;
            for (int i = 0; i <= rows; i++)
            {
                float to = i == rows ? Rim : first + (Rim - first) * i / rows + s.Vary(-0.025f, 0.025f);
                Board(s, t, new Vector2(-half, from), new Vector2(half, to), 0);
                if (t.Tier == Tier.Timberwood && i > 0)
                    Pegs(s, (from + to) * 0.5f);
                from = to;
            }
        }

        // Timberwood is pegged to its joists, as its square floors are.
        private static void Pegs(Shape s, float out_)
        {
            foreach (float turn in new[] { -Half + 4f / out_, 0f, Half - 4f / out_ })
            {
                Vector3 at = heart.Point(TowerRing.At(turn, out_ / Mathf.Cos(turn * Mathf.Deg2Rad), Top - 0.008f));
                s.Box(Frame.At(at).TurnY(s.Vary(20f, 70f)), new Vector3(0.055f, 0.034f, 0.055f), Swatches.DarkTrim, 1);
            }
        }

        private static void Outward(Shape s, Timber t)
        {
            const int rows = 5;
            float half = Rim * Mathf.Sin(Half * Mathf.Deg2Rad) + 0.01f, from = -half;
            for (int i = 1; i <= rows; i++)
            {
                float to = i == rows ? half : -half + half * 2f * i / rows + s.Vary(-0.02f, 0.02f);
                Board(s, t, new Vector2(from, 0f), new Vector2(to, Rim), 2);
                from = to;
            }
        }

        // One board, sawn on the slice's two sides and to its rim.
        private static void Board(Shape s, Timber t, Vector2 min, Vector2 max, int grain)
        {
            float top = Top - s.Vary(0f, 0.007f);
            Solid board = Bent.Timber(new Vector3(min.x, top - Thick, min.y), new Vector3(max.x, top, max.y), grain, 0.02f);
            foreach (float side in new[] { 1f, -1f })
                board.Cut(Vector3.zero, TowerRing.At(side * (Half + 90f), 1f, 0f));
            const float each = TowerRing.Section / Facets;
            for (int i = 0; i < Facets; i++)
            {
                Vector3 way = TowerRing.At(-Half + each * (i + 0.5f), 1f, 0f);
                board.Cut(way * (Rim * Mathf.Cos(each * 0.5f * Mathf.Deg2Rad)), way);
            }
            s.Add(board, heart, t.Board, grain);
        }

        // Half a joist along each side, the next slice's makes it whole, one down the middle, and the rim they end in.
        private static void Joists(Shape s, Timber t)
        {
            const float deep = 0.15f, wide = 0.1f, high = Top - Thick + 0.012f, end = 2.9f;
            Swatch wood = t.Round ? t.Board : t.Frame;
            foreach (float side in new[] { 1f, -1f })
                Joist(s, wood, heart.TurnY(side * Half).Move(side * wide * -0.5f, high - deep * 0.5f, 0f), new Vector3(wide, deep, 0f), 0.4f, end);
            if (t.Round)
                s.Log(heart.Point(new Vector3(0f, high - 0.08f, 1.1f)), heart.Point(new Vector3(0f, high - 0.08f, end)), 0.12f, 0.12f, t.Frame, 7);
            else
                Joist(s, wood, heart.Move(0f, high - deep * 0.5f, 0f), new Vector3(wide * 1.7f, deep, 0f), 1.1f, end);
            new RingWork(s, heart).Rail(wood, Facets, (-Half, Half), (TowerRing.Inner - 0.14f, TowerRing.Inner), (high - deep - 0.01f, high), 0.02f);
        }

        private static void Joist(Shape s, Swatch wood, Frame at, Vector3 size, float from, float to)
        {
            Vector3 half = size * 0.5f;
            s.Add(Bent.Timber(new Vector3(-half.x, -half.y, from), new Vector3(half.x, half.y, to), 2, 0.018f), at, wood, 2);
        }
    }
}
