using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>Shingles of wood: boards and rafters of the same wood below, two boards over a ridge, a plank in a valley.</summary>
    public abstract class WoodShingles : Shingles
    {
        protected WoodShingles(Tier tier)
        {
            Timber = Timber.Of(tier);
        }

        protected Timber Timber { get; }

        /// <summary>What the boards over the ridge and in the valley are of.</summary>
        protected virtual Swatch Trim => Timber.Frame;
        protected override Swatch Cope => Trim;

        /// <summary>How deep the boards over a ridge reach, to the covering's lowest parts.</summary>
        protected virtual float Reach => Deep + 0.03f;

        protected override void Under(RoofPlane p) => RoofDeck.Wood(p, Timber);

        public override void Beam(RoofSpine spine) => RoofDeck.Spine(spine, Timber.Frame, 0.22f, 0.13f);

        public override void Cap(RoofSpine spine) => spine.Carry(Trim, spine.Saddle(0.19f, Lift, 0.05f, Reach), -spine.Past, spine.Length + spine.Past, 0.025f);

        public override void Valley(RoofSpine spine) => spine.Carry(Trim, spine.Trough(0.17f, Lift - 0.05f, 0.1f), 0f, spine.Length, 0.025f);
    }

    /// <summary>Finewood: narrow, clean shakes in close rows, with a round moulding along the ridge.</summary>
    public sealed class FineShakes : WoodShingles
    {
        public FineShakes() : base(Tier.Finewood)
        {
        }

        protected override (int Low, int Mid, int Steep) Rows => (6, 6, 8);
        protected override float Wide => 0.333f;
        protected override float Thick => 0.065f;
        protected override Swatch Skin => Timber.Board;

        public override void Cap(RoofSpine spine)
        {
            base.Cap(spine);
            const float wide = 0.065f;
            float foot = spine.Height(wide, Lift) + 0.02f, top = spine.Height(0f, Lift) + 0.05f;
            spine.Carry(Trim, new[] { new Vector2(-wide, foot), new Vector2(-wide, top), new Vector2(-wide * 0.5f, top + 0.05f), new Vector2(wide * 0.5f, top + 0.05f), new Vector2(wide, top), new Vector2(wide, foot) }, -spine.Past - spine.Hair, spine.Length + spine.Past + spine.Hair, 0.025f);
        }
    }

    /// <summary>Ashwood: broad charred shingles, burnt off unevenly, black over the brown boards.</summary>
    public sealed class CharredShingles : WoodShingles
    {
        public CharredShingles() : base(Tier.Ashwood)
        {
        }

        protected override (int Low, int Mid, int Steep) Rows => (4, 6, 8);
        protected override float Wide => 0.4f;
        protected override float Thick => 0.08f;
        protected override float Uneven => 0.014f;
        protected override float Ragged => 0.07f;
        protected override float Shifted => 0.2f;
        protected override float Tilted => 0.05f;
        protected override Swatch Skin => Timber.Frame;
        protected override Swatch Trim => Timber.Board;

        // Burnt off on the slant, either way.
        protected override Vector2[] Edge(RoofPlane p, RoofRow row, float left, float right, float longer, bool flatLeft, bool flatRight) => new[]
        {
            new Vector2(left, flatLeft ? 0f : -longer * p.Shape.Vary(0.3f, 1f) - p.Shape.Vary(0f, 0.045f)),
            new Vector2(right, flatRight ? 0f : -longer * p.Shape.Vary(0.3f, 1f) - p.Shape.Vary(0f, 0.045f)),
        };
    }

    /// <summary>
    /// Timberwood: the pointed scales of the game's scale walls, each with a crease down its middle, in the walls' own
    /// painted scales.
    /// </summary>
    public sealed class PointedScales : WoodShingles
    {
        // Where the picture's scales lie: four beside each other in two rows, by their lower points; half as wide, half as tall.
        private const float First = 0.08f, Apart = 0.158f, Half = 0.0785f, UpperPoint = 0.698f, LowerPoint = 0.386f, Tall = 0.151f, Crease = 0.03f;

        private static readonly Swatch scales = new Swatch(Look.Of("scale_wall_2x2", "Scaledwall_mat", "Scaledwall_broken_mat"), Rect.MinMaxRect(0.66f, 0.4f, 0.97f, 0.98f), true, 1.9f, 1f);

        public PointedScales() : base(Tier.Timberwood)
        {
        }

        protected override (int Low, int Mid, int Steep) Rows => (4, 6, 8);
        protected override float Wide => 0.5f;
        protected override float Uneven => 0.004f;
        protected override float Shifted => 0f;
        protected override float Deep => Thick + Crease + 0.01f;
        protected override float Reach => Thick * 2f + Crease;
        protected override bool Stepped => false;
        protected override bool Open => true;
        protected override Swatch Skin => scales;

        protected override float Above(RoofRow row, float edge) => row.Step - edge;

        // A row's points hang over the shoulders of the row below: the scales show whole, as on the walls.
        protected override Vector2[] Edge(RoofPlane p, RoofRow row, float left, float right, float longer, bool flatLeft, bool flatRight)
        {
            if (row.Odd && left == -p.Half)
                return new[] { new Vector2(left, 0f), new Vector2(right, row.Step) };
            if (row.Odd && (right == -p.Half || Mathf.Abs(right - p.Half) < 0.01f))
                return new[] { new Vector2(left, row.Step), new Vector2(right, 0f) };
            if (row.Odd && Mathf.Abs(left - p.Half) < 0.01f)
                return new[] { new Vector2(left, 0f), new Vector2(right, row.Step) };
            return new[] { new Vector2(left, row.Step), new Vector2((left + right) * 0.5f, 0f), new Vector2(right, row.Step) };
        }

        private static float Point(Shingle s) => s.Edge.Length == 3 ? s.Edge[1].x : s.Edge[0].y < s.Edge[1].y ? s.Left : s.Right;

        protected override float Surface(RoofRow row, Shingle s, float x, float u) =>
            base.Surface(row, s, x, u) - Crease * Mathf.Abs(x - Point(s)) / (Wide * 0.5f);

        protected override void Upper(RoofPlane p, RoofRow row, Shingle s, Vector3[] corners)
        {
            float point = Point(s), low = s.Edge.Length == 3 && p.Shape.Random.Next(2) == 0 ? LowerPoint : UpperPoint;
            float middle = First + Apart * (s.Edge.Length == 3 ? p.Shape.Random.Next(4) : 1);
            float top = p.Peak ? row.Top + row.Step : Mathf.Min(row.Top + row.Step, p.High);
            Vector2 Place(Vector3 c) => new Vector2(middle + (c.x - point) / (Wide * 0.5f) * Half, Mathf.Min(low + (c.y - row.Front) / row.Step * Tall, 0.99f));
            foreach (float way in new[] { -1f, 1f })
            {
                float side = way < 0f ? s.Left : s.Right;
                if (Mathf.Abs(side - point) < 0.01f)
                    continue;
                Vector3 normal = new Vector3(way * Crease / (Wide * 0.5f), Thick / row.Step, 1f).normalized;
                Vector3 On(float x, float u) => new Vector3(x, u, Surface(row, s, x, u));
                p.Face(Skin.Look, normal, Place, On(point, row.Front), On(side, row.Front + row.Step), On(side, top), On(point, top));
            }
        }
    }
}