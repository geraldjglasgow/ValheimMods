# Storage

The storage crates (2026-11-02) and the sea chests (2026-12-25, the user's words: "wood, bronze, iron, silver chests", with
the whole mod "more powerful as you go on"). Every one is a copy of the game's `piece_chest_wood` (its Container, whose
items the game keeps in the ZDO, its placement, wards, wear and sounds) at a workbench, its recipe given back when
removed; built on land or on a launched ship, which it then rides; lifted by the cargo crane and carried by the game's
cart (`Crane/CRANE.md`). In the hammer after the cannons, in the build menu under Broadside's entry and the game's Storage
filter.

## The sea chests

| Piece | Slots | Size (m, long x deep x tall) | Recipe | Health | Dropped from a crane | Perks |
| --- | --- | --- | --- | --- | --- | --- |
| `BS_crate_sea_wood` "Wooden sea chest" | 5 x 2 | 0.68 x 0.44 x 0.36 | 10 `Wood`, 4 `LeatherScraps` | 250 | 2 m | low, another stacks on its lid |
| `BS_crate_sea_bronze` "Bronze sea chest" | 5 x 4 | 0.86 x 0.52 x 0.48 | 8 `FineWood`, 2 `Bronze`, 2 `LeatherScraps` | 500 | 6 m | |
| `BS_crate_sea_iron` "Iron sea chest" | 6 x 4 | 0.94 x 0.58 x 0.55 | 10 `ElderBark`, 3 `Iron` | 900 | 10 m | floats free of a wreck; no rain wear |
| `BS_crate_sea_silver` "Silver sea chest" | 8 x 4 | 1.06 x 0.60 x 0.59 | 14 `FineWood`, 4 `Silver` | 1300 | any | and locks to a crew |
| `BS_crate_sea_blackmetal` "Black metal sea chest" | 8 x 5 | 1.14 x 0.66 x 0.62 | 14 `FineWood`, 6 `BlackMetal`, 4 `Tar` | 1800 | any | the same |
| `BS_crate_sea_flametal` "Flametal sea chest" | 8 x 5 | 1.20 x 0.68 x 0.67 | 16 `Blackwood`, 4 `FlametalNew` | 2500 | any | and fire, ash and lava leave it alone |
| `BS_crate_sea_gold` "Bloodgold sea chest" | 8 x 6 | 1.32 x 0.70 x 0.72 | 18 `Frostwood`, 6 `Gold` | 3500 | any | the same |

