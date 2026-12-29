# Roofs (section `17. Roofs`, switch `Roof Pieces`)

101 pieces, made 2026-12-28. Seen in offline pictures only, never run in the game.

| Shape (family) | Copies | Materials |
| --- | --- | --- |
| `Roof26`, `Roof67` | `wood_roof`, `wood_roof_67` | Finewood, CoreWood, Yggdrasil, Ashwood, Timberwood, Stone, Marble, Grausten |
| `Roof45` | `wood_roof_45` | the same but Grausten (the game has it) |
| `Ridge26`, `Ridge45`, `Ridge67` | `wood_roof_top`, `_45`, `_67` | all eight; the game has no grausten ridge |
| `RoofInner26`, `45`, `67` | `wood_roof_icorner`, `_45`, `_67` | as the slope |
| `RoofOuter26`, `45`, `67` | `wood_roof_ocorner`, `_45`, `_67` | as the slope |
| `EBP_TurfRoof`, `TurfRidge`, `TurfInner`, `TurfOuter` + `26`, `45` | the thatch piece of that shape | names of their own, no family |

Prefabs are `EBP_<Shape>_<Material>`. Cost: 2 units of the wood (4 Frostwood) as thatch, 5 of the stone as the game's grausten
roof, 3 wood for turf. Station, health and damage rules are the tier's; grausten roofs have 800 health as the game's.

## How it is built (`src/Sets/Roofing`)

- `RoofPitch`: the three slopes. All heights are measured out of the line of the snap points.
- `RoofPlane`: one flat side of a roof. A ridge, hip or valley is two of them, each cut off by the upright plane between them.
- `RoofShapes`: slope, ridge, inner and outer corner on the game's pivots, snap points and colliders.
- `RoofDeck`, `StoneDeck`: the underside (boards, rafter and purlin; flagstones and ribs; the game's grausten vault).
- `RoofCover`: rows that repeat with the tile, always an even number. The lowest row hangs 0.35 to 0.56 m over the tile below.
- `Shingles` and its kinds: `FineShakes`, `CharredShingles`, `PointedScales` (`WoodCovers.cs`), `RoughSlates`, `GraustenSlabs`
  (`StoneCovers.cs`), `TurfSods`. Not flat: `MarbleTiles`, `SplitLogCover`, `CurvedBoards`.
- `RoofSpine`: what covers a ridge, a hip or a valley, and the beam under it.
- No patches, no RPCs, no ZDO keys: a roof does nothing. Random choices come from the shape's seed.

## Decisions

- **Rain does not wear them.** The tiers take their damage rules from walls, which rain wears; the game's roofs are all exempt.
  `RoofDress` sets `m_noRoofWear` off and tags the colliders `roof`.
- **Stone and marble hold like grausten** (`Hung`, Ashstone). With their own hold a 6 m wide stone roof stands once finished, but
  a second row or a ridge resting on one side only falls while it is built (stone at every slope, marble at 67 degrees).
  By the game's formula with this hold, 6 and 10 m wide houses with 4 m walls stand at every slope.
  Known limit: a 67 degree stone ridge on one slope alone falls (88 of 100) when the walls stand half a metre out from the eave line.
  Finewood at 67 degrees falls at the ridge of a 10 m wide house without posts (9 of 10): it holds like plain wood.
- **Grausten lies 8 cm higher** than the rest: the heads of the game's grausten tiles stand that high.
- **Half shingles at a tile's sides** in every second row lie the same way on every tile, so the tiles do not show as a grid.
- **Turf** wears the materials of the game's unused `turf_roof`. Its grass gets a copy with a normal alpha cutoff: the game's is 1.0,
  which cuts away all but fully opaque pixels.
- Mesh corners: slopes 344 to 742, ridges 606 to 1,134, inner corners 466 to 836, outer corners 712 to 1,446. Most outer corners
  and some ridges are over the 900 asked for: they carry two sides, two eaves and a cap.

## To try in the game

- [ ] A hip roof with an inner corner in one wood and one stone: everything snaps, no gaps from above or inside.
- [ ] Ours beside and above thatch, shingles and the game's grausten roof, the 45 degree grausten ridge on the game's slopes.
- [ ] Stone roof over a 6 m house, built from one wall up: nothing falls.
- [ ] Rain: dry underneath, no wear after a rainy day, bed and workbench count as under a roof.
- [ ] Turf: is the grass seen from both sides, does it move in the wind, does it show in the build ghost.
- [ ] The material key goes through all woods on one entry a shape; hammer order after the shingle roofs.
- [ ] Heavy snow in the Deep North: only the materials whose walls withstand it do.
