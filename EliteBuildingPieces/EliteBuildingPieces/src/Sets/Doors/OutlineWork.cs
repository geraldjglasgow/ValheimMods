using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// Joinery that follows an <see cref="Outline"/>: a rim of timbers mitred at its corners, boards that fill it, and the
    /// boards of the panel round it. Everything lies in the outline's own plane, through the piece's middle.
    /// </summary>
    public static class OutlineWork
    {
        /// <summary>
        /// A rim just inside the outline, so wide and so deep. An open one leaves the outline's last side out (an arch's
        /// foot) and ends square on it.
        /// </summary>
        public static void Rim(Shape s, Outline line, float wide, float deep, Swatch swatch, float chamfer = 0.025f, bool open = false, float z = 0f)
        {
            Outline inner = line.Inset(wide);
            int last = line.Count - 1;
            for (int i = 0; i < (open ? last : line.Count); i++)
            {
                Vector2 a = line[i], b = line[i + 1], way = (b - a).normalized, middle = (a + b) * 0.5f - line.Out(i) * (wide * 0.5f);
                Frame at = new Frame(new Vector3(middle.x, middle.y, z), way, line.Out(i) * -1f, new Vector3(0f, 0f, 1f));
                Saw[] ends =
                {
                    open && i == 0 ? new Saw(a.x, a.y, line.Out(last)) : Mitre(a, inner[i], way * -1f),
                    open && i == last - 1 ? new Saw(b.x, b.y, line.Out(last)) : Mitre(b, inner[i + 1], way),
                };
                Vector3 size = new Vector3(Vector2.Distance(a, b) + wide * 2f, wide, deep + (i % 2 == 0 ? 0f : 0.006f));
                Joinery.Squared(s, Frame.Identity, at, size, swatch, 0, chamfer, ends);
            }
        }

        // The cut from an outer corner to the inner one across from it.
        private static Saw Mitre(Vector2 outer, Vector2 inner, Vector2 off)
        {
            Vector2 cut = (inner - outer).normalized, across = new Vector2(cut.y, -cut.x);
            return new Saw(outer.x, outer.y, Vector2.Dot(across, off) < 0f ? across * -1f : across);
        }

        /// <summary>Boards that fill the outline, upright or level, about this wide each.</summary>
        public static void Fill(Shape s, Outline line, float board, float thick, Swatch swatch, bool level = false)
        {
            (Vector2 min, Vector2 max) = line.Bounds();
            float from = level ? min.y : min.x, over = level ? max.y - min.y : max.x - min.x, length = level ? max.x - min.x : max.y - min.y;
            int count = Mathf.Max(1, Mathf.RoundToInt(over / board));
            Saw[] saws = line.Saws();
            for (int i = 0; i < count; i++)
            {
                float middle = from + over * (i + 0.5f) / count, z = s.Vary(-0.005f, 0.005f);
                Frame at = level ? Frame.At((min.x + max.x) * 0.5f, middle, z).TurnZ(90f) : Frame.At(middle, (min.y + max.y) * 0.5f, z);
                Joinery.Board(s, Frame.Identity, at, new Vector3(over / count, length + 0.02f, thick), swatch, saws);
            }
        }

        /// <summary>
        /// Upright boards between a rectangle and the outline in it, above it and (below: true) under it. Their ends follow
        /// the outline in short straight cuts, for a rim to cover.
        /// </summary>
        public static void Around(Shape s, Outline line, float half, float bottom, float top, int boards, float thick, Swatch swatch, bool below)
        {
            float wide = half * 2f / boards;
            for (int i = 0; i < boards; i++)
            {
                float left = -half + wide * i, right = left + wide;
                Piece(s, line, left, right, top, true, thick, swatch);
                if (below)
                    Piece(s, line, left, right, bottom, false, thick, swatch);
            }
        }

        private static void Piece(Shape s, Outline line, float left, float right, float end, bool upper, float thick, Swatch swatch)
        {
            float a = line.At(left, upper), b = line.At(right, upper), near = upper ? Mathf.Min(a, b) : Mathf.Max(a, b);
            if (Mathf.Abs(end - near) < 0.02f)
                return;
            Vector3 off = new Vector3(b - a, left - right, 0f) * (upper ? 1f : -1f);
            Frame at = Frame.At((left + right) * 0.5f, (end + near) * 0.5f, s.Vary(-0.008f, 0.008f));
            Joinery.Board(s, Frame.Identity, at, new Vector3(right - left, Mathf.Abs(end - near), thick), swatch, new Saw(left, a, off));
        }
    }
}
