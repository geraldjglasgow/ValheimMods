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
        public static void Knotwork(Shape s, Timber t)
        {
            Ground wood = Plain.Pole(s, t);
            float round = wood.Round, turn = Mathf.Atan2(round, Plain.Long) * Mathf.Rad2Deg, length = Mathf.Sqrt(round * round + Plain.Long * Plain.Long);
            float wide = round * 0.23f, past = wide;
            const int swings = 4;
            Ribbon ribbon = new Ribbon { Swatch = Plain.Relief(t), Wide = wide * 0.2f, Proud = 0.025f, Sunk = 0.015f };
            IEnumerable<Strand> strands = Patterns.Plait(3, wide * 0.31f, length / swings, -length * 0.5f - past, length * 0.5f + past, wide * 0.2f)
                .Concat(Patterns.Borders(wide * 0.5f, -length * 0.5f - past, length * 0.5f + past, 0.6f));
            Interlace.Cut(s, new Knot(0f, strands), wood.Turned(Vector2.zero, turn), ribbon);
        }
    }
}