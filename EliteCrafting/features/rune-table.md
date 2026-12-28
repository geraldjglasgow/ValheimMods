# The Rune Table

User decision 2026-10-06: a crafting station that holds every rune and applies runes to gear, an essence choosing what
they add. About the size of the workbench, the game's look and feel, working with and without PackPanel. Reworked on
2026-12-25 (user decision, "do all of this stuff" on the proposal of that day): five essences named for what they do,
essence for every rune that rolls, the Tempering Rune, inheriting, trophies traded for an essence. One setting
(`2 - Runes` / `Rune Table`, synced, default on); every number below is a constant unless it names a YAML key.

## 1. What the player sees

A table built with the hammer at a workbench. Use it (E) and the inventory screen opens with the Rune Table's window
where the crafting panel normally is: the same frame, tabs, list, description, requirement slots and button, so it reads
as one of the game's stations. Four tabs:

| Tab | List (left) | Right side | Button |
|---|---|---|---|
| Inscribe | your gear that runes can change (inventory order) | the piece and its inscriptions, the five runes and the five essences the table holds, the cost; Store all under the name | Inscribe |
| Sockets (hidden while `Gems and sockets` is off) | your gear that takes sockets | the piece, its sockets and gems, the chisel and gems, what the chosen stone does here (sockets.md section 6) | Cut socket / Set gem |
| Inherit | your magic gear that is not sealed | the old item, its inscriptions as pills to pick one, the plain items you carry that can receive it, the cost | Inherit |
| Trade | the trophies you carry that the table takes, with counts, then Raw Essence | what one is worth, the five essences to choose from; Trade all trophies under the name | Trade (Shift: all of that kind) |

Every hover text in the window shows in a box beside what is hovered, to its right or, without room there, its left
(`HoverBox` with a `TipHover` per element, never the game's `UITooltip`, which follows the pointer). The rows have none.

A use at the table (a rune, the chisel, a gem, inheriting) plays for every client near it: the game's skill level-up chime,
heard near the table only (`TableSound`), and a vortex in the stone's colour rising from the slab's middle glyph
(`TableCast`, `TableVortex`, bundle `ecf_tablefx`); the owner's payment counts the use in the ZDO (`ecf_rt_cast`,
`ecf_rt_cast_stone`), so no RPC is sent. Inheriting uses the Awakening Rune's colour.

The window closes with the inventory screen (Esc, Tab, E, death), when the player walks more than 4 m away, when the
table is destroyed or its ownership is lost, or when the setting is turned off.

## 2. The piece

`ECF_RuneTable`: a copy of the game's workbench (`piece_workbench`: placement, wear, sounds, wood material, health)
without its crafting station or area marker, wearing the table's own model from the embedded bundle `ecf_runetable`
(ValheimAssets `Assets/Props/RuneTable`; without the bundle it keeps the workbench's look). Hammer, Crafting tab, needs
a workbench nearby. Cost: 10 Wood, 10 Stone, 5 Greydwarf eye (all recovered on deconstruction). Registered on every peer
before ZNetScene.Awake, whether the setting is on or not, so built tables always load; the setting only adds it to or
removes it from the hammer and refuses the use key.

What it holds shows on it, drawn by every client from the ZDO:

- The back shelf stands one tablet per rune it holds on the middle five of its seven anchors (`TableShelf`).
- The offering bowl fills with a pale glowing surface, a step for every 10 essences of any kind, full at 100 (`TableBowl`),
  with a cloud chamber of thin cyan tracks over it (`BowlChamber`, effect `ecf_essence_chamber`).
- One gem of each kind it holds lies on the free end of the top (`TableGems`).

## 3. Essences

Five, named for what they give (they replaced Beast, Stone, Elemental, Spirit and Grave, which were sorted by theme: on a
bow two of them had two inscriptions, on armour one had none). An inscription belongs to exactly one (YAML `essence`; one
that names none goes by its category: offense Might, defense Guard, utility Fortune).

| Essence | Icon | Its inscriptions |
|---|---|---|
| Might | crossed sword and bow | damage, critical hits, stagger, summons |
| Elements | cracked stone mask | elemental damage and resistances |
| Guard | banded shield | armour, health, blocking, life leech |
| Swiftness | swirling orb | attack speed, stamina, eitr, movement |
| Fortune | stacked coins | skills, gathering, food, loot, durability |

**Offered** (`Rolling/EssenceReach`): an essence can be added to an item only when at least 4 of its inscriptions can roll
on the item's class at its level, whatever the item holds now; otherwise it is grey and refuses (`essence_too_few`). So a
choice always leaves the result to chance.

**Items** (`EssenceItems`, prefabs `ECF_Essence<Kind>`): copies of the game's Wisp without its mist clearing, tinted, stack
100, weight 0.1, teleportable. They come from:

- **Creatures with stars or a mutation, and bosses** (drops.md section 15).
- **Trophies** on the Trade tab (`TrophyYields`): essences of the kind you pick, half the biome's number rounded up (1 Meadows
  ... 4 Deep North), so about two trophies of an item's own biome pay one use on it. A boss trophy gives twice its biome's
  number (Eikthyr 2 ... the Fader 14); Trade all trophies leaves it alone, since it also unlocks a Forsaken power.

