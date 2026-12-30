using System;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Roofing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Diagonals
{
    /// <summary>
    /// What a cut corner's roof is covered with in each material: the set "17. Roofs" has eight of them; in plain wood and
    /// darkwood the straight roofs are the game's own, and these two go on from its thatch and its shingles.
    /// </summary>
    public static class GameCovers
    {
        private static readonly RoofCover thatch = new Thatch(), dark = new DarkShingles();

        public static RoofCover Of(Tier tier) => tier == Tier.Wood ? thatch : tier == Tier.Darkwood ? dark : RoofCovers.Of(tier);

        /// <summary>The game's roof from inside: boards, and one beam across them.</summary>
        internal static void Under(RoofPlane p, Swatch boards, Swatch beam)
        {
            RoofDeck.Boards(p, boards);
            RoofDeck.Bar(p, beam, true, 0f, -1f, 1f, 0.18f, -0.165f);
        }
    }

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

        protected override (int Low, int Mid, int Steep) Rows => (2, 2, 4);
        protected override float Lift => 0.2f;
        protected override Swatch Skin => bed;

        protected override void Under(RoofPlane p)
        {
            GameCovers.Under(p, timber.Board, timber.Frame);
            Vector3 up = new Vector3(0f, 1f, 0f);
            p.Face(bed, new Vector3(0f, 0f, 1f), up, new Vector3(-1f, p.Low, 0.075f), new Vector3(1f, p.Low, 0.075f), new Vector3(1f, p.High, 0.075f), new Vector3(-1f, p.High, 0.075f));
        }

        protected override void Row(RoofPlane p, RoofRow row)
        {
            float full = Full * p.Share, turn = p.Shape.Vary(0f, 1f);
            // Fullest where two tiles meet, under the head of a cut corner's roof.
            float left = p.LeftSide ? 1f : 0f, right = p.RightSide ? 1f : 0f;
            RoofPoint[] Line(float u, float v, float lift, float swell) => Array.ConvertAll(new[] { -1f, 0f, 1f }, x =>
            {
                float share = Mathf.Lerp(left, right, (x + 1f) * 0.5f);
                return new RoofPoint(new Vector3(x, u, lift + swell * share), new Vector3(0f, 0.1f, 1f), new Vector2(turn + x / Wide, v));
            });
            RoofPoint[] foot = Line(row.Front, 0f, row.Eave ? 0.01f : 0.17f, 0.1f), bend = Line(row.Front + full, Swell, row.Eave ? 0.15f : 0.21f, 0.16f);
            RoofPoint[] head = Line(row.Shown + full * 0.95f, 1f, 0.09f, 0.02f);
            p.Strip(fringe, foot, bend);
            p.Strip(fringe, bend, head);
        }

        public override void Beam(RoofSpine spine) => RoofDeck.Spine(spine, timber.Frame, 0.22f, 0.13f);

        public override void Valley(RoofSpine spine) => spine.Carry(timber.Frame, spine.Trough(0.17f, Lift - 0.05f, 0.1f), 0f, spine.Length, 0.025f);

        public override void Cap(RoofSpine spine)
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
        private const float Crease = 0.045f;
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
        protected override Swatch Skin => tarred;
        protected override Swatch Trim => Timber.Board;

        protected override void Under(RoofPlane p) => GameCovers.Under(p, Timber.Board, Timber.Board);

        public override void Beam(RoofSpine spine) => RoofDeck.Spine(spine, Timber.Board, 0.22f, 0.13f);

        public override void Cap(RoofSpine spine)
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
            if (row.Odd && left == -1f)
                return new[] { new Vector2(left, 0f), new Vector2(right, row.Step) };
            if (row.Odd && Mathf.Abs(right - 1f) < 0.01f)
                return new[] { new Vector2(left, row.Step), new Vector2(right, 0f) };
            return new[] { new Vector2(left, row.Step), new Vector2((left + right) * 0.5f, 0f), new Vector2(right, row.Step) };
        }

        private static float Point(Shingle s) => s.Edge.Length == 3 ? s.Edge[1].x : s.Edge[0].y < s.Edge[1].y ? s.Left : s.Right;

        protected override float Surface(RoofRow row, Shingle s, float x, float u) =>
            base.Surface(row, s, x, u) - Crease * Mathf.Abs(x - Point(s)) / (Wide * 0.5f);

        protected override void Upper(RoofPlane p, RoofRow row, Shingle s, Vector3[] corners)
        {
            float point = Point(s), top = Mathf.Min(row.Top + row.Step, p.High);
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
