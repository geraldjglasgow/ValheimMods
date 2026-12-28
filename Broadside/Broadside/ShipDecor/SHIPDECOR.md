# Ship decorations (`ShipDecor/`)

The user, 2026-12-25: "I want to have players have the ability to decorate ships well" and "do all of the decoration things".
Decorations are built on a launched ship and sail with it, and Broadside has a set of its own, made in code.

## How it plays

- **What rides.** `Ships` / `AllowDecorationsOnShips` (synced, true): the game's and other mods' furniture, rugs, banners,
  lights, signs, item and armour stands, pots, chairs, tables and carvings are built aboard. Refused: structure (floors,
  walls, roofs, beams, stairs, doors), stations and their extensions, smelters, portals, wards, defences, beds, chests (there
  are the storage crates), anything that moves, floats or works the ground. A fire the game keeps off wood stays off the deck.
  `AllowBuildingOnShips` still means any piece. `BS_deco_` and `BS_aboard_` ride whatever the settings.
- **Told by what a piece is** (`KwDecorationRules`): its build menu flags, its tab when it has none, its components. No names
  of the game's pieces. Broadside's dockside decorations that belong aboard are listed there by id; a new one is added there.
- **Placing.** A `BS_deco_` ghost snaps to what it belongs on (`KwDecoMount`): a deck, floor or table (square to the ship), a
  railing's top (facing inboard, a quarter turn a wheel step), a mast (plumb, one of eight ways) or post, a wall (flat on it;
  a shelf level), a ceiling or square yard, a hull's outside. Elsewhere it is red and says what to aim at. Shift places
  freely. Any other decoration aboard turns by steps from the ship's heading and stands upright on the deck. On land a floor
  piece is placed as any of the game's.
- **Lights** burn from dusk to dawn, cast no shadow, keep the game's light limit. Hanging and mast lanterns swing with the ship.
- **The desk** is a cartography table: the chart reads the shared map and opens your own, the ink writes to it.
- **The stove** cooks what the iron cooking station cooks, on wood of its own, and warms 4 m round it.
- **The awning** keeps rain off: its canopy is a roof to the game's cover check.
- Bunk, chairs, benches (two seats), weapon pegs (one item) and the bell are the game's (or the dockside's) own behaviour.

## Code map

- Rules: `KwDecorationRules` (+ `KwPieceFacts`), used by `Ships/KwShipRiderRules`; `KwDecoAboard` (seats, fires and areas aboard),
  `KwDecoDry` (a rider is never under water), both hooked from `KwShipRiders.Take` / `Drop`.
- Placing: `KwDecoSnap` (patches), `KwDecoAim` (the surface, spars and railings), `KwDecoPose` (the maths, plain data), `KwDecoWords`.
  `KwShipRiderAim.Take` lets a mast, which the game's ray passes, be the ship hit; `KwShipRiderGhost.Refuse` says why.
- The set: `KwDecoDef`, lists in `KwDecoLights`, `KwDecoCabin`, `KwDecoDeck`; `KwDecos` (made, registered), `KwDecoHammer`.
- Shapes, plain arithmetic in kit axes: `KwDecoDraft`, `KwDecoPen`, `KwDecoRound`, `KwDecoLook` + `KwDecoSwatch` (UVs), `KwDeco*Shapes`,
  `KwDecoFish`. `KwDecoModel` makes the prefab; `KwDecoLooks` and `KwDecoPaint` the materials.
- Behaviour: `KwDecoLamp`, `KwDecoMotion` (`KwDecoSwing`, `KwDecoCompass`), `KwDecoHold` (a lantern falls with its mast), `KwDecoFits`.
- A new decoration: a shape, a line in a list. Raise `KwDecos.Stamp` when a look changes, or the kept icons stay.

## Identity

- Prefabs `BS_deco_` + `lantern_hang_bronze`, `_iron`, `_silver`, `_gold`, `lantern_rail_bronze`, `_silver`, `lantern_stern_bronze`,
  `_gold`, `lantern_mast`, `lamp_table`, `desk`, `chair`, `bunk`, `messtable`, `messbench`, `washstand`, `globe`, `hourglass`, `shelf`,
  `hooks`, `weaponpegs`, `wallmap`, `carpet`, `stove`, `awning`, `deckbench`, `binnacle`, `shipbell`, `waterbutt`, `barrels`, `hawser`,
  `bucket`, `fishbasket`, `pinrack`, `fender`. Copies of `piece_table`, but `bed` (bunk), `piece_cartographytable` (desk),
  `itemstand` (pegs), `piece_cookingstation_iron` (stove).
- No ZDO keys or RPCs of its own: the riders' `kw_rider*`, the game components' own, `BS_dock_bell_ring` for the bell.
- Patches: `Player.UpdatePlacementGhost` (prefix, postfix, finalizer), `Player.PieceRayTest` (postfix, low), `WearNTear.IsUnderWater` (prefix).

## Multiplayer

Every prefab is made and registered on every peer, the dedicated server without meshes. What a piece holds or does is the
game's own networked state. Lamps, swinging and the compass are worked out on each screen from the shared clock and the ship as
drawn. A lantern falling with its mast is destroyed by its owner. Placing is local; the piece replicates as any rider.

## Aboard: what broke and what was done

- `Chair.m_inShip` off: sitting below the waterline counted as standing in water. Set on for riders.
- `Fireplace`: out when under the sea's level (a hold), lights fires round it in the Ashlands. Both stopped for riders.
- `EffectArea` keeps burning and no-monster bounds where they were made. Moved with the ship once a second.
- `WearNTear` wore furniture in a hold as if under water. A rider never is.
- Most furniture is kept out of water, so the placing ray stopped at the sea's surface over a hold. It passes it from aboard.
- Read and found to need nothing: `ItemStand`, `ArmorStand`, `Sign`, `MapTable`, pots, comfort, cover.

Tried in game 2026-12-28: all 35 built with real clicks on a ship afloat, on deck, cabin floor, walls, ceiling, table, railings,
mast and hull side; dismantled with the hammer; 42 pieces the same after a save and reload; lamps lit at night. A piece in front of
the aim (a lantern on the mast, the captain's wheel) is what the ghost lands on, as in the game. A fender hangs from the deck by
aiming at the edge of the ship's side.

## Not checked yet

Checked offline: the build; each mesh's size, triangles and outward faces, and a rendered contact sheet with the game's
textures; the rule against the 398 pieces of the game's hammer; the placing maths (108,000 checks). Never run in game: the
snapping on a sailing ship, masts and railings; materials under the game's light, the icons (35 rendered at the first
launch); lanterns lit and swinging; cooking, feeding and the warmth of the stove; the desk's map; sleeping in the bunk; sitting
poses and heights; rain under the awning; the bell; the compass; a lantern falling with a mast; other mods' furniture; two
players and a dedicated server; a ship with many decorations.
