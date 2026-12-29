using System.Collections.Generic;
using PatchGuard;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// A raised bed in the world: four places for a crop (<see cref="RaisedBedShape.Slots"/>). It keeps nothing itself: what grows in
    /// it is an ordinary plant of the game's standing at one of its places, with a mark in its own ZDO (<see cref="BedCrop"/>). When
    /// the bed is taken down or broken its owner takes the plants with it; a ripe one gives its crop first.
    /// </summary>
    public sealed class RaisedBed : MonoBehaviour
    {
        // How near a plant is to its place, sideways and up and down, and the room round a place another plant may not be in.
        private const float Beside = 0.15f, Over = 0.4f, Room = 0.22f, High = 1.8f;
        private static readonly List<RaisedBed> loaded = new List<RaisedBed>();
        private static readonly Collider[] found = new Collider[24];
        private static int plants;

        private ZNetView view;

        /// <summary>Whether any bed is loaded on this game.</summary>
        public static bool Any => loaded.Count > 0;

        /// <summary>What the copy of the game's floor gets.</summary>
        public static void Dress(GameObject piece)
        {
            piece.AddComponent<RaisedBed>();
            piece.GetComponent<Piece>().m_clipGround = true;
        }

        private void Awake()
        {
            view = GetComponent<ZNetView>();
            if (view == null || !view.IsValid())
                return;
            loaded.Add(this);
            GetComponent<WearNTear>().m_onDestroyed += Guard.Wrap("Raised bed", Clear);
        }

        private void OnDestroy() => loaded.Remove(this);

        private Vector3 Place(int slot) => transform.TransformPoint(RaisedBedShape.Slots[slot]);

        /// <summary>Whether a plant at this point stands at a place of a bed.</summary>
        public static bool Holds(Vector3 point)
        {
            foreach (RaisedBed bed in loaded)
            {
                for (int i = 0; i < RaisedBedShape.Slots.Length; i++)
                {
                    Vector3 off = bed.Place(i) - point;
                    if (Mathf.Abs(off.y) < Over && off.x * off.x + off.z * off.z < Beside * Beside)
                        return true;
                }
            }
            return false;
        }

        /// <summary>The bed a point is in or right over; null for none.</summary>
        public static RaisedBed Under(Vector3 point)
        {
            foreach (RaisedBed bed in loaded)
            {
                Vector3 p = bed.transform.InverseTransformPoint(point);
                if (Mathf.Abs(p.x) <= 1.02f && Mathf.Abs(p.z) <= 1.02f && p.y > 0.05f && p.y < High)
                    return bed;
            }
            return null;
        }

        /// <summary>The free place nearest to a point; false when all are taken, with the nearest of those.</summary>
        public bool Free(Vector3 point, out Vector3 place)
        {
            float nearest = float.MaxValue, nearestTaken = float.MaxValue;
            Vector3 free = default, taken = default;
            for (int i = 0; i < RaisedBedShape.Slots.Length; i++)
            {
                Vector3 at = Place(i);
                float far = (at - point).sqrMagnitude;
                if (Growing(at) != null)
                    (nearestTaken, taken) = far < nearestTaken ? (far, at) : (nearestTaken, taken);
                else if (far < nearest)
                    (nearest, free) = (far, at);
            }
            bool any = nearest < float.MaxValue;
            place = any ? free : taken;
            return any;
        }

        // The plant or ripe crop at a place.
        private static ZNetView Growing(Vector3 place)
        {
            if (plants == 0)
                plants = LayerMask.GetMask("piece_nonsolid", "piece", "item", "Default", "Default_small", "static_solid");
            int count = Physics.OverlapSphereNonAlloc(place + Vector3.up * 0.2f, Room, found, plants);
            for (int i = 0; i < count; i++)
            {
                ZNetView one = found[i].GetComponentInParent<ZNetView>();
                if (one != null && one.IsValid() && (one.TryGetComponent(out Plant _) || one.TryGetComponent(out Pickable _)))
                    return one;
            }
            return null;
        }

        // On the bed's owner, as it goes.
        private void Clear()
        {
            for (int i = 0; i < RaisedBedShape.Slots.Length; i++)
            {
                ZNetView plant = Growing(Place(i));
                if (plant == null || !BedCrop.Marked(plant))
                    continue;
                plant.ClaimOwnership();
                // The game's own picking, which wants a player at hand.
                if (Player.m_localPlayer != null && plant.TryGetComponent(out Pickable crop) && crop.CanBePicked())
                    plant.InvokeRPC("RPC_Pick", 0);
                if (plant != null && plant.IsValid())
                    plant.Destroy();
            }
        }
    }
}
