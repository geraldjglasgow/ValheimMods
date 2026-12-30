using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood;
using EliteBuildingPieces.Sets.CarvedWood.Carving;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StaveChurch
{
    /// <summary>
    /// What is carved round the doorway, after the portal of Urnes: on either side a great beast climbs the jamb, its tail curled below,
    /// its neck crossed with the other's over the door, and bites a thin snake; two thin snakes wind about it in long loops and
    /// bite it in turn. Drawn for the right side, as seen from outside, and laid mirrored on the left; all of it is one
    /// weave, over and under in turn.
    /// </summary>
    public static class DoorBeasts
    {
        // How far the simplified lines may lie off the smooth ones, and into how many steps a smooth length is parted first.
        private const float Off = 0.0055f, Eye = 0.024f;
        private const int Steps = 10;

        private static readonly Vector2[] great = Line(1.20f, -0.55f, 1.26f, -0.49f, 1.30f, -0.58f, 1.22f, -0.67f, 1.12f, -0.59f, 1.15f, -0.43f, 1.30f, -0.27f, 1.36f, -0.10f, 1.24f, 0.10f, 1.15f, 0.28f,
            1.18f, 0.48f, 1.33f, 0.68f, 1.36f, 0.88f, 1.24f, 1.07f, 1.0f, 1.17f, 0.74f, 1.15f, 0.45f, 1.14f, 0.2f, 1.19f, 0f, 1.32f, -0.17f, 1.47f, -0.18f, 1.65f, 0f, 1.77f, 0.18f, 1.74f, 0.33f, 1.64f, 0.45f, 1.58f, 0.57f, 1.61f);

        private static readonly Vector2[] snake = Line(1.06f, -0.60f, 1.08f, -0.72f, 1.22f, -0.785f, 1.37f, -0.71f, 1.41f, -0.54f, 1.36f, -0.32f, 1.18f, -0.14f, 1.12f, 0.06f, 1.31f, 0.24f, 1.40f, 0.42f,
            1.24f, 0.60f, 1.11f, 0.78f, 1.18f, 0.95f, 1.35f, 1.05f, 1.32f, 1.21f, 1.15f, 1.31f, 0.94f, 1.26f, 0.80f, 1.12f, 0.62f, 1.09f, 0.46f, 1.24f, 0.50f, 1.47f, 0.66f, 1.58f, 0.84f, 1.51f, 0.90f, 1.37f, 0.80f, 1.23f);

        // From the middle over the left side.
        private static readonly Vector2[] loop = Line(-0.08f, 1.16f, 0.03f, 1.10f, 0.19f, 1.09f, 0.33f, 1.21f, 0.30f, 1.41f, 0.14f, 1.54f, -0.05f, 1.62f, -0.17f, 1.75f, -0.30f, 1.81f, -0.50f, 1.75f, -0.74f, 1.65f, -1.0f, 1.54f,
            -1.24f, 1.44f, -1.40f, 1.33f, -1.39f, 1.20f, -1.25f, 1.17f, -1.14f, 1.13f, -1.07f, 1.07f);

        private static readonly Vector2[] jaw = Line(0.27f, 1.66f, 0.37f, 1.52f, 0.47f, 1.46f, 0.60f, 1.48f);

        private static readonly Vector2[] body = Line(0f, 0.12f, 0.12f, 0.45f, 0.45f, 1f, 0.8f, 0.85f, 0.9f, 0.62f, 0.95f, 1.25f, 0.98f, 0.6f, 1f, 0.3f);
        private static readonly Vector2[] thin = Line(0f, 0.4f, 0.06f, 1f, 0.92f, 1f, 0.965f, 1.7f, 1f, 0.5f);
        private static readonly Vector2[] tapered = Line(0f, 1f, 0.6f, 0.85f, 1f, 0.35f);

        private static Vector2[] Line(params float[] at) => Enumerable.Range(0, at.Length / 2).Select(i => new Vector2(at[i * 2], at[i * 2 + 1])).ToArray();

        /// <summary>Cuts them into the front (-z) of the frame, whose origin is the middle of the door.</summary>
        public static void Carve(Shape s, Timber t, Frame face)
        {
            const float wide = 0.125f;
            Ribbon ribbon = new Ribbon { Swatch = Plain.Relief(t), Wide = wide, Proud = 0.04f, Slope = 0.028f, Sunk = 0.012f, Low = 0.5f, Ramp = 0.06f };
            Ribbon under = new Ribbon { Swatch = ribbon.Swatch, Wide = wide, Proud = 0.03f, Slope = 0.028f, Sunk = 0.012f };
            Ground wood = Ground.Face(face);
            Knot knot = new Knot(Both(great, 1f, body).Concat(Both(snake, 0.42f, thin)).Concat(Both(loop, 0.42f, thin)).ToArray());
            Interlace.Cut(s, knot, wood, ribbon);
            foreach (Strand one in Both(jaw, 0.42f, tapered))
                Interlace.Cut(s, new Knot(one), wood, under);
            foreach (float side in new[] { 1f, -1f })
                Look(s, t, face.Move(side * 0.345f, 1.65f, -ribbon.Proud));
        }

        // An eye: a dark ball in a ring.
        private static void Look(Shape s, Timber t, Frame at) =>
            s.Lathe(at.TurnX(-90f), new[] { new Vector2(Eye * 1.6f, -0.012f), new Vector2(Eye * 1.35f, 0.012f), new Vector2(Eye, 0.004f), new Vector2(Eye * 0.6f, 0.016f), new Vector2(0f, 0.02f) }, Plain.Under(t), 7);

        private static IEnumerable<Strand> Both(Vector2[] corners, float wide, Vector2[] swell)
        {
            Vector2[] line = Plainer(Smooth(corners));
            foreach (float side in new[] { 1f, -1f })
                yield return new Strand(line.Select(p => new Vector2(p.x * side, p.y)), false, wide) { Swell = share => At(swell, share) };
        }

        private static float At(Vector2[] steps, float x)
        {
            int i = 1;
            while (i < steps.Length - 1 && steps[i].x < x)
                i++;
            return Mathf.Lerp(steps[i - 1].y, steps[i].y, (x - steps[i - 1].x) / (steps[i].x - steps[i - 1].x));
        }

        // A smooth line through all the points (Catmull and Rom's).
        private static List<Vector2> Smooth(Vector2[] p)
        {
            Vector2 Corner(int i) => i < 0 ? p[0] * 2f - p[1] : i >= p.Length ? p[p.Length - 1] * 2f - p[p.Length - 2] : p[i];
            List<Vector2> line = new List<Vector2>();
            for (int i = 0; i + 1 < p.Length; i++)
            {
                (Vector2 a, Vector2 b, Vector2 c, Vector2 d) = (Corner(i - 1), Corner(i), Corner(i + 1), Corner(i + 2));
                for (int k = 0; k < Steps; k++)
                {
                    float x = (float)k / Steps;
                    line.Add((b * 2f + (c - a) * x + (a * 2f - b * 5f + c * 4f - d) * (x * x) + (b * 3f - a - c * 3f + d) * (x * x * x)) * 0.5f);
                }
            }
            line.Add(p[p.Length - 1]);
            return line;
        }

        // The same line with only the points it needs (Douglas and Peucker's way): straight runs cost nothing.
        private static Vector2[] Plainer(List<Vector2> line)
        {
            (Vector2 a, Vector2 b) = (line[0], line[line.Count - 1]);
            Vector2 way = (b - a).normalized;
            int far = 0;
            float most = Off;
            for (int i = 1; i + 1 < line.Count; i++)
            {
                Vector2 from = line[i] - a;
                float off = (b - a).magnitude < 0.02f ? from.magnitude : Math.Abs(from.x * way.y - from.y * way.x);
                if (off > most)
                    (far, most) = (i, off);
            }
            return far == 0 ? new[] { a, b } : Plainer(line.GetRange(0, far + 1)).Concat(Plainer(line.GetRange(far, line.Count - far)).Skip(1)).ToArray();
        }
    }
}
