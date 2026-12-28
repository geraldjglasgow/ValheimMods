using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Small things on the desk, tables, shelves and walls (kit axes, metres): an open chart and rolled ones, ink and quill,
    /// dividers, bowls, jugs, bottles and books, the hourglass and the globe.
    /// </summary>
    public static class KwDecoSmallShapes
    {
        private const KwDecoLook Dark = KwDecoLook.DarkWood, Brass = KwDecoLook.Bronze;
        private static readonly float[] Sides = { -1f, 1f };

        private static Vector2 P(float radius, float height) => new Vector2(radius, height);

        private static Vector3 Up(float z) => new Vector3(0f, 0f, z);

        /// <summary>A chart lying open about a point, so deep and so wide, its near and far edges curling up, a bronze weight on two corners.</summary>
        public static void OpenChart(KwDecoDraft d, Vector3 at, float deep, float wide)
        {
            List<Vector3[]> rows = new List<Vector3[]>();
            // read from the front: its foot toward the front, its top edge away
            for (int r = 0; r <= 6; r++)
            {
                float t = 0.5f - r / 6f, curl = Mathf.Pow(Mathf.Abs(t) * 2f, 6f) * 0.03f;
                rows.Add(new[] { at + new Vector3(t * deep, -wide / 2f, curl), at + new Vector3(t * deep, 0f, curl * 0.8f), at + new Vector3(t * deep, wide / 2f, curl) });
            }
            d[KwDecoLook.Chart].Sheet(rows);
            foreach (float s in Sides)
                d[Brass].Turned(at + new Vector3(s * deep * 0.36f, s * wide * 0.42f, 0f), new[] { P(0.026f, 0f), P(0.026f, 0.014f), P(0.012f, 0.02f), P(0.014f, 0.034f), P(0.004f, 0.042f) }, 8);
        }

        /// <summary>Two charts rolled up and tied, side by side.</summary>
        public static void Rolls(KwDecoDraft d, Vector3 at)
        {
            for (int i = 0; i < 2; i++)
            {
                Vector3 a = at + new Vector3(i * 0.075f, -0.27f + i * 0.05f, 0.034f), c = a + new Vector3(0.04f * i, 0.46f, 0f);
                d[KwDecoLook.Parchment].Rod(a, c, 0.033f, 9);
                d[KwDecoLook.Cloth].Rod(Vector3.Lerp(a, c, 0.47f), Vector3.Lerp(a, c, 0.53f), 0.0355f, 9);
            }
        }

        /// <summary>An ink pot and a quill standing in it.</summary>
        public static void Ink(KwDecoDraft d, Vector3 at)
        {
            d[Brass].Turned(at, new[] { P(0.045f, 0f), P(0.05f, 0.02f), P(0.03f, 0.05f), P(0.022f, 0.056f), P(0.024f, 0.066f), P(0.015f, 0.066f), P(0.015f, 0.04f) }, 10);
            Vector3 foot = at + Up(0.045f), tip = at + new Vector3(-0.07f, -0.07f, 0.29f), way = (tip - foot).normalized;
            d[KwDecoLook.Parchment].Rod(foot, tip, 0.003f, 4, 0.001f);
            Vector3 side = Vector3.Cross(way, new Vector3(1f, -1f, 0f)).normalized * 0.026f, low = Vector3.Lerp(foot, tip, 0.35f), mid = Vector3.Lerp(foot, tip, 0.72f);
            foreach (float s in Sides)
            {
                d[KwDecoLook.Canvas].Face(new List<Vector3> { low, mid + side * s, tip, mid }, way);
                d[KwDecoLook.Canvas].Face(new List<Vector3> { mid, tip, mid + side * s, low }, way);
            }
        }

        /// <summary>A pair of dividers lying open.</summary>
        public static void Dividers(KwDecoDraft d, Vector3 at)
        {
            foreach (float s in Sides)
                d[Brass].Rod(at + new Vector3(0.06f, 0f, 0.006f), at + new Vector3(-0.1f, s * 0.04f, 0.004f), 0.006f, 5, 0.002f);
            d[Brass].Turned(at + new Vector3(0.062f, 0f, 0f), new[] { P(0.013f, 0f), P(0.013f, 0.013f), P(0.005f, 0.018f) }, 8);
        }

        /// <summary>A turned wooden bowl.</summary>
        public static void Bowl(KwDecoDraft d, Vector3 at) =>
            d[KwDecoLook.FineWood].Turned(at, new[] { P(0.045f, 0f), P(0.05f, 0.012f), P(0.095f, 0.06f), P(0.1f, 0.075f), P(0.09f, 0.075f), P(0.05f, 0.025f) }, 12);

        /// <summary>A bellied jug with a lip and a bent handle.</summary>
        public static void Jug(KwDecoDraft d, Vector3 at, float size, KwDecoLook look)
        {
            Vector2[] body = { P(0.055f, 0f), P(0.06f, 0.012f), P(0.09f, 0.075f), P(0.084f, 0.13f), P(0.05f, 0.185f), P(0.046f, 0.215f), P(0.062f, 0.25f), P(0.052f, 0.25f), P(0.036f, 0.2f) };
            d[look].Turned(at, System.Array.ConvertAll(body, p => p * size), 12);
            List<Vector3> handle = new List<Vector3>();
            for (int i = 0; i <= 7; i++)
            {
                float t = i / 7f;
                handle.Add(at + new Vector3(0f, -(0.055f + 0.075f * Mathf.Sin(t * Mathf.PI) + 0.025f * (1f - t)), 0.09f + 0.14f * t) * size);
            }
            d[look].Tube(handle, 0.008f * size, 5);
        }

        /// <summary>A corked bottle.</summary>
        public static void Bottle(KwDecoDraft d, Vector3 at, float size, KwDecoLook look)
        {
            Vector2[] body = { P(0.036f, 0f), P(0.042f, 0.01f), P(0.042f, 0.11f), P(0.016f, 0.15f), P(0.015f, 0.19f), P(0.02f, 0.195f), P(0.02f, 0.205f) };
            d[look].Turned(at, System.Array.ConvertAll(body, p => p * size), 9);
            d[KwDecoLook.FineWood].Rod(at + Up(0.2f * size), at + Up(0.225f * size), 0.012f * size, 6);
        }

        /// <summary>A book standing on its foot, its spine toward the front, leaning so much to the left.</summary>
        public static void Book(KwDecoDraft d, Vector3 at, float thick, float high, float lean, KwDecoLook look)
        {
            Vector3 up = new Vector3(0f, lean, 1f).normalized * (high / 2f), wide = new Vector3(0f, 1f, -lean).normalized * (thick / 2f), deep = new Vector3(0.07f, 0f, 0f);
            Vector3 middle = at + up + Up(Mathf.Abs(wide.z));
            d[look].Block(middle, deep, wide, up, 0.005f);
            d[KwDecoLook.Parchment].Block(middle + up * 0.025f - deep * 0.06f, deep * 0.97f, wide * 0.72f, up, 0.001f);
            foreach (float t in new[] { -0.55f, 0.55f })
                d[Brass].Block(middle + up * t + deep * 0.99f, new Vector3(0.004f, 0f, 0f), wide * 0.98f, up.normalized * 0.006f, 0.001f);
        }

        /// <summary>An hourglass 0.3 m high: two turned plates on three posts, two bulbs of glass, the sand half run.</summary>
        public static void Hourglass(KwDecoDraft d)
        {
            foreach (float z in new[] { 0f, 0.272f })
                d[Dark].Turned(Up(z), new[] { P(0.085f, 0f), P(0.095f, 0.008f), P(0.095f, 0.02f), P(0.085f, 0.028f) }, 14);
            for (int i = 0; i < 3; i++)
            {
                float a = (i * 120f + 60f) * Mathf.Deg2Rad;
                Vector3 at = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.077f;
                d[Brass].Turned(at + Up(0.026f), new[] { P(0.009f, 0f), P(0.006f, 0.06f), P(0.012f, 0.124f), P(0.006f, 0.188f), P(0.009f, 0.248f) }, 6);
            }
            d[KwDecoLook.Glass].Turned(Up(0.028f), new[]
            {
                P(0.03f, 0f), P(0.056f, 0.03f), P(0.056f, 0.06f), P(0.03f, 0.1f), P(0.008f, 0.122f), P(0.03f, 0.144f), P(0.056f, 0.184f), P(0.056f, 0.214f), P(0.03f, 0.244f),
            }, 12, false);
            d[KwDecoLook.Wax].Turned(Up(0.031f), new[] { P(0.028f, 0f), P(0.051f, 0.028f), P(0.051f, 0.036f), P(0.006f, 0.06f) }, 10);
            d[KwDecoLook.Wax].Turned(Up(0.155f), new[] { P(0.004f, 0f), P(0.026f, 0.02f), P(0.048f, 0.052f), P(0.02f, 0.045f) }, 10);
            d.Soft(new Vector3(-0.1f, -0.1f, 0f), new Vector3(0.1f, 0.1f, 0.3f));
        }

        /// <summary>A globe of the known world 0.95 m high in a turned stand, tilted in a bronze ring, a level ring round it.</summary>
        public static void Globe(KwDecoDraft d)
        {
            Vector3 middle = Up(0.72f), axis = new Vector3(0f, 0.4f, 0.917f);
            KwDecoGlobe.Ball(d[KwDecoLook.Chart], middle, axis, 0.2f, 16, 9);
            d[Brass].Ring(middle, new Vector3(1f, 0f, 0f), 0.216f, 0.008f, 24, 4);
            foreach (float s in Sides)
                d[Brass].Rod(middle + axis * (0.195f * s), middle + axis * (0.226f * s), 0.008f, 6);
            d[Dark].Turned(middle - Up(0.015f), new[] { P(0.228f, 0f), P(0.285f, 0f), P(0.285f, 0.028f), P(0.228f, 0.028f), P(0.228f, 0f) }, 20, false);
            for (int i = 0; i < 4; i++)
            {
                float a = (i * 90f + 45f) * Mathf.Deg2Rad;
                Vector3 way = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                d[Dark].Turned(way * 0.255f, new[] { P(0.02f, 0f), P(0.03f, 0.03f), P(0.017f, 0.07f), P(0.026f, 0.3f), P(0.017f, 0.5f), P(0.028f, 0.62f), P(0.024f, 0.706f) }, 8);
                d[Dark].Rod(way * 0.25f + Up(0.17f), Up(0.17f), 0.014f, 6);
            }
            d[Dark].Turned(Up(0.14f), new[] { P(0.03f, 0f), P(0.05f, 0.03f), P(0.03f, 0.075f), P(0.02f, 0.3f), P(0.035f, 0.36f) }, 10);
            d.Solid(new Vector3(-0.26f, -0.26f, 0f), new Vector3(0.26f, 0.26f, 0.92f));
        }
    }

    /// <summary>A ball wearing its look's part as a picture wrapped round it, there and back, so its two edges meet.</summary>
    public static class KwDecoGlobe
    {
        public static void Ball(KwDecoPen pen, Vector3 middle, Vector3 axis, float radius, int around, int bands)
        {
            axis = axis.normalized;
            (Vector3 u, Vector3 v) = KwDecoRound.Square(axis);
            Vector3 At(int band, int s)
            {
                float h = (float)band / bands * Mathf.PI, a = s * 2f * Mathf.PI / around;
                return middle - axis * (Mathf.Cos(h) * radius) + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * (Mathf.Sin(h) * radius);
            }
            Vector2 Share(int band, int s) => new Vector2(1f - Mathf.Abs(1f - 2f * s / around), (float)band / bands);
            for (int i = 0; i < bands; i++)
            {
                for (int s = 0; s < around; s++)
                {
                    List<(int Band, int S)> ring = new List<(int Band, int S)> { (i, s) };
                    if (i > 0)
                        ring.Add((i, s + 1));
                    ring.Add((i + 1, s + 1));
                    if (i + 1 < bands)
                        ring.Add((i + 1, s));
                    pen.Picture(ring.ConvertAll(p => At(p.Band, p.S)), ring.ConvertAll(p => Share(p.Band, p.S)));
                }
            }
        }
    }
}
