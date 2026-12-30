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
        private const float Hall = -1f, Bow = 1f, End = 3f;

        // The line of the hull a stringer runs along inside, and where the hall's sections begin.
        private const int Inner = 3;
        private const float Back = -2f;

        /// <summary>Two metres of the hull over the hall.</summary>
        public static void Middle(Shape s, Timber t)
        {
            Hull hull = new Hull(s, new HullWood(t), Hall);
            hull.Strakes(Back, 0f);
            Framed(hull);
            foreach (float side in new[] { 1f, -1f })
                HullBoxes.Side(hull, side, Back, 0f, 0, 2, 4, 5, 7);
            HullBoxes.Keel(hull, Back, 0f);
            HullBoxes.Thwart(hull, -1f);
        }

        /// <summary>The same with an opening on either side of the keel for the smoke, under a hood.</summary>
        public static void Smoke(Shape s, Timber t)
        {
            Hull hull = new Hull(s, new HullWood(t), Hall);
            foreach (float side in new[] { 1f, -1f })
            {
                for (int i = 0; i < SmokeHood.First; i++)
                    hull.Joined(i, side, Back, 0f);
                SmokeHood.Strakes(hull, side, Back, 0f);
            }
            Framed(hull);
            SmokeHood.Lay(hull);
            foreach (float side in new[] { 1f, -1f })
            {
                HullBoxes.Side(hull, side, Back, 0f, 0, 2, 4, 5);
                HullBoxes.Side(hull, side, Back, -1.5f, 5, 7);
                HullBoxes.Side(hull, side, -0.5f, 0f, 5, 7);
            }
            HullBoxes.Keel(hull, Back, 0f);
            HullBoxes.Thwart(hull, -1f);
            // The plate that keeps the rain off over the smoke's opening, as high as the hood's ridge.
            s.Collider(Frame.At(new Vector3(0f, SmokeHood.Plate, 0f)), new Vector3(SmokeHood.Reach * 2f, 0.1f, SmokeHood.Long * 2f));
        }

        private static void Framed(Hull hull)
        {
            HullFrame frame = new HullFrame(hull);
            frame.Keel(Back, 0f);
            frame.Gunwale(Back, 0f);
            frame.Stringer(Inner, Back, 0f);
            frame.Rib(-1.5f);
            frame.Rib(-0.5f);
            frame.Thwart(-1f);
            Snaps(hull, Back, 0f);
        }

        /// <summary>The first two metres past the gable, drawing in, with the deck that closes them from below.</summary>
        public static void Narrowing(Shape s, Timber t)
        {
            Hull hull = new Hull(s, new HullWood(t), Bow);
            hull.Strakes(0f, HullForm.Joint);
            HullFrame frame = new HullFrame(hull);
            frame.Keel(0f, HullForm.Joint);
            frame.Gunwale(0f, HullForm.Joint);
            frame.Stringer(Inner, 0f, HullForm.Joint);
            frame.Rib(0.5f);
            frame.Rib(1.5f);
            BowDeck.Beam(hull);
            BowDeck.Boards(hull, 0.16f, HullForm.Joint);
            Snaps(hull, 0f, HullForm.Joint);
            foreach (float side in new[] { 1f, -1f })
            {
                HullBoxes.Side(hull, side, 0f, 1f, 0, 2, 4, 5, 7);
                HullBoxes.Side(hull, side, 1f, HullForm.Joint, 0, 2, 4, 5, 7);
            }
            HullBoxes.Keel(hull, 0f, HullForm.Joint);
            HullBoxes.Deck(hull, 0f, 1f);
            HullBoxes.Deck(hull, 1f, HullForm.Joint);
            // The deck's beam at the gable, where the hall's end meets the bow: it stops the rain, so not leaky.
            s.Collider(Frame.At(new Vector3(0f, 0.105f, -hull.Start)), new Vector3(5.8f, 0.21f, 0.34f));
        }

        /// <summary>The end of the ship: the strakes run into the stem, which rises to a neck for a head.</summary>
        public static void StemEnd(Shape s, Timber t)
        {
            Hull hull = new Hull(s, new HullWood(t), End);
            hull.Strakes(HullForm.Joint, float.MaxValue);
            HullFrame frame = new HullFrame(hull);
            frame.Keel(HullForm.Joint, HullForm.End(HullForm.Strakes) + 0.05f);
            frame.Gunwale(HullForm.Joint, HullForm.End(0));
            frame.Stringer(Inner, HullForm.Joint, HullForm.End(Inner) - 0.55f);
            frame.Rib(2.5f);
            frame.Stem();
            BowDeck.Boards(hull, HullForm.Joint, HullForm.End(0));
            Snaps(hull, HullForm.Joint);
            s.Snap("top $hud_snappoint_center", 0f, HullFrame.Neck.y, HullFrame.Neck.z - End);
            foreach (float side in new[] { 1f, -1f })
            {
                HullBoxes.Side(hull, side, HullForm.Joint, 3f, 0, 2, 4, 6, 7);
                HullBoxes.Side(hull, side, 3f, 99f, 0, 2, 4, 6, 7);
            }
            HullBoxes.Keel(hull, HullForm.Joint, HullForm.End(HullForm.Strakes));
            HullBoxes.Deck(hull, HullForm.Joint, 2.8f);
            HullBoxes.Stem(hull);
        }

        // At each end the feet on the walls (or where the bow's gunwales are by then) and the keel.
        private static void Snaps(Hull hull, params float[] ends)
        {
            foreach (float past in ends)
            {
                Vector3 foot = past <= 0f ? new Vector3(HullForm.Wall, 0f, past) : HullForm.At(0, past), keel = HullForm.At(HullForm.Strakes, past);
                foreach (float side in new[] { 1f, -1f })
                    hull.Shape.Snap("bottom", foot.x * side, foot.y, foot.z - hull.Start);
                hull.Shape.Snap("top", 0f, keel.y, keel.z - hull.Start);
            }
        }
    }
}
