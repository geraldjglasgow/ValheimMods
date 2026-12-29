using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StoneBasics
{
    /// <summary>
    /// The wall tops in smooth stone: the stone battlement's sizes and rhythm (<see cref="CastleWalls"/>: a merlon of a metre,
    /// half a gap at each end), in courses with a string of moulding under the merlons and a hipped coping. As thick as the
    /// stone's walls; a thin wall's corner stands where the middles of two walls meet.
    /// </summary>
    public static class AshlarTops
    {
        private const float String = 0.12f, StringOut = 0.05f, Over = 0.07f, Eaves = CastleWalls.Merlon + 0.14f, Ridge = CastleWalls.Merlon + 0.32f;

        /// <summary>2 m wide, 2 m high, its middle at the origin.</summary>
        public static void Battlement(Shape s, Mason m)
        {
            Breast(s, m, Frame.Identity, -1f, 1f, 1f);
            Merlon(s, m, Frame.Identity, -0.5f, 0.5f);
            Cap(s, m, Frame.Identity, -0.5f - Over, 0.5f + Over, Hip(-0.5f - Over, -1f), Hip(0.5f + Over, 1f));
            foreach (float x in new[] { 1f, -1f })
            {
                Ashlar.Snaps(s, m, "bottom", x, -1f);
                Ashlar.Snaps(s, m, "mid", x, 0f);
            }
        }

        /// <summary>
        /// The corner, the turn at +x +z: one leg along x and one along z, each written along its own x. The first goes on
        /// through the turn, the second stops at it; their copings meet on the mitre.
        /// </summary>
        public static void Corner(Shape s, Mason m)
        {
            float line = Ashlar.Thin(m) ? 1f : 0.5f, half = Ashlar.Deep(m) * 0.5f, end = line + half, stop = line - half;
            Frame first = Frame.At(0f, 0f, line), second = Frame.At(line, 0f, 0f).TurnY(-90f);
            Breast(s, m, first, -1f, end, end + StringOut);
            Breast(s, m, second, -1f, stop, stop - StringOut);
            Merlon(s, m, first, -0.5f, end);
            Merlon(s, m, second, -0.5f, stop);
            Cap(s, m, first, -0.5f - Over, end + Over, Hip(-0.5f - Over, -1f), new Saw(line, 0f, new Vector3(1f, 0f, -1f)));
            Cap(s, m, second, -0.5f - Over, end + Over, Hip(-0.5f - Over, -1f), new Saw(line, 0f, new Vector3(1f, 0f, 1f)));
            CornerSnaps(s, m);
        }

        private static void CornerSnaps(Shape s, Mason m)
        {
            (float X, float Z)[] corners = Ashlar.Thin(m) ? new[] { (-1f, 1f), (1f, -1f), (1f, 1f) }
                : new[] { (-1f, 1f), (-1f, 0f), (0f, -1f), (1f, -1f), (1f, 1f) };
            foreach ((float x, float z) in corners)
            {
                s.Snap("bottom", x, -1f, z);
                s.Snap("mid", x, 0f, z);
            }
        }

        // The breast wall a metre high, the string along its top; the string of a leg may end elsewhere than its wall.
        private static void Breast(Shape s, Mason m, Frame leg, float from, float to, float stringTo)
        {
            float half = Ashlar.Deep(m) * 0.5f;
            Ashlar.Courses(s, m, leg, new Vector3(from, -1f, -half), new Vector3(to, -String, half));
            Ashlar.Block(s, m, leg, new Vector3(from, -String, -half - StringOut), new Vector3(stringTo, 0f, half + StringOut));
            s.Collider(leg.Move((from + to) * 0.5f, -0.5f, 0f), new Vector3(to - from, 1f, Ashlar.BoxDeep(m)));
        }

        private static void Merlon(Shape s, Mason m, Frame leg, float from, float to)
        {
            const float in_ = 0.02f;
            float half = Ashlar.Deep(m) * 0.5f - in_, high = Ridge - 0.08f;
            Ashlar.Block(s, m, leg, new Vector3(from, -0.01f, -half), new Vector3(to, CastleWalls.Merlon, half));
            s.Collider(leg.Move((from + to) * 0.5f, high * 0.5f, 0f), new Vector3(to - from, high, Ashlar.BoxDeep(m)));
        }

        // The coping: it falls from its ridge to both faces, and to the ends given.
        private static void Cap(Shape s, Mason m, Frame leg, float from, float to, Saw left, Saw right)
        {
            float half = Ashlar.Deep(m) * 0.5f + Over;
            Saw front = new Saw(0f, Ridge, new Vector3(0f, half, Eaves - Ridge)), back = new Saw(0f, Ridge, new Vector3(0f, half, Ridge - Eaves));
            Ashlar.Block(s, m, leg, new Vector3(from, CastleWalls.Merlon, -half), new Vector3(to, Ridge, half), front, back, left, right);
        }

        private static Saw Hip(float x, float way) => new Saw(x, Eaves, new Vector3(way * (Ridge - Eaves), 0.4f, 0f));

        private const float SlitLow = -0.5f, SlitHigh = 0.72f, SlitOut = 0.12f;

        /// <summary>
        /// The arrow slit, 2 m by 2 m, its middle at the origin: a hand wide outside (+z) and splayed inside, with a small
        /// hood over it outside.
        /// </summary>
        public static void ArrowSlit(Shape s, Mason m)
        {
            float half = Ashlar.Deep(m) * 0.5f, inside = Ashlar.Thin(m) ? 0.36f : 0.46f;
            Ashlar.Courses(s, m, Frame.Identity, new Vector3(-1f, -1f, -half), new Vector3(1f, SlitLow, half));
            Ashlar.Block(s, m, Frame.Identity, new Vector3(-1f, SlitHigh, -half), new Vector3(1f, 1f, half));
            Ashlar.Block(s, m, Frame.Identity, new Vector3(-0.34f, SlitHigh - 0.05f, half - 0.08f), new Vector3(0.34f, SlitHigh + 0.1f, half + 0.05f));
            s.Collider(Frame.At(0f, (SlitLow - 1f) * 0.5f, 0f), new Vector3(2f, 1f + SlitLow, Ashlar.BoxDeep(m)));
            s.Collider(Frame.At(0f, (SlitHigh + 1f) * 0.5f, 0f), new Vector3(2f, 1f - SlitHigh, Ashlar.BoxDeep(m)));
            foreach (float side in new[] { 1f, -1f })
            {
                Jamb(s, m, side, half, inside);
                Ashlar.Snaps(s, m, "top", side, 1f);
                Ashlar.Snaps(s, m, "bottom", side, -1f);
            }
        }

        // One side of the slit in two courses, sawn to the splay; its boxes follow it.
        private static void Jamb(Shape s, Mason m, float side, float half, float inside)
        {
            float middle = (SlitLow + SlitHigh) * 0.5f, high = SlitHigh - SlitLow, deep = half * 2f, edge = (SlitOut + inside) * 0.5f;
            Saw splay = new Saw(side * edge, 0f, new Vector3(-side * deep, 0f, SlitOut - inside));
            foreach ((float bottom, float top) in new[] { (SlitLow, middle), (middle, SlitHigh) })
            {
                float a = side * SlitOut, b = side;
                Ashlar.Block(s, m, Frame.Identity, new Vector3(Mathf.Min(a, b), bottom, -half), new Vector3(Mathf.Max(a, b), top, half), splay);
            }
            float box = Ashlar.BoxDeep(m), thick = Ashlar.Thin(m) ? 0.14f : 0.3f, turn = Mathf.Atan2(inside - SlitOut, deep) * Mathf.Rad2Deg;
            s.Collider(Frame.At(side * (1f + inside) * 0.5f, middle, 0f), new Vector3(1f - inside, high, box));
            s.Collider(Frame.At(side * edge, middle, 0f).TurnY(-side * turn).Move(side * thick * 0.5f, 0f, 0f), new Vector3(thick, high, box));
        }
    }
}
