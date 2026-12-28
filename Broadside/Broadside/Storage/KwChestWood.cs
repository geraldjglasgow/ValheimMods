using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A sea chest's woodwork and its rope handles, in kit axes (<see cref="KwChestSpec"/>): the body on the floor (a plinth,
    /// the hollow box in boards with a groove between each two, a cleat on each end, and the leather chest's wooden toggle);
    /// the lid about its hinge (a hollow shell of staves on an upright rim, closed at both ends, and on the stacking chest two
    /// battens with a flat top); a becket of rope hanging from each cleat, clear inside the plinth's footprint.
    /// </summary>
    public static class KwChestWood
    {
        private const float Groove = 0.005f, Floor = 0.035f, Foot = 0.01f, Cleat = 0.66f, Rope = 0.01f, CleatOut = 0.022f;
        private static readonly float[] Ends = { 1f, -1f };

        public static void Body(KwChestMesh b, KwChestSpec c)
        {
            float x = c.Deep / 2f, y = c.Wide / 2f, up = KwChestSpec.PlinthTall, bevel = 0.012f;
            KwChestPen.Stack(b, new KwChestPen.Ring(x, y, 0f), new KwChestPen.Ring(x, y, up - bevel), new KwChestPen.Ring(x - bevel, y - bevel, up));
            KwChestPen.Stack(b, Box(c).ToArray());
            foreach (float end in Ends)
            {
                float z = Cleat * c.Body, half = CleatHalf(c);
                Vector3 at = KwChestIrons.OnEnd(c, end, 0f, z), slope = KwChestIrons.OnEnd(c, end, 0f, z + 0.02f) - at;
                KwChestPen.Plate(b, at, new Vector3(half, 0f, 0f), slope, KwChestIrons.EndWay(c, end) * CleatOut, 0.4f);
            }
            if (c.Stacks)
                Toggle(b, c);
        }

        // Up the outside board by board, over the rim, down the inside to the floor.
        private static List<KwChestPen.Ring> Box(KwChestSpec c)
        {
            List<KwChestPen.Ring> rings = new List<KwChestPen.Ring> { At(c, Foot, 0f) };
            float from = KwChestSpec.PlinthTall, step = (c.Body - from) / c.Boards;
            for (int i = 1; i < c.Boards; i++)
            {
                float z = from + i * step;
                rings.Add(At(c, z - Groove, 0f));
                rings.Add(At(c, z, Groove));
                rings.Add(At(c, z + Groove, 0f));
            }
            rings.Add(At(c, c.Body, 0f));
            rings.Add(At(c, c.Body, KwChestSpec.Board));
            rings.Add(At(c, Floor, KwChestSpec.Board));
            return rings;
        }

        private static KwChestPen.Ring At(KwChestSpec c, float z, float inside) => new KwChestPen.Ring(c.HalfDeep(z) - inside, c.HalfWide(z) - inside, z);

        // The peg the leather flap buttons over.
        private static void Toggle(KwChestMesh b, KwChestSpec c)
        {
            float z = c.Body - 0.045f, x = c.HalfDeep(z);
            KwChestPen.Tube(b, new[] { new Vector3(x - 0.005f, 0f, z), new Vector3(x + 0.022f, 0f, z) }, 0.007f, 6);
            KwChestPen.Tube(b, new[] { new Vector3(x + 0.022f, -0.024f, z), new Vector3(x + 0.022f, 0.024f, z) }, 0.009f, 6);
        }

        /// <summary>The lid in its own frame (<see cref="KwChestSpec.Profile"/>).</summary>
        public static void Lid(KwChestMesh b, KwChestSpec c)
        {
            Vector2[] outer = c.Profile(0f), inner = c.Profile(-KwChestSpec.Board);
            float half = c.LidWide;
            KwChestPen.Strip(b, Vector3.zero, outer, inner, -half, half);
            KwChestPen.Prism(b, Vector3.zero, inner, half - KwChestSpec.Board, half);
            KwChestPen.Prism(b, Vector3.zero, inner, -half, -half + KwChestSpec.Board);
            if (!c.Stacks)
                return;
            float middle = -c.Pivot.x, reach = 0.72f * c.LidDeep, low = c.Rim + 0.3f * c.Dome, top = c.Rim + c.Dome + KwChestSpec.Batten;
            Vector2[] batten = { new Vector2(middle - reach, low), new Vector2(middle - reach, top), new Vector2(middle + reach, top), new Vector2(middle + reach, low) };
            foreach (float end in Ends)
                KwChestPen.Prism(b, Vector3.zero, batten, end * 0.4f * half - 0.026f, end * 0.4f * half + 0.026f);
        }

        /// <summary>The two rope beckets: out of each cleat's ends and hanging in a bight under it.</summary>
        public static void Beckets(KwChestMesh b, KwChestSpec c)
        {
            foreach (float end in Ends)
            {
                List<Vector3> path = new List<Vector3>();
                float half = CleatHalf(c) * 0.72f, drop = Mathf.Min(0.1f, 0.38f * c.Body);
                for (int i = 0; i <= 10; i++)
                {
                    float a = Mathf.PI * i / 10f, z = Cleat * c.Body - 0.006f - drop * Mathf.Pow(Mathf.Max(Mathf.Sin(a), 0f), 0.7f);
                    path.Add(KwChestIrons.OnEnd(c, end, half * Mathf.Cos(a), z) + KwChestIrons.EndWay(c, end) * (Rope + 0.002f));
                }
                KwChestPen.Tube(b, path, Rope, 6);
            }
        }

        private static float CleatHalf(KwChestSpec c) => Mathf.Min(0.15f * c.Deep, 0.09f);
    }
}
