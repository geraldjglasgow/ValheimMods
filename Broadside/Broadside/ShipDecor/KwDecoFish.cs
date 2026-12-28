using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>A fish: a lens-shaped body and a tail, each side wearing the perch painted on the game's fish texture, cut along its outline there.</summary>
    public static class KwDecoFish
    {
        // the perch on the 128 px picture, nose to tail: how far across, its back and its belly down it; and half its thickness, a share of its length
        private static readonly (float X, float Back, float Belly, float Thick)[] Outline =
        {
            (2f, 17.6f, 19.6f, 0.004f), (8f, 14f, 22.4f, 0.036f), (17f, 11f, 24.6f, 0.058f), (29f, 10.8f, 25f, 0.06f),
            (40f, 11.8f, 23.8f, 0.042f), (50f, 14.6f, 20.8f, 0.018f), (57.5f, 14.8f, 21.4f, 0.009f), (65f, 10.8f, 25.2f, 0.002f),
        };

        private const float Pixels = 128f, Middle = 18f, Long = 63f;

        /// <summary>A fish lying on its side about a point, heading a way, so long; flipped, it shows its other side.</summary>
        public static void Draw(KwDecoPen pen, Vector3 at, Vector3 heading, float length, bool flip)
        {
            Vector3 way = heading.normalized, high = Vector3.Cross(new Vector3(0f, 0f, 1f), way).normalized * (flip ? -1f : 1f), thick = Vector3.Cross(way, high);
            for (int i = 0; i < 4 * (Outline.Length - 1); i++)
            {
                // each stretch in four: either side, between its middle line, which stands out by its thickness, and its back or belly
                (int at0, float side, bool back) = (i / 4, i % 2 == 0 ? -1f : 1f, i % 4 < 2);
                List<(Vector3 P, Vector2 Uv)> ring = new List<(Vector3 P, Vector2 Uv)> { On(at0, null, side), On(at0 + 1, null, side), On(at0 + 1, back, 0f), On(at0, back, 0f) };
                if (side > 0f == back)
                    ring.Reverse();
                pen.Picture(ring.ConvertAll(c => c.P), ring.ConvertAll(c => c.Uv));
            }

            (Vector3 P, Vector2 Uv) On(int i, bool? back, float t)
            {
                (float x, float top, float under, float half) = Outline[i];
                float y = back == null ? Middle : back.Value ? top : under;
                Vector3 p = at + (way * (0.5f - (x - 2f) / Long) + high * ((Middle - y) / Long) + thick * (half * t)) * length;
                return (p, new Vector2(x / Pixels, 1f - y / Pixels));
            }
        }
    }
}
