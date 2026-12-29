using System;
using System.Linq;
using EliteBuildingPieces.Sets.Furnishing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// Lays the stall's goods out on its counter: what lies in a slot of the chest stands at the place of the same number, as a
    /// model without any life of its own (<see cref="ShelfModel"/>). Redrawn shortly after the goods change, here or in what
    /// arrived from their owner, and only where something differs. A dedicated server never draws.
    /// </summary>
    public sealed class StallView : MonoBehaviour
    {
        private const string Cleared = "EBP_StallCleared";
        private const int Places = StallShape.Across * StallShape.Rows;
        private const float Pause = 0.15f;

        private readonly GameObject[] models = new GameObject[Places];
        private readonly (int Item, int Quality, int Copies)[] shown = new (int, int, int)[Places];
        private Transform[] places;
        private MarketStall stall;
        private ZNetView view;

        private void Start()
        {
            view = GetComponent<ZNetView>();
            stall = GetComponent<MarketStall>();
            if (!stall.Valid || stall.Goods == null)
                return;
            view.Register(Cleared, RPC_Cleared);
            WearNTear wear = GetComponent<WearNTear>();
            wear.m_onDestroyed = (Action)Delegate.Combine(wear.m_onDestroyed, new Action(TellCleared));
            if (ZNet.instance.IsDedicated())
                return;
            places = Enumerable.Range(0, Places).Select(i => transform.Find(StallShape.PlaceName + i)).ToArray();
            stall.Changed += Changed;
            Changed();
        }

        private void OnDestroy()
        {
            if (stall != null)
                stall.Changed -= Changed;
        }

        private void Changed()
        {
            if (!IsInvoking(nameof(Draw)))
                Invoke(nameof(Draw), Pause);
        }

        private void Draw()
        {
            for (int i = 0; i < Places; i++)
                Show(i, stall.Goods.GetItemAt(i % StallShape.Across, i / StallShape.Across));
        }

        private void Show(int i, ItemDrop.ItemData stack)
        {
            if (stack != null && stack.m_dropPrefab == null)
                stack = null;
            (int, int, int) wanted = stack == null ? (0, 0, 0)
                : (stack.m_dropPrefab.name.GetStableHashCode(), stack.m_quality, stack.m_stack >= 10 ? 3 : stack.m_stack > 1 ? 2 : 1);
            if (places[i] == null || shown[i] == wanted)
                return;
            shown[i] = wanted;
            Clear(i);
            if (stack != null)
                models[i] = ShelfModel.Set(stack.m_dropPrefab, places[i], i, stack.m_quality, wanted.Item3);
        }

        private void Clear(int i)
        {
            if (models[i] == null)
                return;
            models[i].SetActive(false);
            Destroy(models[i]);
            models[i] = null;
        }

        private void TellCleared()
        {
            if (view.IsValid() && view.IsOwner())
                view.InvokeRPC(ZNetView.Everybody, Cleared);
        }

        // Before the counter flies apart: what is no longer drawn makes no fragments beside the goods that really drop.
        private void RPC_Cleared(long sender)
        {
            CancelInvoke(nameof(Draw));
            for (int i = 0; i < Places; i++)
                Clear(i);
        }
    }
}
