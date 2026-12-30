using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood.Carving;
using EliteBuildingPieces.Sets.CarvedWood.Runes;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood
{
    /// <summary>
    /// The carved posts. On one a band of knotwork winds once round it on its 2 m, so on a post that stands on another it goes
    /// on. On the other a serpent winds round it as often, words in runes cut through its body.
    /// </summary>
    public static class CarvedPosts
    {
        // "Gestr es kominn", a guest has come: from the second verse of the Havamal, that greets the host of a hall. In the
        // spelling of the runestones, which have one rune for k and g and one for i and e.
        private const string Words = "kistr:is:kumin";

        // How often the plait swings on its way round.
        private const int Swings = 3;

        // Where in a swing it starts: so that no two ribbons cross where the post's ends cut the band off.
        private const float Start = 0.77f;

        public static void Knotwork(Shape s, Timber t)
        {
            (Ground band, float round, float length) = Winding(s, t, 0f);
            float wide = round * 0.29f, end = length * 0.5f + wide;
            Ribbon ribbon = new Ribbon { Swatch = Plain.Relief(t), Wide = wide * 0.21f, Proud = 0.028f, Slope = 0.018f, Sunk = 0.015f, Ramp = 0.06f };
            Ribbon border = new Ribbon { Swatch = Plain.Trim(t), Wide = wide * 0.125f, Proud = 0.028f, Slope = 0.016f, Sunk = 0.015f };
            Interlace.Cut(s, new Knot(0f, Patterns.Plait(3, wide * 0.32f, length / Swings, -end, end, wide * 0.24f, Start)), band, ribbon);
            Interlace.Cut(s, new Knot(0f, Patterns.Borders(wide * 0.5f, -end, end)), band, border);
        }

        public static void Runes(Shape s, Timber t)
        {
            // The head comes to lie on the middle of the right side.
            (Ground band, _, float length) = Winding(s, t, 0.25f - RuneBand.Head * 0.5f);
            new RuneBand(s, band, Plain.Relief(t), length * 0.5f).Carve(Words, Plain.Under(t));
        }

        // The post, and the pattern's place on it that goes once round on its way up, its middle so much of the way round from the
        // front; how far round, and how long the way is.
        private static (Ground Band, float Round, float Length) Winding(Shape s, Timber t, float middle)
        {
            Ground wood = Plain.Pole(s, t);
            float round = wood.Round;
            return (wood.Turned(new Vector2(round * middle, 0f), Mathf.Atan2(round, Plain.Long) * Mathf.Rad2Deg), round, Mathf.Sqrt(round * round + Plain.Long * Plain.Long));
        }
    }
}