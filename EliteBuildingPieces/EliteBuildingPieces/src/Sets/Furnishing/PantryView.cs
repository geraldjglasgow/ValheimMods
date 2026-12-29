using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// Shows what the pantry holds: up to twelve of its stacks as models on its shelves, food and drink first, then the
    /// rest, in the order they lie in the chest. The game's Container does the storing. Its inventory says so whenever
    /// it changes, on the player using it and on every client that loads the change from the ZDO, so that is when the
    /// shelves are redrawn (shortly after, once for a burst of changes, and only the places that differ). A dedicated
    /// server never draws.
    /// </summary>
    public sealed class PantryView : MonoBehaviour
    {
        private const string Emptied = "EBP_PantryEmptied";
        private const float Pause = 0.15f;

        private readonly GameObject[] models = new GameObject[PantryShape.Places];
        private readonly (int Item, int Quality, int Copies)[] shown = new (int, int, int)[PantryShape.Places];
        private Transform[] places;
        private Inventory inventory;
        private ZNetView view;

        // The container makes its inventory in its Awake; a ghost being placed has none.
        private void Start()
        {
            view = GetComponent<ZNetView>();
            inventory = GetComponent<Container>().GetInventory();
            if (inventory == null || view == null || !view.IsValid())
                return;
            view.Register(Emptied, RPC_Emptied);
            WearNTear wear = GetComponent<WearNTear>();
            wear.m_onDestroyed = (Action)Delegate.Combine(wear.m_onDestroyed, new Action(TellEmptied));
            if (ZNet.instance.IsDedicated())
                return;
            places = Enumerable.Range(0, PantryShape.Places).Select(i => transform.Find(PantryShape.PlaceName + i)).ToArray();
            inventory.m_onChanged = (Action)Delegate.Combine(inventory.m_onChanged, new Action(Changed));
            Changed();
        }

        private void OnDestroy()
        {
            if (inventory != null)
                inventory.m_onChanged = (Action)Delegate.Remove(inventory.m_onChanged, new Action(Changed));
        }

        private void Changed()
        {
            if (!IsInvoking(nameof(Draw)))
                Invoke(nameof(Draw), Pause);
        }

        private void Draw()
        {
            List<ItemDrop.ItemData> stacks = inventory.GetAllItems().Where(i => i.m_dropPrefab != null)
                .OrderBy(i => IsFood(i) ? 0 : 1).ThenBy(i => i.m_gridPos.y).ThenBy(i => i.m_gridPos.x).Take(PantryShape.Places).ToList();
            for (int i = 0; i < PantryShape.Places; i++)
                Show(i, i < stacks.Count ? stacks[i] : null);
        }

        private static bool IsFood(ItemDrop.ItemData item) =>
            item.m_shared.m_itemType == ItemDrop.ItemData.ItemType.Consumable || item.m_shared.m_food > 0f || item.m_shared.m_isDrink;

        private void Show(int i, ItemDrop.ItemData stack)
        {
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

        private void TellEmptied()
        {
            if (view.IsValid() && view.IsOwner())
                view.InvokeRPC(ZNetView.Everybody, Emptied);
        }

        // Before the shelves fly apart: what is no longer drawn makes no fragments beside the food that really drops.
        private void RPC_Emptied(long sender)
        {
            CancelInvoke(nameof(Draw));
            for (int i = 0; i < models.Length; i++)
                Clear(i);
        }
    }
}
