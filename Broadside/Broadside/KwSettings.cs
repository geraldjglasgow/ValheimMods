using BepInEx.Configuration;
using SyncedConfig;

namespace Broadside
{
    /// <summary>
    /// Broadside's .cfg (<c>BepInEx/config/milkyteam.broadside.cfg</c>), written at startup, hot reloaded on edit and bound
    /// to the server's values through Charter: the lock, whether decorations (<see cref="DecorationsOnShips"/>) and whether any piece is built on a launched ship
    /// (<see cref="KwShipRiderRules"/>; 2026-11-01, from a player's wish to "build on these boats like any other structure.
    /// I want to live on board one of these beauties!"), how fast every Broadside ship goes (<see cref="Speed"/>; 2026-12-03,
    /// players: "a config for speed, it's a bit annoying having to stack sails" and "the boats feel very slow") and whether
    /// the game's cart keeps its own storage beside the crates it carries (<see cref="CartStorage"/>; 2026-12-03, players:
    /// "revert the cart back to vanilla or allow options to do so", "carts now useless without the cargo crane"); and, each
    /// player's own and never synced, whether the ship panel shows (<see cref="KwShipPanelHud"/>; 2026-11-09, a player's wish
    /// for "an on/off toggle") and where (<see cref="PanelOffset"/>; 2026-12-03, "the inability to ... move the speedometer
    /// hud with the config"). Every value is read where it is used, so an edit applies at once.
    /// </summary>
    public static class KwSettings
    {
        private static ConfigEntry<bool>? buildingOnShips, cartStorage, shipPanel, decorationsOnShips;
        private static ConfigEntry<float>? speed, panelX, panelY;
        private static ConfigEntry<bool>? itemFloors;
        private static ConfigEntry<bool>? playerPictures;
        private static ConfigEntry<int>? picturesPerPlayer;

        /// <summary>Whether players build any piece on a launched ship, not only ship cannons (the server's value while it binds).</summary>
        public static bool BuildingOnShips => buildingOnShips?.Value ?? false;

        /// <summary>Whether players build decorations on a launched ship (the server's value while it binds).</summary>
        public static bool DecorationsOnShips => decorationsOnShips?.Value ?? true;

        /// <summary>How many times as fast as built every launched Broadside ship sails and rows (the server's value while it binds).</summary>
        public static float Speed => speed != null ? UnityEngine.Mathf.Clamp(speed.Value, MinSpeed, MaxSpeed) : 1f;

        /// <summary>Whether the game's cart keeps its own storage, crates riding it as well (the server's value while it binds).</summary>
        public static bool CartStorage => cartStorage?.Value ?? true;

        /// <summary>Whether this player's screen shows the ship panel aboard a launched ship (each player's own, never synced).</summary>
        public static bool ShipPanel => shipPanel?.Value ?? true;

        /// <summary>How far this player moved the ship panel from its place under the minimap, in the HUD's units (right and up).</summary>
        public static UnityEngine.Vector2 PanelOffset => new UnityEngine.Vector2(panelX?.Value ?? 0f, panelY?.Value ?? 0f);

        /// <summary>Whether this game gives dropped items floors of their own on launched ships (each player's own, never synced; <see cref="KwShipItemFloors"/>).</summary>
        public static bool SeparateItemFloors => itemFloors?.Value ?? false;

        /// <summary>Whether players' own pictures on sails and flags are shown to everyone, kept and handed out by the server (its value while it binds).</summary>
        public static bool PlayerPictures => playerPictures?.Value ?? true;

        /// <summary>How many pictures the server keeps of one player (its value while it binds).</summary>
        public static int PicturesPerPlayer => picturesPerPlayer?.Value ?? 20;

        private const float MinSpeed = 0.5f, MaxSpeed = 3f, MostOffset = 4000f;

