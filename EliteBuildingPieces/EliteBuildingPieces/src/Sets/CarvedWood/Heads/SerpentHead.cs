using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Heads
{
    /// <summary>
    /// The world serpent: its tail laid in a ring on the timber's end, the neck rising out of it, a flat broad head with fangs
    /// and a forked tongue.
    /// </summary>
    public static class SerpentHead
    {
        // The ring it lies in, half its thickness, and how high the block under it is on a timber 0.4 m thick.
        private const float Ring = 0.165f, Body = 0.108f, Foot = 0.235f;

        public static void Carve(Shape s, Timber t)
        {
            BeastParts beast = new BeastParts(s, t);
            beast.Socket();
            float foot = beast.High - Foot * beast.Size;
            s.Sweep(Path().ConvertAll(p => p * beast.Size + new Vector3(0f, foot, 0f)), at => Half(at) * beast.Size, beast.Body, 8);
            Frame raised = Frame.At(0f, foot, 0f);
            Hewn body = new Hewn(s, beast.Body, raised, beast.Size);
            Head(body);
            body.Lay();
            Hewn bright = new Hewn(s, beast.Bright, raised, beast.Size);
            Mouth(bright);
            Back(bright);
            bright.Lay();
            BeastParts.Both(side => beast.Eye(new Vector3(side * 0.135f, 1.0f + foot / beast.Size, 0.34f), new Vector3(side, 0.7f, 0.3f), new Vector3(side * -0.3f, 0f, 1f), 0.032f));
            beast.Solid(0f, 0.4f, 0f, 0.5f, 0.32f, 0.5f);
            beast.Solid(0.2f, 0.82f, 0f, 0.3f, 0.4f, 0.8f);
        }

        // Its half thickness along it: from the tip of the tail, thick by the time it has gone half round.
        private static float Half(float at) => Mathf.Max(0.006f, Body * Mathf.Min(1f, at * 3.4f) * Mathf.Lerp(1.04f, 0.84f, at));

        // A little more than once round, lying on the block and over its own tail, then up and forward.
        private static List<Vector3> Path()
        {
            const int steps = 18;
            const float share = 0.66f;
            List<Vector3> path = new List<Vector3>();
            for (int i = 0; i <= steps; i++)
            {
                float t = (float)i / steps, a = (-250f + 430f * t) * Mathf.Deg2Rad, over = Mathf.Clamp01((t - 0.62f) / 0.38f);
                path.Add(new Vector3(Mathf.Sin(a) * Ring, Foot - 0.02f + Half(t * share) + over * over * 0.17f, Mathf.Cos(a) * Ring));
            }
            path.AddRange(new[] { new Vector3(0f, 0.6f, -0.2f), new Vector3(0f, 0.71f, -0.19f), new Vector3(0f, 0.81f, -0.145f), new Vector3(0f, 0.89f, -0.06f), new Vector3(0f, 0.93f, 0.05f), new Vector3(0f, 0.945f, 0.14f) });
            return path;
        }

        private static void Head(Hewn body)
        {
            body.Body(
                new Rib(0.02f, 0.92f, 22f, 0.1f, 0.092f, 0.092f),
                new Rib(0.15f, 0.955f, 6f, 0.13f, 0.082f, 0.075f),
                new Rib(0.26f, 0.965f, 0f, 0.17f, 0.082f, 0.065f),
                new Rib(0.37f, 0.965f, -4f, 0.15f, 0.078f, 0.045f),
                new Rib(0.49f, 0.95f, -6f, 0.115f, 0.06f, 0.04f),
                new Rib(0.6f, 0.935f, -6f, 0.085f, 0.055f, 0.035f),
                new Rib(0.67f, 0.925f, -14f, 0.045f, 0.03f, 0.025f));
            body.Body(
                new Rib(0.18f, 0.9f, -12f, 0.145f, 0.035f, 0.055f),
                new Rib(0.34f, 0.845f, -18f, 0.125f, 0.026f, 0.05f),
                new Rib(0.48f, 0.805f, -10f, 0.095f, 0.024f, 0.045f),
                new Rib(0.58f, 0.8f, 6f, 0.06f, 0.022f, 0.034f),
                new Rib(0.625f, 0.81f, 16f, 0.025f, 0.016f, 0.018f));
        }

        private static void Mouth(Hewn bright)
        {
            BeastParts.Both(side =>
            {
                BeastParts.Fang(bright, new Vector3(side * 0.06f, 0.905f, 0.58f), 0.028f, -0.125f);
                BeastParts.Fang(bright, new Vector3(side * 0.05f, 0.81f, 0.555f), 0.024f, 0.065f);
                BeastParts.Spike(bright, new Vector3(side * 0.03f, 0.868f, 0.73f), new Vector3(0.026f, 0f, 0f), new Vector3(0f, 0.018f, 0f), new Vector3(side * 0.085f, 0.835f, 0.86f));
            });
            bright.Body(
                new Rib(0.3f, 0.885f, 0f, 0.045f, 0.02f, 0.02f),
                new Rib(0.55f, 0.88f, -4f, 0.042f, 0.02f, 0.02f),
                new Rib(0.74f, 0.866f, -8f, 0.05f, 0.018f, 0.018f, 0.8f));
        }

        // Diamonds along the back of the neck and the head.
        private static void Back(Hewn bright)
        {
            foreach ((float y, float z, float way) in new[] { (0.62f, -0.293f, 92f), (0.755f, -0.268f, 70f), (0.873f, -0.18f, 48f), (0.965f, -0.055f, 28f), (1.012f, 0.08f, 12f), (1.04f, 0.21f, 2f) })
            {
                float a = way * Mathf.Deg2Rad;
                Vector3 along = new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a)), out_ = new Vector3(0f, Mathf.Cos(a), -Mathf.Sin(a)), foot = new Vector3(0f, y, z);
                BeastParts.Spike(bright, foot - out_ * 0.012f, along * 0.062f, new Vector3(0.045f, 0f, 0f), foot + out_ * 0.03f);
            }
        }
    }
}