- **The lid** opens on its hinge while someone has it open, 62 to 72 degrees: as far as it can without going back past the
  plinth, so a chest flush against a cabin wall opens. The game's container window scrolls past the rows it shows; its grid
  is made for any size (checked in `InventoryGrid.UpdateGui` and `ResetView`; the game's wardrobe holds 50).
- **Snug placing** (`KwChestSnug`, on the placing player's game): brought within 0.45 m of its place by another sea chest it
  stands plinth to plinth with it, backs in line and turned as that one is (so a row is straight on a deck whatever way
  the ship lies), back to back with it, or on its lid when both are the wooden one; else, with a wall within 0.3 m behind
  its back, flat against that. Shift (the game's alternate placement) places it free; the game's snap keys step through its
  ends, back, foot and lid, which meet only another sea chest's.
- **Floating free** (iron and up): when its ship sinks or is destroyed, the chest is not broken. It comes up to the surface
  over where it stood, clear of the others, stays there on the waves (it never drifts) with everything in it, and can be
  opened, lifted or removed. In water too shallow to float it, it settles on the bottom. Players within 60 m are told. The
  wooden and bronze ones, and the crates, still break and spill. A ship broken up with the hammer still puts every chest's
  recipe and goods into its floating cargo crates, locked ones too.
- **Crew lock** (silver and up): Shift+E by its builder or an admin locks it to its builder, the players aboard its ship at
  that moment (on land, within 6 m) and his party then (the Party mod, if installed); Shift+E again unlocks it, and locking
  again takes the crew afresh. Anyone else is refused with the game's words, by its own access check, so mods that craft or
  stack from chests are too; the hover tells who it is locked to; the hammer removes it only for its builder or an admin.
  Wards come first, as the game has them. On the game's cart Shift+E unloads it, as any crate. It can still be lifted by a
  crane, and broken by blows.

## Code

- `KwCrates` makes every one from `Defs` (`KwCrateDef`: slots, recipe, perks), the crates first, then `KwSeaChests.Defs`.
  Crates: `KwCrateModel` (bundles), `KwCrateCoat`, `KwCratePattern`, `KwCrateMarks` (the slatted ones' marks). All:
  `KwCrateLid`, `KwCrateHammer`, and the crane's `KwCrate`, `KwCrateLook`.
- A sea chest is made in code from its measures: `KwChestSpec` (plain data and the figures drawn from it),
  `KwChestWood` and `KwChestIrons` (the shapes), `KwChestPen` (closed, one-sided solids) into `KwChestMesh`,
  `KwChestLooks` (the game's own materials; tarred boards a dark copy of the plank wood; bloodgold `BloodGoldBar_mat` from
  `bar_gold_stack`, timberwood `frostwood_mat` from the first building piece of that wood, each with a fallback and one
  warning), `KwChestModel` (put on the prefab; raise its `Stamp` when the look changes, so kept icons are drawn again).
- Perks: `KwChestPerks` (health, weather, fire), `KwChestAfloat` + `KwChestSpread`, `KwCrewLock` + `KwCrewList` +
  `KwCrewGather` + `KwCrewPatches`; the drop is read by `Crane/KwCrateBreak`.
- Placing: `KwChestSnug` + `KwChestBeside` (plain arithmetic), `KwChestSnaps`.

## Identity

- ZDO: `bs_chest_crew` (a string, `crew1|id:name|...`; empty or missing: not locked), and the crates' `bs_crate_seed`.
- RPCs, each to the chest's owner: `BS_Chest_Free` (`Vector3`, `float`: float free at this spot), `BS_Chest_Lock` (`string`: the
  crew, or "" to unlock).
- Patches: `Container.CheckAccess`, `Container.GetHoverText`, `Piece.CanBeRemoved` (postfixes), `Container.Interact` (prefix,
  after the crane's and the cart's), `Player.UpdatePlacementGhost` (postfix), `Player.FindClosestSnapPoints` (prefix, only for
  a sea chest in hand).

## Multiplayer

- The prefabs, their box, lid pivot, snap points and perks are the same on every peer; a dedicated server makes no mesh.
- Floating free: the wrecked ship's owner finds the spots and calls each chest's owner, who clears the ship's record and
  writes the place and `kwc_afloat`; every screen draws it from that. If the call is lost, the chest is an ordinary free
  crate once its ship is gone, which settles or floats by itself within seconds.
- The lock: the locking player's game gathers the crew and the chest's owner writes it. Every peer reads the ZDO, so the
  opener's game refuses first and the owner again. The owner takes the asking game's word that it may lock, as the game
  does for its own chests. A locked chest does not wear on a game whose player may not remove it (the game's own rule for
  pieces that cannot be removed).

Tried in game 2026-12-28: a ship destroyed with a wooden and a bloodgold chest aboard: the wooden one broke and spilled, the
bloodgold one floated with everything in it and opened; the crew lock set and told on the hover (one player).

## Not checked yet

Compiled, and checked offline (every mesh closed and facing out, everything inside the plinth's footprint, the lid clear of
the body and of a wall through its swing, the cart's cells, the crew list, the spread and the snug places). Not yet seen in
game: the materials on these shapes (timberwood's above all) and the icons, the lid seen by a second player, 5 and 6 rows in
the window, snug placing on a heeling ship, a wreck with chests owned by two players, the rise from a sunk hull, the lock
with a stranger, a party and an admin, a locked chest on the cart, the sling round a domed lid, a crate set down in a hold.
