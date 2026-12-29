using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// The stone round a window: a sill, jambs and a lintel, as thick as that stone's own walls (plain stone and black marble
    /// 1 m, grausten 40 cm), so the window sits deep in the wall. Plain stone is cut from the game's rough blocks, the
    /// reveal sawn flat; the others are sawn blocks. The bars are in the tier's metal.
    /// </summary>
    public static class StoneCasing
    {
        private const float SillOut = 0.05f;

        /// <summary>How thick a wall of this stone is.</summary>
        public static float Deep(Mason m) => m.Tier == Tier.Grausten ? 0.4f : 1f;

        /// <summary>The bars' measures in metal.</summary>
        public static Fretwork.Cut Bars(Mason m) => Bars(m.Iron);

        public static Fretwork.Cut Bars(Swatch metal) => new Fretwork.Cut(metal, 0.1f, 0.05f, 0.025f, 0.011f);

        /// <summary>Lays the stones; gives the clear opening.</summary>
        public static Rect Round(Shape s, Mason m, float half, float bottom, float top)
        {
            bool wide = half > 0.75f;
            float jamb = wide ? 0.29f : 0.18f, sill = wide ? 0.25f : 0.18f, head = wide ? 0.3f : 0.2f;
            Rect clear = Rect.MinMaxRect(jamb - half, bottom + sill, half - jamb, top - head);
            Level(s, m, half, bottom, clear.yMin, true);
            Level(s, m, half, clear.yMax, top, false);
            int courses = top - bottom > 1.5f ? 2 : 1;
            float high = clear.height / courses;
            for (int i = 0; i < courses; i++)
            {
                foreach (float side in new[] { -1f, 1f })
                    Jamb(s, m, side, half, jamb, clear.yMin + high * (i + 0.5f), high);
            }
            foreach (float side in new[] { -1f, 1f })
                s.Collider(Frame.At(side * (half - jamb * 0.5f), clear.center.y, 0f), new Vector3(jamb, clear.height, Deep(m)));
            return clear;
        }

        // The sill or the lintel, the whole width.
        private static void Level(Shape s, Mason m, float half, float low, float high, bool sill)
        {
            float deep = Deep(m), middle = (low + high) * 0.5f, tall = high - low;
            s.Collider(Frame.At(0f, middle, 0f), new Vector3(half * 2f, tall, deep));
            if (m.Sawn)
            {
                m.Sized(new Vector3(half * 2f, tall, deep + (sill ? SillOut * 2f : 0f))).Lay(s, Frame.At(0f, middle, 0f));
                return;
            }
            Hewn block = half > 0.75f ? m.Long() : m.Block();
            // Its own rough face outward, sawn flat toward the window.
            if (sill)
                block.Between(1, -2f, tall - 0.5f, m.Face).Scale(1f, 1f, 1.04f).Lay(s, Frame.At(0f, low + 0.5f, 0f));
            else
                block.Between(1, 0.5f - tall, 2f, m.Face).Lay(s, Frame.At(0f, high - 0.5f, 0f));
        }

        // One block of a jamb, its reveal sawn.
        private static void Jamb(Shape s, Mason m, float side, float half, float wide, float middle, float high)
        {
            if (m.Sawn)
            {
                m.Sized(new Vector3(wide, high, Deep(m))).Lay(s, Frame.At(side * (half - wide * 0.5f), middle, 0f));
                return;
            }
            Frame at = Frame.At(side * (half - 0.5f), middle, 0f);
            m.Block().Between(0, 0.5f - wide, 2f, m.Face).Between(1, -0.42f, 0.42f).Scale(1f, (high + 0.06f) / 0.84f, 1f).Lay(s, side > 0f ? at : at.TurnY(180f));
        }

        /// <summary>The panes' own box, and the snap points: the middle of the wall, and both faces of a thick one.</summary>
        public static void Body(Shape s, Mason m, Rect clear, float half, float bottom, float top)
        {
            s.Collider(Frame.At(clear.center.x, clear.center.y, 0f), new Vector3(clear.width, clear.height, 0.12f), true);
            CrystalWindows.Corners(s, half, bottom, top, 0f);
            if (Deep(m) < 0.75f)
                return;
            CrystalWindows.Corners(s, half, bottom, top, 0.5f);
            CrystalWindows.Corners(s, half, bottom, top, -0.5f);
        }
    }
}
