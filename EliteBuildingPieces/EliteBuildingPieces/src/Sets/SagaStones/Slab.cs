using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.StoneBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// The block a picture stands in: a rim of the stone as the walls have it (rough in plain stone, sawn in the others) round a
    /// field cut back on both faces. As thick as each stone's walls and on their pivot and snap points, so it stands among
    /// them. The figures rise no higher than the rim. The cut back ground is of another shade, or a relief this low could not
    /// be read from ten metres: darkened by dirt in plain stone and grausten, and grey, as black marble is where it is chiselled.
    /// </summary>
    public static class Slab
    {
        /// <summary>How deep the field is cut back.</summary>
        public const float Deep = 0.055f;

        // The ground runs this far in under the rim; the end of a border that runs on stands back this far behind the joint, so that
        // it lies in no other end's plane; and the share of its lumps left there.
        private const float Under = 0.02f, Back = 0.002f, Flat = 0.01f;

        private static readonly Dictionary<Tier, Swatch> grounds = new Dictionary<Tier, Swatch>
        {
            [Tier.Stone] = new Swatch(Look.Tinted("ebp_saga_stone", Looks.Stone, new Color(0.40f, 0.38f, 0.36f), 0f, 0.1f), Rect.MinMaxRect(0.012f, 0.012f, 0.70f, 0.39f), false, 4f, 2.1f),
            [Tier.Marble] = Whole(Look.Tinted("ebp_saga_marble", Mason.Of(Tier.Grausten).Face.Look, new Color(1.5f, 1.5f, 1.55f), 0f, 0.1f), 2.6f),
            [Tier.Grausten] = Whole(Look.Tinted("ebp_saga_grausten", Mason.Of(Tier.Grausten).Face.Look, new Color(0.38f, 0.37f, 0.38f), 0f, 0.1f), 2.6f),
        };

        private static Swatch Whole(Look look, float metres) => new Swatch(look, Rect.MinMaxRect(0f, 0f, 1f, 1f), true, metres, metres, true);

        public static void Build(Shape s, Mason m, SagaStone stone)
        {
            Tablet t = stone.Tablet;
            float half = Ashlar.Deep(m) * 0.5f, foot = Ashlar.Thin(m) ? 0f : t.High * -0.5f;
            Frame middle = Frame.At(0f, foot + t.High * 0.5f, 0f);
            foreach (Hewn part in Rim(m, t, half * 2f))
                part.Lay(s, middle);
            foreach (float turn in new[] { 0f, 180f })
            {
                Frame ground = middle.TurnY(turn).Move(0f, t.Field.y * -0.5f, Deep - half);
                Ground(s, ground, t, m);
                Relief.Cut(s, stone.Picture, ground, t.Field, m.Face, grounds[m.Tier]);
            }
            Ends(s, m, middle, t, half - Deep);
            s.Collider(middle, new Vector3(t.Wide, t.High, Ashlar.BoxDeep(m)));
            foreach (float x in new[] { t.Wide * 0.5f, t.Wide * -0.5f })
            {
                Ashlar.Snaps(s, m, "top", x, foot + t.High);
                Ashlar.Snaps(s, m, "bottom", x, foot);
            }
        }

        // The block without its field: a strip along each side that has a rim, cut from one and the same block.
        private static IEnumerable<Hewn> Rim(Mason m, Tablet t, float deep)
        {
            float x = t.Field.x * 0.5f, y = t.Field.y * 0.5f;
            if (t.Side > 0f)
            {
                yield return Block(m, t, deep).Cut(new Vector3(-x, 0f, 0f), new Vector3(1f, 0f, 0f), m.Face);
                yield return Block(m, t, deep).Cut(new Vector3(x, 0f, 0f), new Vector3(-1f, 0f, 0f), m.Face);
            }
            if (t.Rim > 0f)
            {
                yield return Between(Block(m, t, deep), t, x).Cut(new Vector3(0f, y, 0f), new Vector3(0f, -1f, 0f), m.Face);
                yield return Between(Block(m, t, deep), t, x).Cut(new Vector3(0f, -y, 0f), new Vector3(0f, 1f, 0f), m.Face);
            }
        }

        private static Hewn Between(Hewn block, Tablet t, float x) => t.Side > 0f ? block.Between(0, -x, x) : block;

        // Plain stone's comes from the game's own walls. What its lumps stand out in front is made less, or they would hang over
        // the picture, and where a border runs on they stop at the joint, or their cut sides would lie in the next block's.
        private static Hewn Block(Mason m, Tablet t, float deep)
        {
            if (m.Sawn)
                return m.Sized(new Vector3(t.Wide, t.High, deep));
            (float wide, float x) = t.Side > 0f ? (t.Wide, 1f) : (t.Wide - Back * 2f, Flat);
            (float high, float y) = t.Rim > 0f ? (t.High, 1f) : (t.High - Back * 2f, Flat);
            return m.Slab().Map(p => new Vector3(Calm(p.x * 0.25f, x) * wide, Calm(p.y * 0.5f, y) * high, Calm(p.z, 0.4f) * deep));
        }

        // Of what lies outside a block of 1 m only a share is left.
        private static float Calm(float at, float share) => Mathf.Abs(at) > 0.5f ? Mathf.Sign(at) * (0.5f + (Mathf.Abs(at) - 0.5f) * share) : at;

        private static void Ground(Shape s, Frame at, Tablet t, Mason m)
        {
            float x = t.Field.x * 0.5f + (t.Side > 0f ? Under : 0f), low = t.Rim > 0f ? -Under : 0f, high = t.Field.y - low;
            Vector2[] corners = { new Vector2(-x, low), new Vector2(x, low), new Vector2(x, high), new Vector2(-x, high) };
            Face(s, at, corners, grounds[m.Tier]);
        }

        // Where a border runs on, the block between its two fields is seen from the end.
        private static void Ends(Shape s, Mason m, Frame middle, Tablet t, float half)
        {
            if (t.Side <= 0f)
            {
                foreach (float turn in new[] { 90f, -90f })
                    Face(s, middle.TurnY(turn).Move(0f, 0f, Back - t.Wide * 0.5f), Box(half, t.Field.y * 0.5f), m.Face);
            }
            if (t.Rim <= 0f)
            {
                foreach (float turn in new[] { 90f, -90f })
                    Face(s, middle.TurnX(turn).Move(0f, 0f, Back - t.High * 0.5f), Box(t.Field.x * 0.5f, half), m.Face);
            }
        }

        private static Vector2[] Box(float x, float y) => new[] { new Vector2(-x, -y), new Vector2(x, -y), new Vector2(x, y), new Vector2(-x, y) };

        // A flat face on the front (-z) of a frame.
        private static void Face(Shape s, Frame at, Vector2[] corners, Swatch stone)
        {
            Vector2 min = corners[0], size = corners[2] - min, place = stone.Place(size.x, size.y, s.Random);
            s.Part(stone.Look).Polygon(System.Array.ConvertAll(corners, c => at.Point(c)), System.Array.ConvertAll(corners, c => stone.At(c.x - min.x, c.y - min.y, size, place)),
                at.Way(new Vector3(0f, 0f, -1f)));
        }
    }
}
