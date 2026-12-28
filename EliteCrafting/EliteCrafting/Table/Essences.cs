using System;
using EliteCrafting.Items;
using EliteCrafting.Rules;
using UnityEngine;

namespace EliteCrafting.Tables
{
    /// <summary>
    /// The five essences (user decision 2026-12-25: groups named for what they do, in place of Beast, Stone, Elemental,
    /// Spirit and Grave) and what they cost. An essence added to a rune that rolls inscriptions (Awakening, Recasting,
    /// Ascension) guarantees that one of the new ones is its own.
    /// </summary>
    internal static class Essences
    {
        /// <summary>In <see cref="EssenceKinds.All"/>'s order.</summary>
        public static readonly Essence[] All =
        {
            new Essence(EssenceKinds.Might, "SwordIron", new Color(0.93f, 0.52f, 0.32f)),
            new Essence(EssenceKinds.Elements, "SurtlingCore", new Color(0.6f, 0.85f, 1f)),
            new Essence(EssenceKinds.Guard, "ShieldWood", new Color(0.76f, 0.74f, 0.64f)),
            new Essence(EssenceKinds.Swiftness, "Feathers", new Color(0.62f, 0.96f, 0.76f)),
            new Essence(EssenceKinds.Fortune, "Coins", new Color(1f, 0.82f, 0.36f)),
        };

        public static Essence? Get(string? id) => Array.Find(All, essence => essence.Id == id);

        /// <summary>What one use costs on this item: one essence per item level (1 Meadows ... 8 Deep North).</summary>
        public static int CostOn(ItemDrop.ItemData item) => Mathf.Clamp(ItemTier.Of(item), 1, 8);
    }
}
