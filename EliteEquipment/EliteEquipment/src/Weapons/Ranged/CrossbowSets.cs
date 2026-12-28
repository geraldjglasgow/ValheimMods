using System.Collections.Generic;
using System.Linq;
using EliteEquipment.Core;
using Translations;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// One crossbow: how it is spanned and how long that takes, its damage, how fast its bolt leaves (the Arbalest's 200 m/s;
    /// the older the slower) and how hard it kicks (the Arbalest's 40), the game item its recipe sits beside, its cost.
    /// </summary>
    public sealed class CrossbowSet
    {
        public string Prefab;
        public string Asset;
        public ReloadKind Reload;
        public float Seconds;
        public float Speed;
        public float Kick;

        /// <summary>How far it throws what it hits (the Arbalest's 210).</summary>
        public float Force;
        public HitData.DamageTypes Damage;
        public string Beside;
        public RecipePart[] Cost;

        /// <summary>The item prefab, once made; null when it could not be.</summary>
        public GameObject Item;

        public int Hash { get; private set; }

        public string Token => Lang.Token(Asset);

        public string DescriptionToken => Lang.Token(Asset + "_desc");

        public CrossbowSet Named(string key, string name)
        {
            Asset = "ee_xbow_" + key;
            Prefab = "EE_Crossbow" + name;
            Hash = Prefab.GetStableHashCode();
            return this;
        }
    }

    /// <summary>
    /// A crossbow for every biome. The game's three (Arbalest 200, Ripper 220, Nord 264 pierce, all 3.5 s to reload) start in
    /// the Mistlands; the five before them fill the gap (features/weapon_gaps.txt), and the last three are lighter and
    /// quicker than the game's own of their biome, not stronger. The numbers are a start, to be checked in game
    /// (WEAPONS.md, "Crossbows and throwing knives").
    /// </summary>
    public static class CrossbowSets
    {
        private static RecipePart P(string item, int amount, int perLevel = 0) => new RecipePart(item, amount, perLevel);

        private static HitData.DamageTypes Hit(float pierce, float spirit = 0f, float fire = 0f, float frost = 0f) =>
            new HitData.DamageTypes { m_pierce = pierce, m_spirit = spirit, m_fire = fire, m_frost = frost };

        public static readonly IReadOnlyList<CrossbowSet> All = new[]
        {
            new CrossbowSet
            {
                Reload = ReloadKind.Hand, Seconds = 2.2f, Speed = 80f, Kick = 0f, Force = 60f, Damage = Hit(45f), Beside = "Bow",
                Cost = new[] { P("Wood", 12, 6), P("DeerHide", 4, 2), P("Flint", 4, 2), P("LeatherScraps", 6, 3) },
            }.Named("wood", "Wood"),
            new CrossbowSet
            {
                Reload = ReloadKind.Hand, Seconds = 2.2f, Speed = 90f, Kick = 0f, Force = 75f, Damage = Hit(62f), Beside = "SwordBronze",
                Cost = new[] { P("RoundLog", 12, 6), P("Bronze", 10, 5), P("TrollHide", 3, 2), P("GreydwarfEye", 3) },
            }.Named("bronze", "Bronze"),
            new CrossbowSet
            {
                Reload = ReloadKind.Lever, Seconds = 2.7f, Speed = 105f, Kick = 10f, Force = 95f, Damage = Hit(90f), Beside = "SwordIron",
                Cost = new[] { P("ElderBark", 15, 8), P("Iron", 20, 10), P("Chain", 1), P("Ooze", 4, 2) },
            }.Named("iron", "Iron"),
            new CrossbowSet
            {
                Reload = ReloadKind.Lever, Seconds = 2.7f, Speed = 115f, Kick = 10f, Force = 115f, Damage = Hit(112f, spirit: 20f), Beside = "SwordSilver",
                Cost = new[] { P("FineWood", 10, 5), P("Silver", 30, 15), P("WolfPelt", 3, 2), P("FreezeGland", 4) },
            }.Named("silver", "Silver"),
            new CrossbowSet
            {
                Reload = ReloadKind.Crank, Seconds = 3.2f, Speed = 135f, Kick = 20f, Force = 140f, Damage = Hit(145f), Beside = "SwordBlackmetal",
                Cost = new[] { P("FineWood", 10, 5), P("BlackMetal", 25, 12), P("LinenThread", 10, 5), P("Needle", 4) },
            }.Named("blackmetal", "BlackMetal"),
            new CrossbowSet
            {
                Reload = ReloadKind.Crank, Seconds = 2.8f, Speed = 150f, Kick = 20f, Force = 165f, Damage = Hit(165f), Beside = "CrossbowArbalest",
                Cost = new[] { P("YggdrasilWood", 8, 4), P("Carapace", 12, 6), P("Mandible", 2, 1), P("Eitr", 8, 4) },
            }.Named("carapace", "Carapace"),
            new CrossbowSet
            {
                Reload = ReloadKind.Lever, Seconds = 2.4f, Speed = 160f, Kick = 15f, Force = 180f, Damage = Hit(155f, fire: 15f), Beside = "CrossbowRipper",
                Cost = new[] { P("Blackwood", 10, 5), P("FlametalNew", 15, 8), P("CharredBone", 8, 4), P("AskHide", 3, 1) },
            }.Named("flametal", "Flametal"),
            new CrossbowSet
            {
                Reload = ReloadKind.Crank, Seconds = 2.8f, Speed = 170f, Kick = 20f, Force = 200f, Damage = Hit(205f, frost: 20f), Beside = "CrossbowGold",
                Cost = new[] { P("Frostwood", 12, 6), P("Gold", 20, 10), P("MooseHide", 3, 2), P("NornThread", 2, 1) },
            }.Named("gold", "Antler"),
        };

        private static readonly Dictionary<int, CrossbowSet> byHash = All.ToDictionary(set => set.Hash);

        /// <summary>The crossbow with this prefab hash; null for anything else.</summary>
        public static CrossbowSet Find(int hash) => hash != 0 && byHash.TryGetValue(hash, out CrossbowSet set) ? set : null;
    }
}
