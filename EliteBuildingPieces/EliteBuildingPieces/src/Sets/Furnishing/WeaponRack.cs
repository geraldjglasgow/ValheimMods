using System;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// The weapon rack at work: six places, each holding one weapon (<see cref="RackStore"/>). Hanging and taking are
    /// done by the player's own game once it owns the rack's ZDO, in one step: the weapon leaves the inventory as it
    /// enters the ZDO, and the other way round, so it is never in both or neither. A rack nobody
    /// owns gets its owner from the server within two seconds: claiming it here could give two players the same weapon.
    /// Until the ownership comes nothing has happened, and a wish that waits too long is dropped. Every client draws the
    /// places from the ZDO when it changes, so late comers see the same; a dedicated server draws nothing. Broken or taken
    /// down, its owner drops the weapons.
    /// </summary>
    public sealed class WeaponRack : MonoBehaviour
    {
        private const string AskOwner = "EBP_RackAskOwner", Emptied = "EBP_RackEmptied";
        private const float Patience = 4f, AskEvery = 0.5f, Settle = 0.15f, Step = 0.05f;

        /// <summary>The item stand's sound and dust for a weapon put up or taken.</summary>
        public static EffectList Effects { get; set; } = new EffectList();

        private ZNetView view;
        private RackSlot[] places;
        private uint drawn = uint.MaxValue;

        // What the local player asked for: a place, and the item to hang there (null: take what hangs there).
        private int wishSlot = -1;
        private ItemDrop.ItemData wishItem;
        private float wishEnds, asked, owned;

        public string Name { get; private set; } = "";
        public ZDO Data => view != null && view.IsValid() ? view.GetZDO() : null;

        private void Awake()
        {
            Name = GetComponent<Piece>().m_name;
            view = GetComponent<ZNetView>();
            places = GetComponentsInChildren<RackSlot>(true);
            // A ghost being placed has no ZDO.
            if (view == null || view.GetZDO() == null)
                return;
            view.Register(AskOwner, RPC_AskOwner);
            view.Register(Emptied, RPC_Emptied);
            WearNTear wear = GetComponent<WearNTear>();
            wear.m_onDestroyed = (Action)Delegate.Combine(wear.m_onDestroyed, new Action(DropAll));
            if (!ZNet.instance.IsDedicated())
                InvokeRepeating(nameof(Draw), 0.05f, 0.5f);
        }

        // ---- The local player's wish ----

        /// <summary>Hangs the player's item in the place, or with none takes down what hangs there.</summary>
        public void Wish(int slot, ItemDrop.ItemData item)
        {
            (wishSlot, wishItem, wishEnds, asked, owned) = (slot, item, Time.time + Patience, float.MinValue, view.IsOwner() ? float.MinValue : float.MaxValue);
            CancelInvoke(nameof(Try));
            InvokeRepeating(nameof(Try), 0f, Step);
        }

        private void Try()
        {
            Player player = Player.m_localPlayer;
            if (Data == null || player == null || player.IsDead() || Time.time > wishEnds)
            {
                Forget();
                return;
            }
            if (!Mine())
                return;
            (int slot, ItemDrop.ItemData item) = (wishSlot, wishItem);
            Forget();
            if (item != null)
                Hang(player, slot, item);
            else
                Take(player, slot);
            Draw();
        }

        // Whether the rack is ours to change. One just handed to us waits a moment: a change its last owner made while the
        // server was giving it away may still be coming, and takes the rack back with it.
        private bool Mine()
        {
            if (view.IsOwner())
            {
                owned = Mathf.Min(owned, Time.time);
                return Time.time >= owned + Settle;
            }
            owned = float.MaxValue;
            if (Time.time >= asked + AskEvery)
            {
                asked = Time.time;
                view.InvokeRPC(AskOwner);
            }
            return false;
        }

        private void Forget()
        {
            CancelInvoke(nameof(Try));
            (wishSlot, wishItem) = (-1, null);
        }

        private void RPC_AskOwner(long sender)
        {
            if (!view.IsOwner())
                return;
            ZDOMan.instance.ForceSendZDO(sender, Data.m_uid);
            Data.SetOwner(sender);
        }

        // ---- Hanging and taking: the owner only ----

        private void Hang(Player player, int slot, ItemDrop.ItemData item)
        {
            Inventory inventory = player.GetInventory();
            if (RackStore.Item(Data, slot) != 0 || !inventory.ContainsItem(item) || !RackStore.Hangs(item))
                return;
            player.UnequipItem(item);
            RackStore.Put(Data, slot, item);
            if (!inventory.RemoveOneItem(item))
            {
                RackStore.Clear(Data, slot);
                return;
            }
            Game.instance.IncrementPlayerStat(PlayerStatType.ItemStandUses);
            Effects.Create(places[slot].transform.position, Quaternion.identity);
        }

        private void Take(Player player, int slot)
        {
            ItemDrop.ItemData item = RackStore.Read(Data, slot);
            if (item == null)
                return;
            if (!player.GetInventory().CanAddItem(item) || !Give(player.GetInventory(), slot, item))
            {
                player.Message(MessageHud.MessageType.Center, "$msg_noroom");
                return;
            }
            player.ShowPickupMessage(item, 1);
            Effects.Create(places[slot].transform.position, Quaternion.identity);
        }

        // Off the rack, then into the inventory; whatever stops it going in (another mod's error too) puts it back up.
        private bool Give(Inventory inventory, int slot, ItemDrop.ItemData item)
        {
            RackStore.Clear(Data, slot);
            bool added = false;
            try
            {
                added = inventory.AddItem(item);
            }
            finally
            {
                if (!added && !inventory.ContainsItem(item))
                    RackStore.Put(Data, slot, item);
            }
            return added;
        }

        // ---- The end of the rack ----

        // Called by the game on the owner just before the rack goes, whether broken or taken down.
        private void DropAll()
        {
            if (Data == null || !view.IsOwner())
                return;
            for (int i = 0; i < places.Length; i++)
            {
                ItemDrop.ItemData item = RackStore.Read(Data, i);
                if (item == null)
                    continue;
                RackStore.Clear(Data, i);
                Transform place = places[i].transform;
                ItemDrop.DropItem(item, 1, place.position + Vector3.up * 0.4f - place.forward * 0.2f, place.rotation);
            }
            view.InvokeRPC(ZNetView.Everybody, Emptied);
        }

        // Before the rack flies apart: what is no longer drawn makes no fragments, so no weapon seems to be there twice.
        private void RPC_Emptied(long sender)
        {
            CancelInvoke(nameof(Draw));
            foreach (RackSlot place in places)
                place.Show(0, 0, 1);
        }

        private void Draw()
        {
            if (Data == null || Data.DataRevision == drawn || ZNet.instance.IsDedicated())
                return;
            drawn = Data.DataRevision;
            for (int i = 0; i < places.Length; i++)
                places[i].Show(RackStore.Item(Data, i), RackStore.Variant(Data, i), RackStore.Quality(Data, i));
        }
    }
}
