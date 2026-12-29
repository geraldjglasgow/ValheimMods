using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Timberwood;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// The timber round a window or a panel, in any wood: a deep sill the whole width, uprights standing on it and the head
    /// let into them. Squared timber for most; core wood is whole logs and Timberwood has its hewn posts. Gives the clear
    /// opening the bars are let into.
    /// </summary>
    public static class TimberCasing
    {
        /// <summary>As deep as the game's wood and crystal walls.</summary>
        public const float Deep = 0.3f;

        private const float Upright = 0.14f, Rail = 0.13f, Bevel = 0.02f, Log = 0.11f, Hewn = 0.2f;

        public static Rect Round(Shape s, Timber t, float half, float bottom, float top)
        {
            if (t.Round)
                return Logs(s, t, half, bottom, top);
            bool hewn = t.Tier == Tier.Timberwood;
            Swatch wood = Bars(t);
            float wide = hewn ? Hewn : Upright, inner = half - wide;
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * (half - wide * 0.5f);
                if (hewn)
                    Staves.Post(s, x, bottom + Rail, wide, top - bottom - Rail, Deep + 0.04f);
                else
                    Timber(s, new Vector3(x, (bottom + Rail + top) * 0.5f, 0f), new Vector3(wide, top - bottom - Rail, Deep), 1, wood);
            }
            Timber(s, new Vector3(0f, top - Rail * 0.5f, 0f), new Vector3((inner + 0.04f) * 2f, Rail - 0.004f, Deep - 0.05f), 0, wood);
            Timber(s, new Vector3(0f, bottom + Rail * 0.5f, 0f), new Vector3(half * 2f, Rail, Deep + 0.07f), 0, wood);
            if (t.Tier == Tier.Yggdrasil)
                Plates(s, t, half, bottom, top);
            return Rect.MinMaxRect(-inner, bottom + Rail, inner, top - Rail);
        }

        // The dvergr's metal plates over the corners' joints, on both sides.
        private static void Plates(Shape s, Timber t, float half, float bottom, float top)
        {
            const float size = 0.11f, thick = 0.02f;
            foreach (float side in new[] { -1f, 1f })
            {
                foreach (float face in new[] { -1f, 1f })
                {
                    s.Box(Frame.At(side * (half - Upright * 0.5f), top - 0.085f, face * (Deep * 0.5f + 0.004f)), new Vector3(size, size, thick), t.Iron);
                    s.Box(Frame.At(side * (half - Upright * 0.5f), bottom + Rail * 0.5f, face * (Deep * 0.5f + 0.039f)), new Vector3(size, 0.075f, thick), t.Iron);
                }
            }
        }

        /// <summary>The wood of the bars: the frame's own, so both read as one; pale heartwood in core wood's bark.</summary>
        public static Swatch Bars(Timber t) => t.Round || t.Tier == Tier.Timberwood ? t.Board : t.Frame;

        /// <summary>A timber chamfered along its grain only.</summary>
        public static void Timber(Shape s, Vector3 middle, Vector3 size, int grain, Swatch wood) =>
            s.Add(Plank(size, grain, Bevel), Frame.At(middle), wood, grain);

        private static Rect Logs(Shape s, Timber t, float half, float bottom, float top)
        {
            float inner = half - Log * 2f, middle = half - Log;
            foreach (float side in new[] { -1f, 1f })
                s.Log(new Vector3(side * middle, bottom, 0f), new Vector3(side * middle, top, 0f), Log, Log, t.Frame, 9);
            foreach (float y in new[] { bottom + Log, top - Log })
                s.Sweep(new[] { new Vector3(-middle, y, 0f), new Vector3(middle, y, 0f) }, _ => Log - 0.004f, t.Frame, 9);
            return Rect.MinMaxRect(-inner, bottom + Log * 2f, inner, top - Log * 2f);
        }

        /// <summary>A box with only its four edges along the grain chamfered: a board that shows its joints, cheaply.</summary>
        public static Solid Plank(Vector3 size, int grain, float bevel)
        {
            Solid solid = Solid.Box(size);
            int u = (grain + 1) % 3, v = (grain + 2) % 3;
            for (int i = 0; i < 4; i++)
            {
                Vector3 normal = default, at = default;
                (normal[u], normal[v]) = (i % 2 == 0 ? 1f : -1f, i < 2 ? 1f : -1f);
                (at[u], at[v]) = (normal[u] * (size[u] * 0.5f - bevel), normal[v] * size[v] * 0.5f);
                solid.Cut(at, normal);
            }
            return solid;
        }
    }
}
