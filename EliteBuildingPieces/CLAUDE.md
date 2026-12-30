# CLAUDE.md - EliteBuildingPieces

New building pieces for the hammer, each a copy of the closest game piece. The core wood set wears models from
`../ValheimAssets`; every set since is shaped in code (the kit, below) and wears the game's own materials. Required on the
server and every client (the pieces are networked prefabs).

## The kit (`src/Kit`) and its sets (`src/Sets`, made 2026-12-25)

One `PieceSet` a folder, one .cfg switch each; `PieceSets` lists them. How each works is in `features/<set>.md`.

| Section | Set | Pieces |
| --- | --- | --- |
| 2. Darkwood | `Darkwood` | walls, gables both ways up, floors, stairs, door, window |
| 3. Log House | `LogHouse` | log walls, corner, gables, floors, window, palisade walkway and ladder |
| 4. Stone Castle | `Castle` | battlements, arrow slit, gables, round tower (wall, battlement, floor, spiral stair), portcullis, winch |
| 5. Crystal Windows | `Crystal` | 1x1, 1x2, 2x2 and round windows in two woods, skylights |
| 6. Timberwood | `Timberwood` | half and quarter wall, window, door, floors |
| 7. Bridges and Wheels | `Crossings` | rope bridge posts (and the bridge they hang), waterwheel |
| 8. Fireplaces | `Hearthside` | fireplace, chimney sections, iron flue, log basket |
| 9. Hidden Doors | `Hidden` | bookcase, bookcase door, stone door |
| 10. Furnishings | `Furnishing` | weapon rack, bookshelf, pantry shelves, chandeliers, mead barrel rack |
| 11. Monuments | `Monuments` | runestone, waystone, plinth, a statue of each boss |
| 12. Wood Basics | `WoodBasics` | every basic shape in every wood that lacked it: walls, gables, floors, beams, stairs, ladders, parapets, fences |
| 13. Stone Basics | `StoneBasics` | the same for stone, black marble and grausten |
| 14. Round Towers | `Rounds` | spiral stairs both ways, round walls, floors, battlements, cone and dome roofs |
| 15. Doors | `Doors` | small, large and double doors, shuttered windows, round door, trapdoor, livestock gate |
| 16. Windows and Greenhouses | `Glazing` | crystal windows and skylights in every material, stained glass, bay and dormer, greenhouse pieces |
| 17. Roofs | `Roofing` | 26, 45 and 67 degree roofs with ridges and corners, turf roofs |
| 18. Metalwork | `Metalwork` | grates, gateways, gates, bars, railings, braziers, chandeliers, torches, lanterns, flues in seven metals |
| 19. Castle Works | `Defences` | overhanging battlement, tar cauldron, alarm bell, secret levers, bridge arches |
| 20. Land and Water | `Grounds` | well, fountain, raised bed, rope ferry, zip line, tree platforms |
| 21. Houses and Trade | `Town` | balcony, lift, market stall, sundial, moon dial |
| 22. Diagonals | `Diagonals` | walls, half walls, beams, lintels, floors and roofs for cut corners |
| 23. Garden | `Garden` | hedge, corner, end and arch, trellises, pergola, stepping stones |
| 24. Turf Houses | `TurfHouses` | turf walls, corners, gables, doorway, window |
| 25. Ship Roofs | `ShipRoofs` | hull, smoke opening, bow, stem, curl: a longship over a hall 6 m wide |
| 26. Carved Wood | `CarvedWood` | posts, beams, panels, four beast heads; the interlace routine other sets use |
| 27. Stave Church | `StaveChurch` | skirt roofs, doorway, gallery, cross brace, spire, ridge turret |
| 28. Wattle | `Wattle` | walls, window, gables, fence, gate |
| 29. Foundations | `Foundations` | fieldstone footings and corners, footing stone, retaining walls |
| 30. Columns and Vaults | `Vaults` | round and square columns, cross, barrel and half vault, end wall |
| 31. Rib Arches | `RibArches` | half arches for 26 and 45 degree roofs, post, spine, jaw gateway |
| 32. Saga Stones | `SagaStones` | picture blocks, borders; a boss' block shows once its trophy was held |

1,515 pieces, 404 entries in the hammer. Sets 12 to 21 are of 0.4.0, 22 to 32 and the lengths, stair rails and roof finishers of 0.5.0 (they have no
`features/<set>.md`; the reasons are in the commit messages). What does not fit well enough yet is in `TODO.md`.

- **Materials.** `Tier` (seven woods, three stones) and `Metal` (seven) say what a material costs, where it is worked, its health, hold and
  the game piece whose damage rules, weathering and sounds it takes (`Traits`). `Timber` and `Mason` say how it looks. `Shaped.Wood`, `.Stone` and
  `.InMetal` make one shape in many materials: `EBP_<Shape>_<Material>`, named by two words ("Finewood" + "wall 2x2").
