using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crossings;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// The lift's shape in two sizes: 2 m by 2 m for people and small animals, 4 m by 4 m for a cart with the player who
    /// pulls it. It takes a floor's place and has its pivot, snap points and height. What stays is a sunken bed; the platform
    /// (<see cref="Platform"/>, moved by <see cref="LiftCar"/>) rests in it, open in front and behind, with a rail on
    /// either side and four ropes from its posts to an iron ring (<see cref="Slings"/>). From the ring one rope
    /// (<see cref="Rope"/>) goes up to the lift's head.
    /// </summary>
    public static class LiftShape
    {
        /// <summary>The moving parts' names: the platform, and on it the slings and the rope above them.</summary>
        public const string Platform = "platform", Slings = "slings", Rope = "rope";

        /// <summary>The rope's thickness.</summary>
        public const float RopeThick = 0.036f;

        /// <summary>The platform's top and underside above the snap points while it is down.</summary>
        public const float Top = TownTimber.Top, Under = -0.1f;

        // The posts' middles stand this far in from the platform's place, so their lashings stay inside it.
        private const float Gap = 0.02f, PostTop = 1.05f, In = 0.145f;

        /// <summary>Half the platform's width in the two sizes.</summary>
        public const float Small = 1f, Large = 2f;

        /// <summary>How high above the snap points the slings meet.</summary>
        public static float Ring(float half) => half > 1.5f ? 2.95f : 2.15f;

        public static void SmallLift(Shape s, Timber t) => Lift(s, t, Small);

        public static void LargeLift(Shape s, Timber t) => Lift(s, t, Large);

        private static void Lift(Shape s, Timber t, float half)
        {
            Bed(s, t, half);
            Shape car = s.Node(Platform, Frame.Identity);
            Floor(car, t, half - Gap);
            foreach (float side in new[] { -1f, 1f })
                Side(car, t, half, Frame.At(side * (half - In), 0f, 0f).TurnY(90f));
            car.Collider(Frame.At(0f, (Top + Under) * 0.5f, 0f), new Vector3((half - Gap) * 2f, Top - Under, (half - Gap) * 2f));
            Sling(car.Node(Slings, Frame.Identity), t, half);
            Shape rope = car.Node(Rope, Frame.At(0f, Ring(half) + 0.1f, 0f));
            Ropes.Lay(rope, new[] { Vector3.zero, new Vector3(0f, 0.3f, 0f) }, RopeThick);
        }

        // Rough boards the platform settles on: what one looks at, and calls the lift by, while it is up.
        private static void Bed(Shape s, Timber t, float half)
        {
            const float thick = 0.07f, top = Under - 0.012f;
            int count = Mathf.RoundToInt(half * 2f);
            for (int i = 0; i < count; i++)
                s.Box(Frame.At(0f, top - thick * 0.5f - s.Vary(0f, 0.006f), -half + i + 0.5f), new Vector3(half * 2f - 0.01f, thick, 1f), t.Board, 0, 0.012f);
            s.Collider(Frame.At(0f, top - thick * 0.5f, 0f), new Vector3(half * 2f, thick, half * 2f), true);
            for (float a = -half; a <= half; a += half)
            {
                foreach (float edge in new[] { -half, half })
                {
                    s.Snap(a == 0f ? "mid" : "corner", a, 0f, edge);
                    if (a == 0f)
                        s.Snap("mid", edge, 0f, a);
                }
            }
        }

        private static void Floor(Shape car, Timber t, float half)
        {
            // Broad floors take two boards end to end: no tree gives a plank of 4 m in this width.
            float[] joints = half > 1.5f ? new[] { -half, 0f, half } : new[] { -half, half };
            for (int i = 0; i + 1 < joints.Length; i++)
                TownTimber.Deck(car, t, Frame.At(0f, 0f, 0f), joints[i], joints[i + 1], -half, half);
            for (float x = -half * 0.62f; x <= half; x += half * 0.62f)
                car.Box(Frame.At(x, Under + 0.045f, 0f), new Vector3(0.2f, 0.09f, half * 2f - 0.05f), t.Frame, 2, 0.018f);
        }

        // One side, along the frame's x: a post at each end, a rail and a lower rail.
        private static void Side(Shape car, Timber t, float half, Frame at)
        {
            float end = half - In;
            foreach (float x in new[] { -end, end })
            {
                TownTimber.Post(car, t, at.Move(x, 0f, 0f), Under + 0.01f, PostTop, 0.15f);
                Ropes.Wind(car, at.Move(x, PostTop - 0.1f, 0f), 0.11f, 0.024f, 2);
                car.Box(at.Move(x, 0.16f, 0f), new Vector3(0.175f, 0.09f, 0.175f), t.Iron, 1, 0.01f);
            }
            foreach (float y in new[] { 0.5f, 0.86f })
                t.Post(car, at.Point(new Vector3(-end, y, 0f)), at.Point(new Vector3(end, y, 0f)), 0.1f, 0.09f, 0.016f);
            if (half > 1.5f)
                TownTimber.Post(car, t, at, Under + 0.01f, 0.88f, 0.13f);
            car.Collider(at.Move(0f, PostTop * 0.5f, 0f), new Vector3(end * 2f + 0.15f, PostTop, 0.15f));
        }

        // Four ropes from the posts to the ring.
        private static void Sling(Shape s, Timber t, float half)
        {
            float end = half - In, ring = Ring(half);
            foreach ((float x, float z) in new[] { (-end, -end), (end, -end), (-end, end), (end, end) })
            {
                Vector3 foot = new Vector3(x, PostTop - 0.08f, z), top = new Vector3(x * 0.03f, ring - 0.07f, z * 0.03f);
                Ropes.Lay(s, new[] { foot, top }, RopeThick * 0.8f, 5);
                Ropes.Knot(s, Vector3.Lerp(foot, top, 0.97f), top - foot, 0.045f);
            }
            Vector3[] round = new Vector3[10];
            for (int i = 0; i < round.Length; i++)
                round[i] = new Vector3(Mathf.Cos(i * Mathf.PI * 0.2f) * 0.1f, ring + Mathf.Sin(i * Mathf.PI * 0.2f) * 0.1f, 0f);
            s.Sweep(round, _ => 0.022f, t.Iron, 6, true);
        }
    }
}
