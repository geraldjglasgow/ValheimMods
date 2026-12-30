using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.LogHouse;
using UnityEngine;

namespace EliteBuildingPieces.Sets.ShipRoofs
{
    /// <summary>
    /// The way out for the smoke: between the two ribs of a section the two strakes beside the keel are left off on either side, and
    /// over that stands a hood of lapped boards on rafters. A ball of the game's smoke is 0.84 m thick and would not pass under
    /// its eaves, so what stops the rain (the piece's collider) is a level plate as high as the hood's ridge.
    /// </summary>
    public static class SmokeHood
    {
        /// <summary>The first strake with the opening in it, and how far from the section's middle it ends (on the ribs).</summary>
        public const int First = 5;
        public const float Half = 0.5f;

        /// <summary>The hood's reach across the hall and along it, and the height of the plate that keeps the rain off and lets smoke pass.</summary>
        public const float Reach = 1.84f, Long = 0.95f, Plate = 3.82f;

        private const float Thick = 0.07f, Lap = 0.09f;

        // The hood's right side from its eave to its ridge (x, y): the hull's own bend, flatter.
        private static readonly Vector2[] across = { new Vector2(1.78f, 3f), new Vector2(1.24f, 3.27f), new Vector2(0.68f, 3.47f), new Vector2(0.09f, 3.77f) };

        /// <summary>The strakes beside the opening: only their ends, on the ribs.</summary>
        public static void Strakes(Hull hull, float side, float from, float to)
        {
            float middle = (from + to) * 0.5f;
            for (int i = First; i < HullForm.Strakes; i++)
            {
                hull.Strake(i, side, from, middle - Half);
                hull.Strake(i, side, middle + Half, to);
                if (hull.Wood.Fastening == Fastening.Rivets)
                {
                    HullNails.Lay(hull, i, side, from, middle - Half);
                    HullNails.Lay(hull, i, side, middle + Half, to);
                }
            }
        }

        /// <summary>The hood, its middle over the piece's pivot.</summary>
        public static void Lay(Hull hull)
        {
            Shape s = hull.Shape;
            foreach (float side in new[] { 1f, -1f })
            {
                for (int i = 0; i + 1 < across.Length; i++)
                    Board(hull, across[i], across[i + 1], side, Long + (i % 2 == 0 ? 0.02f : -0.02f) + s.Vary(-0.009f, 0.009f));
            }
            Ridge(hull);
            foreach (float z in new[] { Half, -Half })
                Trestle(hull, z);
        }

        // Rafters under the boards from eave to eave, over the keel, on a short post either side.
        private static void Trestle(Hull hull, float z)
        {
            Vector3 along = new Vector3(0f, 0f, 1f);
            foreach (float side in new[] { 1f, -1f })
            {
                List<Station> rafter = new List<Station>();
                for (int i = 0; i < across.Length; i++)
                {
                    Vector2 way = (across[Mathf.Min(i + 1, across.Length - 1)] - across[Mathf.Max(i - 1, 0)]).normalized, out_ = new Vector2(way.y, -way.x);
                    Vector2 at = across[i] - out_ * 0.05f - (i == 0 ? way * -0.08f : Vector2.zero);
                    rafter.Add(new Station(new Vector3(at.x * side, at.y, z), along, new Vector3(out_.x * side, out_.y, 0f), 0.15f, 0.14f));
                }
                BentTimber.Lay(hull.Shape, hull.Wood.Beam, rafter, 0.02f);
                hull.Shape.Box(Frame.At(1.34f * side, 2.86f, z), new Vector3(0.18f, 0.66f, 0.18f), hull.Wood.Beam, 1, 0.02f);
            }
        }
        // One board along the ship, its foot lapping over the head of the one below; so long to either end that no two that lap end in one plane.
        private static void Board(Hull hull, Vector2 low, Vector2 high, float side, float end)
        {
            Vector2 up = (high - low).normalized, out_ = new Vector2(-up.y, up.x) * (up.x > 0f ? 1f : -1f), foot = low + out_ * Thick, head = high + up * Lap;
            Vector2 way = (head - foot).normalized, middle = (foot + head) * 0.5f;
            float wide = Vector2.Distance(foot, head);
            Vector3 y = new Vector3(way.x * side, way.y, 0f), x = new Vector3(0f, 0f, 1f), z = Vector3.Cross(x, y);
            z = z.y < 0f ? z * -1f : z;
            Frame at = new Frame(new Vector3(middle.x * side, middle.y, 0f) + z * (Thick * 0.5f), x, y, z);
            if (hull.Wood.Split)
                SplitLogs.Lay(hull.Shape, new Frame(at.Origin - z * (Thick * 0.5f), x, z * -1f, y), -end, end, wide, 0.12f);
            else
                hull.Shape.Box(at, new Vector3(end * 2f, wide, Thick), hull.Wood.Strake, 0);
        }

        // A small keel of its own, its ends turned up a little.
        private static void Ridge(Hull hull)
        {
            float[] places = { -1.12f, -0.8f, -0.4f, 0.4f, 0.8f, 1.12f };
            List<Station> line = places.Select(z => new Station(new Vector3(0f, 3.81f + 0.14f * Mathf.Pow(Mathf.Abs(z), 3f), z), new Vector3(1f, 0f, 0f), new Vector3(0f, 1f, 0f), 0.24f, 0.26f)).ToList();
            BentTimber.Lay(hull.Shape, hull.Wood.Beam, line, 0.03f);
        }
    }
}