- **Families** (`Kit/Families`): the build menu shows one entry a shape and a key (Y, Shift+Y back) switches its material, for every shape of the same stuff
  at once. Only the menu's lists are narrowed; the hammer's table keeps every piece, so copying, favourites and the material tabs
  work on each. Finding a material gives one message, not one a shape. Released pieces join by `Shaped.Joined`.
- **Health** goes by material, not by biome or size, as in the game (grausten alone by size): doors half as much again, gates and grates the
  metal's own (copper 1000 to bloodgold 3500), bars half, small lights a tenth.
- **Icons** are kept in `BepInEx/cache/EliteBuildingPieces.Icons` under a stamp of the shape (`PieceStamp`); only a changed piece is rendered again.
- **Symmetry** (user, 2026-12-28): what can look the same from both sides does. Mirror stones (a negative size in `Masonry.Block`), do not turn them.

- **`PieceDef`**: a piece as data: prefab name (a save key), the game piece it copies (choose it by what it does: Door,
  Container, Fireplace, Sign), words, cost, station, place in the hammer, the shape, the game piece's children to keep,
  and `Dress` (what the copy gets beyond that, once, on the prefab).
- **`Shape`** (`Kit/Shapes`): timbers, logs, swept and turned work, planes cut from blocks (`Solid`), the game's own meshes
  as they are (`Borrow`) or in another material (`Carve`), colliders, snap points, moving parts (`Node`). Plain arithmetic
  only, no native Unity calls: the same code runs outside the game to draw previews. Random choices are seeded by the
  piece's name, so every peer builds the same.
- **`Look`, `Swatch`**: the game's materials by the prefab that wears them, and where in their textures each kind of timber or
  stone lies, measured from the game's pieces. No game art is shipped.
- **`PiecePrefabs`** builds them all before `ZNetScene.Awake` registers them, switched on or not, so built pieces always load.
  `PieceModel` puts the shape on the copy (a new and a worn look) and gives each moving part a kinematic body, as the
  game's door leaves have. `PieceHammer` prices them and puts them in. Icons: the PieceIcons library.

Rules learned making them:

- **No prefab name may start with another one's** where both can stand on the same spot, turned the same: the game does not place
  one there whose name the other's starts with (`Player.IsOverlappingOtherPiece`). `EBP_TowerWall` and its materials are harmless.
- Borrow only from prefabs in `ZNetScene`'s list (not location parts such as runestones), and only readable meshes.
- **A piece is weighed from its pivot.** With the pivot at the foot that point lies on the piece below, which the game then
  does not see as below: stone loses all its hold and falls within a second. `PieceModel.Weigh` raises
  `WearNTear.m_comOffset` for such pieces; a set's Dress may set a better one. Every piece was worked through the game's
  support formula on a floor of its kind (2026-12-25).
- **A prefab that fails to build is still registered** (`PieceDef.Whole` false, not in the hammer): a server deletes placed
  pieces, and what they hold, whose prefab is missing. Costs are set for switched off sets too, or their pieces would
  give back the copied game piece's materials.
- The front is -z (the player who has just placed it unturned looks along +z).
- Several sets patch `Door.SetState` and `ZNetScene.Awake`: each patch acts on its own component only.

## Core wood (section `1. Core Wood`, switch `Core Wood Pieces`, on)

| Prefab (save key) | Copies | Bundle (workshop source) | Cost | Health |
| --- | --- | --- | --- | --- |
| `EBP_CoreWoodWall` | `stake_wall` | `va_corewoodwall_v002` (`Assets/Props/CoreWoodWall/v002`) | 4 RoundLog | stakewall's (1000) |
| `EBP_CoreWoodWallLarge` | `stake_wall` | `va_corewoodwall_double_v003` (`CoreWoodWall/Variants/DoubleWidth_v003`) | 8 RoundLog | 2x stakewall |
| `EBP_CoreWoodDoor` | `wood_gate` | `va_corewoodgate_single_v002` (`Assets/Props/CoreWoodGate/v002/Single`) | 6 RoundLog | wood gate's (400) |
| `EBP_CoreWoodDoubleDoor` | `wood_gate` | `va_corewoodgate_double_v002` (`CoreWoodGate/v002/Double`) | 12 RoundLog | 2x wood gate |

All four sit in the hammer's Building tab right after the wood gate, at the workbench (the base pieces' station).

