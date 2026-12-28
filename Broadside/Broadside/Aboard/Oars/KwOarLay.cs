using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// How a rowing bench's oar lies on its ship, in the ship's frame, felt out from the ship's own side
    /// (<see cref="KwHullProbe"/>) the same on every peer, so nothing is saved: which side it rows on, the rowlock on top of
    /// the side a little aft of the bench, the bench's height (the taller the side, the higher it is built, so the loom
    /// comes to the rower's chest), how long the oar is outboard and how steeply it goes down to the water.
    /// </summary>
    public readonly struct KwOarLay
    {
        /// <summary>From the side in to the bench's middle; from the bench aft to the rowlock; between two benches at least, along the ship and across it.</summary>
        public const float Inboard = 0.95f, Aft = 0.42f, Apart = 0.95f, Wide = 0.8f;

        // The rowlock over the side's top; the loom over the seat; the lowest and highest seat; how deep the blade goes; how
        // far out the side may be from the aim; the tallest side over the deck and the highest rowlock over the water.
        private const float Lock = 0.08f, Chest = 0.58f, LeastSeat = 0.4f, MostSeat = 1.05f, Blade = 0.25f, Reach = 2.6f, MostSide = 1.35f, MostHeight = 2.6f;

        private KwOarLay(float side, Vector3 rowlock, float seat, float length, float dip) =>
            (Side, Rowlock, Seat, Length, Dip) = (side, rowlock, seat, length, dip);

        /// <summary>1 to starboard (the ship's +x), -1 to port.</summary>
        public float Side { get; }

        /// <summary>The rowlock, in the ship's frame.</summary>
        public Vector3 Rowlock { get; }

        /// <summary>The seat's top over the bench's foot.</summary>
        public float Seat { get; }

        /// <summary>The oar's length outboard, and the degrees it slopes down with its blade in the water.</summary>
        public float Length { get; }
        public float Dip { get; }

        /// <summary>The side a place on the deck rows on: the nearer.</summary>
        public static float SideOf(Vector3 at) => at.x < 0f ? -1f : 1f;

        /// <summary>Where a bench aimed at a place on the deck stands, and why it may not.</summary>
        public static KwAboardSpot Spot(KwShipRiders ship, Vector3 aimed)
        {
            float side = SideOf(aimed);
            if (!(KwHullProbe.Rail(ship, aimed, side, Reach) is Vector3 rail))
                return new KwAboardSpot(aimed, Quaternion.identity, "Aim at the deck near the ship's side");
            float x = side * Mathf.Max(0.3f, Mathf.Abs(rail.x) - Inboard);
            float deck = KwHullProbe.Hit(ship, new Vector3(x, aimed.y + 1f, aimed.z), Vector3.down, 1.4f)?.y ?? float.NaN;
            Vector3 at = new Vector3(x, float.IsNaN(deck) ? aimed.y : deck, aimed.z);
            if (float.IsNaN(deck) || Mathf.Abs(deck - aimed.y) > 0.35f)
                return new KwAboardSpot(at, Quaternion.identity, "There is no level deck for a rowing bench here");
            return new KwAboardSpot(at, Quaternion.identity, Crowded(ship, at) ? "Too near another rowing bench" : Find(ship, at, out _));
        }

        // Another bench standing in this one's room, or its oar in this one's way on the same side (a narrow boat's benches go one behind the other).
        private static bool Crowded(KwShipRiders ship, Vector3 at)
        {
            foreach (KwShipRider rider in ship.Riders)
            {
                if (rider == null || rider.GetComponent<KwOar>() == null || Mathf.Abs(rider.Local.z - at.z) >= Apart || Mathf.Abs(rider.Local.y - at.y) >= 1.5f)
                    continue;
                if (SideOf(rider.Local) == SideOf(at) || Mathf.Abs(rider.Local.x - at.x) < Wide)
                    return true;
            }
            return false;
        }

        /// <summary>The oar of a bench standing there; why there can be none, or null.</summary>
        public static string? Find(KwShipRiders ship, Vector3 at, out KwOarLay lay)
        {
            lay = default;
            float side = SideOf(at), water = ship.TryGetComponent(out KwShipHydro hydro) ? hydro.Waterline : 0f;
            if (!(KwHullProbe.Rail(ship, new Vector3(at.x, at.y, at.z - Aft), side, Reach) is Vector3 rail))
                return "The ship's side is too far off for an oar";
            float up = rail.y + Lock - at.y, over = rail.y + Lock - water;
            if (up > MostSide)
                return "The ship's side is too tall here to row over";
            if (over > MostHeight || over < 0.1f)
                return "The ship's side is too high over the water to row here";
            float length = Mathf.Clamp(2.4f * (over + Blade) + 1.2f, 3f, 5.4f), slope = (over + Blade) / length;
            float loom = up + Mathf.Abs(rail.x - at.x) * slope;
            lay = new KwOarLay(side, new Vector3(rail.x - side * 0.03f, rail.y + Lock, at.z - Aft), Mathf.Clamp(loom - Chest, LeastSeat, MostSeat), length, Mathf.Asin(slope) * Mathf.Rad2Deg);
            return null;
        }

        /// <summary>The way the oar points outboard, in the ship's frame: swung toward the bow and lifted by so many degrees.</summary>
        public Vector3 Way(float sweep, float lift)
        {
            float a = (Dip - lift) * Mathf.Deg2Rad, s = sweep * Mathf.Deg2Rad;
            return new Vector3(Side * Mathf.Cos(a) * Mathf.Cos(s), -Mathf.Sin(a), Mathf.Cos(a) * Mathf.Sin(s));
        }
    }
}
