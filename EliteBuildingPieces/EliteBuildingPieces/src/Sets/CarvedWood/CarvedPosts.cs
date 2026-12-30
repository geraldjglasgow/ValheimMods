using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood.Carving;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood
{
    /// <summary>
    /// A post with a band of knotwork winding once round it on its 2 m, so on a post that stands on another it goes on.
    /// </summary>
    public static class CarvedPosts
    {
        // How often the plait swings on its way round.
        private const int Swings = 3;

        public static void Knotwork(Shape s, Timber t)
        {
            Ground wood = Plain.Pole(s, t);
            float round = wood.Round, turn = Mathf.Atan2(round, Plain.Long) * Mathf.Rad2Deg, length = Mathf.Sqrt(round * round + Plain.Long * Plain.Long);
            float wide = round * 0.29f, end = length * 0.5f + wide;
            Ribbon ribbon = new Ribbon { Swatch = Plain.Relief(t), Wide = wide * 0.21f, Proud = 0.028f, Slope = 0.018f, Sunk = 0.015f, Ramp = 0.06f };
            IEnumerable<Strand> strands = Patterns.Plait(3, wide * 0.32f, length / Swings, -end, end, wide * 0.24f)
                .Concat(Patterns.Borders(wide * 0.5f, -end, end, 0.6f));
            Interlace.Cut(s, new Knot(0f, strands), wood.Turned(Vector2.zero, turn), ribbon);
        }
    }
}