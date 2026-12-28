using System.Collections.Generic;
using System.Linq;
using EliteEquipment.Core;
using Translations;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>One metal's throwing knives: damage and stamina a throw, the game item the recipe sits beside, the cost of five.</summary>
    public sealed class KnifeSet
    {
        /// <summary>Knives a crafting makes, and a stack holds.</summary>
        public const int Makes = 5, Stack = 20;

        public string Prefab;
        public string Asset;
        public HitData.DamageTypes Damage;
        public float Stamina;
        public string Beside;
        public RecipePart[] Cost;

        /// <summary>The item and what flies, once made; null when they could not be.</summary>
        public GameObject Item;
        public GameObject Projectile;

        public int Hash { get; private set; }

        public string Token => Lang.Token(Asset);

        public string DescriptionToken => Lang.Token(Asset + "_desc");

        public KnifeSet Named(string key, string name)
        {
            Asset = "ee_tknife_" + key;
            Prefab = "EE_ThrowingKnife" + name;
            Hash = Prefab.GetStableHashCode();
            return this;
        }
    }

    /// <summary>
    /// Throwing knives of every metal in the game, in the order it is found: tin, copper, bronze, iron, silver, black metal,
    /// flametal, bloodgold. A stack in the hand, one used a throw, picked up again where it falls. A start, to be checked in
    /// game (WEAPONS.md, "Crossbows and throwing knives").
    /// </summary>
    public static class KnifeSets
    {
        private static RecipePart P(string item, int amount) => new RecipePart(item, amount, 0);

        private static KnifeSet Of(string key, string name, float pierce, float stamina, string beside, params RecipePart[] cost) =>
            new KnifeSet { Damage = new HitData.DamageTypes { m_pierce = pierce }, Stamina = stamina, Beside = beside, Cost = cost }.Named(key, name);

        public static readonly IReadOnlyList<KnifeSet> All = Made();

        private static readonly Dictionary<int, KnifeSet> byHash = All.ToDictionary(set => set.Hash);
        private static readonly HashSet<string> tokens = new HashSet<string>(All.Select(set => set.Token));

        /// <summary>The knives with this prefab hash; null for anything else.</summary>
        public static KnifeSet Find(int hash) => hash != 0 && byHash.TryGetValue(hash, out KnifeSet set) ? set : null;

        public static bool Is(ItemDrop.ItemData item) => tokens.Contains(item.m_shared.m_name);

        private static KnifeSet[] Made()
        {
            var all = new[]
            {
                Of("tin", "Tin", 14f, 4f, "KnifeCopper", P("Tin", 2), P("LeatherScraps", 1)),
                Of("copper", "Copper", 18f, 4f, "KnifeCopper", P("Copper", 2), P("LeatherScraps", 1)),
                Of("bronze", "Bronze", 24f, 5f, "SwordBronze", P("Bronze", 2), P("LeatherScraps", 1)),
                Of("iron", "Iron", 34f, 6f, "SwordIron", P("Iron", 2), P("LeatherScraps", 2)),
                Of("silver", "Silver", 40f, 7f, "SwordSilver", P("Silver", 3), P("LeatherScraps", 2)),
                Of("blackmetal", "BlackMetal", 56f, 8f, "SwordBlackmetal", P("BlackMetal", 3), P("LinenThread", 2)),
                Of("flametal", "Flametal", 74f, 9f, "SpearSplitner", P("FlametalNew", 3), P("AskHide", 1)),
                Of("gold", "Bloodgold", 105f, 10f, "KnifeGold", P("Gold", 3), P("NornThread", 1)),
            };
            all[4].Damage.m_spirit = 10f;
            all[6].Damage.m_fire = 8f;
            return all;
        }
    }
}
