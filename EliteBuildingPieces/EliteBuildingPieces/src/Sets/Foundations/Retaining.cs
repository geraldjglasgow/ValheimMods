using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Foundations
{
    /// <summary>
    /// The retaining wall that holds a bank back (+z is the earth): a metre thick at the ground and a little less at its
    /// top, both faces leaning toward the earth, with a metre of stone below the point it was placed at. Snapped foot on
    /// top by the front, a second one carries the lean on.
    /// </summary>
    public static class Retaining
    {
        private const float Foot = -1f, Front = 0.125f, Behind = 0.0625f;

        private static readonly (float, float)[] Low = { (0.62f, 0.75f), (0.56f, 0.64f), (0.52f, 0.58f), (0.18f, 0.44f) };
        private static readonly (float, float)[] High = { (0.62f, 0.75f), (0.56f, 0.66f), (0.54f, 0.62f), (0.5f, 0.56f), (0.42f, 0.5f), (0.24f, 0.46f) };
        private static readonly (float, float)[] LowEnd = { (0.66f, 0.5f), (0.62f, 0.5f), (0.5f, 0.5f) };
        private static readonly (float, float)[] HighEnd = { (0.66f, 0.5f), (0.62f, 0.5f), (0.6f, 0.5f), (0.56f, 0.5f), (0.4f, 0.5f) };
        private static readonly (float, float)[] LowBack = { (0.66f, 0.9f), (0.66f, 0.8f), (0.56f, 0.66f) };
        private static readonly (float, float)[] HighBack = { (0.76f, 0.95f), (0.72f, 0.85f), (0.66f, 0.75f), (0.74f, 0.66f) };

        public static void Wall(Shape s) => Lay(s, 2f, High, HighBack, HighEnd);

        public static void Half(Shape s) => Lay(s, 1f, Low, LowBack, LowEnd);

        private static void Lay(Shape s, float top, (float, float)[] courses, (float, float)[] behind, (float, float)[] ends)
        {
            Laying lay = new Laying(s);
            float front = -0.5f + Front * top, back = 0.5f + Behind * top;
            lay.Courses(new Laying.Run { From = new Vector3(-1f, 0f, -0.5f), To = new Vector3(1f, 0f, -0.5f), Out = new Vector3(0f, 0f, -1f),
                Stand = y => -Front * Mathf.Max(0f, y) }, Foot, courses);
            lay.Courses(new Laying.Run { From = new Vector3(-1f, 0f, 0.5f), To = new Vector3(1f, 0f, 0.5f), Out = new Vector3(0f, 0f, 1f),
                Stand = y => Behind * Mathf.Max(0f, y) }, Foot, behind);
            foreach (float x in new[] { -1f, 1f })
                lay.End(new Vector3(x, 0f, -0.2f), new Vector3(x, 0f, 0.28f), new Vector3(x, 0f, 0f), Foot, ends);
            lay.Core(new Vector3(-0.85f, Foot + 0.05f, -0.22f), new Vector3(0.85f, top * 0.5f - 0.2f, 0.24f));
            lay.Core(new Vector3(-0.83f, top * 0.5f - 0.2f, -0.08f), new Vector3(0.83f, top - 0.08f, 0.36f));
            lay.Top(-1f, 1f, front, back, top);
            float half = (top - Foot) * 0.5f, split = Foot + half;
            s.Collider(Frame.At(0f, Foot + half * 0.5f, 0.02f), new Vector3(2f, half, 0.96f));
            s.Collider(Frame.At(0f, split + half * 0.5f, (front + back) * 0.5f - 0.02f), new Vector3(2f, half, back - front + 0.02f));
            foreach (float x in new[] { -1f, 1f })
            {
                foreach (float z in new[] { -0.5f, 0f, 0.5f })
                    s.Snap("bottom", x, 0f, z);
                foreach (float z in new[] { front, (front + back) * 0.5f, back })
                    s.Snap("top", x, top, z);
            }
        }
    }
}
