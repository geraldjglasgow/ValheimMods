using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Which preview the player aims at (DECORATE.md, "Editing the previews"): the camera's ray against each shown
    /// decoration's box (its footprint to its height, as it is turned), not past what the aim really meets by more than half
    /// a metre; of several, the nearest, a large one counted farther, so what stands under the shed's roof can be picked. No
    /// collider and no garbage: plain arithmetic once a frame.
    /// </summary>
    public static class KwDecorPick
    {
        private const float Past = 0.5f, LargeCost = 0.5f, Thin = 0.15f;

        /// <summary>The preview aimed at; null for none.</summary>
        public static KwDecorPlan? Under(List<KwDecorPlan> shown, Vector3 from, Vector3 way, float reach)
        {
            (KwDecorPlan? best, float least) = (null, float.MaxValue);
            foreach (KwDecorPlan plan in shown)
            {
                KwDecorFit fit = plan.Kind.Fit;
                float at = Meets(plan, fit, from, way);
                float cost = at + LargeCost * Mathf.Max(fit.Width, fit.Depth);
                if (at <= reach + Past && cost < least)
                    (best, least) = (plan, cost);
            }
            return best;
        }

        // How far along the ray it enters the box; past everything when it misses.
        private static float Meets(KwDecorPlan plan, KwDecorFit fit, Vector3 from, Vector3 way)
        {
            Quaternion back = Quaternion.Inverse(plan.Rotation);
            Vector3 o = back * (from - plan.Position), d = back * way;
            (float near, float far) = (0f, float.MaxValue);
            bool hit = Slab(o.x, d.x, fit.MinX, fit.MaxX, ref near, ref far) && Slab(o.y, d.y, 0f, Mathf.Max(Thin, fit.Height), ref near, ref far)
                && Slab(o.z, d.z, fit.MinZ, fit.MaxZ, ref near, ref far);
            return hit ? near : float.MaxValue;
        }

        private static bool Slab(float o, float d, float min, float max, ref float near, ref float far)
        {
            if (Mathf.Abs(d) < 1e-6f)
                return o >= min && o <= max;
            float a = (min - o) / d, b = (max - o) / d;
            near = Mathf.Max(near, Mathf.Min(a, b));
            far = Mathf.Min(far, Mathf.Max(a, b));
            return near <= far;
        }
    }
}
