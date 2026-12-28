using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A swinging sail against a fan of shrouds (<see cref="KwShroudFan"/>): how far out the mast's own boom may go before
    /// its boom, its gaff or its sail, bellied by a fresh wind, bears on the lee shrouds (<see cref="Most"/>), which is as
    /// far as a real one goes; and whether another mast's boom ever sweeps through them (<see cref="Swept"/>). Kit axes as
    /// <see cref="KwSailLayout"/>. Pure.
    /// </summary>
    public static class KwFanBoom
    {
        /// <summary>How far past its drawn fullness the hardest wind bellies a sail along the ship (<see cref="KwSailWind.Gale"/>).</summary>
        public const float Blown = 1f + KwSailWind.Gale;

        // The room kept off a spar, off the cloth and off its billows over its size, and how nearly a boom's angle is found.
        private const float Spar = 0.06f, Cloth = 0.05f, Billows = 0.03f, Step = 2f;

        /// <summary>The greatest angle off the centre line a sail's boom may swing to on the web's side, 0 when it never clears it.</summary>
        public static float Most(KwRatWeb web, KwSailLayout s)
        {
            if (Clears(web, s, KwSailTrim.BoomOut * Mathf.Deg2Rad))
                return KwSailTrim.BoomOut;
            float clear = 0f, bears = KwSailTrim.BoomOut;
            while (bears - clear > Step)
            {
                float angle = (clear + bears) / 2f;
                if (Clears(web, s, angle * Mathf.Deg2Rad))
                    clear = angle;
                else
                    bears = angle;
            }
            return clear;
        }

        // Every shroud, a quarter metre at a time, clear of the boom, gaff and cloth swung that far (radians) to its side.
        private static bool Clears(KwRatWeb web, KwSailLayout s, float angle)
        {
            float cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
            for (float z = web.Foot - 0.5f; z < web.Head; z += 0.25f)
            {
                for (int i = 0; i < web.Shrouds; i++)
                {
                    Vector3 p = web.On(i, z);
                    float lee = p.y * web.Side, along = lee * sin - p.x * cos, off = p.x * sin + lee * cos;
                    if (off < Reach(s, along, z))
                        return false;
                }
            }
            return true;
        }

        /// <summary>
        /// How far to leeward of its boom's line a sail reaches at a distance aft along it from the mast's axis and a height,
        /// the room to keep off it counted; none (a great way short) where it has nothing there.
        /// </summary>
        public static float Reach(KwSailLayout s, float along, float z)
        {
            const float nothing = -100f;
            float aft = along - s.Radius - 0.05f, rise = z - s.ClothOrigin.z;
            if (aft < -0.05f || along > s.Width + 0.25f)
                return nothing;
            float reach = Mathf.Abs(z - s.At) < s.Spar + Spar ? s.Spar + Spar : nothing;
            bool gaff = s.Spec.Shape == 2;
            float v = rise / (gaff ? s.Height * KwSailCanvas.Gaff(Mathf.Clamp01(aft / s.Width)) : s.Height);
            if (v < 0f || v > 1f + (gaff ? Spar / s.Height : 0f))
                return reach;
            float u = aft / (gaff ? s.Width : Mathf.Max(s.Width * (1f - v), 0.05f));
            if (u > 1f)
                return reach;
            float draft = Mathf.Sin(Mathf.PI * Mathf.Pow(Mathf.Clamp01(u), 0.75f)) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(v));
            float cloth = (s.BellyAt(s.Height) * 0.8f * Blown + Billows * Mathf.Max(s.Width, s.Height)) * draft + Cloth;
            return Mathf.Max(reach, gaff && v > 0.97f ? Mathf.Max(cloth, s.Spar * 0.9f + Spar) : cloth);
        }

        /// <summary>
        /// Whether another mast's boom, gaff or sail along the ship sweeps through the web anywhere in its whole swing (that
        /// mast's own shrouds may stop it short, which is not counted on).
        /// </summary>
        public static bool Swept(KwRatWeb web, List<(KwAnchorPose Mast, KwSailLayout Sail)> others)
        {
            foreach ((KwAnchorPose mast, KwSailLayout s) in others)
            {
                for (float z = web.Foot - 0.5f; z < web.Head; z += 0.25f)
                {
                    for (int i = 0; i < web.Shrouds; i++)
                    {
                        if (Sweeps(s, mast.Local(web.On(i, z))))
                            return true;
                    }
                }
            }
            return false;
        }

        /// <summary>Whether a point of a mast's kit frame lies in the sector its boom and sail swing through.</summary>
        public static bool Sweeps(KwSailLayout s, Vector3 p)
        {
            float out1 = new Vector2(p.x, p.y).magnitude, high = s.ClothOrigin.z + s.Height + Spar;
            if (out1 > s.Width + 0.3f || p.z < s.At - s.Spar - Spar || p.z > high)
                return false;
            return Mathf.Atan2(Mathf.Abs(p.y), -p.x) < (KwSailTrim.BoomOut + 3f) * Mathf.Deg2Rad;
        }
    }
}
