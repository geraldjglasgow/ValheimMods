using BepInEx.Configuration;
using SyncedConfig;
using UnityEngine;

namespace OpenKeep.Reach
{
    /// <summary>
    /// Section "1. Reach". Gameplay settings are synced and locked; keys, display and colours are per player.
    /// Values are read at use time.
    /// </summary>
    public static class ReachSettings
    {
        public const string Section = "1. Reach";
        public const string DefaultColour = "#6fc3ff";

        public static ConfigEntry<bool> Enabled { get; private set; }
        public static ConfigEntry<float> Range { get; private set; }
        public static ConfigEntry<bool> Crafting { get; private set; }
        public static ConfigEntry<bool> Building { get; private set; }
        public static ConfigEntry<bool> Upgrading { get; private set; }
        public static ConfigEntry<bool> FeedStations { get; private set; }
        public static ConfigEntry<KeyboardShortcut> FillModifier { get; private set; }
        public static ConfigEntry<KeyboardShortcut> PullModifier { get; private set; }
        public static ConfigEntry<KeyboardShortcut> ToggleKey { get; private set; }
        public static ConfigEntry<bool> ShowLinks { get; private set; }
        public static ConfigEntry<KeyboardShortcut> LinkKey { get; private set; }
        public static ConfigEntry<float> LinkSeconds { get; private set; }
        public static ConfigEntry<RequirementDisplay> Display { get; private set; }
        public static ConfigEntry<string> StorageColour { get; private set; }
        public static ConfigEntry<bool> FlashOnPull { get; private set; }

        public static void Initialize(SyncedConfiguration synced)
        {
            BindGameplay(synced);
            BindPlayer(synced);
        }

        private static void BindGameplay(SyncedConfiguration synced)
        {
            Enabled = synced.Bind(Section, "Enabled", true,
                "Master switch of the Reach module: crafting, building and station feeding from nearby containers.");
            Range = synced.Bind(Section, "Range", 20f,
                "Metres from the player within which containers are reachable for crafting, building and station feeding. OpenKeep.Reach.yml may override it per container prefab.");
            Crafting = synced.Bind(Section, "Crafting", true,
                "Recipes in the crafting panel, and Epic Loot's enchanting table when it is installed, may consume from containers.");
            Building = synced.Bind(Section, "Building", true,
                "Pieces placed with the hammer, hoe and cultivator may consume from containers.");
            Upgrading = synced.Bind(Section, "Upgrading", true,
                "Item upgrades in the crafting panel may consume from containers.");
            FeedStations = synced.Bind(Section, "Feed Stations", true,
                "Smelters, kilns, blast furnaces, spinning wheels, windmills, fires, torches, hot tubs, cooking stations, ovens and fermenters take ore, fuel, food or base mead from containers when the player interacts with them and carries none.");
        }

        private static void BindPlayer(SyncedConfiguration synced)
        {
            FillModifier = synced.Bind(Section, "Fill Modifier", new KeyboardShortcut(KeyCode.LeftShift),
                "Held while interacting with a station: keeps adding until the station is full or the containers run out.", false);
            PullModifier = synced.Bind(Section, "Pull Modifier", new KeyboardShortcut(KeyCode.LeftAlt),
                "Held while interacting with a station or clicking Craft: the matching materials are moved into the player's inventory instead of being consumed from containers.", false);
            ToggleKey = synced.Bind(Section, "Toggle Key", new KeyboardShortcut(KeyCode.R, KeyCode.LeftAlt),
                "Toggles the whole module for this player; the state is remembered per character and shown in the centre message.", false);
            ShowLinks = synced.Bind(Section, "Show Links", true,
                "When a container is placed, lines are drawn from it to every station within range for Link Seconds; also on Link Key.", false);
            LinkKey = synced.Bind(Section, "Link Key", new KeyboardShortcut(KeyCode.L, KeyCode.LeftAlt),
                "Draws the lines from every container in range to their stations for Link Seconds.", false);
            LinkSeconds = synced.Bind(Section, "Link Seconds", 5f,
                "How long the lines stay.", false);
            Display = synced.Bind(Section, "Requirement Display", RequirementDisplay.Split,
                "How the crafting and building panels show a requirement amount. Split \"3 + 12\" and Total \"15\" when containers pay part of it, Vanilla the game's number only. Available \"200/1\" on every row: what you carry plus what the containers in reach hold, against the amount needed.", false);
            StorageColour = synced.Bind(Section, "Storage Colour", DefaultColour,
                "Colour (hex, #rrggbb) of the amount from containers in the crafting and building panels and of the link lines.", false);
            FlashOnPull = synced.Bind(Section, "Flash On Pull", true,
                "The requirement rows that were paid from containers flash once after crafting or placing.", false);
        }

        /// <summary>The storage colour as a hex string usable in a rich text colour tag; the default when the setting is not a colour.</summary>
        public static string ColourHex()
        {
            string value = (StorageColour.Value ?? "").Trim();
            return ColorUtility.TryParseHtmlString(value, out _) ? value : DefaultColour;
        }

        public static Color Colour()
        {
            return ColorUtility.TryParseHtmlString(ColourHex(), out Color colour) ? colour : Color.cyan;
        }
    }
}
