using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Foundations
{
    /// <summary>
    /// The footings: a level top half a metre above the point they were placed at (where the game's stone floor laid on
    /// the same ground has its top), a face that stands out going down, and a metre of stone below that point, so they
    /// close on uneven ground. The front is -z. The foot rounds back in under the ground, so one stands on another.
    /// </summary>
    public static class Footings
    {
        public const float Top = 0.5f, Foot = -1f;
        private const float Under = 0.41f, Stand = 0.28f, Widest = -0.45f, Tuck = 0.08f, Slab = 0.2f;

        private static readonly (float, float)[] Face = { (0.54f, 0.66f), (0.45f, 0.62f), (0.35f, 0.52f) };
        private static readonly (float, float)[] Back = { (0.54f, 0.76f), (0.45f, 0.68f), (0.35f, 0.56f) };
        private static readonly (float, float)[] Heart = { (0.56f, 0.6f), (0.46f, 0.6f), (0.32f, 0.6f) };

        private static readonly Vector3 South = new Vector3(0f, 0f, -1f), North = new Vector3(0f, 0f, 1f),
            West = new Vector3(-1f, 0f, 0f), East = new Vector3(1f, 0f, 0f);

        private static float Slope(float y) => y >= Widest ? Stand * (Top - y) / (Top - Widest) : Stand - (Stand - Tuck) * (Widest - y) / (Widest - Foot);

        private static Vector3 P(float x, float z) => new Vector3(x, 0f, z);

        public static void Straight(Shape s)
        {
            Laying lay = new Laying(s);
            lay.Courses(new Laying.Run { From = P(-1f, -0.5f), To = P(1f, -0.5f), Out = South, Stand = Slope }, Foot, Face);
            lay.Courses(new Laying.Run { From = P(-1f, 0.5f), To = P(1f, 0.5f), Out = North }, Foot, Back);
            lay.End(P(-1f, -0.3f), P(-1f, 0.3f), West, Foot, Heart);
            lay.End(P(1f, -0.3f), P(1f, 0.3f), East, Foot, Heart);
            lay.Core(new Vector3(-0.87f, -0.95f, -0.31f), new Vector3(0.87f, Under, 0.3f));
            lay.Top(-1f, 1f, -0.5f, 0.5f, Top);
            Body(s, -1f, 1f, -0.5f, 0.5f);
            Sloped(s, P(-1f, -0.5f), P(1f, -0.5f), South);
            foreach (float x in new[] { -1f, 1f })
                Ends(s, P(x, -0.5f), P(x, 0f), P(x, 0.5f));
        }

        public static void Block(Shape s)
        {
            Laying lay = new Laying(s);
            lay.Courses(new Laying.Run { From = P(-1f, -1f), To = P(1f, -1f), Out = South, Stand = Slope }, Foot, Face);
            lay.Courses(new Laying.Run { From = P(-1f, 1f), To = P(1f, 1f), Out = North }, Foot, Back);
            foreach (float x in new[] { -1f, 1f })
                lay.Courses(new Laying.Run { From = P(x, -0.66f), To = P(x, 0.66f), Out = x < 0f ? West : East, Wide = 0.78f }, Foot, Back);
            lay.Core(new Vector3(-0.87f, -0.95f, -0.86f), new Vector3(0.87f, Under, 0.86f));
            lay.Top(-1f, 1f, -1f, 1f, Top);
            Body(s, -1f, 1f, -1f, 1f);
            Sloped(s, P(-1f, -1f), P(1f, -1f), South);
            foreach (float x in new[] { -1f, 1f })
                Ends(s, P(x, -1f), P(x, 1f));
        }

        // Round a house's corner: arms a metre from the corner point toward -x and +z, the faces on -z and +x.
        public static void Outer(Shape s)
        {
            Laying lay = new Laying(s);
            lay.Courses(new Laying.Run { From = P(-1f, -0.5f), To = P(0.5f, -0.5f), Out = South, Stand = Slope, GrowTo = 1f, TrimTo = 0.54f }, Foot, Face);
            lay.Courses(new Laying.Run { From = P(0.5f, -0.5f), To = P(0.5f, 1f), Out = East, Stand = Slope, GrowFrom = 1f, TrimFrom = 0.54f }, Foot, Face);
            lay.Corner(P(0.5f, -0.5f), South, East, Slope, Foot, (0.52f, 0.66f), (0.48f, 0.66f), (0.34f, 0.6f));
            lay.Courses(new Laying.Run { From = P(-1f, 0.5f), To = P(-0.3f, 0.5f), Out = North }, Foot, Back);
            lay.Courses(new Laying.Run { From = P(-0.5f, 0.3f), To = P(-0.5f, 1f), Out = West }, Foot, Back);
            lay.End(P(-1f, -0.3f), P(-1f, 0.3f), West, Foot, Heart);
            lay.End(P(-0.3f, 1f), P(0.3f, 1f), North, Foot, Heart);
            lay.Core(new Vector3(-0.87f, -0.95f, -0.31f), new Vector3(0.3f, Under, 0.27f));
            lay.Core(new Vector3(-0.27f, -0.95f, 0.27f), new Vector3(0.28f, Under, 0.87f));
            lay.Top(-1f, 0.53f, -0.5f, 0.5f, Top);
            lay.Top(-0.5f, 0.53f, 0.5f, 1f, Top, 0f);
            Body(s, -1f, 0.5f, -0.5f, 0.5f);
            Body(s, -0.5f, 0.5f, 0.5f, 1f);
            Sloped(s, P(-1f, -0.5f), P(0.62f, -0.5f), South);
            Sloped(s, P(0.5f, -0.62f), P(0.5f, 1f), East);
            Ends(s, P(-1f, -0.5f), P(-1f, 0f), P(-1f, 0.5f));
            Ends(s, P(-0.5f, 1f), P(0f, 1f), P(0.5f, 1f));
        }

        // Into an inner corner: arms toward -x and -z, the faces on -z and -x meeting in the angle.
        public static void Inner(Shape s)
        {
            Laying lay = new Laying(s);
            lay.Courses(new Laying.Run { From = P(-1f, -0.5f), To = P(-0.42f, -0.5f), Out = South, Stand = Slope, GrowTo = -1f }, Foot, Face);
            lay.Courses(new Laying.Run { From = P(-0.5f, -1f), To = P(-0.5f, -0.42f), Out = West, Stand = Slope, GrowTo = -1f }, Foot, Face);
            lay.Courses(new Laying.Run { From = P(-1f, 0.5f), To = P(0.5f, 0.5f), Out = North }, Foot, Back);
            lay.Courses(new Laying.Run { From = P(0.5f, -1f), To = P(0.5f, 0.5f), Out = East }, Foot, Back);
            lay.End(P(-1f, -0.3f), P(-1f, 0.3f), West, Foot, Heart);
            lay.End(P(-0.3f, -1f), P(0.3f, -1f), South, Foot, Heart);
            lay.Core(new Vector3(-0.87f, -0.95f, -0.31f), new Vector3(0.3f, Under, 0.3f));
            lay.Core(new Vector3(-0.31f, -0.95f, -0.87f), new Vector3(0.28f, Under, -0.31f));
            lay.Core(new Vector3(-0.46f, -0.95f, -0.46f), new Vector3(-0.31f, Under, -0.31f));
            lay.Top(-1f, 0.5f, -0.5f, 0.5f, Top);
            lay.Top(-0.5f, 0.5f, -1f, -0.5f, Top, 0f);
            lay.Top(-0.58f, -0.22f, -0.62f, -0.3f, Top, 0f);
            Body(s, -1f, 0.5f, -0.5f, 0.5f);
            Body(s, -0.5f, 0.5f, -1f, -0.5f);
            Sloped(s, P(-1f, -0.5f), P(-0.62f, -0.5f), South);
            Sloped(s, P(-0.5f, -1f), P(-0.5f, -0.62f), West);
            Ends(s, P(-1f, -0.5f), P(-1f, 0f), P(-1f, 0.5f));
            Ends(s, P(-0.5f, -1f), P(0f, -1f), P(0.5f, -1f));
        }

        private static void Body(Shape s, float x0, float x1, float z0, float z1) =>
            s.Collider(Frame.At((x0 + x1) * 0.5f, (Top + Foot) * 0.5f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, Top - Foot, z1 - z0));

        // The leaning face, one flat slab from the top edge to where the foot is widest.
        private static void Sloped(Shape s, Vector3 from, Vector3 to, Vector3 outward)
        {
            float high = Top - Widest;
            Vector3 middle = (from + to) * 0.5f + outward * (Stand * 0.5f);
            middle.y = (Top + Widest) * 0.5f;
            Frame at = Laying.Facing(middle, outward).TurnX(Mathf.Atan2(Stand, high) * Mathf.Rad2Deg).Move(0f, 0f, Slab * 0.5f);
            s.Collider(at, new Vector3(Vector3.Distance(from, to), Mathf.Sqrt(Stand * Stand + high * high), Slab));
        }

        // Snap points at these places of the top edge, and straight under them at the foot.
        private static void Ends(Shape s, params Vector3[] places)
        {
            foreach (Vector3 p in places)
            {
                s.Snap("top", p.x, Top, p.z);
                s.Snap("bottom", p.x, Foot, p.z);
            }
        }
    }
}
