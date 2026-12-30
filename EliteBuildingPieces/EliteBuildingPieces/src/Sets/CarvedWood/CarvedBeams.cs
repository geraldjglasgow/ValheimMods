using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood.Carving;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood
{
    /// <summary>
    /// A beam with a ring chain along its front and its back: two strands twisted round each other and a ring through every
    /// crossing. It repeats three times on the beam's 2 m, so the next beam in the row carries it on.
    /// </summary>
    public static class CarvedBeams
    {
        private const int Rings = 3;

        public static void RingChain(Shape s, Timber t)
        {
            float size = Plain.Thick(t) / 0.4f;
            Ribbon ribbon = new Ribbon { Swatch = Plain.Relief(t), Wide = 0.07f * size, Proud = 0.028f, Slope = 0.018f, Sunk = 0.012f, Ramp = 0.05f };
            Knot knot = new Knot(Plain.Long, Patterns.RingChain(0.115f * size, Plain.Long / Rings, Plain.Long, 0.2f * size, 0.13f * size));
            foreach (Ground side in Plain.Beam(s, t))
                Interlace.Cut(s, knot, side, ribbon);
        }
    }
}