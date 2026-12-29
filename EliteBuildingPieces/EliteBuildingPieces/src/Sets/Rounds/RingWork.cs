using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>
    /// Timber and stone laid on the round tower's plan (<see cref="TowerRing"/>): each block given by its degrees round the
    /// ring, its distance from the tower's middle and its height.
    /// </summary>
    public sealed class RingWork
    {
        /// <summary>Half a section: it runs from this many degrees to one side to as many to the other.</summary>
        public const float Half = TowerRing.Section * 0.5f;

        /// <summary>A wooden wall's inner face lies on the ring's; it is this deep where a stone one is a metre.</summary>
        public const float Wood = 0.36f;

        private readonly Frame heart;

        public RingWork(Shape shape, Frame heart)
        {
            (Shape, this.heart) = (shape, heart);
        }

        public Shape Shape { get; }

        public Vector3 At(float degrees, float radius, float y) => heart.Point(TowerRing.At(degrees, radius, y));

        /// <summary>One block, its grain round the ring (0), upright (1) or out from the middle (2).</summary>
        public void Block(Swatch swatch, int grain, (float From, float To) turn, (float From, float To) deep, (float From, float To) high, float chamfer = 0.02f)
        {
            Solid block = Bent.Timber(Flat(turn.From, deep, high.From, false), Flat(turn.To, deep, high.To, true), grain, chamfer);
            Lay(block, deep.To, swatch, grain);
        }

        /// <summary>A block's corner measured out flat: metres round the ring at its outer face, up, and out.</summary>
        private static Vector3 Flat(float degrees, (float From, float To) deep, float y, bool outer) =>
            new Vector3(degrees * Mathf.Deg2Rad * deep.To, y, outer ? deep.To : deep.From);

        /// <summary>Lays a block measured out flat with its x in metres at this radius.</summary>
        public void Lay(Solid block, float radius, Swatch swatch, int grain) =>
            Bent.Lay(Shape, block, p => At(p.x / radius * Mathf.Rad2Deg, p.z, p.y), swatch, grain);

        /// <summary>
        /// A rail that runs on round the ring in so many straight lengths, climbing this much on its way. Its two ends are
        /// closed, the joints between are not seen.
        /// </summary>
        public void Rail(Swatch swatch, int lengths, (float From, float To) turn, (float From, float To) deep, (float From, float To) high, float chamfer = 0.02f, float climb = 0f)
        {
            float each = (turn.To - turn.From) / lengths, metres = deep.To * Mathf.Deg2Rad;
            for (int i = 0; i < lengths; i++)
            {
                float from = turn.From + each * i;
                bool first = i == 0, last = i + 1 == lengths;
                Solid length = Bent.Timber(Flat(from, deep, high.From, false), Flat(from + each, deep, high.To, true), 0, chamfer);
                Bent.Lay(Shape, length, p => At(p.x / metres, p.z, p.y + climb * (p.x / metres - turn.From) / (turn.To - turn.From)), swatch, 0,
                    n => (n.x > 0.8f && !last) || (n.x < -0.8f && !first));
            }
        }

        /// <summary>
        /// A dressed stone of the ring, all its edges taken off, in lengths of about 11 degrees that show no joint between
        /// them. For the smooth stones, whose picture tiles.
        /// </summary>
        public void Stone(Swatch swatch, (float From, float To) turn, (float From, float To) deep, (float From, float To) high, float bevel)
        {
            int lengths = Mathf.Max(1, Mathf.RoundToInt((turn.To - turn.From) / 11.25f));
            float metres = deep.To * Mathf.Deg2Rad, each = (turn.To - turn.From) / lengths;
            Vector3 min = Flat(turn.From, deep, high.From, false), max = Flat(turn.To, deep, high.To, true), size = max - min, middle = (min + max) * 0.5f;
            Vector2 picture = new Vector2(Shape.Vary(0f, 1f), Shape.Vary(0f, 1f));
            for (int i = 0; i < lengths; i++)
            {
                bool first = i == 0, last = i + 1 == lengths;
                Solid length = Solid.Box(size).Bevel(size, bevel);
                length.Cut(new Vector3((turn.From + each * i) * metres - middle.x, 0f, 0f), new Vector3(-1f, 0f, 0f));
                length.Cut(new Vector3((turn.From + each * (i + 1)) * metres - middle.x, 0f, 0f), new Vector3(1f, 0f, 0f));
                Bent.Lay(Shape, length, p => At((p.x + middle.x) / metres, p.z + middle.z, p.y + middle.y), swatch, 0,
                    n => (n.x > 0.99f && !last) || (n.x < -0.99f && !first), picture);
            }
        }

        /// <summary>Upright boards side by side over the degrees given, a little uneven in depth.</summary>
        public void Boards(Swatch swatch, int count, (float From, float To) turn, (float From, float To) deep, (float From, float To) high, float uneven = 0.012f, float chamfer = 0.02f)
        {
            float each = (turn.To - turn.From) / count;
            for (int i = 0; i < count; i++)
                Block(swatch, 1, (turn.From + each * i, turn.From + each * (i + 1)), (deep.From + Shape.Vary(0f, uneven), deep.To + Shape.Vary(-uneven, uneven)), high, chamfer);
        }

        /// <summary>A wooden wall's boxes, which rain gets past as past the game's; for a battlement a narrower one on top.</summary>
        public void Colliders(float degrees, int count, float y, float high)
        {
            float each = degrees / count, wide = 2f * (TowerRing.Inner + Wood) * Mathf.Tan(each * 0.5f * Mathf.Deg2Rad);
            for (int i = 0; i < count; i++)
            {
                Frame box = heart.TurnY(-degrees * 0.5f + each * (i + 0.5f)).Move(0f, y, TowerRing.Inner + Wood * 0.5f);
                Shape.Collider(box, new Vector3(wide, high, Wood), true);
            }
        }
    }
}
