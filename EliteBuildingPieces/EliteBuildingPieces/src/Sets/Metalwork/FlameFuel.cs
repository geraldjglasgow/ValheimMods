using System;
using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// Lets a fire burn more than one fuel, in the colour of the one put in last. The game's Fireplace knows a single fuel
    /// item and only counts how much is left, so this keeps which kind it is beside that count in the ZDO, set by the
    /// ZDO's owner, and every peer shows its flame from there. The Fireplace does all the rest: its fuel item is simply
    /// the kind that burns, and for the moment a player adds some, the kind they add (<see cref="FuelPatches"/>). So
    /// whatever else feeds a fire by its fuel item (OpenKeep, from a chest) keeps its colour.
    /// </summary>
    public sealed class FlameFuel : MonoBehaviour
    {
        // Save and wire names. The number kept is the fuel's in Fuels plus one; none kept is the fire's usual fuel.
        private const string BurnCall = "ebp_burn";
        private static readonly int kindKey = "ebp_flame".GetStableHashCode();
        private const float Interval = 0.5f;

        /// <summary>The fuels it takes, the usual first: their numbers, and their items.</summary>
        public int[] m_kinds = Array.Empty<int>();
        public ItemDrop[] m_items = Array.Empty<ItemDrop>();

        private ZNetView view;
        private Fireplace fire;
        private Flame shown = Flame.Warm;

        private void Awake()
        {
            view = GetComponent<ZNetView>();
            fire = GetComponent<Fireplace>();
            // Not the ghost in a builder's hands: it has no ZDO.
            if (view == null || view.GetZDO() == null || fire == null || m_items.Length == 0)
            {
                view = null;
                return;
            }
            view.Register<int>(BurnCall, RPC_Burn);
            InvokeRepeating(nameof(Follow), 0f, Interval);
        }

        /// <summary>It is a placed fire that can be asked.</summary>
        public bool Ready => view != null && view.IsValid();

        // The place among this fire's fuels of the one that burns; its usual one when the ZDO names none it takes.
        private int Burning => Mathf.Max(0, Array.IndexOf(m_kinds, view.GetZDO().GetInt(kindKey) - 1));

        private void Follow()
        {
            if (!Ready)
                return;
            Rest();
            Flame flame = Fuels.FlameOf(m_kinds[Burning]);
            if (flame == shown)
                return;
            shown = flame;
            FlameColour.Show(gameObject, view.GetZDO().GetPrefab(), flame);
        }

        /// <summary>The Fireplace's fuel item is the kind that burns, as it is whenever nobody is adding any.</summary>
        public void Rest() => fire.m_fuelItem = m_items[Burning];

        /// <summary>
        /// The Fireplace's fuel item becomes what this player would add with the use key: the kind that burns, or when they
        /// carry none of it the first they do carry.
        /// </summary>
        public void Offer(Humanoid user)
        {
            Rest();
            Inventory bag = user != null ? user.GetInventory() : null;
            if (bag == null || bag.HaveItem(Name(fire.m_fuelItem)))
                return;
            foreach (ItemDrop item in m_items)
            {
                if (!bag.HaveItem(Name(item)))
                    continue;
                fire.m_fuelItem = item;
                return;
            }
        }

        /// <summary>The Fireplace's fuel item becomes this item, when the fire takes it.</summary>
        public void Take(ItemDrop.ItemData given)
        {
            foreach (ItemDrop item in m_items)
            {
                if (Name(item) == given.m_shared.m_name)
                    fire.m_fuelItem = item;
            }
        }

        /// <summary>Some of what the Fireplace's fuel item names was just put in: its owner is told which, after the game's own message.</summary>
        public void Added()
        {
            int at = Array.IndexOf(m_items, fire.m_fuelItem);
            if (at >= 0)
                view.InvokeRPC(BurnCall, m_kinds[at]);
        }

        /// <summary>Every fuel it takes that the player carries, by name.</summary>
        public void Carried(Player player, List<string> names)
        {
            foreach (ItemDrop item in m_items)
            {
                if (player.GetInventory().HaveItem(Name(item)))
                    names.Add(Name(item));
            }
        }

        private void RPC_Burn(long sender, int kind)
        {
            if (!view.IsOwner() || Array.IndexOf(m_kinds, kind) < 0)
                return;
            view.GetZDO().Set(kindKey, kind + 1);
            Follow();
        }

        public static string Name(ItemDrop item) => item.m_itemData.m_shared.m_name;
    }
}