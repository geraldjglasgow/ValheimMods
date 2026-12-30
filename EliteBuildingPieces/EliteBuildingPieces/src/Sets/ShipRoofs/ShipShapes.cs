using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.ShipRoofs
{
    /// <summary>
    /// The pieces of the overturned ship. Each has its pivot in the middle of the hall, at the height of the walls' tops and in the
    /// middle of its 2 m of length; a bow points along +z, turned round it is the other one.
    /// </summary>
    public static class ShipShapes
    {
        // How far past the gable the pivots lie: the hall's own sections end there, the bow begins there.
        private const float Hall = -1f, Bow = 1f, Stem = 3f;

        /// <summary>Two metres of the hull over the hall.</summary>
        public static void Middle(Shape s, Timber t)
        {
            Hull hull = new Hull(s, new HullWood(t), Hall);
            hull.Strakes(-2f, 0f);
            Snaps(s, hull, -2f, 0f);
        }

        /// <summary>The same with an opening on either side of the keel for the smoke, under a hood.</summary>
        public static void Smoke(Shape s, Timber t) => Middle(s, t);

        /// <summary>The first two metres past the gable, drawing in, with the deck that closes them from below.</summary>
        public static void Narrowing(Shape s, Timber t)
        {
            Hull hull = new Hull(s, new HullWood(t), Bow);
            hull.Strakes(0f, HullForm.Joint);
            Snaps(s, hull, 0f, HullForm.Joint);
        }

        /// <summary>The end of the ship: the strakes run into the stem, which rises to a neck for a head.</summary>
        public static void StemEnd(Shape s, Timber t)
        {
            Hull hull = new Hull(s, new HullWood(t), Stem);
            hull.Strakes(HullForm.Joint, float.MaxValue);
            Snaps(s, hull, HullForm.Joint);
        }

        /// <summary>A plain curl to end the stem in, on the block the beast heads stand on.</summary>
        public static void Curl(Shape s, Timber t)
        {
            s.Snap("attach", 0f, 0f, 0f);
        }

        // At each end the feet on the walls (or where the bow's gunwales are by then) and the keel.
        private static void Snaps(Shape s, Hull hull, params float[] ends)
        {
            foreach (float past in ends)
            {
                Vector3 foot = past <= 0f ? new Vector3(HullForm.Wall, 0f, past) : HullForm.At(0, past), keel = HullForm.At(HullForm.Strakes, past);
                foreach (float side in new[] { 1f, -1f })
                    s.Snap("bottom", foot.x * side, foot.y, foot.z - hull.Start);
                s.Snap("top", 0f, keel.y, keel.z - hull.Start);
            }
        }
    }
}
