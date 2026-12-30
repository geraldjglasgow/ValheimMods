using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.ShipRoofs
{
    /// <summary>
    /// The collider boxes of the upturned ship: a few boxes that follow the curved planking closely, instead of
    /// one for every board. Each is made in the piece's own frame (<see cref="Hull.Place"/>), from the hull's
    /// lines (<see cref="HullForm"/>), so the pieces meet without a gap and the boxes meet each other. A box
    /// that is leaky lets the weather and the smoke through, as the game's beams do.
    /// </summary>
    public static class HullBoxes
    {
        // The keel's depth and how far its middle stands over the keel's line, as HullFrame makes the keel itself.
        private const float KeelDeep = 0.34f, KeelOver = 0.06f;

        // A Side box shorter than this is left out, where the lines have ended into the stem.
        private const float Short = 0.1f;

        /// <summary>
        /// One box between each two neighbouring lines of the list, over that stretch: its four corners on the
        /// planking's skin, its thickness across the planking, its length and width the full extent of the corners.
        /// </summary>
        public static void Side(Hull hull, float side, float from, float to, params int[] lines)
        {
            for (int i = 0; i + 1 < lines.Length; i++)
            {
                int a = lines[i], b = lines[i + 1];
                if (from > HullForm.End(a) || from > HullForm.End(b))
                    continue;
                Vector3[] corners = Corners(hull, side, a, b, from, to);
                Vector3 x = ((corners[1] - corners[0]) + (corners[3] - corners[2])).normalized;
                Vector3 up = ((corners[2] - corners[0]) + (corners[3] - corners[1])).normalized;
                Vector3 z = Vector3.Cross(x, up);
                if (Vector3.Dot(z, new Vector3(side, 1f, 0f)) < 0f)
                    z = -z;
                Vector3 y = Vector3.Cross(z, x);
                Vector3 middle, size;
                Extent(corners, x, y, z, out middle, out size);
                if (size.x < Short)
                    continue;
                middle += z * (Vector3.Dot(Crown(hull, side, a, b, from, to) - middle, z) * 0.5f);
                hull.Shape.Collider(new Frame(middle, x, y, z), size);
            }
        }

        /// <summary>One box round the keel over that stretch: the keel's own width and depth, its middle over the
        /// keel's line, tilted with the keel's rise toward the stem.</summary>
        public static void Keel(Hull hull, float from, float to)
        {
            float past = (from + to) * 0.5f;
            Vector3 at = HullForm.At(HullForm.Strakes, past);
            Vector3 way = HullForm.Along(HullForm.Strakes, past);
            Vector3 x = Vector3.Cross(new Vector3(0f, 1f, 0f), way).normalized;
            Vector3 middle = hull.Place(new Vector3(0f, at.y + KeelOver, at.z), 1f);
            float length = Vector3.Distance(hull.Place(HullForm.At(HullForm.Strakes, from), 1f),
                hull.Place(HullForm.At(HullForm.Strakes, to), 1f));
            hull.Shape.Collider(new Frame(middle, x, Vector3.Cross(way, x), way), new Vector3(HullFrame.KeelWide, KeelDeep, length));
        }

        /// <summary>The thwart that ties the two gunwales: leaky, under the planking, no roof of its own.</summary>
        public static void Thwart(Hull hull, float past)
        {
            Vector3 middle = hull.Place(new Vector3(0f, HullFrame.Free + 0.1f, past), 1f);
            hull.Shape.Collider(Frame.At(middle), new Vector3(HullForm.Wall * 2f, 0.2f, 0.3f), true);
        }

        /// <summary>One box under the bow's deck over that stretch: as wide as the deck at its middle, its middle
        /// over the gunwale's line, tilted along z with the deck's rise.</summary>
        public static void Deck(Hull hull, float from, float to)
        {
            float past = (from + to) * 0.5f;
            Vector3 at = HullForm.At(0, past);
            Vector3 start = HullForm.At(0, from), end = HullForm.At(0, to);
            Vector3 way = new Vector3(0f, end.y - start.y, end.z - start.z).normalized;
            Vector3 x = new Vector3(1f, 0f, 0f);
            Vector3 middle = hull.Place(new Vector3(0f, at.y + 0.05f, at.z), 1f);
            float length = Vector3.Distance(hull.Place(start, 1f), hull.Place(end, 1f));
            hull.Shape.Collider(new Frame(middle, x, Vector3.Cross(way, x), way), new Vector3(2f * (at.x - 0.2f), 0.08f, length));
        }

        /// <summary>Two leaky boxes round the stem: from the gunwale's end to the keel's end, and from there to
        /// the neck the head stands on.</summary>
        public static void Stem(Hull hull)
        {
            Vector3 foot = OnCentre(HullForm.At(0, 99f)), knee = OnCentre(HullForm.At(HullForm.Strakes, 99f)), neck = OnCentre(HullFrame.Neck);
            StemBox(hull, foot, knee);
            StemBox(hull, knee, neck);
        }

        // The four corners of one Side box: each line's skin at both ends of the stretch, clamped to the stem.
        private static Vector3[] Corners(Hull hull, float side, int a, int b, float from, float to) => new[]
        {
            hull.Place(HullForm.Skin(a, from), side),
            hull.Place(HullForm.Skin(a, Mathf.Min(to, HullForm.End(a))), side),
            hull.Place(HullForm.Skin(b, from), side),
            hull.Place(HullForm.Skin(b, Mathf.Min(to, HullForm.End(b))), side),
        };

        // The planking in the middle between the corners: it bulges past the flat box they make, which goes half the way with it.
        private static Vector3 Crown(Hull hull, float side, int a, int b, float from, float to)
        {
            float low = (from + Mathf.Min(to, HullForm.End(a))) * 0.5f, high = (from + Mathf.Min(to, HullForm.End(b))) * 0.5f;
            int middle = (a + b) / 2;
            Vector3 at = middle > a ? HullForm.Skin(middle, (low + high) * 0.5f) : (HullForm.Skin(a, low) + HullForm.Skin(b, high)) * 0.5f;
            return hull.Place(at, side);
        }

        // The corners' full extent along x and y, the middle at the extent's middle in x and y and the mean in z.
        private static void Extent(Vector3[] corners, Vector3 x, Vector3 y, Vector3 z, out Vector3 middle, out Vector3 size)
        {
            float minX = float.MaxValue, minY = minX, sumZ = 0f;
            float maxX = -minX, maxY = -minY;
            foreach (Vector3 c in corners)
            {
                float px = Vector3.Dot(c, x), py = Vector3.Dot(c, y), pz = Vector3.Dot(c, z);
                minX = Mathf.Min(minX, px); maxX = Mathf.Max(maxX, px);
                minY = Mathf.Min(minY, py); maxY = Mathf.Max(maxY, py);
                sumZ += pz;
            }
            middle = x * ((minX + maxX) * 0.5f) + y * ((minY + maxY) * 0.5f) + z * (sumZ / corners.Length);
            size = new Vector3(maxX - minX, maxY - minY, HullForm.Thick * 2f);
        }

        // A point on the ship's middle plane, x put to 0: the stem's timber stands on the middle.
        private static Vector3 OnCentre(Vector3 at) => new Vector3(0f, at.y, at.z);

        // One leaky box along the stem from one end to the other, the stem's width across and depth along its run.
        private static void StemBox(Hull hull, Vector3 from, Vector3 to)
        {
            Vector3 way = (to - from).normalized;
            Vector3 x = Vector3.Cross(way, new Vector3(0f, 1f, 0f)).normalized;
            Vector3 middle = hull.Place((from + to) * 0.5f, 1f);
            hull.Shape.Collider(new Frame(middle, x, Vector3.Cross(way, x), way),
                new Vector3(0.28f, 0.36f, Vector3.Distance(from, to)), true);
        }
    }
}