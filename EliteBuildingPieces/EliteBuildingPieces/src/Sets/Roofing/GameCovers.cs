using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>
    /// The game's thatch: fringed sheets of straw that swell over their foot and lie under the next one at the head, on the
    /// places and heights of the sheets of its straight roofs. Over a hip straw hangs down to either side.
    /// </summary>
    public sealed class Thatch : RoofCover
    {
        // Where in the straw's picture a sheet's foot, its swell and its head lie; a sheet is 2.2 m wide.
        private const float Swell = 0.373f, Wide = 2.2f, Full = 0.6f;

        private static readonly Look straw = Look.Of("wood_roof_45", "straw_roof", "straw_roof_worn"), fringe = Look.Of("wood_roof_45", "straw_roof_alpha", "straw_roof_worn_alpha");
        private static readonly Swatch bed = new Swatch(straw, Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 2.3f, 2.05f, true);
        private static readonly Timber timber = Timber.Of(Tier.Wood);

        // How high the straw over a hip lies along it, from its low end to its high one: just over the sheets.
        private static readonly Vector2[] hip = { new Vector2(0.05f, 0f), new Vector2(0.24f, 0.19f), new Vector2(0.44f, 0.26f), new Vector2(0.715f, 0.31f), new Vector2(1f, 0.15f) };

        public override float Highest => 0.3f;
        protected override (int Low, int Mid, int Steep) Rows => (2, 2, 4);
        protected override float Lift => 0.2f;
        protected override Swatch Skin => bed;
        protected override Swatch Cope => timber.Frame;

        protected override void Under(RoofPlane p)
        {
            RoofDeck.Plain(p, timber.Board, timber.Frame);
            Vector3 up = new Vector3(0f, 1f, 0f);
            p.Face(bed, new Vector3(0f, 0f, 1f), up, new Vector3(-p.Half, p.Low, 0.075f), new Vector3(p.Half, p.Low, 0.075f), new Vector3(p.Half, p.High, 0.075f), new Vector3(-p.Half, p.High, 0.075f));
        }

        protected override void Row(RoofPlane p, RoofRow row)
        {
            float full = Full * p.Share, turn = p.Shape.Vary(0f, 1f);
            // Fullest where two tiles meet, under the head of a cut corner's roof.
            float left = p.LeftSide ? 1f : 0f, right = p.RightSide ? 1f : 0f;
            RoofPoint[] Line(float u, float v, float lift, float swell) => Array.ConvertAll(new[] { 0f, 0.5f, 1f }, way =>
            {
                float share = Mathf.Lerp(left, right, way), x = Mathf.Lerp(-p.Back, p.Reach, way);
                return new RoofPoint(new Vector3(x, u, lift + swell * share), new Vector3(0f, 0.1f, 1f), new Vector2(turn + x / Wide, v));
            });
            // The last sheet before a ridge sinks in under its timber.
            bool last = p.Peak && row.Front > p.High - full;
            RoofPoint[] foot = Line(row.Front, 0f, row.Eave ? 0.01f : 0.17f, 0.1f), bend = last ? Line(row.Front + full * 0.4f, Swell, 0.2f, 0.09f) : Line(row.Front + full, Swell, row.Eave ? 0.15f : 0.21f, 0.16f);
            RoofPoint[] head = last ? Line(p.High + 0.1f, 1f, 0.05f, 0f) : Line(row.Shown + full * 0.95f, 1f, 0.09f, 0.02f);
            p.Strip(fringe, foot, bend);
            p.Strip(fringe, bend, head);
        }

        // A ridge's beam is its cap: one timber, as deep below the roof as above it.
        public override void Beam(RoofSpine spine)
        {
            if (!spine.Level)
                RoofDeck.Spine(spine, timber.Frame, 0.22f, 0.13f);
        }

        public override void Valley(RoofSpine spine) => spine.Carry(timber.Frame, spine.Trough(0.17f, Lift - 0.05f, 0.1f), 0f, spine.Length, 0.025f);

        public override void Cap(RoofSpine spine)
        {
            // Over an eave's short corner the sheets themselves meet, under the straw that hangs down from the hip above.
            if (spine.Level)
                Ridge(spine);
            else if (spine.Length > 1.6f)
                Hip(spine);
        }

        // The heavy timber along the game's thatch ridges, a hair apart from it where the two run on into each other.
        private static void Ridge(RoofSpine spine)
        {
            const float wide = 0.198f, edge = 0.025f;
            float top = spine.Fall < 0.75f ? 0.308f : 0.148f, low = spine.Fall < 0.75f ? -0.37f : -0.47f;
            spine.Carry(timber.Frame, new[]
            {
                new Vector2(edge - wide, low), new Vector2(-wide, low + edge), new Vector2(-wide, top - edge), new Vector2(edge - wide, top),
                new Vector2(wide - edge, top), new Vector2(wide, top - edge), new Vector2(wide, low + edge), new Vector2(wide - edge, low), new Vector2(edge - wide, low),
            }, -spine.Past, spine.Length + spine.Past);
        }

        private static void Hip(RoofSpine spine)
        {
            const float wide = 0.44f;
            MeshPart part = spine.Shape.Part(fringe);
            float turn = spine.Shape.Vary(0f, 1f);
            Vector3 On(float side, Vector2 at) => spine.Place(at.x * spine.Length).Point(new Vector3(side, 0f, spine.Height(side, at.y - Mathf.Abs(side) * 0.05f)));
            foreach (float side in new[] { wide, -wide })
            {
                for (int i = 0; i + 1 < hip.Length; i++)
                {
                    Vector3[] corners = { On(0f, hip[i]), On(side, hip[i]), On(side, hip[i + 1]), On(0f, hip[i + 1]) };
                    float a = turn + hip[i].x * spine.Length / Wide, b = turn + hip[i + 1].x * spine.Length / Wide;
                    Vector3 normal = Vector3.Cross(corners[1] - corners[0], corners[3] - corners[0]).normalized;
                    part.Polygon(corners, new[] { new Vector2(a, 0.6f), new Vector2(a, 0.02f), new Vector2(b, 0.02f), new Vector2(b, 0.6f) }, normal.y < 0f ? normal * -1f : normal);
                }
            }
        }
    }

    /// <summary>The game's darkwood shingles: big pointed tarred boards, brown boards under them and a brown timber over the hips.</summary>
    public sealed class DarkShingles : WoodShingles
    {
        private const float Crease = 0.045f, Bare = RoofDeck.Top + 0.002f;
        private static readonly Swatch tarred = new Swatch(Look.Of("darkwood_roof", "RoofShingles", "RoofShingles_worn"), Rect.MinMaxRect(0.02f, 0.45f, 0.3f, 0.98f), true, 3.7f, 1.85f);

        public DarkShingles() : base(Tier.Darkwood)
        {
        }

        protected override (int Low, int Mid, int Steep) Rows => (4, 4, 6);
        protected override float Wide => 2f / 3f;
        protected override float Thick => 0.09f;
        protected override float Uneven => 0.012f;
        protected override float Shifted => 0f;
        protected override float Deep => Thick + Crease + 0.02f;
        protected override bool Stepped => false;
        protected override bool Open => true;
        protected override Swatch Skin => tarred;
        protected override Swatch Trim => Timber.Board;

        protected override void Under(RoofPlane p) => RoofDeck.Plain(p, Timber.Board, Timber.Board);

        // Where a row is longer than its lap, the lowest one's shoulders lie above the deck's foot and show it bare between them.
        public override void Lay(RoofPlane p, float tile)
        {
            base.Lay(p, tile);
            float top = p.Low + Step(tile) - Lap(tile) + 0.05f;
            if (p.Hair > 0f && p.Length > 0f && top > p.Low + 0.06f)
                p.Face(Skin, new Vector3(0f, 0f, 1f), new Vector3(0f, 1f, 0f), new Vector3(-p.Back, p.Low, Bare), new Vector3(p.Reach, p.Low, Bare), new Vector3(p.Reach, top, Bare), new Vector3(-p.Back, top, Bare));
        }

        // The game's ridge has none.
        public override void Beam(RoofSpine spine)
        {
            if (!spine.Level)
                RoofDeck.Spine(spine, Timber.Board, 0.22f, 0.13f);
        }

        // On a cut corner's hips a timber with a flat back; else as on the game's shingle roofs.
        public override void Cap(RoofSpine spine)
        {
            if (spine.Hair > 0f)
                Boards(spine);
            else
                Hip(spine);
        }

        // Two brown boards leaning together over a ridge or a hip, each slope's as high and as flat as the game's own.
        private void Boards(RoofSpine spine)
        {
            const float thick = 0.11f;
            float wide = spine.Level ? 0.312f : 0.27f;
            (float edge, float top) = spine.Level
                ? spine.Fall < 0.75f ? (0.035f, 0.265f) : spine.Fall < 1.5f ? (0.012f, 0.208f) : (0.065f, 0.227f)
                : spine.Fall < 0.45f ? (0.165f, 0.325f) : spine.Fall < 0.7f ? (0.09f, 0.246f) : (0.06f, 0.226f);
            Vector2 left = new Vector2(-wide, edge), right = new Vector2(wide, edge), peak = new Vector2(0f, top), down = new Vector2(0f, -thick), under = peak + down * 1.2f;
            spine.Carry(Trim, new[] { left + down, left, peak, right, right + down, under, left + down }, -spine.Past, spine.Length + spine.Past, spine.Level ? 0f : 0.025f,
                new[] { peak, right, right + down, under, left + down, left });
        }
        private void Hip(RoofSpine spine)
        {
            const float wide = 0.19f, crown = 0.12f;
            float low = spine.Height(wide, Lift), top = spine.Height(0f, Lift) + 0.11f;
            Vector2[] outline = { new Vector2(-wide, low - Deep - 0.03f), new Vector2(-wide, top - 0.06f), new Vector2(-crown, top), new Vector2(crown, top), new Vector2(wide, top - 0.06f), new Vector2(wide, low - Deep - 0.03f) };
            spine.Carry(Trim, spine.Closed(outline), 0f, spine.Length, 0.025f);
        }

        protected override float Above(RoofRow row, float edge) => row.Step - edge;

        // A point in the middle; half of one at a tile's side in every second row.
        protected override Vector2[] Edge(RoofPlane p, RoofRow row, float left, float right, float longer, bool flatLeft, bool flatRight)
        {
            if (row.Odd && left == -p.Half)
                return new[] { new Vector2(left, 0f), new Vector2(right, row.Step) };
            if (row.Odd && (right == -p.Half || Mathf.Abs(right - p.Half) < 0.01f))
                return new[] { new Vector2(left, row.Step), new Vector2(right, 0f) };
            return new[] { new Vector2(left, row.Step), new Vector2((left + right) * 0.5f, 0f), new Vector2(right, row.Step) };
        }

        private static float Point(Shingle s) => s.Edge.Length == 3 ? s.Edge[1].x : s.Edge[0].y < s.Edge[1].y ? s.Left : s.Right;

        protected override float Surface(RoofRow row, Shingle s, float x, float u) =>
            base.Surface(row, s, x, u) - Crease * Mathf.Abs(x - Point(s)) / (Wide * 0.5f);

        protected override void Upper(RoofPlane p, RoofRow row, Shingle s, Vector3[] corners)
        {
            float point = Point(s), top = p.Peak ? Mathf.Max(row.Front + row.Step, Mathf.Min(row.Top + row.Step, p.High)) : Mathf.Min(row.Top + row.Step, p.High);
            foreach (float way in new[] { -1f, 1f })
            {
                float side = way < 0f ? s.Left : s.Right;
                if (Mathf.Abs(side - point) < 0.01f)
                    continue;
                Vector3 On(float x, float u) => new Vector3(x, u, Surface(row, s, x, u));
                p.Face(Skin, new Vector3(way * Crease / (Wide * 0.5f), Thick / row.Step, 1f), new Vector3(0f, 1f, 0f), On(point, row.Front), On(side, row.Front + row.Step), On(side, top), On(point, top));
            }
        }
    }
}