        public static void Bind(SyncedConfiguration config)
        {
            config.BindLocking("General", "Lock Configuration", true,
                "Server only. When on, every player uses the server's values for this file and cannot override them locally.");
            BindShips(config);
            cartStorage = config.Bind("Cart", "KeepCartStorage", true,
                "When on, the game's cart keeps its own storage as in the game, and crates lowered onto it with a cargo crane ride " +
                "on it as well. When off, the cart carries only crates: its storage takes nothing more in (what it already holds " +
                "can still be taken out).");
            BindPanel(config);
            itemFloors = config.Bind("Performance", "SeparateItemFloors", false,
                "Your own game only. Leave it off: launched ships are cheaper that way. Turn it on only if items you drop fall " +
                "through a launched ship's deck; its decks then get a second set of boxes that only items touch.", synced: false);
            itemFloors.SettingChanged += (_, _) => KwShipItemFloors.Refit();
            BindPictures(config);
        }

        private static void BindPictures(SyncedConfiguration config)
        {
            playerPictures = config.Bind("Pictures", "PlayerPictures", true,
                "When on, a player's own picture (a PNG in BepInEx/config/Broadside.Sails) on a sail or a flag is seen by every player: the " +
                "server keeps it for its world, at most 128 by 128 pixels, in BepInEx/config/Broadside.Pictures, and hands it to whoever " +
                "sees it. When off, no player's picture is kept, sent or shown.");
            picturesPerPlayer = config.Bind("Pictures", "PicturesPerPlayer", 20,
                "How many different pictures the server keeps of each player. Past that, others do not see his new ones.",
                acceptableValues: new AcceptableValueRange<int>(0, 200));
        }

        private static void BindShips(SyncedConfiguration config)
        {
            buildingOnShips = config.Bind("Ships", "AllowBuildingOnShips", false,
                "When on, players build any piece on a launched ship (walls, floors, roofs, chests, beds, workbenches, decorations, " +
                "other mods' pieces), and it sails with the ship. When off, only Broadside's own ship pieces and, with " +
                "AllowDecorationsOnShips, decorations are built there. Pieces already on a ship stay either way.");
            speed = config.Bind("Ships", "SpeedMultiplier", 1f,
                "Every launched Broadside ship sails and rows this many times as fast as its build makes it (1 = as built, 1.5 = half " +
                "again as fast), and gathers way as much sooner. The ship panel's top speeds and the blueprint table's figures " +
                "count it. The game's own ships are not changed.", acceptableValues: new AcceptableValueRange<float>(MinSpeed, MaxSpeed));
            decorationsOnShips = config.Bind("Ships", "AllowDecorationsOnShips", true,
                "When on, players build decorations on a launched ship and they sail with it: the game's and other mods' furniture, rugs, " +
                "banners, lights, signs, item and armour stands, pots and carvings. When off, only Broadside's own ship pieces are built " +
                "there (its ship decorations always). Decorations already on a ship stay either way.");
        }

        private static void BindPanel(SyncedConfiguration config)
        {
            shipPanel = config.Bind("Ship panel", "ShowShipPanel", true,
                "Your own screen only. When on, the ship panel (speed, health, explore radius, the guns' reloads) shows under the " +
                "minimap while you are aboard a launched ship. When off, it stays hidden.", synced: false);
            AcceptableValueRange<float> range = new AcceptableValueRange<float>(-MostOffset, MostOffset);
            panelX = config.Bind("Ship panel", "PanelOffsetX", 0f,
                "Your own screen only. Moves the ship panel from its place under the minimap: right by this much, left when " +
                "negative, in the HUD's own units, which grow and shrink with the game's GUI scale. 0 leaves it under the minimap.", synced: false,
                acceptableValues: range);
            panelY = config.Bind("Ship panel", "PanelOffsetY", 0f,
                "Your own screen only. Moves the ship panel from its place under the minimap: up by this much, down when " +
                "negative, in the HUD's own units, which grow and shrink with the game's GUI scale. 0 leaves it under the minimap.", synced: false,
                acceptableValues: range);
        }
    }
}
