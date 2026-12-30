using System.Linq;
using EliteBuildingPieces.Sets.CarvedWood.Carving;
using UnityEngine;

namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// The pictures that are no boss: a longship under sail, a shield wall, a hunt, a feast, the world serpent round the ash,
    /// and a rider welcomed with a horn. The large ones are 182 cm each way, the tall one 84 by 182.
    /// </summary>
    public static class Scenes
    {
        // A man seen over a ship's rail or a table, from the waist up.
        private static readonly Picture Bust = new Picture()
            .Raise(Folk.Behind, -9, 0, 9, 0, 9, 14, 6, 19, 12, 18, 8, 24, 9, 27, 6, 30, 0, 40, -6, 30, -6, 21, -9, 15)
            .SlitLine(Folk.Behind, 1.6f, -5, 29.5f, 6, 29.5f);

        private static readonly Picture RoundShield = new Picture().Disc(Folk.Front, 0, 0, 8.6f, 10).Disc(Folk.Top, 0, 0, 2.8f, 6)
            .SlitLine(Folk.Front, 1.6f, -6.4f, 0, -3.6f, 0).SlitLine(Folk.Front, 1.6f, 3.6f, 0, 6.4f, 0);

        public static Picture Ship()
        {
            Picture p = new Picture()
                // The hull, its stems and strakes.
                .Raise(Folk.Body, -80, 100, -86, 80, -80, 58, -66, 40, -42, 30, 0, 26, 40, 30, 62, 41, 73, 60, 76, 84, 70, 104, 62, 100, 66, 82, 62, 66, 50, 56, 30, 51, 0, 49, -34, 51, -58, 57, -70, 68, -75, 82, -71, 98)
                .SlitLine(Folk.Body, 1.6f, -68, 52, -42, 41, 0, 37, 38, 41, 60, 53)
                // The dragon on the stem, a curl on the stern.
                .Raise(Folk.Before, 60, 98, 73, 98, 74, 108, 90, 112, 88, 118, 78, 118, 89, 123, 82, 130, 70, 131, 62, 140, 62, 126, 57, 114)
                .Eye(Folk.Before, 71, 123, 2.2f)
                .Taper(Folk.Before, 9, 3.5f, -76, 92, -78, 110, -68, 118, -59, 112, -62, 104)
                // Mast, yard, pennant, the ropes.
                .Line(Folk.Behind - 0.5f, 5, 0, 46, 0, 176)
                .Raise(Folk.Behind, 2, 181, 2, 171, 28, 175, 28, 178)
                .Line(Folk.Behind - 0.8f, 1.8f, -60, 166, -76, 116)
                .Line(Folk.Behind - 0.8f, 1.8f, 60, 166, 68, 136)
                .Line(Folk.Behind - 0.8f, 1.8f, -48, 108, -56, 56)
                .Line(Folk.Behind - 0.8f, 1.8f, 48, 108, 54, 58)
                .Raise(Folk.Body, -60, 165, 60, 165, 55, 142, 58, 116, 50, 102, 25, 107, 0, 102, -25, 107, -50, 102, -58, 116, -55, 142)
                .Line(Folk.Before, 4.6f, -66, 166, 66, 166);
            Diamonds(p);
            for (int i = 0; i < 6; i++)
                p.Put(Bust, -44 + i * 17, 48, 0.86f);
            for (int i = 0; i < 7; i++)
                p.Put(RoundShield, -52 + i * 17, 53);
            return Waves(p, 16).Line(Folk.Before + 0.2f, 3.6f, -58, 60, -74, 12);
        }

        // The sail's pattern.
        private static void Diamonds(Picture p)
        {
            for (int row = 0; row < 3; row++)
            {
                for (int i = 0; i < 6 - row % 2; i++)
                {
                    float x = -42.5f + i * 17 + row % 2 * 8.5f, y = 118 + row * 16;
                    p.Slit(Folk.Body, x - 5, y, x, y - 6.5f, x + 5, y, x, y + 6.5f);
                }
            }
        }

        // Two rows of waves along the foot.
        private static Picture Waves(Picture p, float top)
        {
            foreach (float shift in new[] { 0f, 11f })
                p.Line(shift > 0f ? 1.6f : 2.2f, 3.4f, Enumerable.Range(0, 17 - (shift > 0f ? 1 : 0)).SelectMany(i => new[] { -88 + shift + i * 11, top - shift * 0.8f + (i % 2 == 0 ? -3f : 3f) }).ToArray());
            return p;
        }

        public static Picture ShieldWall()
        {
            Picture p = new Picture();
            for (int i = 0; i < 5; i++)
            {
                float x = -66 + i * 31, near = i % 2 * 0.6f;
                p.Line(1.5f, 3f, x - 2, 60, x + 10, 142);
                p.Raise(1.9f + near, x + 5, 138, x + 11, 134, x + 16, 139, x + 14, 162);
                p.Put(Folk.Unbelted, x, 3, 1.26f, 0f, false, near);
                p.Put(Folk.Shield, x + 14, 48, 1.4f, 0f, false, near / 3f);
            }
            return p.Put(Raven, -46, 146, 0.8f, 0f, false, 0.8f).Put(Raven, 46, 156, 0.66f, 0f, false, 0.8f);
        }

        // In flight, its wing raised.
        private static readonly Picture Raven = new Picture()
            .Raise(Folk.Body, -34, 2, -30, -4, -18, 0, 0, -6, 14, -2, 26, 1, 38, 1, 28, 9, 18, 10, 10, 8, 2, 14, -12, 30, -32, 34, -26, 27, -30, 25, -22, 20, -25, 16, -14, 8, -24, 5)
            .Eye(Folk.Body, 23, 5, 1.6f);

        public static Picture Hunt() => new Picture()
            .Put(Beasts.Horse, -18, 4, 0.92f).Put(Rider, -20, 50, 0.92f)
            .Put(Beasts.Hound, 58, 24, 0.78f, 0f, false, 0.6f)
            .Put(Beasts.Stag, 36, 96, 0.78f).Put(Beasts.Hound, -44, 128, 0.86f)
            // An arrow in the stag's back.
            .Line(Folk.Before, 2, 20, 134, 8, 156).Raise(Folk.Front, 8, 154, 13, 158, 6, 168, 0, 163);

        // Seen on a horse whose back is at the origin.
        private static readonly Picture Rider = new Picture()
            .Raise(Folk.Before, -10, 4, -2, 2, 2, -16, 0, -28, 12, -28, 12, -24, 8, -22, 12, 0, 12, 10, 9, 24, 7, 28, 14, 27, 9, 34, 11, 37, 7, 39, 8, 42, 0, 52, -6, 42, -6, 32, -10, 26, -11, 12)
            .SlitLine(Folk.Before, 1.7f, -5, 41, 7, 41)
            .Line(Folk.Front, 5, -3, 24, -14, 28, -8, 38)
            .Line(Folk.Behind - 0.4f, 2.7f, -44, 26, 58, 50)
            .Raise(Folk.Behind - 0.2f, 57, 45, 72, 53.3f, 55, 54);

        public static Picture Feast() => new Picture()
            // The hall: gables with beasts' heads, posts, a hanging cauldron.
            .Line(Folk.Before, 9, -88, 117, 7, 172)
            .Line(Folk.Before + 0.5f, 9, 88, 117, -7, 172)
            .Raise(Folk.Body, -82, 4, -72, 4, -72, 128, -82, 122).Raise(Folk.Body, 72, 4, 82, 4, 82, 122, 72, 128)
            .Line(1.6f, 1.8f, 0, 166, 0, 136).Put(Folk.Shield, -42, 117, 0.8f).Put(Folk.Shield, 42, 117, 0.8f)
            .Raise(Folk.Body, -15, 138, -13, 124, -6, 118, 6, 118, 13, 124, 15, 138)
            // Those who drink.
            .Put(Drinker, -48, 46).Put(Drinker, 48, 46, 1f, 0f, true).Put(Bust, 0, 46, 1.25f)
            // The board and what is on it, the dog under it.
            .Raise(Folk.Before, -66, 40, 66, 40, 66, 48, -66, 48)
            .Raise(Folk.Behind, -58, 4, -50, 4, -44, 42, -52, 42).Raise(Folk.Behind, 58, 4, 50, 4, 44, 42, 52, 42)
            .Raise(Folk.Front, -20, 48.6f, 20, 48.6f, 15, 57, 0, 61, -15, 57)
            .Put(Beasts.Hound, 0, 4, 0.92f);

        // Behind the board, a horn at his mouth.
        private static readonly Picture Drinker = new Picture().Put(Bust, 0, 0, 1.25f)
            .Line(Folk.Before, 5, -4, 20, 8, 12, 19, 26)
            .Taper(Folk.Front, 8, 2, 13, 36, 24, 34, 32, 42, 33, 54);

        /// <summary>The looped square of the oldest picture stones, made of the serpent round the world, his tail in his mouth.</summary>
        public static Picture Serpent()
        {
            const float in_ = 50f, out_ = 84f;
            Vector2[] way =
            {
                new Vector2(4, in_), new Vector2(out_, in_), new Vector2(out_, out_), new Vector2(in_, out_), new Vector2(in_, -out_), new Vector2(out_, -out_), new Vector2(out_, -in_),
                new Vector2(-out_, -in_), new Vector2(-out_, -out_), new Vector2(-in_, -out_), new Vector2(-in_, out_), new Vector2(-out_, out_), new Vector2(-out_, in_), new Vector2(-22, in_),
            };
            Strand body = new Strand(Strand.Rounded(way, 17f, false).Points, false) { Swell = t => Mathf.Lerp(1f, 0.4f, Mathf.Clamp01((t - 0.7f) / 0.3f)) };
            return new Picture().Woven(Folk.Body, 12.5f, 0f, 91f, 0f, 0f, new[] { body })
                .Raise(Folk.Front, 12, 134, 14, 148, 0, 153, -14, 152, -34, 146, -18, 143, -34, 135, -14, 130, 0, 131)
                .Eye(Folk.Front, -5, 146, 2.4f)
                .Put(Ash, 0, 48);
        }

        private static readonly Picture Leaf = new Picture().Raise(Folk.Before, 0, 0, 5, 9, 4, 17, 0, 25, -4, 17, -5, 9).SlitLine(Folk.Before, 1.5f, 0, 5, 0, 18);

        // The world's tree within him: three roots, seven leaves.
        private static readonly Picture Ash = Leaves(new Picture()
            .Raise(Folk.Body, -30, 4, -22, 2, -12, 8, -4, 6, 0, 0, 4, 6, 12, 8, 22, 2, 30, 4, 18, 15, 8, 20, 5, 34, 6, 44, 0, 50, -6, 44, -5, 34, -8, 20, -18, 15));

        private static Picture Leaves(Picture p)
        {
            for (int i = -3; i <= 3; i++)
            {
                float a = i * 32f * Mathf.Deg2Rad;
                p.Put(Leaf, Mathf.Sin(a) * 13f, 43 + Mathf.Cos(a) * 10f, 0.95f, -i * 32f, false, i % 2 == 0 ? 0f : 0.4f);
            }
            return p;
        }

        public static Picture Welcome() => new Picture()
            .Put(Beasts.Horse, -1, 94, 0.56f).Put(Rider, -2, 122, 0.56f).Put(Raven, 4, 158, 0.62f)
            .Raise(Folk.Behind, -42, 85, 42, 85, 42, 90, -42, 90)
            .Put(Folk.Man, -22, 4, 0.98f).Line(Folk.Before, 5, -23, 49, -12, 42, -2, 48)
            .Put(Lady, 16, 4, 1f, 0f, true);

        /// <summary>Her hair in a knot, her dress trailing behind her, a horn held out.</summary>
        private static readonly Picture Lady = new Picture()
            .Raise(Folk.Body, -25, 0, 9, 0, 8, 26, 5, 38, 7, 48, 5, 54, 8, 59, 6, 66, 0, 69, -6, 66, -12, 70, -17, 65, -12, 60, -6, 58, -6, 52, -9, 46, -7, 36, -14, 18)
            .Line(Folk.Before, 4.6f, -1, 46, 8, 42, 17, 50)
            .Taper(Folk.Front, 7, 1.8f, 19, 60, 17, 50, 9, 47)
            .SlitLine(Folk.Body, 1.6f, -15, 6, -6, 24);
    }
}
