using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Sets.CarvedWood.Carving;
using EliteBuildingPieces.Sets.CarvedWood.Runes;
using UnityEngine;

namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// What frames a saga wall: a plait that runs on from block to block, lying and upright, a line of runes, and the looped
    /// square that ends both at a corner.
    /// </summary>
    public static class Borders
    {
        private const float Long = 200f, Up = 3.6f, Ribbon = 6.6f;

        // Odinn a ydr alla, "Odin owns you all": cried when the first spear was cast over the other host. In the runes' own spelling,
        // with a mark after each word, so that the next block can go on with it.
        private const string Words = "u\u00fein:a:u\u00fer:ala:";

        // Three strands. A plait of them looks the same again after each third of its swing: five of those are in a block, so the next
        // one goes on with it. A little longer than the block, which saws it off.
        private static IEnumerable<Strand> Plait => Patterns.Plait(3, 13.5f, Long * 0.6f, Long * -0.5f - 2f, Long * 0.5f + 2f, 28f);

        public static Picture Knotwork() => new Picture().Woven(Up, Ribbon, 0f, 19.5f, -90f, Long, Plait);

        public static Picture Upright() => new Picture().Woven(Up, Ribbon, 0f, 100f, 0f, Long, Plait);

        public static Picture Corner()
        {
            const float in_ = 8.5f, out_ = 15.8f, middle = 19.2f;
            Vector2[] way = new Vector2[12];
            for (int i = 0; i < 4; i++)
            {
                way[i * 3] = Quarter(new Vector2(in_, out_), i);
                way[i * 3 + 1] = Quarter(new Vector2(out_, out_), i);
                way[i * 3 + 2] = Quarter(new Vector2(out_, in_), i);
            }
            return new Picture().Woven(Up, 4.4f, 0f, middle, 0f, 0f, new[] { Strand.Rounded(way, 4f, true, 30f) }).Raise(Up, 0, middle - 4.5f, 4.5f, middle, 0, middle + 4.5f, -4.5f, middle);
        }

        // Turned left by quarters.
        private static Vector2 Quarter(Vector2 p, int turns) => turns == 0 ? p : Quarter(new Vector2(-p.y, p.x), turns - 1);

        public static Picture Runes()
        {
            const float wide = 19.6f, tall = 27f, foot = 6f, stroke = 4f;
            Rune[] runes = Words.Select(Rune.Of).ToArray();
            float gap = (Long - runes.Sum(r => r.Wide) * wide) / runes.Length, x = Long * -0.5f + gap * 0.5f;
            Picture p = new Picture();
            foreach (Rune rune in runes)
            {
                for (int i = 0; i < rune.Strokes.Count; i++)
                {
                    Stroke s = rune.Strokes[i];
                    p.Line(Up + 0.4f - i * 0.3f, stroke, x + s.A.x * wide, foot + s.A.y * tall, x + s.B.x * wide, foot + s.B.y * tall);
                }
                x += rune.Wide * wide + gap;
            }
            return p;
        }
    }
}
