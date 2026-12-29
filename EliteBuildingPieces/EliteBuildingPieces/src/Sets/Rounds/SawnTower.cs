using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>
    /// The round tower in black marble and grausten, which the game cuts smooth: sawn blocks in courses whose joints pass
    /// each other, paving in rings, plain wedge steps round an eight-sided newel. Plan, colliders and snap points are the
    /// rough stone tower's (<see cref="CastleTower"/>, <see cref="CastleStair"/>).
    /// </summary>
    public static class SawnTower
    {
        private const float In = TowerRing.Inner, Out = TowerRing.Outer, Half = RingWork.Half;

        /// <summary>The wall section: two high courses in marble, three and a band standing out in grausten.</summary>
        public static void Wall(Shape s, Mason m)
        {
            bool banded = m.Tier == Tier.Grausten;
            int courses = banded ? 3 : 2;
            float high = (banded ? 1.8f : 2f) / courses;
            RingWork ring = new RingWork(s, TowerRing.Heart);
            for (int i = 0; i < courses; i++)
                Course(ring, m, (-1f + high * i, -1f + high * (i + 1)), i % 2 == 0);
            if (banded)
                ring.Stone(m.Face, (-Half, Half), (In, Out + 0.05f), (0.8f, 1f), 0.03f);
            TowerRing.Colliders(s, TowerRing.Section, 3, 0f, 2f);
            TowerRing.Snaps(s, "top", 1f);
            TowerRing.Snaps(s, "bottom", -1f);
        }

        // Two long blocks, or one between two halves.
        private static void Course(RingWork ring, Mason m, (float, float) high, bool two)
        {
            foreach ((float, float) turn in two ? new[] { (-Half, 0f), (0f, Half) } : new[] { (-Half, -Half * 0.5f), (-Half * 0.5f, Half * 0.5f), (Half * 0.5f, Half) })
                ring.Stone(m.Face, turn, (In, Out), high, 0.032f);
        }

        /// <summary>The battlement section: the wall's courses 1 m high, one merlon over the middle under a sloped coping.</summary>
        public static void Battlement(Shape s, Mason m)
        {
            const float merlon = 10f, top = CastleWalls.Merlon;
            RingWork ring = new RingWork(s, TowerRing.Heart);
            Course(ring, m, (-1f, m.Tier == Tier.Grausten ? -0.2f : 0f), true);
            if (m.Tier == Tier.Grausten)
                ring.Stone(m.Face, (-Half, Half), (In, Out + 0.05f), (-0.2f, 0f), 0.03f);
            ring.Stone(m.Face, (-merlon, merlon), (In + 0.02f, Out - 0.02f), (-0.03f, top + 0.02f), 0.03f);
            Hewn cap = CastleStone.Coping(m, 1.36f, 1f + CastleWalls.CapOver, CastleWalls.CapHigh).Move(0f, top, 0f);
            TowerRing.Bend(cap, 1.36f, merlon * 2f + 2.3f).Lay(s, TowerRing.Heart);
            TowerRing.Colliders(s, TowerRing.Section, 3, -0.5f, 1f);
            TowerRing.Colliders(s, merlon * 2f, 1, 0.48f, 0.96f);
            TowerRing.Snaps(s, "mid", 0f);
            TowerRing.Snaps(s, "bottom", -1f);
        }

        private const float Paving = 0.44f, Rim = In + 0.04f;

        /// <summary>The floor slice, 1 m thick like the stone one, on its pivot 2 m out from the tower's middle.</summary>
        public static void Floor(Shape s, Mason m)
        {
            Frame heart = Frame.At(0f, 0f, -2f);
            RingWork ring = new RingWork(s, heart);
            for (int i = 0; i < 4; i++)
                ring.Block(m.Face, 1, (-Half + 11.25f * i, -Half + 11.25f * (i + 1)), (0f, Rim), (-0.5f, Paving), 0f);
            int outer = m.Tier == Tier.Marble ? 4 : 3;
            foreach ((int tiles, float from, float to) in new[] { (1, 0f, 1f), (2, 1f, 2f), (outer, 2f, Rim) })
            {
                for (int i = 0; i < tiles; i++)
                    Tile(ring, m, (-Half + TowerRing.Section * i / tiles, -Half + TowerRing.Section * (i + 1) / tiles), from, to);
            }
            for (float r = 0.25f; r < In; r += 0.5f)
                s.Collider(heart.Move(0f, 0f, r), new Vector3(2f * r * Mathf.Tan(Half * Mathf.Deg2Rad), 1f, 0.5f));
            foreach ((string place, float y) in new[] { ("top", 0.5f), ("bottom", -0.5f) })
            {
                s.Snap(place, 0f, y, -2f);
                foreach (float side in new[] { Half, -Half })
                {
                    Vector3 p = heart.Point(TowerRing.At(side, In, y));
                    s.Snap(place, p.x, p.y, p.z);
                }
            }
        }

        // A paving stone on the slice's bed, its upper edges taken off so that the joints show.
        private static void Tile(RingWork ring, Mason m, (float From, float To) turn, float from, float to)
        {
            const float edge = 0.022f, top = 0.5f;
            float metres = to * Mathf.Deg2Rad;
            Vector3 min = new Vector3(turn.From * metres, Paving - 0.02f, from), max = new Vector3(turn.To * metres, top, to);
            Solid tile = Solid.Box(min, max);
            tile.Cut(new Vector3(max.x - edge, top, 0f), new Vector3(1f, 1f, 0f)).Cut(new Vector3(min.x + edge, top, 0f), new Vector3(-1f, 1f, 0f));
            tile.Cut(new Vector3(0f, top, max.z - edge), new Vector3(0f, 1f, 1f)).Cut(new Vector3(0f, top, min.z + edge), new Vector3(0f, 1f, -1f));
            ring.Lay(tile, to, m.Face, 0);
        }

        private const float Newel = 0.62f, Deep = 0.3f;

        /// <summary>The spiral stair's eighth, clockwise going up.</summary>
        public static void Spiral(Shape s, Mason m)
        {
            RingWork ring = new RingWork(s, Frame.Identity);
            for (int i = 0; i < CastleStair.Steps; i++)
            {
                float top = CastleStair.Rise * (i + 1), from = CastleStair.Turn * i, to = from + CastleStair.Turn;
                ring.Block(m.Face, 2, (from - 0.6f, i + 1 < CastleStair.Steps ? to + 2.5f : to - 0.2f), (0.15f, In - 0.01f), (top - Deep, top), 0.025f);
            }
            Octagon(s, m, Newel, 0f, 1f);
            Octagon(s, m, Newel + 0.1f, 0.84f, 0.985f);
            // Not in one plane with a floor laid round the newel's top.
            Octagon(s, m, Newel - 0.05f, 0.95f, 1.012f);
            CastleStair.Walk(s, Newel, false);
        }

        // Eight sides, so that the next section, an eighth further round, carries them on.
        private static void Octagon(Shape s, Mason m, float wide, float low, float high)
        {
            float half = wide * 0.5f;
            s.Add(Bent.Timber(new Vector3(-half, low, -half), new Vector3(half, high, half), 1, wide * 0.2929f), Frame.Identity, m.Face);
        }
    }
}
