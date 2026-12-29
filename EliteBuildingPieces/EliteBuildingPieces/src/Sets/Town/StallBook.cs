using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>What a kind of goods costs: so many coins for so many of it.</summary>
    public readonly struct StallPrice
    {
        private const int MostCoins = 99999, MostPieces = 999;

        public StallPrice(int coins, int lot)
        {
            (Coins, Lot) = (coins, lot);
        }

        public int Coins { get; }
        public int Lot { get; }

        public bool Set => Coins > 0;

        /// <summary>As the owner types it: "5", or "5/20" for 5 coins for 20 pieces. Nothing, 0 or anything else is no price.</summary>
        public static StallPrice Read(string text)
        {
            string[] parts = (text ?? "").Split(new[] { '/', ':', ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            int lot = 1;
            if (parts.Length == 0 || parts.Length > 2 || !Number(parts[0], out int coins) || (parts.Length == 2 && !Number(parts[1], out lot)))
                return default;
            return new StallPrice(UnityEngine.Mathf.Clamp(coins, 0, MostCoins), UnityEngine.Mathf.Clamp(lot, 1, MostPieces));
        }

        private static bool Number(string text, out int number) => int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out number);

        public override string ToString() => !Set ? "" : Lot > 1 ? Coins + "/" + Lot : Coins.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// A stall's price list, one line of text in its ZDO ("Wood:1=5/20;SwordIron:3=250"). A price belongs to a kind of goods (an
    /// item and its quality), not to a stack, so it stays when the owner tidies up, runs out or restocks.
    /// </summary>
    public sealed class StallBook
    {
        private const string Key = "ebp_stall_prices";

        private readonly Dictionary<string, StallPrice> prices = new Dictionary<string, StallPrice>();

        public static string Kind(ItemDrop.ItemData item) => item.m_dropPrefab.name + ":" + item.m_quality;

        public static StallBook Read(ZDO zdo)
        {
            StallBook book = new StallBook();
            foreach (string line in zdo.GetString(Key).Split(';'))
            {
                int at = line.IndexOf('=');
                if (at > 0)
                    book.Set(line.Substring(0, at), StallPrice.Read(line.Substring(at + 1)));
            }
            return book;
        }

        /// <summary>On the ZDO's owner.</summary>
        public void Write(ZDO zdo) => zdo.Set(Key, string.Join(";", prices.Select(p => p.Key + "=" + p.Value)));

        public StallPrice Of(string kind) => prices.TryGetValue(kind, out StallPrice price) ? price : default;

        public void Set(string kind, StallPrice price)
        {
            if (price.Set)
                prices[kind] = price;
            else
                prices.Remove(kind);
        }
    }
}
