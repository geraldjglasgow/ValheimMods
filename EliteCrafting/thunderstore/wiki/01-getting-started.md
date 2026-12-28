# Getting Started

This wiki describes version 0.12.0. **Work in progress:** the config, the YAML files and the data stored on items will change.

## What it does

- Gear comes in three rarities: Normal (plain), Magic (2 inscriptions) and Rare (3); the Sealed Rune can add one more.
- An inscription is a magic property such as +damage or faster movement. There are 174. Each is a prefix (the item's core power: damage, health, armour, blocking, leech) or a suffix (everything else).
- Each kind of item, its class (swords, bows, helmets, trinkets...), rolls its own inscriptions, and gear from later biomes rolls stronger tiers.
- Five runes change an item's rarity or inscriptions; the Dvergr Chisel cuts sockets. Magic gear never drops: every Magic or Rare item is made with runes.
- Essences steer the luck: added to a rune at the Rune Table, one guarantees an inscription of its kind (Might, Elements, Guard, Swiftness or Fortune).
- The Rune Table holds runes and essences, trades trophies for essence, and hands an inscription on from an old item to a new one.
- Weapons, staves, armour, shields and backpacks can carry up to three sockets; eleven gems, dropped only by bosses, fill them, each adding a stat that depends on the item.
- Creatures, bosses and world chests drop runes; starred creatures and bosses also drop essence.

## Install

Install on the server **and** every client, same version, with r2modman, the Thunderstore app, or `EliteCrafting.dll` in `BepInEx/plugins`. Needs BepInExPack Valheim.

## Updating from 0.11

- Update the server and every client together.
- `EliteCrafting_inscriptions.yml` and `EliteCrafting_economy.yml` are saved as `.v4.bak` and `.v3.bak` and written fresh: redo your changes in the new files ([Configuration and Commands](wiki:Configuration and Commands)).
- Cleansing Runes you hold become Tempering Runes. Nothing turns a magic item back to Normal any more.
- Essence you hold is now Raw Essence: the Rune Table's Trade tab gives one essence of any kind for five.
- The `Synergy` setting is now `Elite rewards` and is on; switch it off if you had left `Synergy` off on purpose.
- Magic and Rare items keep their inscriptions. 23 weak inscriptions no longer roll, but still work on items that have them.

## Quick start

1. Kill creatures and open dungeon chests to find runes.
2. Click an **Awakening Rune** onto a plain weapon, armour piece, trinket or tool in your inventory: it becomes Magic with two inscriptions.
3. Hover the item to read its inscriptions: prefixes first, then suffixes, each with its tier. T1 is the strongest.
4. **Recasting** rerolls a Magic or Rare item you do not like, **Ascension** makes a Magic item Rare with a third inscription, **Tempering** improves one inscription. The **Dvergr Chisel** cuts sockets for gems.
5. Build a [Rune Table](wiki:Rune Table) and add an essence to a rune to guarantee the kind of inscription you want.
6. Type `ecraft help` in the console (F5) for commands.

## Other mods

- **Elite Creatures Reborn**: its elite stars and world tier raise the drops, and a creature's mutation decides which essence it leaves (`Elite rewards`, on by default).
- **PackPanel**: its backpacks take runes and roll inscriptions, including its own Deep Pockets (extra backpack slots).
- **Elite Creatures Pack**: its creatures drop runes, its bosses more; its bone weapons and Kraken shield have item levels.
- **OpenKeep**: salvaging a Magic item may give back an Awakening Rune, a Rare item an Ascension Rune, one time in four (`Runes from salvage`).
- **Stackable gear**: if a mod makes weapons or armour stack, those items cannot become magic, and magic copies merged into a stack can lose their inscriptions.

## Pages

- [Runes and Magic Gear](wiki:Runes and Magic Gear): rarities, runes, item classes, item levels and tiers
- [Inscription List](wiki:Inscription List): every inscription that rolls
- [Drops and Loot](wiki:Drops and Loot): what drops where
- [Configuration and Commands](wiki:Configuration and Commands): settings, YAML files, commands
- [Gems and Sockets](wiki:Gems and Sockets): sockets, the Dvergr Chisel and the eleven gems
- [Rune Table](wiki:Rune Table): the table, essences, inheriting and trading trophies

Bugs and ideas: https://github.com/geraldjglasgow/ValheimMods/issues (name the mod and version).
