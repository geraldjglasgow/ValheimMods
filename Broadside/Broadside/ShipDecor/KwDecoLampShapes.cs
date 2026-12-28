using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The lanterns' shapes (kit axes, metres; <see cref="KwDecoLights"/>): one lantern head (a turned base, six bars and
    /// glass panes, a band, a hood with its vent and ring, a candle inside with a glowing wick) at different sizes, hung on a
    /// chain from a ceiling plate, standing on a rail, on the stern on a turned pillar, out from a mast on a scrolled
    /// bracket, and as a small lamp for a table. The candle's flame and light are made at the point <see cref="Light"/>
    /// (<see cref="KwDecoLamp"/>); a hanging one is drawn in the node <see cref="Swing"/> about its hook.
    /// </summary>
    public static class KwDecoLampShapes
    {
        public const string Light = KwDockLantern.PointName, Swing = "swing";
        private const int Panes = 6;
        private static readonly float[] Sides = { -1f, 1f };
        private static readonly Vector3 Forward = new Vector3(1f, 0f, 0f), Left = new Vector3(0f, 1f, 0f);

        /// <summary>A lantern head's height without its ring, at size 1.</summary>
        public const float Tall = 0.33f;

        private static Vector3 Up(float z) => new Vector3(0f, 0f, z);

        private static Vector2 P(float radius, float height) => new Vector2(radius, height);

        private static Vector2[] Sized(float size, params Vector2[] outline) => System.Array.ConvertAll(outline, p => p * size);

        /// <summary>A lantern head standing on a point.</summary>
        public static void Head(KwDecoDraft d, KwDecoLook metal, Vector3 at, float size)
        {
            d[metal].Turned(at, Sized(size, P(0.06f, 0f), P(0.09f, 0.012f), P(0.09f, 0.03f), P(0.074f, 0.045f)), 12);
            d[metal].Turned(at, Sized(size, P(0.074f, 0.2f), P(0.1f, 0.206f), P(0.094f, 0.222f), P(0.055f, 0.262f), P(0.034f, 0.272f), P(0.034f, 0.296f), P(0.046f, 0.3f), P(0.012f, 0.33f)), 12);
            Cage(d, metal, at, size);
            d[KwDecoLook.Wax].Turned(at + Up(0.045f * size), Sized(size, P(0.024f, 0f), P(0.022f, 0.05f), P(0.008f, 0.056f)), 7);
            d[KwDecoLook.Ember].Rod(at + Up(0.1f * size), at + Up(0.116f * size), 0.005f * size, 4);
            d.Point(Light, at + Up(0.122f * size));
        }

        // Six bars from base to hood, a band half way up, and a pane of glass between each two.
        private static void Cage(KwDecoDraft d, KwDecoLook metal, Vector3 at, float size)
        {
            float low = 0.04f * size, high = 0.205f * size, r = 0.076f * size;
            List<Vector3> band = new List<Vector3>();
            for (int i = 0; i < Panes; i++)
            {
                Vector3 a = Way(i) * r, p = at + a * 0.95f, q = at + Way(i + 1) * (r * 0.95f);
                d[metal].Rod(at + a + Up(low), at + a + Up(high), 0.0055f * size, 5);
                d[KwDecoLook.Glass].Face(new List<Vector3> { p + Up(low), q + Up(low), q + Up(high), p + Up(high) }, Up(1f));
                band.Add(at + a + Up(0.155f * size));
            }
            d[metal].Tube(band, 0.0045f * size, 4, true);
        }

        private static Vector3 Way(int i)
        {
            float a = i * 2f * Mathf.PI / Panes;
            return new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
        }

        /// <summary>Hung from what is over it (the origin, its plate): hook, links and the head, swinging about the hook.</summary>
        public static void Hanging(KwDecoDraft d, KwDecoLook metal)
        {
            const float size = 1.2f, top = -0.27f;
            d[metal].Turned(Up(-0.022f), new[] { P(0.03f, 0f), P(0.055f, 0.01f), P(0.055f, 0.022f) }, 10);
            d[metal].Rod(Up(-0.05f), Up(-0.015f), 0.008f, 6);
            d[metal].Ring(Up(-0.068f), Forward, 0.02f, 0.006f, 10, 4);
            d.In(Swing, Up(-0.085f));
            Chain(d[metal], Up(-0.085f), 4, 0.034f);
            d[metal].Ring(Up(top + 0.03f), Forward, 0.034f, 0.006f, 12, 4);
            Head(d, metal, Up(top - Tall * size), size);
            d.In(KwDecoDraft.Body);
            d.Soft(new Vector3(-0.13f, -0.13f, top - Tall * size - 0.02f), new Vector3(0.13f, 0.13f, 0f));
        }

        /// <summary>Links hanging one through the next from a point down, each turned a quarter from the last.</summary>
        public static void Chain(KwDecoPen pen, Vector3 at, int links, float pitch)
        {
            for (int i = 0; i < links; i++)
                pen.Ring(at - Up(pitch * (i + 0.5f)), i % 2 == 0 ? Left : Forward, pitch * 0.62f, pitch * 0.13f, 8, 4);
        }

        /// <summary>Standing on a rail: a plate with a strap down either side of the rail, a short stem and the head.</summary>
        public static void OnRail(KwDecoDraft d, KwDecoLook metal)
        {
            const float size = 1.15f, foot = 0.078f;
            d[metal].Box(new Vector3(-0.072f, -0.075f, 0f), new Vector3(0.072f, 0.075f, 0.012f), 0.003f);
            foreach (float s in Sides)
            {
                d[metal].Box(new Vector3(s * 0.069f - 0.005f, -0.024f, -0.1f), new Vector3(s * 0.069f + 0.005f, 0.024f, 0.006f), 0.002f);
                d[metal].Rod(new Vector3(s * 0.07f, 0f, -0.075f), new Vector3(s * 0.084f, 0f, -0.075f), 0.01f, 6);
            }
            d[metal].Turned(Up(0.01f), new[] { P(0.04f, 0f), P(0.018f, 0.02f), P(0.016f, 0.045f), P(0.032f, 0.06f), P(0.05f, 0.07f) }, 10);
            Head(d, metal, Up(foot), size);
            d[metal].Ring(Up(foot + Tall * size + 0.03f), Forward, 0.034f, 0.006f, 12, 4);
            d.Soft(new Vector3(-0.12f, -0.12f, 0f), new Vector3(0.12f, 0.12f, 0.53f));
        }

        /// <summary>The great stern lantern: a foot on the rail, a turned pillar between two scrolls and a head over twice the size, crowned.</summary>
        public static void Stern(KwDecoDraft d, KwDecoLook metal)
        {
            const float size = 2.3f, foot = 0.34f, top = foot + Tall * size;
            d[KwDecoLook.DarkWood].Box(new Vector3(-0.1f, -0.16f, 0f), new Vector3(0.1f, 0.16f, 0.045f), 0.012f);
            d[metal].Turned(Vector3.zero, new[]
            {
                P(0.085f, 0.045f), P(0.09f, 0.07f), P(0.045f, 0.1f), P(0.036f, 0.16f), P(0.06f, 0.21f), P(0.066f, 0.235f), P(0.04f, 0.275f), P(0.05f, 0.3f), P(0.13f, foot),
            }, 12);
            foreach (float s in Sides)
                Scroll(d[metal], new Vector3(0f, s * 0.13f, 0.05f), new Vector3(0f, s * 0.05f, 0.27f), Left * s);
            Head(d, metal, Up(foot), size);
            d[metal].Turned(Up(top - 0.01f), new[] { P(0.03f, 0f), P(0.018f, 0.02f), P(0.04f, 0.045f), P(0.04f, 0.065f), P(0.012f, 0.095f), P(0.004f, 0.15f) }, 8);
            for (int i = 0; i < Panes; i++)
                d[metal].Rod(Up(foot + 0.213f * size) + Way(i) * 0.215f, Up(foot + 0.255f * size) + Way(i) * 0.24f, 0.016f, 5, 0.004f);
            d.Soft(new Vector3(-0.23f, -0.23f, 0f), new Vector3(0.23f, 0.23f, top + 0.13f));
        }

        /// <summary>A bent bar from one point to another, bowed out along a way and back again.</summary>
        public static void Scroll(KwDecoPen pen, Vector3 from, Vector3 to, Vector3 bow)
        {
            List<Vector3> path = new List<Vector3>();
            for (int i = 0; i <= 8; i++)
                path.Add(Vector3.Lerp(from, to, i / 8f) + bow * (0.055f * Mathf.Sin(i / 8f * Mathf.PI * 1.5f) * (1f - i / 8f * 0.4f)));
            path[8] = to;
            pen.Tube(path, 0.009f, 5);
        }

        /// <summary>Out from a mast: a back plate, two straps round the mast, a scrolled arm and the lantern hanging at its end.</summary>
        public static void OnMast(KwDecoDraft d, KwDecoLook metal)
        {
            const float reach = 0.34f, size = 1.2f, arm = 0.12f;
            d[metal].Box(new Vector3(0f, -0.04f, -0.2f), new Vector3(0.014f, 0.04f, 0.2f), 0.004f);
            foreach (float z in new[] { -0.15f, 0.16f })
            {
                foreach (float s in Sides)
                    d[metal].Beam(new Vector3(0.006f, s * 0.035f, z), new Vector3(-0.05f, s * 0.13f, z), 0.01f, 0.035f, Up(1f), 0.002f);
                d[metal].Rod(new Vector3(0.012f, 0f, z), new Vector3(0.026f, 0f, z), 0.012f, 6);
            }
            d[metal].Rod(new Vector3(0.01f, 0f, arm), new Vector3(reach + 0.03f, 0f, arm), 0.012f, 6);
            Scroll(d[metal], new Vector3(0.012f, 0f, -0.13f), new Vector3(reach - 0.06f, 0f, arm - 0.008f), new Vector3(0.4f, 0f, -1f));
            Vector3 eye = new Vector3(reach, 0f, arm - 0.03f);
            d[metal].Ring(eye, Left, 0.02f, 0.006f, 10, 4);
            d.In(Swing, eye - Up(0.017f));
            Chain(d[metal], eye - Up(0.017f), 2, 0.034f);
            d[metal].Ring(eye - Up(0.11f), Forward, 0.03f, 0.006f, 12, 4);
            Head(d, metal, eye - Up(0.137f + Tall * size), size);
            d.In(KwDecoDraft.Body);
            d.Soft(new Vector3(0f, -0.12f, -0.45f), new Vector3(reach + 0.13f, 0.12f, 0.2f));
        }

        /// <summary>A lamp for a table: a dish with a finger ring, a candle in a turned cup and a tall glass round it.</summary>
        public static void Table(KwDecoDraft d, KwDecoLook metal)
        {
            d[metal].Turned(Vector3.zero, new[] { P(0.075f, 0f), P(0.105f, 0.018f), P(0.108f, 0.026f), P(0.1f, 0.026f), P(0.07f, 0.01f) }, 14);
            d[metal].Turned(Up(0.009f), new[] { P(0.03f, 0f), P(0.016f, 0.02f), P(0.03f, 0.045f), P(0.03f, 0.06f) }, 10);
            d[metal].Ring(new Vector3(0.13f, 0f, 0.025f), Left, 0.024f, 0.005f, 12, 4);
            d[KwDecoLook.Wax].Turned(Up(0.06f), new[] { P(0.021f, 0f), P(0.02f, 0.075f), P(0.006f, 0.082f) }, 8);
            d[KwDecoLook.Ember].Rod(Up(0.14f), Up(0.156f), 0.004f, 4);
            d[KwDecoLook.Glass].Turned(Up(0.03f), new[] { P(0.05f, 0f), P(0.066f, 0.05f), P(0.066f, 0.1f), P(0.042f, 0.17f), P(0.046f, 0.21f) }, 12, false);
            d.Point(Light, Up(0.165f));
            d.Soft(new Vector3(-0.11f, -0.11f, 0f), new Vector3(0.14f, 0.11f, 0.25f));
        }
    }
}
