using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A standing decoration settled on all its feet (DECORATE.md, "On the ground"): the ground is measured under its whole
    /// footprint, corners, edges and middle, 40 cm apart; a loose piece is tilted to the ground's slope, as far as it
    /// leans, any other stands upright; then it is set down on the lowest ground under it, at most 1.5 cm over it, so no foot
    /// hangs, its uphill side let into the ground by no more than its <see cref="KwDecorFit.Sink"/>. Plain arithmetic.
    /// </summary>
    public static class KwDecorSettle
    {
        /// <summary>The most a foot may hang over the ground, metres.</summary>
        public const float Hang = 0.015f;

        private const float Every = 0.4f, Inset = 0.02f;
        private static readonly List<Vector3> feet = new List<Vector3>();

        /// <summary>Its place and turn at a point of the ground; false where the ground under it is too uneven for it.</summary>
        public static bool On(KwDecorSoil soil, KwDecorFit fit, Vector3 at, float yaw, int level, out Vector3 position, out Quaternion turn)
        {
            Quaternion flat = Quaternion.Euler(0f, yaw, 0f);
            Measure(soil, fit, at, flat, level);
            (float sx, float sz) = fit.Rest == KwDecorRest.Loose ? Slope(fit) : (0f, 0f);
            (float low, float high) = (float.MaxValue, float.MinValue);
            foreach (Vector3 foot in feet)
            {
                float over = foot.y - sx * foot.x - sz * foot.z;
                (low, high) = (Mathf.Min(low, over), Mathf.Max(high, over));
            }
            float y = low + Mathf.Min(Hang, (high - low) / 2f);
            position = new Vector3(at.x, y, at.z);
            turn = sx == 0f && sz == 0f ? flat : Quaternion.FromToRotation(Vector3.up, flat * new Vector3(-sx, 1f, -sz).normalized) * flat;
            return high - y <= fit.Sink * (fit.Rest == KwDecorRest.Level ? soil.Sinks : 1f);
        }

        // The ground under the footprint: each foot's x and z in the piece's own frame, and the height there.
        private static void Measure(KwDecorSoil soil, KwDecorFit fit, Vector3 at, Quaternion turn, int level)
        {
            feet.Clear();
            Vector3 right = turn * Vector3.right, forward = turn * Vector3.forward;
            int across = Mathf.Max(2, Mathf.CeilToInt(fit.Width / Every)), along = Mathf.Max(2, Mathf.CeilToInt(fit.Depth / Every));
            for (int i = 0; i <= across; i++)
            {
                float x = Mathf.Lerp(fit.MinX + Inset, fit.MaxX - Inset, i / (float)across);
                for (int j = 0; j <= along; j++)
                {
                    float z = Mathf.Lerp(fit.MinZ + Inset, fit.MaxZ - Inset, j / (float)along);
                    feet.Add(new Vector3(x, soil.Height(at + right * x + forward * z, level), z));
                }
            }
        }

        // The ground's slope along the piece's x and z (the best plane through its feet), no steeper than it leans.
        private static (float, float) Slope(KwDecorFit fit)
        {
            float cx = (fit.MinX + fit.MaxX) / 2f, cz = (fit.MinZ + fit.MaxZ) / 2f;
            (float xy, float xx, float zy, float zz) = (0f, 0f, 0f, 0f);
            foreach (Vector3 foot in feet)
            {
                float x = foot.x - cx, z = foot.z - cz;
                (xy, xx, zy, zz) = (xy + x * foot.y, xx + x * x, zy + z * foot.y, zz + z * z);
            }
            (float sx, float sz) = (xy / Mathf.Max(xx, 1e-4f), zy / Mathf.Max(zz, 1e-4f));
            float steep = Mathf.Sqrt(sx * sx + sz * sz), most = Mathf.Tan(fit.Lean * Mathf.Deg2Rad);
            return steep > most ? (sx * most / steep, sz * most / steep) : (sx, sz);
        }

        /// <summary>The largest gap under a foot and the deepest any is let in, for a piece as it stands (its own tilt counted).</summary>
        public static (float Gap, float Buried) Off(KwDecorSoil soil, KwDecorPlan plan, int level)
        {
            KwDecorFit fit = plan.Kind.Fit;
            (float gap, float buried) = (0f, 0f);
            for (int i = 0; i <= 8; i++)
            {
                for (int j = 0; j <= 8; j++)
                {
                    Vector3 foot = new Vector3(Mathf.Lerp(fit.MinX, fit.MaxX, i / 8f), 0f, Mathf.Lerp(fit.MinZ, fit.MaxZ, j / 8f));
                    Vector3 at = plan.Position + plan.Rotation * foot;
                    float over = at.y - soil.Height(at, level);
                    (gap, buried) = (Mathf.Max(gap, over), Mathf.Max(buried, -over));
                }
            }
            return (gap, buried);
        }
    }
}
