using System;
using System.Reflection;
using System.Text;
using HarmonyLib;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// What a stall says and does under the crosshair. Everyone reads what it sells and for how much. Its owner opens it as the
    /// chest it is, and with the second key the list where prices are set and coins collected; everybody else gets the shop.
    /// A ward around it does not keep buyers away: a stall is there for strangers, and they can take nothing without paying.
    /// </summary>
    public sealed class StallCounter : MonoBehaviour, Hoverable, Interactable
    {
        private const int Most = 8;
        private const string Use = "\n[<color=yellow><b>$KEY_Use</b></color>] ", AltUse = "\n[<color=yellow><b>$KEY_AltPlace + $KEY_Use</b></color>] ";

        // The game's filter for names other players typed. By its signature: its twin takes a type of an assembly we do not reference.
        private static readonly Func<string, UGCType, long, string> filter = 
            AccessTools.Method(typeof(CensorShittyWords), "FilterUGC", new[] { typeof(string), typeof(UGCType), typeof(long) }) is MethodInfo own
                ? AccessTools.MethodDelegate<Func<string, UGCType, long, string>>(own) : (name, _, __) => name;

        private MarketStall stall;
        private string said;
        private uint saidAt;
        private int saidIn;

        private void Awake()
        {
            stall = GetComponentInParent<MarketStall>();
            // The goods another player changed are read a moment after the ZDO's new revision is here.
            stall.Changed += Forget;
        }

        private void OnDestroy()
        {
            if (stall != null)
                stall.Changed -= Forget;
        }

        private void Forget() => said = null;

        public string GetHoverName() => stall.Title;

        public float GetHoverOffset() => 0f;

        // Put together again only when something in the stall or the language changed.
        public string GetHoverText()
        {
            if (!stall.Valid || stall.Goods == null)
                return "";
            uint now = stall.Zdo.DataRevision;
            if (said == null || now != saidAt || saidIn != Lang.Version)
                (said, saidAt, saidIn) = (Say(), now, Lang.Version);
            return said;
        }

        private string Say()
        {
            StringBuilder text = new StringBuilder(Heading());
            int lines = 0;
            foreach (StallOffer offer in stall.Offers(stall.Mine))
            {
                if (lines++ == Most)
                {
                    text.Append("\n...");
                    break;
                }
                text.Append("\n").Append(offer.Name()).Append(": ").Append(Cost(offer));
            }
            if (lines == 0)
                text.Append("\n").Append(Lang.Get("ebp_town_stall_empty"));
            if (stall.Mine)
                text.Append(Key(Use)).Append(Lang.Get("ebp_town_stall_stock")).Append(Key(AltUse)).Append(Lang.Format("ebp_town_stall_manage", StallCoins.In(stall)));
            else if (lines > 0)
                text.Append(Key(Use)).Append(Lang.Get("ebp_town_stall_browse"));
            return text.ToString();
        }

        private static string Key(string hint) => Localization.instance.Localize(hint);

        private static string Cost(StallOffer offer) => offer.Price.Set
            ? "<color=orange>" + Lang.Format("ebp_town_stall_coins", offer.Coins) + "</color>" : Lang.Get("ebp_town_stall_unpriced");

        private string Heading()
        {
            string keeper = stall.Keeper;
            return stall.Mine || keeper.Length == 0
                ? Localization.instance.Localize(stall.Title)
                : Lang.Format("ebp_town_stall_of", filter(keeper, UGCType.CharacterName, stall.Creator));
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold || !stall.Valid || stall.Goods == null)
                return false;
            if (stall.Mine && !alt)
                return stall.Chest.Interact(user, false, false);
            if (stall.Offers(stall.Mine).Count > 0)
                stall.Trader.Open();
            else if (stall.Mine)
                stall.Deal(StallDeals.Collect);
            else
                user.Message(MessageHud.MessageType.Center, Lang.Get("ebp_town_stall_empty"));
            return true;
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;
    }
}
