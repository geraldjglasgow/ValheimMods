using System.Collections.Generic;
using EliteEquipment.Core;
using Translations;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>A bolt of ours: its damage, the game arrow its recipe sits beside, the cost of twenty.</summary>
    public sealed class BoltSet
    {
        public const int Makes = 20;

        public string Prefab;
        public string Asset;
        public HitData.DamageTypes Damage;
        public string Beside;
        public RecipePart[] Cost;

        public GameObject Item;
        public GameObject Projectile;

        public string Token => Lang.Token(Asset);

        public string DescriptionToken => Lang.Token(Asset + "_desc");
    }

    /// <summary>
    /// Bolts for the biomes before the Mistlands. Every bolt of the game's is made at the black forge, so an early crossbow
    /// would have nothing to shoot: flint, bronze and silver are new (below and between the game's bone 32 and iron 42), and
    /// the game's own iron and black metal bolts can be made at the forge too (<see cref="Forged"/>), each for what its arrows cost.
    /// </summary>
    public static class BoltSets
    {
        private static RecipePart P(string item, int amount) => new RecipePart(item, amount, 0);

        public static readonly IReadOnlyList<BoltSet> All = new[]
        {
            new BoltSet
            {
                Prefab = "EE_BoltFlint", Asset = "ee_bolt_flint", Damage = new HitData.DamageTypes { m_pierce = 27f }, Beside = "AxeFlint",
                Cost = new[] { P("Wood", 8), P("Flint", 2), P("Feathers", 2) },
            },
            new BoltSet
            {
                Prefab = "EE_BoltBronze", Asset = "ee_bolt_bronze", Damage = new HitData.DamageTypes { m_pierce = 32f }, Beside = "SwordBronze",
                Cost = new[] { P("Wood", 8), P("Bronze", 1), P("Feathers", 2) },
            },
            new BoltSet
            {
                Prefab = "EE_BoltSilver", Asset = "ee_bolt_silver", Damage = new HitData.DamageTypes { m_pierce = 52f, m_spirit = 20f }, Beside = "SwordSilver",
                Cost = new[] { P("Wood", 8), P("Silver", 1), P("Feathers", 2) },
            },
        };

        /// <summary>The game's own bolts made at the forge as well: the bolt, the item the recipe sits beside, the cost.</summary>
        public static readonly IReadOnlyList<(string Bolt, string Beside, RecipePart[] Cost)> Forged = new[]
        {
            ("BoltIron", "SwordIron", new[] { P("Wood", 8), P("Iron", 1), P("Feathers", 2) }),
            ("BoltBlackmetal", "SwordBlackmetal", new[] { P("Wood", 8), P("BlackMetal", 2), P("Feathers", 2) }),
        };
    }
}
