using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What a dropped item lands on aboard a launched ship (the user, 2026-10-26: "I just dropped an item ... it went
    /// straight through the ship all the way to the sea floor"). The ship's boxes are on the vehicle layer, like the game's
    /// own ships', and the game's layer table never lets the item layer meet the vehicle layer, so items fell through every
    /// deck. Each of the ship's own boxes therefore asks for the item layer as well (<see cref="Meet"/>, Unity's
    /// <c>Collider.includeLayers</c>). Unity's rule for two colliders: when both decide alike that stands; when only one of
    /// them overrides its layers, its decision stands; when both do, the higher <c>layerOverridePriority</c>'s; at equal
    /// priority they do not meet. Nothing in the game overrides its layers, so a box meets an item (only the box overrides)
    /// and its answer for every other layer is the table's own: it still never meets the water's surface (the ships sat on top
    /// of the sea when copies of the boxes were put on the item layer itself, 2026-10-26). A hole shot through a box lets items
    /// through as it does shots. The railings' boxes do not ask: an item passes them, as it did.
    /// Until 2026-12-25 every box had a copy on the UI layer (items and terrain only) instead, and the physics engine's work
    /// on a ship's body grows with the square of its boxes. Copies are still made where this game does not keep the rule
    /// (tried once a session with bodies of its own, <see cref="KwShipItemCheck"/>) or this player asks for them
    /// (<see cref="KwSettings.SeparateItemFloors"/>), now only of the boxes an item can lie on. On every peer (an item's
    /// physics run on its owner).
    /// </summary>
    public static class KwShipItemFloors
    {
        public const string Name = "item_floors";

        // A box counts as something to lie on when its broad face leans less than about 70 degrees from level.
        private const float Level = 0.35f;
        private static int item;
        private static bool refused;

        /// <summary>The item layer as a mask.</summary>
        public static int Items => item != 0 ? item : item = LayerMask.GetMask("item");

        // Copies in place of the boxes' own asking: this player's choice, or this game does not keep the rule.
        private static bool Copies => refused || KwSettings.SeparateItemFloors;

        /// <summary>One of the ship's boxes made to meet dropped items itself (none of them where copies stand in).</summary>
        public static void Meet(BoxCollider box) => box.includeLayers = Copies ? 0 : Items;

        /// <summary>The ship's boxes just made: copies for items where they are needed; the first ship of a session tries the rule.</summary>
        public static void Add(Transform colliders)
        {
            Remove(colliders.parent);
            if (Copies)
                Copy(colliders);
            else
                KwShipItemCheck.Once();
        }

        /// <summary>The rule tried and not kept by this game: every ship here and to come has copies instead.</summary>
        public static void Refuse(string why)
        {
            refused = true;
            Log.Warn($"Broadside: dropped items need floors of their own on launched ships here ({why}); made for each ship");
            Refit();
        }

        /// <summary>Every launched ship here fitted again as things are now (the setting changed, or the rule was refused).</summary>
        public static void Refit()
        {
            foreach (KwShipRiders ship in KwShipRiders.Loaded)
            {
                Transform? colliders = ship != null ? ship.transform.Find(KwShipPrefab.Colliders) : null;
                if (colliders == null)
                    continue;
                foreach (Transform child in colliders)
                {
                    if (child.TryGetComponent(out BoxCollider box))
                        Meet(box);
                }
                KwBodyMass kept = KwBodyMass.Of(ship!.GetComponent<Rigidbody>());
                Add(colliders);
                kept.Put(ship.GetComponent<Rigidbody>());
            }
        }

        private static void Remove(Transform ship)
        {
            Transform? old = ship.Find(Name);
            if (old == null)
                return;
            old.name = Name + "_gone";
            old.gameObject.SetActive(false);
            Object.Destroy(old.gameObject);
        }

        // A copy on the UI layer, which meets items, pieces and terrain only, of each box an item can lie on; made switched
        // off and switched on once: each box added live to the ship's body cost about three times as much (2026-10-27).
        private static void Copy(Transform colliders)
        {
            int layer = LayerMask.NameToLayer("UI");
            GameObject holder = new GameObject(Name) { layer = layer };
            holder.SetActive(false);
            holder.transform.SetParent(colliders.parent, false);
            holder.transform.SetLocalPositionAndRotation(colliders.localPosition, colliders.localRotation);
            foreach (Transform child in colliders)
            {
                if (child.TryGetComponent(out BoxCollider box) && LiesOn(child.localRotation, box.size))
                    Copy(holder.transform, child, box, layer);
            }
            holder.SetActive(true);
        }

        /// <summary>Whether an item can lie on a box (its turn in the ship's frame, its size): its broad face is not a wall.</summary>
        public static bool LiesOn(Quaternion turn, Vector3 size)
        {
            Vector3 thin = size.x <= size.y && size.x <= size.z ? Vector3.right : size.y <= size.z ? Vector3.up : Vector3.forward;
            return Mathf.Abs((turn * thin).y) > Level;
        }

        // One box's copy, placed and sized as it is.
        private static void Copy(Transform holder, Transform from, BoxCollider box, int layer)
        {
            GameObject copy = new GameObject(from.name) { layer = layer };
            copy.transform.SetParent(holder, false);
            copy.transform.SetLocalPositionAndRotation(from.localPosition, from.localRotation);
            copy.transform.localScale = from.localScale;
            BoxCollider made = copy.AddComponent<BoxCollider>();
            (made.center, made.size) = (box.center, box.size);
        }
    }
}
