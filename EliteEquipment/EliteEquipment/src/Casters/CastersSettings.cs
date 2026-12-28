using BepInEx.Configuration;
using SyncedConfig;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Section "4. Casters": one switch for everything the casters add, off by default (user, 2026-10-09: "it should
    /// default to off"), synced and locked; read at use time.
    /// </summary>
    public static class CastersSettings
    {
        public const string Section = "4. Casters";
        public const string Key = "Wands and Spells";

        public static ConfigEntry<bool> Enabled { get; private set; }

        public static bool On => Enabled != null && Enabled.Value;

        public static void Initialize(SyncedConfiguration synced)
        {
            Enabled = synced.Bind(Section, Key, false,
                "A healer and caster line from the Meadows on: wands that cast the spells whose pages are in the spellbook " +
                "held in the left hand (hold right mouse to pick one on a ring, tap it to cast the last one again; without a " +
                "book a wand only attacks), spellbooks of 2, 4 and 8 pages (one more for each upgrade), seer's robes that give eitr in every biome and " +
                "eitr foods before the Mistlands. Spells are pages found in the world, never crafted, from their own biome or " +
                "a later one: each boss drops its own (one for each player within 100 m), creatures with two stars or " +
                "more 5%, dungeon chests 10%, other world chests 5%, any other creature a player kills 0.5% (2% in the " +
                "Meadows). A page the book already holds raises its spell's rank, to 3, each 15% less eitr. A character keeps " +
                "two chants at most, the newest. Off by default. Off: none of it can be crafted, no pages drop, pages go in no book, wands cast " +
                "nothing, the gear gives no eitr and no spell bar or Spellbook shows (items already made stay).");
        }
    }
}
