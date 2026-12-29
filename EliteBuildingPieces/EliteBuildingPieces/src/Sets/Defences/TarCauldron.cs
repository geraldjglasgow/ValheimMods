using EliteBuildingPieces.Sets.Castle;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// The tar cauldron one works: filled with tar a pour at a time, tipped with the use key. The ZDO's owner decides every
    /// pour: it takes one off the store and writes when it was and who tipped it, in one step, so two players at once pour
    /// once. Every peer shows the pour from that (<see cref="TarPour"/>), a late one the rest of it, and the game of the player
    /// who tipped it, and no other, burns who stands below, as that player's own weapon would (<see cref="TarHarm"/>).
    /// </summary>
    public sealed class TarCauldron : MonoBehaviour, Hoverable, Interactable
    {
        /// <summary>How many pours it holds, and what one takes.</summary>
        public const int Most = 5, TarEach = 2;

        private const string TarItem = "Tar", AddRpc = "EBP_TarAdd", TipRpc = "EBP_TarTip";
        private static readonly int poursKey = "ebp_tar_pours".GetStableHashCode(), whenKey = "ebp_tar_when".GetStableHashCode(), whoKey = "ebp_tar_who".GetStableHashCode();

        private ZNetView view;
        private TarPour pour;
        private uint looked = uint.MaxValue;
        private long shown;

        /// <summary>Makes a prefab a cauldron; its stream shows only while it pours, its tar only when it has some.</summary>
        public static void Fit(GameObject piece)
        {
            CastleStone.Weight(0f, 0.45f, 0f)(piece);
            // Made to stand in the open: the rain does not wear it as it does the log it copies.
            piece.GetComponent<WearNTear>().m_noRoofWear = false;
            piece.transform.Find(CauldronShape.Stream).gameObject.SetActive(false);
            piece.transform.Find(CauldronShape.Kettle).Find(CauldronShape.Tar).gameObject.SetActive(false);
            piece.AddComponent<TarPour>();
            piece.AddComponent<TarCauldron>();
        }

        private int Pours => view.GetZDO().GetInt(poursKey);

        private bool Pouring => GameClock.Since(view.GetZDO().GetLong(whenKey)) < TarPour.Whole;

        private void Awake()
        {
            view = GetComponent<ZNetView>();
            pour = GetComponent<TarPour>();
            if (view == null || view.GetZDO() == null)
                return;
            view.Register(AddRpc, RPC_Add);
            view.Register(TipRpc, RPC_Tip);
            InvokeRepeating(nameof(Look), 0f, 0.2f);
        }

        // What the ZDO says now, whenever it changed.
        private void Look()
        {
            if (!view.IsValid() || looked == view.GetZDO().DataRevision)
                return;
            ZDO zdo = view.GetZDO();
            looked = zdo.DataRevision;
            pour.Fill(Mathf.Clamp01((float)Pours / Most));
            long when = zdo.GetLong(whenKey);
            float since = GameClock.Since(when);
            if (when != shown && since < TarPour.Whole)
                pour.Begin(since, zdo.GetLong(whoKey) == ZDOMan.GetSessionID());
            shown = when;
        }

        private void RPC_Add(long sender)
        {
            // Never refused: the player has already paid, and two at once may put in one more than it holds.
            if (view.IsOwner())
                view.GetZDO().Set(poursKey, Pours + 1);
        }

        private void RPC_Tip(long sender)
        {
            if (!view.IsOwner() || Pours <= 0 || Pouring)
                return;
            ZDO zdo = view.GetZDO();
            zdo.Set(poursKey, Pours - 1);
            zdo.Set(whoKey, sender);
            zdo.Set(whenKey, GameClock.Now);
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold || !view.IsValid())
                return false;
            if (!PrivateArea.CheckAccess(transform.position))
                return true;
            if (alt || Pours <= 0)
                return Add(user);
            if (Pouring)
                return false;
            Ask(TipRpc);
            return true;
        }

        /// <summary>Tar used on it from the hotbar goes in.</summary>
        public bool UseItem(Humanoid user, ItemDrop.ItemData item)
        {
            if (item?.m_dropPrefab == null || item.m_dropPrefab.name != TarItem || !view.IsValid())
                return false;
            if (PrivateArea.CheckAccess(transform.position))
                Add(user);
            return true;
        }

        private bool Add(Humanoid user)
        {
            string tar = Tar();
            if (Pours >= Most)
                return Say(user, Localization.instance.Localize("$msg_cantaddmore", tar));
            if (user.GetInventory().CountItems(tar) < TarEach)
                return Say(user, Lang.Format("ebp_defences_cauldron_needs", TarEach));
            user.GetInventory().RemoveItem(tar, TarEach);
            Ask(AddRpc);
            user.Message(MessageHud.MessageType.Center, Localization.instance.Localize("$msg_fireadding", tar));
            CastleSound.Play("sfx_FireAddFuel", transform.position);
            return true;
        }

        private static bool Say(Humanoid user, string text)
        {
            user.Message(MessageHud.MessageType.Center, text);
            return false;
        }

        // To the owner; one that nobody owns just now is taken over, or the call would reach no one.
        private void Ask(string rpc)
        {
            if (!view.HasOwner())
                view.ClaimOwnership();
            view.InvokeRPC(rpc);
        }

        private static string Tar() => ObjectDB.instance.GetItemPrefab(TarItem).GetComponent<ItemDrop>().m_itemData.m_shared.m_name;

        public string GetHoverName() => Lang.Get("ebp_defences_cauldron");

        public float GetHoverOffset() => 0f;

        public string GetHoverText()
        {
            if (!view.IsValid())
                return "";
            int pours = Pours;
            string text = $"{GetHoverName()} ({pours}/{Most})";
            if (!PrivateArea.CheckAccess(transform.position, 0f, false))
                return Localization.instance.Localize(text + "\n$piece_noaccess");
            if (pours > 0)
                text += "\n[<color=yellow><b>$KEY_Use</b></color>] " + Lang.Get("ebp_defences_cauldron_tip");
            if (pours < Most)
                text += $"\n[<color=yellow><b>{(pours > 0 ? "$KEY_AltPlace + " : "")}$KEY_Use</b></color>] " + Lang.Format("ebp_defences_cauldron_add", TarEach);
            return Localization.instance.Localize(text);
        }
    }
}