- **Model** (`CoreWood/CoreWoodModel.cs`): the base piece's children, root renderers, colliders and LOD group are
  stripped; the bundle prefab goes in as child `corewood`; every renderer wears the game's `logwall` material from
  `wood_wall_log` whole (the models are UV-mapped onto the game's core wood atlas). `WearNTear.m_new/m_worn/m_broken`
  point at the model, `m_wet` and `m_fragmentRoots` are cleared (the stakewall's fragment roots were its stripped
  models). The bundle's own Animator is destroyed. The walls' `col_box_*` come mirrored from Blender (negative scale,
  which BoxCollider ignores: the walls found no ground and broke a second after placing); `Unmirror` makes the scale
  positive and mirrors the centre. Icons: the bundles' `<bundle>_icon` sprites, rendered by
  `ValheimAssets/Assets/Props/CoreWoodWall/icons.py` (the first in-game renders were empty).
- **Snap points** (`CoreWood/CoreWoodSnaps.cs`): the bundle anchors `snap_*` move to the piece root (the game reads
  only direct children), tagged `snappoint`, inactive, named `$hud_snappoint_bottom N` / `$hud_snappoint_mid N` like
  the stakewall's. 2 m pieces: x = -1, 1 at y = 0 and 2 (the stakewall's); 4 m pieces also the middle. The walls'
  `col_box_wall_01` (the stakewall's slanted brace collider) is tagged `leaky` like the game's.
- **Doors** (`CoreWood/GateSwing.cs`): the game's `Door` and the wood gate's root Animator (`door_animator`) stay, so
  use, keys, ward check, sounds, the ZDO state and the use timing are the game's. The animator binds nothing on our
  model; a `Door.SetState` postfix hands the state to `GateSwing`, which turns `door_left` (-1) and `door_right` (+1)
  to state x 100 degrees about Y in 0.7 s: state 1 opens towards +Z, away from a user behind the door. Runs on every
  peer, the dedicated server included (the leaves carry colliders); off between swings; snaps on first state.

- **One wall line** (`CoreWood/WallLine.cs`): the 4 m pieces are exactly two 2 m walls side by side (end posts at
  x = -1.806 and 1.803 like the walls'; the double door's leaves meet at 0). A `Player.IsOverlappingOtherPiece`
  postfix treats `stake_wall` and the four pieces as one family by footprint: none snaps onto a family piece's line and
  course overlapping it along the line (the game alone only stops the same prefab at the same spot, so a stakewall
  snapped into a core wood wall).

Words: every player-facing word is in `EliteBuildingPieces/translations/English.yml`, read by the workspace's
Translations library (`Translations.Lang.Install` in `Plugin.Awake`, before the modules); a translation is that file
copied as `EliteBuildingPieces.translations.<Language>.yml`. Keys `ebp_corewood_wall`, `_wall_large`, `_door`,
`_door_double`, each with `_desc`; `CoreWoodPiece.Word` holds the key and the prefabs carry `$` tokens
(`Lang.Token`), so the game translates them at display time. Never translate prefab names or config keys.
Patched: `ZNetScene.Awake` (prefix: build and add prefabs; postfix: hammer), `ObjectDB.Awake` (postfix, last: hammer),
`Door.SetState` (postfix), `Player.IsOverlappingOtherPiece` (postfix); the Translations library adds its own postfix on
`Localization.SetupLanguage` (the words).

## Checked in game (2026-12-28, single player, through DevBridge)

All 85 pieces are made with their own icons and stand, stone ones on stone floors. Worked: doors and shutters, portcullis
and winch, both hidden doors, the weapon rack (hang, take, broken full), the pantry's food, the fireplace with a chimney
(also with the flue shut), chandeliers, the runestone's words, the rope bridge (hung, crossed, taken down, refunded), the
waterwheel with a windmill in no wind, a cottage and a two storey round tower climbed to the top, leaving and coming back
to the world, a statue's refund with its set switched off.

## Seen in the game (2026-12-30, single player, through DevBridge)

All 1,508 pieces but the rib arches and the two tree platforms were set down in rows, stood, and gave no error; a castle, a monastery, a village, a farm, a harbour and
seven homesteads were built of them. Placed by script: snapping by hand, use, wear and a server were not tried.

## Not checked yet

The rib arches in the game. The use of everything in sets 12 to 21, the material key and the new health values: each set's
`features/<set>.md` ends with what to try. Known only from pictures, the game's support formula and its code.

A dedicated server and a second player (the rack used by two at once, a bridge owned by another, hidden doors seen by a
stranger), rain on the skylights, damage and fragments, the Ashlands' fire at the fireplace, placing and snapping by hand.

The core wood set, as noted when it was made:

Never run in game (2026-10-08): placement and snapping against stakewalls and each other, collisions, the leaves'
swing direction, the double door's centre, hover text, wear/destruction fragments, a dedicated server. No
`thunderstore/icon.png` yet.