**Raw Essence** (`ECF_Essence`) is the one essence there was before: held stacks, an old table's pool and what Elite
Creatures Reborn's arena still pays. Five trade for one essence of any kind (it once bought a tenth of an item level).

## 4. Inscribing

A press runs exactly what clicking a rune onto the item runs (`StonePipeline`, `ConfirmGate`, `StoneCommit`), with the
table as the payer (`IRuneSupply`, `TableSupply`): everything from the table's store only. Carried stones are used the
normal way, clicked onto an item.

**An essence** works with every rune that rolls inscriptions: Awakening, Recasting, Ascension (`TableIcons.Steers`: verbs
`promote` and `reroll`). It costs one of its kind per item level (1 Meadows ... 8 Deep North). The first inscription the
rune draws is then one of the essence's own (`RollContext.Essence`, `AffixDraw`), the rest come from the whole pool. Which
one, its tier and its value stay chance. Under the text its candidates show as pills in the essence's colour, exactly
the ones the guaranteed draw picks from (`EssencePills`); hovering one shows its line at its best here, the range and
tiers this item level rolls, and prefix or suffix. A carried rune clicked onto an item always rolls plain.

**The Tempering Rune** shows the item's own inscriptions as pills instead (`LinePills`, `PillClick`); the picked one is
bright, one already at its best here faded. A pick that reaches its best leaves nothing picked and the button grey
(`TemperOps.Pick`), so pressing on never spends a rune on a line the player did not choose. Its verb is stones.md section 9.

Refusals are the runes' own, plus "not enough essence in the table", "has too little to give this item" and "the table is
no longer in your hands". A button is greyed only when its press would be refused (`TableUse.Works`, the press's own dry
run).

## 5. Inheriting

An old item is destroyed to hand one of its inscriptions on (`Inheritance`, `Rolling/InheritOps`). Valheim replaces gear
every biome; this carries a piece of the old one over.

- **Old item**: Magic or Rare, not sealed, not worn, in your own inventory.
- **New item**: plain (Normal), the same item class, at least the old one's item level.
- The new item becomes Magic with the picked inscription exactly as it was (tier and value) and one fresh one, within
  Magic's one prefix and one suffix. Its own sockets and gems stay. The Tempering Rune can then raise the inherited line
  to the new item's level.
- An inscription the new item cannot hold (`requires`, dormant, orphaned) cannot be picked.
- Costs the inscription's own essence, one per item level of the new item. No rune.
- The old item goes with its other inscriptions, sockets and gems, so it asks first the way the Sealed Rune does
  (`Confirm destructive runes`: hold Shift, a dialog, or not at all).
- The write has the reason `inherit` for the API's item-changed listeners.

