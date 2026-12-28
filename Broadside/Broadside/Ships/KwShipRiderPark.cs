using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The pieces waiting for their launched ship (<see cref="KwShipRider"/>): just made or let go, or parked with their ship
    /// not in this game's scene. Whenever a piece comes to wait or a ship comes into the scene (<see cref="Look"/>), at the end
    /// of that same frame each loaded ship takes all of its own that wait, together (<see cref="KwShipRiders.Take"/>): a ship
    /// that loads with two hundred pieces has its body changed once, not two hundred times. Those still waiting have their
    /// upkeep once every <see cref="Again"/> s in one go, a ship's ZDO looked for once for all of its pieces
    /// (<see cref="ShipNear"/>), and the ships are looked through again then too. Switched off with nobody waiting. On every
    /// peer; nothing drawn, sent or saved of its own.
    /// </summary>
    public sealed class KwShipRiderPark : MonoBehaviour
    {
        private const float Again = 1f;
        private static readonly List<KwShipRider> waiting = new List<KwShipRider>(), coming = new List<KwShipRider>();
        private static readonly Dictionary<long, ZDO?> ships = new Dictionary<long, ZDO?>();
        private static KwShipRiderPark? park;
        private static bool look;
        private static int asked = -1;
        private static float next;
        private readonly System.Action board = Board, keep = Keep;

        /// <summary>A piece waits for its ship from now: looked for at the end of this frame.</summary>
        public static void Wait(KwShipRider rider)
        {
            if (!waiting.Contains(rider))
                waiting.Add(rider);
            if (park == null)
            {
                park = new GameObject("Broadside_RiderPark").AddComponent<KwShipRiderPark>();
                DontDestroyOnLoad(park.gameObject);
            }
            Look();
        }

        /// <summary>A piece its ship could not take waits on: tried again with the next look round, a second on.</summary>
        public static void Retry(KwShipRider rider)
        {
            if (!waiting.Contains(rider))
                waiting.Add(rider);
        }

        /// <summary>A piece waits no more (aboard, gone, or an ordinary piece again).</summary>
        public static void Leave(KwShipRider rider) => waiting.Remove(rider);

        /// <summary>The loaded ships looked through for those waiting at the end of this frame (one has come).</summary>
        public static void Look()
        {
            look = true;
            if (park != null)
                park.enabled = true;
        }

        private void LateUpdate()
        {
            long began = KwPerfClock.Begin();
            if (Time.time >= next)
            {
                (next, look) = (Time.time + Again, true);
                KwShipBody.Step("Broadside riders parked", keep);
            }
            if (look)
            {
                look = false;
                KwShipBody.Step("Broadside riders aboard", board);
            }
            enabled = waiting.Count > 0;
            KwPerfClock.End(KwPerfClock.Parked, began);
        }

        // Every loaded ship takes its own of those waiting, all at once.
        private static void Board()
        {
            if (waiting.Count == 0)
                return;
            foreach (KwShipRiders ship in KwShipRiders.Loaded)
            {
                if (ship == null || ship.Zdo == null || ship.Id == 0L)
                    continue;
                coming.Clear();
                foreach (KwShipRider rider in waiting)
                {
                    if (rider != null && rider.Ship == ship.Id)
                        coming.Add(rider);
                }
                if (coming.Count == 0)
                    continue;
                waiting.RemoveAll(r => coming.Contains(r));
                ship.Take(coming);
            }
        }

        // The upkeep of all still waiting (one may leave as it is looked at).
        private static void Keep()
        {
            waiting.RemoveAll(r => r == null);
            for (int i = waiting.Count - 1; i >= 0; i--)
            {
                if (i < waiting.Count)
                    waiting[i].Look();
            }
        }

        /// <summary>The ZDO of the ship of this id near a point, or null (<see cref="KwShipRiderFind"/>), looked for once a frame for a ship.</summary>
        public static ZDO? ShipNear(long id, Vector3 at)
        {
            if (asked != Time.frameCount)
            {
                ships.Clear();
                asked = Time.frameCount;
            }
            if (!ships.TryGetValue(id, out ZDO? zdo))
                ships[id] = zdo = KwShipRiderFind.Near(id, at);
            return zdo;
        }
    }
}
