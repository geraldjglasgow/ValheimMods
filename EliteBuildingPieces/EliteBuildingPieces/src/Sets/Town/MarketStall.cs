using System;
using System.Collections;
using System.Collections.Generic;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// The market stall: the goods lie in the game's own personal chest, the prices (<see cref="StallBook"/>) and the takings
    /// (<see cref="StallCoins"/>) in the ZDO beside them. Every change is made by the ZDO's owner: a player who buys, prices or
    /// collects first asks to become it, as the game's chests do when they are opened, and then changes the stall and
    /// their own bag in one step. So two buyers never get the same goods, nothing is ever on its way between two players,
    /// and whoever drops out before owning the stall has neither paid nor bought. The deals are in <see cref="StallDeals"/>.
    /// </summary>
    public sealed class MarketStall : MonoBehaviour, IPlaced
    {
        private const string Ask = "EBP_StallAsk", Taken = "EBP_StallTaken", KeeperKey = "ebp_stall_keeper";
        private const int Tries = 4;
        private const float Wait = 1f;

        private ZNetView view;
        private Piece piece;
        private bool dealing, refused;

        public Container Chest { get; private set; }
        public Inventory Goods => Chest.GetInventory();
        public ZDO Zdo => view.GetZDO();
        public bool Valid => view != null && view.IsValid();
        public bool Owned => Valid && view.IsOwner();
        public StallTrader Trader { get; private set; }

        /// <summary>The local player built it.</summary>
        public bool Mine => piece.IsCreator();
        public long Creator => piece.GetCreator();

        /// <summary>What the piece is called, and who keeps it (empty when nobody wrote it down).</summary>
        public string Title => piece.m_name;
        public string Keeper => Zdo.GetString(KeeperKey);

        /// <summary>Its goods, prices or takings changed, here or in what arrived from their owner.</summary>
        public event Action Changed;

        /// <summary>Makes the copy of a personal chest a stall.</summary>
        public static void Fit(GameObject stall)
        {
            Container chest = stall.GetComponent<Container>();
            chest.m_name = stall.GetComponent<Piece>().m_name;
            (chest.m_width, chest.m_height) = (StallShape.Across, StallShape.Rows);
            (chest.m_privacy, chest.m_open, chest.m_closed) = (Container.PrivacySetting.Private, null, null);
            GameObject trader = new GameObject("trader");
            trader.transform.SetParent(stall.transform, false);
            trader.AddComponent<StallTrader>();
            stall.AddComponent<MarketStall>();
            stall.AddComponent<StallView>();
            // On the hit boxes themselves: a box's own answer goes before the chest's on the piece.
            foreach (BoxCollider box in stall.GetComponentsInChildren<BoxCollider>(true))
                box.gameObject.AddComponent<StallCounter>();
        }

        private void Awake()
        {
            view = GetComponent<ZNetView>();
            piece = GetComponent<Piece>();
            Chest = GetComponent<Container>();
            Trader = GetComponentInChildren<StallTrader>(true);
        }

        // The chest makes its inventory in its Awake; a ghost being placed has none.
        private void Start()
        {
            if (!Valid || Goods == null)
                return;
            view.Register(Ask, RPC_Ask);
            view.Register(Taken, RPC_Taken);
            Goods.m_onChanged = (Action)Delegate.Combine(Goods.m_onChanged, new Action(Tell));
            WearNTear wear = GetComponent<WearNTear>();
            wear.m_onDestroyed = (Action)Delegate.Combine(wear.m_onDestroyed, new Action(SpillTakings));
            Trader.Keep(this);
        }

        private void OnDestroy()
        {
            if (Chest != null && Goods != null)
                Goods.m_onChanged = (Action)Delegate.Remove(Goods.m_onChanged, new Action(Tell));
        }

        /// <summary>Just built on this game: whose stall it is, for others to read.</summary>
        public void OnPlaced()
        {
            if (Owned && Player.m_localPlayer != null)
                Zdo.Set(KeeperKey, Player.m_localPlayer.GetPlayerName());
        }

        private void Tell() => Changed?.Invoke();

        private void SpillTakings()
        {
            if (Owned)
                StallCoins.Spill(this);
        }

        /// <summary>Makes a deal once this game owns the stall, with the goods as they are by then. One at a time.</summary>
        public void Deal(Action<MarketStall> deal)
        {
            if (!dealing && Valid)
                StartCoroutine(Dealing(deal));
        }

        private IEnumerator Dealing(Action<MarketStall> deal)
        {
            (dealing, refused) = (true, false);
            for (int i = 0; i < Tries && Valid && !Owned && !refused; i++)
            {
                // The owner may just have handed it to another buyer: then that one is asked next.
                view.InvokeRPC(Ask);
                for (float t = 0f; t < Wait && Valid && !Owned && !refused; t += Time.unscaledDeltaTime)
                    yield return null;
            }
            dealing = false;
            if (Owned)
            {
                Chest.Load();
                deal(this);
                Tell();
            }
            else if (Player.m_localPlayer != null)
                Player.m_localPlayer.Message(MessageHud.MessageType.Center, Lang.Get("ebp_town_stall_busy"));
        }

        // As the game's chest answers a player who opens it. While its owner has it open to stock it, it stays with them.
        private void RPC_Ask(long sender)
        {
            if (!view.IsOwner())
                return;
            if (Chest.IsInUse())
            {
                view.InvokeRPC(sender, Taken);
                return;
            }
            ZDOMan.instance.ForceSendZDO(sender, Zdo.m_uid);
            Zdo.SetOwner(sender);
        }

        private void RPC_Taken(long sender) => refused = true;

        /// <summary>What the stall offers; for its owner's list also what has no price yet.</summary>
        public List<StallOffer> Offers(bool unpriced) => StallOffer.List(Goods, StallBook.Read(Zdo), unpriced);
    }
}