## 6. Storage and multiplayer

The table's ZDO holds an int per rune, chisel and gem (`ecf_rt_rune_<id>`), one per essence (`ecf_rt_essence_<id>`) and an
old table's Raw Essence (`ecf_rt_essence`). The use key asks the ZDO owner (`ECF_RT_Open`); unless that machine has it open
for someone else, the owner hands ownership to the asker and answers yes (`ECF_RT_Opened`), as the game's chests do. Every
write happens on the opener's machine while it owns the ZDO; the window waits up to 5 s for the ownership to arrive from
the server and closes if it is lost. A second player gets the game's "in use" message. Items move only between the opener's
own inventory and the table's ZDO.

In: Store all, or Ctrl + click on one stack in the player's inventory (`TableCtrlClick`, before OpenKeep's Route Modifier).
Out: Shift + click on a stone or an essence opens the game's split dialog (`TableSplit`) and takes that many, as many as
fit. When the table is destroyed or taken down, its owner drops everything it holds beside it in full stacks (`RuneStash`,
`WearNTear.m_onDestroyed`).

## 7. The window

Made the first time a table opens on an inventory screen, as a copy of the crafting panel (`Window/PanelBuilder`):
`Darken`, `Bkg` (with whatever a UI mod put in it, PackPanel's timber included), `topic`, one tab, the recipe list,
`Decription` with its icon, name, text, requirement slots, craft button and small style button. Everything else is removed,
and so are UI groups, gamepad hooks, hold triggers, localizers and layout groups. `TabStrip` copies the tab four times and
narrows them together when they would run past the panel. `PanelLayout` lifts the list level with the description, and puts
two labelled rows of small requirement-slot copies between the text and the button's row; `PillStrip` takes the bottom of
the text. Shown as the last child of the crafting panel, filling it, the panel's own parts at alpha 0 without clicks
(`CraftingCover`), so the inventory's show and hide animations slide it with the other panels. Mouse and keyboard; the
gamepad can close it but not drive it yet.

## 8. Test checklist (2026-12-25 rework)

The rolls behind it are checked offline (every class and level: the guarantee, tempering and its pick, inheriting, the drops).
Ticked: seen in game on 2026-12-25 in single player, without PackPanel or Elite Creatures Reborn, driven through DevBridge.

- [x] The four tabs fit the panel and read well.
- [ ] The same with PackPanel; the Sockets tab off leaves no gap.
- [x] Awakening with Might, Ascension with Elements, Recasting a Rare with Guard: one new line is its own; the cost leaves the table.
- [ ] The same with Swiftness and Fortune, and Recasting a Magic item.
- [x] An essence with too little to give the item is grey (Fortune on a sword); so are all with the Tempering Rune.
- [x] Tempering at the table: press again and again; the message says what was rolled, short enough to stay off the window.
- [ ] The picked line reaches its best: nothing is picked, the button is grey, a click on another line goes on.
- [x] Tempering by clicking a carried rune: the popup asks per line, the last one first next time; one candidate asks nothing.
- [x] Inherit: Shift asked for; the old item is gone, the new one Magic with the line and a new one.
- [ ] Inherit: a worn old item refuses.
- [x] Trade one, Shift all, Raw Essence 5 for 1 from the inventory.
- [ ] Trade all trophies (boss trophies left); Raw Essence from an old table's pool.
- [x] A pickaxe becomes Magic.
- [x] A two-star greydwarf killed with a sword drops a rune and an essence.
- [ ] Boss drops, and the share of starred creatures that pay; with Elite Creatures Reborn, the mutation picks the kind.
- [x] Inscriptions on carried items are there after a save and a restart of the game.
- [ ] The table's runes and essences after a save and a restart.
- [ ] Essence items: name, icon and glow of each kind on the ground, in a chest and after a relog.
- [ ] A table from 0.11: its essence is still there as Raw Essence, its runes too; taken down, everything drops.
- [ ] Dedicated server: two players, "in use", values after a restart; essence from a starred creature another player owns.
