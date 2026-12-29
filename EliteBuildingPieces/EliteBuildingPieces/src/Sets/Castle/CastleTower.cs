using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Castle
{
    /// <summary>
    /// The round tower's sections (<see cref="TowerRing"/>): the wall, the battlement that crowns it and the floor slice
    /// that fits inside it. Turned two notches from the one before, each snaps to its side; eight close the ring.
    /// </summary>
    public static class CastleTower
    {
        /// <summary>The wall section, 2 m high round its middle.</summary>
        public static void Wall(Shape s, Mason m)
        {
            TowerRing.Bend(m.Slab(), 4f, TowerRing.Section).Lay(s, TowerRing.Heart);
            TowerRing.Colliders(s, TowerRing.Section, 3, 0f, 2f);
            TowerRing.Snaps(s, "top", 1f);
            TowerRing.Snaps(s, "bottom", -1f);
        }

        private const float Merlon = 20f;

        /// <summary>The battlement section: a breast wall 1 m high, a merlon over its middle, half a gap at each end.</summary>
        public static void Battlement(Shape s, Mason m)
        {
            TowerRing.Bend(m.Slab().Between(1, 0f, 3f, m.Face).Move(0f, -1f, 0f), 4f, TowerRing.Section).Lay(s, TowerRing.Heart);
            Hewn tooth = CastleStone.Course(m.Block(), 1f, CastleWalls.Merlon + 0.06f, 0.95f).Move(0f, CastleWalls.Merlon * 0.5f, 0f);
            TowerRing.Bend(tooth, 1f, Merlon).Lay(s, TowerRing.Heart);
            Hewn cap = CastleStone.Coping(m, 1.36f, 1f + CastleWalls.CapOver, CastleWalls.CapHigh).Move(0f, CastleWalls.Merlon, 0f);
            TowerRing.Bend(cap, 1.36f, Merlon + 2.3f).Lay(s, TowerRing.Heart);
            TowerRing.Colliders(s, TowerRing.Section, 3, -0.5f, 1f);
            TowerRing.Colliders(s, Merlon, 1, 0.48f, 0.96f);
            TowerRing.Snaps(s, "mid", 0f);
            TowerRing.Snaps(s, "bottom", -1f);
        }

        /// <summary>
        /// The floor slice, 1 m thick like the stone floor: a wedge of 45 degrees from the tower's middle to its wall, paved
        /// in rings with the stone floor's own tiles. It stands on its own middle, 2 m out from the tower's.
        /// </summary>
        public static void Floor(Shape s, Mason m)
        {
            const float out_ = 2f;
            Frame heart = Frame.At(0f, 0f, -out_);
            Tile(s, m, heart, 0, -11.25f, 22.5f, 2f);
            Tile(s, m, heart, 1, 11.25f, 22.5f, 2f);
            Tile(s, m, heart, 2, 0f, 45f, 1f);
            Tile(s, m, heart, 3, 0f, 45f, 0f);
            Edges(s, m, heart);
            for (float r = 0.25f; r < TowerRing.Inner; r += 0.5f)
                s.Collider(heart.Move(0f, 0f, r), new Vector3(2f * r * Mathf.Tan(22.5f * Mathf.Deg2Rad), 1f, 0.5f));
            foreach (float y in new[] { 0.5f, -0.5f })
            {
                string place = y > 0f ? "top" : "bottom";
                s.Snap(place, 0f, y, -out_);
                foreach (float side in new[] { 22.5f, -22.5f })
                {
                    Vector3 p = heart.Point(TowerRing.At(side, TowerRing.Inner, y));
                    s.Snap(place, p.x, p.y, p.z);
                }
            }
        }

        // One paving tile of the floor's (the column picks which) bent into its place in the ring that starts at this radius.
        private static void Tile(Shape s, Mason m, Frame heart, int column, float at, float degrees, float from)
        {
            float x = column - 1.5f;
            Hewn tile = m.Paving().Between(0, x - 0.5f, x + 0.5f).Between(2, 0f, 1f);
            // Every ring bends at the same angles, so no slit opens between two of them.
            for (float turn = 11.25f - degrees * 0.5f; turn < degrees * 0.5f; turn += 11.25f)
                tile.Score(new Vector3(x + turn / degrees, 0f, 0f), new Vector3(1f, 0f, 0f));
            tile.Map(p => TowerRing.At(at + (p.x - x) * degrees, from + p.z * (from > 1.5f ? 1.04f : 1f), p.y)).Lay(s, heart);
        }

        // The slice's upright faces: its two sides, seen beside a stair, and its rim, seen where no wall stands round it.
        private static void Edges(Shape s, Mason m, Frame heart)
        {
            const float rim = TowerRing.Inner + 0.04f, half = TowerRing.Section * 0.5f;
            foreach (float side in new[] { half, -half })
                Upright(s, m, heart, Vector3.zero, TowerRing.At(side, rim, 0f), TowerRing.At(side + (side > 0f ? 90f : -90f), 1f, 0f));
            for (float turn = -half; turn < half; turn += 11.25f)
                Upright(s, m, heart, TowerRing.At(turn, rim, 0f), TowerRing.At(turn + 11.25f, rim, 0f), TowerRing.At(turn + 5.625f, 1f, 0f));
        }

        // The floor's side stone between two points, as high as the floor under the rounding of its top.
        private static void Upright(Shape s, Mason m, Frame heart, Vector3 a, Vector3 b, Vector3 normal)
        {
            Vector3 up = new Vector3(0f, 0.485f, 0f), down = new Vector3(0f, -0.5f, 0f);
            Vector2 size = new Vector2(Vector3.Distance(a, b), up.y - down.y);
            Vector2 Place(float along, float high) => m.PavingSide.At(along, high, size, Vector2.zero);
            s.Part(m.PavingSide.Look).Polygon(new[] { heart.Point(a + down), heart.Point(a + up), heart.Point(b + up), heart.Point(b + down) },
                new[] { Place(0f, 0f), Place(0f, size.y), Place(size.x, size.y), Place(size.x, 0f) }, normal);
        }
    }
}
