using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// The skylights: one roof tile of the game's (2 m wide, 26 or 45 degrees, on the same pivot, slope and snap points)
    /// with a crystal window in a raised timber curb. The tiles above and below lap about 60 cm into its place, shingle
    /// and thatch alike, so the window lies between them and dark shingles close the rest. Its collider is the roof
    /// tile's own, so it keeps the rain out like one.
    /// </summary>
    public static class CrystalSkylights
    {
        private const float Curb = 0.8f, Wide = 0.14f, Under = -0.13f, Over = 0.19f;

        /// <summary>One tile's measures: its slope, the height of its middle, half its length along the slope, and its window.</summary>
        private readonly struct Tile
        {
            public Tile(float degrees, float middle, float half, float low, float high, float eave)
            {
                (At, Half, Low, High, Eave) = (Frame.At(0f, middle, 0f).TurnX(degrees - 90f), half, low, high, eave);
            }

            /// <summary>x across the roof, y up its slope, z out of it.</summary>
            public Frame At { get; }
            public float Half { get; }
            public float Low { get; }
            public float High { get; }
            public float Eave { get; }
        }

        private static readonly Tile Low = new Tile(26.565f, 0.5f, 1.118f, -0.6f, 0.52f, -1.48f);
        private static readonly Tile Steep = new Tile(45f, 0f, 1.414f, -0.84f, 0.6f, -1.79f);

        public static void Low26(Shape s)
        {
            Build(s, Low, 1);
            Snaps(s, 0f);
        }

        public static void Steep45(Shape s)
        {
            Build(s, Steep, 2);
            Snaps(s, -1f);
        }

        public static void Dress26(GameObject piece) => Dress(piece, Low);

        public static void Dress45(GameObject piece) => Dress(piece, Steep);

        // Light in, rain out; the collider's tag is the one the game's own roof tiles carry. Heavy snow does not break it, as
        // it does not break the shingle roof: else a skylight would fall out of a roof that stands.
        private static void Dress(GameObject piece, Tile tile)
        {
            CrystalSet.Framed(piece);
            piece.GetComponent<WearNTear>().m_snowDamageImmune = true;
            RainCover.Add(piece, new[]
            {
                tile.At.Point(new Vector3(-Curb, tile.Low, 0.05f)), tile.At.Point(new Vector3(-Curb, tile.High, 0.05f)),
                tile.At.Point(new Vector3(Curb, tile.High, 0.05f)), tile.At.Point(new Vector3(Curb, tile.Low, 0.05f)),
            }, tile.At.Z);
            foreach (Collider collider in piece.GetComponentsInChildren<Collider>(true))
                collider.gameObject.tag = "roof";
        }

        private static void Build(Shape s, Tile tile, int crossBars)
        {
            Deck(s, tile);
            Frames(s, tile);
            Glaze(s, tile, crossBars);
            Shingles(s, tile);
            s.Collider(tile.At.Move(0f, 0f, 0.02f), new Vector3(2f, tile.Half * 2f + 0.03f, 0.15f));
        }

        private static void Snaps(Shape s, float low)
        {
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top", x, 1f, -1f);
                s.Snap("bottom", x, low, 1f);
            }
        }

        // The brown boards one sees from inside: four above and four below the window, one down each side of it.
        private static void Deck(Shape s, Tile tile)
        {
            const float thick = 0.1f, board = 0.5f, side = 1f - Curb;
            for (int i = 0; i < 4; i++)
            {
                float x = -1f + board * (i + 0.5f);
                Board(s, tile, x, board, tile.High, tile.Half + 0.03f, thick + s.Vary(-0.008f, 0.008f));
                Board(s, tile, x, board, -tile.Half - 0.03f, tile.Low, thick + s.Vary(-0.008f, 0.008f));
            }
            Board(s, tile, -1f + side * 0.5f, side, tile.Low, tile.High, thick);
            Board(s, tile, 1f - side * 0.5f, side, tile.Low, tile.High, thick);
        }

        private static void Board(Shape s, Tile tile, float x, float width, float low, float high, float thick) =>
            s.Add(CrystalTimber.Plank(new Vector3(width, high - low, thick), 1, 0.014f), tile.At.Move(x, (low + high) * 0.5f, 0f), Swatches.TimberBoard);

        // The curb: its head and foot reach across the tile under the boards, like the game's cross beam.
        private static void Frames(Shape s, Tile tile)
        {
            float middle = (tile.Low + tile.High) * 0.5f, length = tile.High - tile.Low;
            foreach (float side in new[] { -1f, 1f })
                s.Box(tile.At.Move(side * Curb, middle, (Over + Under) * 0.5f), new Vector3(Wide, length + Wide, Over - Under), Swatches.DarkTimber, 1, 0.02f);
            float inner = (Curb - Wide * 0.5f) * 2f;
            foreach (float y in new[] { tile.Low, tile.High })
            {
                s.Box(tile.At.Move(0f, y, (Over + Under) * 0.5f - 0.012f), new Vector3(inner, Wide, Over - Under), Swatches.DarkTimber, 0, 0.02f);
                s.Box(tile.At.Move(0f, y, -0.11f), new Vector3(1.98f, Wide - 0.03f, 0.13f), Swatches.TimberBoard, 0, 0.02f);
            }
        }

        private static void Glaze(Shape s, Tile tile, int crossBars)
        {
            const float bar = 0.07f, inner = Curb - Wide * 0.5f, lie = 0.06f;
            float low = tile.Low + Wide * 0.5f, high = tile.High - Wide * 0.5f, step = (high - low + bar) / (crossBars + 1);
            s.Box(tile.At.Move(0f, (low + high) * 0.5f, lie), new Vector3(bar, high - low, 0.16f), Swatches.DarkTimber, 1, 0.012f);
            foreach (float side in new[] { -1f, 1f })
            {
                float left = side < 0f ? -inner : bar * 0.5f, right = left + inner - bar * 0.5f;
                for (int i = 0; i <= crossBars; i++)
                {
                    float from = low + step * i;
                    if (i > 0)
                        s.Box(tile.At.Move((left + right) * 0.5f, from - bar * 0.5f, lie), new Vector3(right - left + 0.02f, bar, 0.12f), Swatches.DarkTimber, 0, 0.012f);
                    CrystalPanes.Pane(s, tile.At.Move(0f, 0f, lie + s.Vary(-0.01f, 0.01f)), left, right, from, from + step - bar);
                }
            }
        }

        // Dark over the brown boards: below the window a course of pointed shingles like the shingle roof's, lapping over
        // the tile below; above it, under the lap of the tile above, plain boards; and narrow ones down the sides.
        private static void Shingles(Shape s, Tile tile)
        {
            for (int i = 0; i < 4; i++)
            {
                float x = -0.75f + 0.5f * i;
                Shingle(s, tile, x, tile.Low - Wide * 0.5f + 0.02f, tile.Eave + s.Vary(-0.02f, 0.02f), 0.075f, 0.2f);
                float low = tile.High + Wide * 0.5f - 0.02f, high = tile.Half + 0.02f;
                s.Add(CrystalTimber.Plank(new Vector3(0.5f, high - low, 0.05f), 1, 0.012f), tile.At.Move(x, (low + high) * 0.5f, 0.072f + s.Vary(-0.006f, 0.006f)), Swatches.DarkTimber);
            }
            foreach (float side in new[] { -1f, 1f })
                s.Add(CrystalTimber.Plank(new Vector3(0.14f, tile.High - tile.Low + 0.1f, 0.06f), 1, 0.012f),
                    tile.At.Move(side * 0.925f, (tile.Low + tile.High) * 0.5f, 0.078f), Swatches.DarkTimber);
        }

        // From its top edge down the slope to its point, lifting from the roof by the given heights at either end.
        private static void Shingle(Shape s, Tile tile, float x, float top, float point, float liftTop, float liftPoint)
        {
            const float width = 0.5f, thick = 0.06f;
            float length = top - point, tip = Mathf.Min(0.3f, length * 0.45f);
            Solid solid = CrystalTimber.Plank(new Vector3(width, length, thick), 1, 0.012f);
            foreach (float side in new[] { -1f, 1f })
                solid.Cut(new Vector3(0f, -length * 0.5f, 0f), new Vector3(side * tip, -width * 0.5f, 0f));
            float lean = Mathf.Atan2(liftPoint - liftTop, length) * Mathf.Rad2Deg;
            s.Add(solid, tile.At.Move(x, (top + point) * 0.5f, (liftTop + liftPoint) * 0.5f + s.Vary(-0.006f, 0.006f)).TurnX(-lean), Swatches.DarkTimber);
        }
    }
}
