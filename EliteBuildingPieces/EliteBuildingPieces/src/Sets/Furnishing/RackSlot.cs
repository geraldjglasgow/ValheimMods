using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// One place on the weapon rack: what a player looks at and uses. The use key takes the weapon that hangs there, or
    /// hangs the one in the player's hands; a hotbar item used on it is hung. It also draws its weapon
    /// (<see cref="WeaponPose"/>). The rack does the rest (<see cref="WeaponRack"/>).
    /// </summary>
    public sealed class RackSlot : MonoBehaviour, Hoverable, Interactable
    {
        private WeaponRack rack;
        private int index;
        private GameObject model;
        private (int Item, int Variant, int Quality) shown = (0, 0, 1);

        private void Awake()
        {
            rack = GetComponentInParent<WeaponRack>();
            index = int.Parse(name.Substring(WeaponRackShape.SlotName.Length));
        }

        private bool Filled => rack.Data != null && RackStore.Item(rack.Data, index) != 0;

        public string GetHoverName() => rack.Name;

        public float GetHoverOffset() => 0f;

        public string GetHoverText()
        {
            if (rack.Data == null)
                return "";
            if (!PrivateArea.CheckAccess(rack.transform.position, 0f, flash: false))
                return Localization.instance.Localize(rack.Name + "\n$piece_noaccess");
            const string key = "\n[<color=yellow><b>$KEY_Use</b></color>] ", hotbar = "\n[<color=yellow><b>$KEY_HotbarUse</b></color>] ";
            string text = Filled
                ? rack.Name + " ( " + ItemName() + " )" + key + "$piece_itemstand_take"
                : rack.Name + key + Lang.Token("ebp_furnishing_weaponrack_hang") + hotbar + "$piece_itemstand_attach";
            return Localization.instance.Localize(text);
        }

        private string ItemName()
        {
            GameObject prefab = ObjectDB.instance.GetItemPrefab(RackStore.Item(rack.Data, index));
            return prefab != null ? prefab.GetComponent<ItemDrop>().m_itemData.m_shared.m_name : "?";
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold || rack.Data == null || user != Player.m_localPlayer)
                return false;
            if (!PrivateArea.CheckAccess(rack.transform.position))
                return true;
            ItemDrop.ItemData held = Filled ? null : InHands(user);
            if (!Filled && held == null)
            {
                user.Message(MessageHud.MessageType.Center, "$piece_itemstand_missingitem");
                return false;
            }
            rack.Wish(index, held);
            return true;
        }

        private static ItemDrop.ItemData InHands(Humanoid user) =>
            RackStore.Hangs(user.RightItem) ? user.RightItem : RackStore.Hangs(user.LeftItem) ? user.LeftItem : null;

        public bool UseItem(Humanoid user, ItemDrop.ItemData item)
        {
            if (rack.Data == null || user != Player.m_localPlayer || Filled)
                return false;
            if (!PrivateArea.CheckAccess(rack.transform.position))
                return true;
            if (RackStore.Hangs(item))
                rack.Wish(index, item);
            else
                user.Message(MessageHud.MessageType.Center, "$piece_itemstand_cantattach");
            return true;
        }

        /// <summary>Draws this item in the place (0: none), if it is not already there.</summary>
        public void Show(int item, int variant, int quality)
        {
            if (shown == (item, variant, quality))
                return;
            shown = (item, variant, quality);
            if (model != null)
            {
                // Out of sight at once: Destroy waits for the end of the frame.
                model.SetActive(false);
                Destroy(model);
            }
            GameObject prefab = item != 0 ? ObjectDB.instance.GetItemPrefab(item) : null;
            model = prefab != null ? WeaponPose.Hang(prefab, transform, index, variant, quality) : null;
        }
    }
}
