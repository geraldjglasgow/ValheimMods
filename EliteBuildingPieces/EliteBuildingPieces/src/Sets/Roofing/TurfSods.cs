using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>
    /// Turf: sods of the game's own turf laid thick on plain planks, with tall grass and a few dandelions growing on them. The
    /// turf goes on over ridges and hips and through valleys, so no wood shows from outside.
    /// </summary>
    public sealed class TurfSods : Shingles
    {
        private static readonly Timber timber = Timber.Of(Tier.Wood);
        private static readonly Swatch sod = new Swatch(Look.Of("turf_roof", "turfroof"), Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 1.5f, 1.5f, true);
        private static readonly Look grass = Look.Of("turf_roof", "turfroof_grass"), flower = Look.Of("Pickable_Dandelion", "Dandelion");
        private static readonly Rect blades = Rect.MinMaxRect(0f, 0f, 1f, 1f), bloom = Rect.MinMaxRect(0.01f, 0.5f, 0.48f, 0.97f), stem = Rect.MinMaxRect(0.88f, 0.02f, 0.94f, 0.48f);
        private static readonly Vector3 upright = new Vector3(0f, 1f, 0f);

        protected override float Lift => 0.27f;
        protected override (int Low, int Mid, int Steep) Rows => (2, 2, 4);
        protected override float Wide => 1f;
        protected override float Thick => 0.11f;
        protected override float Uneven => 0.022f;

        // Grown together: only the rows show, never a joint between two sods.
        protected override float Slight => 1f;
        protected override float Ragged => 0.1f;
        protected override float Tilted => 0.03f;
        protected override Swatch Skin => sod;
        protected override Swatch Cope => sod;

        // Grass has no straight edge.
        protected override Vector2[] Edge(RoofPlane p, RoofRow row, float left, float right, float longer, bool flatLeft, bool flatRight)
        {
            Vector2[] edge = new Vector2[4];
            for (int i = 0; i < edge.Length; i++)
            {
                bool flat = (i == 0 && flatLeft) || (i == edge.Length - 1 && flatRight);
                edge[i] = new Vector2(Mathf.Lerp(left, right, i / 3f), flat ? 0f : -longer * 0.5f - p.Shape.Vary(0f, 0.07f));
            }
            return edge;
        }

        protected override void Under(RoofPlane p) => RoofDeck.Wood(p, timber);

        public override void Beam(RoofSpine spine) => RoofDeck.Spine(spine, timber.Frame, 0.22f, 0.13f);

        public override void Lay(RoofPlane p, float tile)
        {
            base.Lay(p, tile);
            int tufts = Mathf.RoundToInt(p.Length * p.Half * 5f), flowers = Mathf.RoundToInt(p.Length * p.Half * 1.8f);
            for (int i = 0; i < tufts + flowers; i++)
            {
                Vector3 at = new Vector3(p.Shape.Vary(0.08f - p.Half, p.Half - 0.08f), Mathf.Lerp(p.Low - 0.35f, p.High - (p.Peak ? 0.1f : 0.6f), (i + p.Shape.Vary(0f, 1f)) / (tufts + flowers)), Lift - 0.07f);
                if (!p.Holds(at))
                    continue;
                if (i % 4 == 3)
                    Flower(p.Shape, p.At.Point(at), p.At.Z);
                else
                    Tuft(p.Shape, p.At.Point(at), p.At.X, p.At.Z);
            }
        }

        public override void Cap(RoofSpine spine)
        {
            const float wide = 0.42f;
            float low = spine.Height(wide, Lift);
            spine.Carry(sod, spine.Closed(new Vector2(-wide, low - 0.12f), new Vector2(-wide, low + 0.03f), new Vector2(-0.17f, spine.Height(0.17f, Lift) + 0.09f), new Vector2(0.17f, spine.Height(0.17f, Lift) + 0.09f),
                new Vector2(wide, low + 0.03f), new Vector2(wide, low - 0.12f)), -spine.Past, spine.Length + spine.Past, 0.03f);
            Row(spine, spine.Height(0.17f, Lift) + 0.05f);
        }

        // A hump of sod where the hips meet, grass standing on it.
        public override void Knob(Shape s, Vector3 point, float cap, float thick)
        {
            const float wide = 0.98f, high = 0.7f, crown = 0.13f;
            Solid hump = Solid.Box(new Vector3(wide, high, wide));
            for (int i = 0; i < 8; i++)
            {
                float turn = (i + 0.5f) * Mathf.PI / 4f;
                Vector3 way = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
                hump.Cut(way * wide * 0.5f, way).Cut(way * (crown + 0.16f) + new Vector3(0f, high * 0.5f - 0.08f, 0f), way + new Vector3(0f, 0.95f, 0f))
                    .Cut(way * crown + new Vector3(0f, high * 0.5f, 0f), way * 0.5f + new Vector3(0f, 1f, 0f));
            }
            float top = cap + 0.13f;
            s.Add(hump, Frame.At(point + new Vector3(0f, top - high * 0.5f, 0f)), sod);
            for (int i = 0; i < 5; i++)
            {
                float turn = i * Mathf.PI * 0.4f + s.Vary(-0.3f, 0.3f);
                Vector3 way = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
                Tuft(s, point + way * 0.16f + new Vector3(0f, top - 0.06f, 0f), Vector3.Cross(upright, way), way);
            }
        }

        public override void Valley(RoofSpine spine)
        {
            spine.Carry(sod, spine.Trough(0.3f, Lift - 0.09f, 0.1f, 0.06f), 0f, spine.Length, 0.03f);
            Row(spine, spine.Height(0.3f, Lift - 0.09f) + 0.05f);
        }

        // Grass along the line, a flower now and then.
        private static void Row(RoofSpine spine, float height)
        {
            for (float along = 0.2f; along < spine.Length; along += 0.36f)
            {
                Frame at = spine.Place(along);
                Vector3 foot = at.Point(new Vector3(spine.Shape.Vary(-0.12f, 0.12f), 0f, height)), way = spine.Shape.Random.Next(2) == 0 ? at.X : at.X * -1f;
                Tuft(spine.Shape, foot, Vector3.Cross(upright, way), way);
                if (spine.Shape.Random.Next(4) == 0)
                    Flower(spine.Shape, foot + at.Y * 0.15f, way);
            }
        }

        // A stand of the game's tall grass, facing about the way the roof does.
        private static void Tuft(Shape s, Vector3 foot, Vector3 side, Vector3 outward)
        {
            float turn = s.Vary(-0.9f, 0.9f), wide = s.Vary(0.38f, 0.5f), high = s.Vary(0.4f, 0.6f);
            Vector3 level = new Vector3(outward.x, 0f, outward.z).normalized, across = (side * Mathf.Cos(turn) + level * Mathf.Sin(turn)).normalized;
            Card(s, grass, blades, foot, across * wide, (upright + outward * 0.35f).normalized * high, level * Mathf.Cos(turn) + upright * 0.6f);
        }

        private static void Flower(Shape s, Vector3 foot, Vector3 outward)
        {
            float high = s.Vary(0.24f, 0.36f), turn = s.Vary(-0.7f, 0.7f), size = s.Vary(0.06f, 0.075f);
            Vector3 level = new Vector3(outward.x, 0f, outward.z).normalized, side = Vector3.Cross(upright, level), across = side * Mathf.Cos(turn) + level * Mathf.Sin(turn), top = foot + upright * high;
            Card(s, flower, stem, foot, across * 0.014f, upright * high, Vector3.Cross(across, upright) * -1f);
            Vector3 face = (upright + level * 0.8f).normalized;
            Card(s, flower, bloom, top - Vector3.Cross(face, across) * -size, across * size, Vector3.Cross(face, across) * -2f * size, face);
        }

        // A flat picture standing on its foot: half its width to either side, all its height up.
        private static void Card(Shape s, Look look, Rect uv, Vector3 foot, Vector3 half, Vector3 high, Vector3 normal) =>
            s.Part(look).Polygon(new[] { foot - half, foot + half, foot + half + high, foot - half + high },
                new[] { new Vector2(uv.xMin, uv.yMin), new Vector2(uv.xMax, uv.yMin), new Vector2(uv.xMax, uv.yMax), new Vector2(uv.xMin, uv.yMax) }, normal.normalized);
    }
}