using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A square sail's cloth kept before one side's climbable shrouds (<see cref="KwRatWeb"/>, <see cref="KwSailClear"/>):
    /// blown back by a wind from ahead, or flapping half hauled up, it lies against the foremost shroud as real cloth does,
    /// and never comes through it or the ratlines behind it. Every point within <see cref="Beside"/> or so of the shroud at its
    /// height is pushed out in front of it, less the further off it is, so the cloth drapes round the rope. Worked in the
    /// cloth's own axes (Unity's) from the shroud's places read once, a table by height; nothing is made while it keeps.
    /// </summary>
    internal sealed class KwSailShrouds
    {
        /// <summary>The room before the shroud, how far to each side of it at least the cloth is held wholly before it, and how the hold lets go past that.</summary>
        public const float Room = 0.08f, Beside = 0.35f, Ease = 0.6f, Give = 0.5f;

        private const float Step = 0.25f;

        // The shroud's place at each step up it: to the side and forward, in the cloth's axes.
        private readonly Vector2[] at;
        private readonly float foot, beside;

        private KwSailShrouds(KwRatWeb web, Vector3 origin, float beside)
        {
            (foot, this.beside) = (web.Foot - 0.3f - origin.z, beside);
            at = new Vector2[Mathf.Max(2, Mathf.CeilToInt((web.Head - web.Foot + 0.4f) / Step) + 1)];
            for (int i = 0; i < at.Length; i++)
            {
                Vector3 p = web.On(0, foot + origin.z + i * Step) - origin;
                at[i] = new Vector2(-p.y, p.x);
            }
        }

        /// <summary>One for each climbable side of a sail's mast, the cloth's widest face counted; none for plain rigging.</summary>
        public static KwSailShrouds[] Of(KwSailLayout s, float span)
        {
            KwSailShrouds[] made = new KwSailShrouds[s.Webs.Count];
            for (int i = 0; i < made.Length; i++)
                made[i] = new KwSailShrouds(s.Webs[i], s.ClothOrigin, Mathf.Max(Beside, 0.6f * span));
            return made;
        }

        /// <summary>Points of the cloth (its own axes) kept before the shroud, in place.</summary>
        public void Keep(Vector3[] points)
        {
            for (int i = 0; i < points.Length; i++)
            {
                float up = (points[i].y - foot) / Step;
                if (up < 0f || up > at.Length - 1)
                    continue;
                int k = Mathf.Min((int)up, at.Length - 2);
                Vector2 shroud = Vector2.LerpUnclamped(at[k], at[k + 1], up - k);
                float past = (Mathf.Abs(points[i].x - shroud.x) - beside) / Ease;
                if (past < 1f)
                    points[i].z = Mathf.Max(points[i].z, shroud.y + Room - (past > 0f ? Give * past * past : 0f));
            }
        }
    }
}
