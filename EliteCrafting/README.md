# EliteCrafting

**Work in progress:** significant changes will come, including to the config, the YAML files and item data.

Runes and magic gear: creatures and chests drop runes; a rune clicked onto an item changes its rarity,
inscriptions or sockets.

## Features
- Rarities: Normal, Magic and Rare, named and coloured (below).
- Inscriptions: 174 magic properties; each kind of item rolls its own.
- Tiers: later biomes roll stronger inscriptions; T1 is the strongest.
- Runes: five, clicked onto an item from your inventory or an open chest (below).
- Essences: added to a rune at the Rune Table, one guarantees an inscription of its kind (below).
- Rune Table: holds runes and essences, trades trophies for essence.
- Inheriting: destroy an old magic item to hand one inscription on to a new one of its kind.
- Sockets: up to three, cut by the Dvergr Chisel, filled with gems that only bosses drop (below).
- Drops: creatures, bosses and chests drop runes; starred creatures and bosses also essence. Magic gear never drops.
- Elite Creatures Reborn: elites pay more, and a mutation decides the essence (`Elite rewards`).
- Salvage: with OpenKeep, salvaged Magic or Rare gear may give a rune back.
- Magic items on the ground glow under a beam of light.
- An API for other mods: PackPanel and Elite Creatures Pack join in.
- Every rune, inscription, command and file:
  [CLAUDE.md](https://github.com/geraldjglasgow/ValheimMods/blob/main/EliteCrafting/CLAUDE.md#player-reference).

## Rarities
- Normal: a plain item, no inscriptions.
- Magic (green): two inscriptions, one prefix and one suffix.
- Rare (blue): three inscriptions, at most two prefixes and two suffixes.

## Runes
- Awakening: makes a Normal item Magic with two inscriptions.
- Recasting: replaces every inscription on a Magic or Rare item with new ones.
- Ascension: makes a Magic item Rare, keeping both and adding a third.
- Tempering: rolls one inscription's tier and value again and keeps the better.
- Sealed: a gamble (nothing, one more inscription, or a wild reroll), then sealed for good.

## Essences
Each guarantees one new inscription of its kind; which one, and how strong, is chance.
- Might: damage, critical hits, stagger, summons.
- Elements: fire, frost, lightning, poison and spirit damage; resistances.
- Guard: armour, health, blocking, life leech.
- Swiftness: attack speed, stamina, eitr, movement.
- Fortune: skills, gathering, food and meads, loot, durability.

## Gems
A gem's stat depends on the item (weapon, staff, or armour and shield); a full item's gem can be replaced.
- Surtr's, Ymir's, Thor's, Nidhogg's, Hel's: an element's damage, staff bonus or resistance.
- Tyr's: physical damage, summon damage, less stagger.
- Freyja's, Odin's, Skadi's: health, eitr or stamina.
- Heimdall's: critical hits, cast speed, avoiding hits.
- Sleipnir's: movement speed, armour, shields and backpacks only.

## Install
Needed on the server and every client, same version. Install with r2modman or the Thunderstore app, or put
`EliteCrafting.dll` in `BepInEx/plugins`. Uninstalling deletes runes, essences and gems; magic gear turns plain until reinstalled.
Mods that make weapons or armor stackable can merge magic items and lose inscriptions.

## Configuration
`BepInEx/config/com.EliteCrafting.cfg` and the `EliteCrafting_*.yml` files. Every setting is described in the file
and applies without a restart; the server's values bind every player (`Lock Configuration`). Console: `ecraft help`.

## Links
Discord: https://discord.gg/Q2sMPGQ4T3

Bugs and ideas: https://github.com/geraldjglasgow/ValheimMods/issues (name the mod and version). Licence: GPL-3.0.

## Shout outs
- The BepInEx and Harmony teams, for the tools every Valheim mod stands on.
- Iron Gate Studio, for Valheim.
- Thunderstore, for hosting this page.
- The Valheim modding community, for the hard work and dedication that keeps enhancing an already great game.
- Every modder who keeps their mods open source so others can collaborate, learn and build on them.
