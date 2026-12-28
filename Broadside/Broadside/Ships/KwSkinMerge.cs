using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A stretch of a hull's face (<see cref="KwSkinSheet"/>) with the box laid on it: from S0 to S1 along the sheet's rows and
    /// T0 to T1 up its points (row 2 and a half is 2.5), and the drawn points it was laid over, which a box over it and its
    /// neighbour together must keep (<see cref="KwSkinMerge"/>).
    /// </summary>
    public sealed class KwSkinLaid
    {
        public KwSkinLaid(float s0, float s1, float t0, float t1, KwSkinBox box, List<Vector3> points) =>
            (S0, S1, T0, T1, Box, Points) = (s0, s1, t0, t1, box, points);

        public float S0 { get; }
        public float S1 { get; }
        public float T0 { get; }
        public float T1 { get; }
        public KwSkinBox Box { get; }
        public List<Vector3> Points { get; }

        /// <summary>A box over the gaps from row i to row i + n on stretch j, every row's two points kept.</summary>
        public static KwSkinLaid Run(KwSkinSheet sheet, int i, int j, int n, KwSkinBox box)
        {
            List<Vector3> points = new List<Vector3>();
            for (int k = 0; k <= n; k++)
            {
                (int at, float s) = k < n ? (i + k, 0f) : (i + n - 1, 1f);
                points.Add(sheet.Point(at, j, s, 0f));
                points.Add(sheet.Point(at, j, s, 1f));
            }
            return new KwSkinLaid(i, i + n, j, j + 1, box, points);
        }

        /// <summary>A box over part of one quad, its four corners kept.</summary>
        public static KwSkinLaid Part(KwSkinSheet sheet, KwSkinPatch q, KwSkinBox box) =>
            new KwSkinLaid(q.I + q.S0, q.I + q.S1, q.J + q.T0, q.J + q.T1, box,
                new List<Vector3> { q.At(sheet, 0f, 0f), q.At(sheet, 0f, 1f), q.At(sheet, 1f, 0f), q.At(sheet, 1f, 1f) });

        /// <summary>Whether another stretch lies beside it with one whole edge shared, so the two are one stretch: along (true) or up (false) the sheet.</summary>
        public bool Beside(KwSkinLaid other, bool along) => along
            ? Same(T0, other.T0) && Same(T1, other.T1) && (Same(S1, other.S0) || Same(S0, other.S1))
            : Same(S0, other.S0) && Same(S1, other.S1) && (Same(T1, other.T0) || Same(T0, other.T1));

        private static bool Same(float a, float b) => Mathf.Abs(a - b) < 1e-4f;
    }

    /// <summary>
    /// Boxes laid stretch by stretch on a hull's face joined where one box serves two (2026-12-25, the physics engine's work
    /// on a ship's body grows with the square of its boxes): two stretches with a whole edge in common are laid again as one
    /// when every drawn point either was laid over lies within <see cref="KwHullSkin.Off"/> of the one box's face plane and
    /// inside its face, and the face's own edge, looked at every <see cref="Every"/> m, lies within
    /// <see cref="KwHullSkin.Stray"/> of the drawn face: the same measures a single stretch's box is held to
    /// (<see cref="KwHullSkin"/>), so joined boxes lie on the hull as closely as the ones they replace. Joined along the
    /// ship and up it in turn until nothing more joins. Pure.
    /// </summary>
    public sealed class KwSkinMerge
    {
        private const float Every = 0.3f;
        private readonly KwSkinSheet sheet;
        private readonly float stand;
        private readonly List<KwSkinLaid> laid;
        private readonly HashSet<(KwSkinLaid, KwSkinLaid)> apart = new HashSet<(KwSkinLaid, KwSkinLaid)>();

        private KwSkinMerge(KwSkinSheet sheet, List<KwSkinLaid> laid, float stand) => (this.sheet, this.laid, this.stand) = (sheet, laid, stand);

        /// <summary>A sheet's laid stretches joined where they can be.</summary>
        public static List<KwSkinLaid> Of(KwSkinSheet sheet, List<KwSkinLaid> laid, float stand)
        {
            KwSkinMerge merge = new KwSkinMerge(sheet, new List<KwSkinLaid>(laid), stand);
            while (merge.Pass(true) | merge.Pass(false))
            {
            }
            return merge.laid;
        }

        // Every stretch joined with its neighbours one way (along or up) as far as it goes; whether any was.
        private bool Pass(bool along)
        {
            bool any = false;
            for (int i = 0; i < laid.Count; i++)
            {
                for (int k = i + 1; k < laid.Count; k++)
                {
                    if (!laid[i].Beside(laid[k], along) || !Join(laid[i], laid[k], out KwSkinLaid? one))
                        continue;
                    laid[i] = one!;
                    laid.RemoveAt(k);
                    (any, k) = (true, i);
                }
            }
            return any;
        }

        // The two as one stretch under one box, by the first way of laying it that fits; a pair that does not is not tried again.
        private bool Join(KwSkinLaid a, KwSkinLaid b, out KwSkinLaid? one)
        {
            one = null;
            if (apart.Contains((a, b)))
                return false;
            float s0 = Mathf.Min(a.S0, b.S0), s1 = Mathf.Max(a.S1, b.S1), t0 = Mathf.Min(a.T0, b.T0), t1 = Mathf.Max(a.T1, b.T1);
            List<Vector3> points = new List<Vector3>(a.Points);
            points.AddRange(b.Points);
            KwSkinLaid whole = new KwSkinLaid(s0, s1, t0, t1, default, points);
            foreach (int lay in new[] { KwSkinFit.Along, KwSkinFit.Upright, KwSkinFit.Top })
            {
                if (KwSkinFit.Over(sheet.At(s0, t0), sheet.At(s0, t1), sheet.At(s1, t0), sheet.At(s1, t1), points, a.Box.Out + b.Box.Out, stand, lay, KwHullSkin.Off, out KwSkinBox box)
                    && Close(whole, box))
                {
                    one = new KwSkinLaid(s0, s1, t0, t1, box, points);
                    return true;
                }
            }
            apart.Add((a, b));
            return false;
        }

        // Whether the box's face lies on the drawn face all round its edge: its corners first, then every so far between.
        private bool Close(KwSkinLaid over, KwSkinBox box)
        {
            Vector3 mid = KwSkinFit.Plane(box, stand), along = box.Along * (box.Size.z / 2f), up = box.Up * (box.Size.y / 2f);
            if (!Near(over, mid - along - up) || !Near(over, mid + along + up) || !Near(over, mid - along + up) || !Near(over, mid + along - up))
                return false;
            return Edge(over, mid - up, along) && Edge(over, mid + up, along) && Edge(over, mid - along, up) && Edge(over, mid + along, up);
        }

        // Points along one edge of the face (its middle, half its run) every so far.
        private bool Edge(KwSkinLaid over, Vector3 mid, Vector3 half)
        {
            int steps = Mathf.CeilToInt(2f * half.magnitude / Every);
            for (int i = 1; i < steps; i++)
            {
                if (!Near(over, mid + half * (2f * i / steps - 1f)))
                    return false;
            }
            return true;
        }

        private bool Near(KwSkinLaid over, Vector3 p) =>
            sheet.Near(p, Mathf.FloorToInt(over.S0 + 1e-3f), Mathf.CeilToInt(over.S1 - 1e-3f), Mathf.FloorToInt(over.T0 + 1e-3f), Mathf.CeilToInt(over.T1 - 1e-3f), KwHullSkin.Stray);
    }
}
