using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crossings;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// The lift's head, its upper stop: a hoist that stands on the upper floor behind the shaft and reaches over it. Two posts
    /// on sills carry a pair of beams with a wheel at each end; the rope comes up over them and winds on a drum between the
    /// posts, whose cranks turn as the lift moves (<see cref="Drum"/>). Its pivot is on the shaft's edge at the floor's snap
    /// points, the shaft in front of it (-z), so it snaps to the floor's edge there.
    /// </summary>
    public static class LiftHeadShape
    {
        /// <summary>The moving part's name.</summary>
        public const string Drum = "drum";

        private const float Wheel = 0.11f, Back = 0.27f, DrumHigh = 1.02f, Wide = 0.37f;

        /// <summary>How high the wheels' axles are; the rope hangs from the front one down the middle of the shaft.</summary>
        public static float Axle(float half) => LiftShape.Ring(half) + 0.42f;

        /// <summary>Where the rope leaves the front wheel, in the head's own frame.</summary>
        public static Vector3 Hoist(float half) => new Vector3(0f, Axle(half), -half);

        public static void SmallHead(Shape s, Timber t) => Head(s, t, LiftShape.Small);

        public static void LargeHead(Shape s, Timber t) => Head(s, t, LiftShape.Large);

        private static void Head(Shape s, Timber t, float half)
        {
            float axle = Axle(half);
            foreach (float side in new[] { -1f, 1f })
                Leg(s, t, side * Wide, axle - 0.2f, half);
            t.Post(s, new Vector3(-Wide - 0.2f, axle - 0.18f, Back), new Vector3(Wide + 0.2f, axle - 0.18f, Back), 0.17f, 0.18f);
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * 0.115f;
                s.Beam(new Vector3(x, axle, Back + 0.28f), new Vector3(x, axle, -half - 0.08f), 0.1f, 0.19f, t.Frame, 0.02f);
                t.Post(s, new Vector3(side * (Wide - 0.03f), axle - 1.05f, Back - 0.02f), new Vector3(side * 0.12f, axle - 0.1f, -half * 0.55f), 0.11f, 0.11f);
            }
            foreach (float z in new[] { Wheel - half, Back })
                Sheave(s, t, new Vector3(0f, axle, z));
            Haul(s, half, axle);
            Winding(s.Node(Drum, Frame.At(0f, DrumHigh, Back)), t);
            s.Collider(Frame.At(0f, axle, (Back + 0.28f - half - 0.08f) * 0.5f), new Vector3(0.34f, 0.2f, half + Back + 0.36f), true);
            for (float x = -half; x <= half; x += half)
                s.Snap(x == 0f ? "mid" : "corner", x, 0f, 0f);
        }

        // A post on a sill that runs back from the shaft, stayed from behind: the weight hangs in front.
        private static void Leg(Shape s, Timber t, float x, float top, float half)
        {
            float back = half > 1.5f ? 1.35f : 1f;
            t.Post(s, new Vector3(x, 0.1f, Back), new Vector3(x, top, Back), 0.17f, 0.17f);
            s.Beam(new Vector3(x, 0.13f, 0.08f), new Vector3(x, 0.13f, back + 0.12f), 0.2f, 0.15f, t.Frame, 0.024f);
            t.Post(s, new Vector3(x, 0.17f, back), new Vector3(x, 1.32f, Back + 0.03f), 0.12f, 0.12f);
            s.Box(Frame.At(x, 0.27f, Back), new Vector3(0.195f, 0.1f, 0.195f), t.Iron, 1, 0.01f);
            s.Collider(Frame.At(x, top * 0.5f + 0.04f, Back), new Vector3(0.18f, top - 0.04f, 0.18f));
            s.Collider(Frame.At(x, 0.13f, back * 0.5f + 0.1f), new Vector3(0.2f, 0.15f, back + 0.04f));
        }

        private static void Sheave(Shape s, Timber t, Vector3 at)
        {
            Vector3 half = new Vector3(0.045f, 0f, 0f), pin = new Vector3(0.19f, 0f, 0f);
            s.Log(at - half, at + half, Wheel - 0.02f, Wheel - 0.02f, t.Frame, 10);
            s.Log(at - pin, at + pin, 0.028f, 0.028f, t.Iron, 6);
        }

        // From the front wheel over the back one and down to the drum.
        private static void Haul(Shape s, float half, float axle)
        {
            const float r = Wheel;
            List<Vector3> path = new List<Vector3> { new Vector3(0f, axle - 0.02f, -half) };
            foreach (float a in new[] { 30f, 60f, 90f })
                path.Add(Round(axle, Wheel - half, 180f - a, r));
            foreach (float a in new[] { 90f, 60f, 30f, 0f })
                path.Add(Round(axle, Back, a, r));
            path.Add(new Vector3(0f, DrumHigh + 0.02f, Back + 0.145f));
            Ropes.Lay(s, path, LiftShape.RopeThick, 6);
        }

        private static Vector3 Round(float axle, float z, float degrees, float r)
        {
            float a = degrees * Mathf.Deg2Rad;
            return new Vector3(0f, axle + Mathf.Sin(a) * r, z + Mathf.Cos(a) * r);
        }

        // In the drum's frame, its axle along x.
        private static void Winding(Shape s, Timber t)
        {
            s.Log(new Vector3(-Wide - 0.18f, 0f, 0f), new Vector3(Wide + 0.18f, 0f, 0f), 0.05f, 0.05f, t.Iron, 7);
            s.Log(new Vector3(-Wide + 0.1f, 0f, 0f), new Vector3(Wide - 0.1f, 0f, 0f), 0.115f, 0.115f, t.Frame, 10);
            foreach (float side in new[] { -1f, 1f })
            {
                s.Log(new Vector3(side * (Wide - 0.13f), 0f, 0f), new Vector3(side * (Wide - 0.095f), 0f, 0f), 0.2f, 0.2f, t.Frame, 10);
                float x = side * (Wide + 0.17f), end = side * 0.3f;
                s.Box(Frame.At(x, end * 0.5f, 0f), new Vector3(0.05f, 0.4f, 0.075f), t.Iron, 1, 0.01f);
                s.Log(new Vector3(x, end, 0f), new Vector3(x + side * 0.22f, end, 0f), 0.034f, 0.038f, t.Frame, 7);
            }
            Ropes.Wind(s, Frame.Identity.TurnZ(90f), 0.145f, LiftShape.RopeThick * 0.9f, 6);
        }
    }
}
