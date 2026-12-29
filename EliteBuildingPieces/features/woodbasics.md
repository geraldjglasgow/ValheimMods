# Wood Basics (section "12. Wood Basics", `src/Sets/WoodBasics`)

The plain shapes in every wood that lacks them: 103 pieces, `EBP_<Shape>_<Wood>`. Sizes, pivots and snap points are the
copied game piece's, so all woods mix. `WoodBasicsSet` holds one row a shape: source, cost, the woods that have it already.

| Shape (family) | Copies | Woods made | Cost in units |
| --- | --- | --- | --- |
| Wall2x2, Wall2x1, Wall1x1 | `woodwall`, `wood_wall_half`, `wood_wall_quarter` | Fine, Ygg | 2, 1, 1 |
| Floor2x2, Floor1x1 | `wood_floor`, `wood_floor_1x1` | Fine, Ygg | 2, 1 |
| Gable26, 45, 67 | `wood_wall_roof_a`, `_45`, `_67_a` | Fine, Ygg | 2 |
| GableInverted26, 45, 67 | the same three | Fine, Core, Ygg | 2 (Core 2, 3, 4) |
| GablePeak26, 45, 67 | `wood_wall_roof_top`, `_45`, `_67` | Fine, Core, Dark, Ygg | 2 |
| Pole, Beam, Beam26, 45, 67 | `wood_pole2`, `wood_beam`, `wood_beam_26`... | Fine, Ygg | 2 |
| Arch | `darkwood_arch` | Wood, Fine, Core, Ygg, Timber | 2 |
| Stair | `wood_stair` | Fine, Core, Ygg, Timber | 2 |
| Ladder | `wood_stepladder` | Fine, Dark, Ygg, Ash, Timber | 2 |
| Railing, FenceGate | `wood_fence`, `wood_fence_gate` | all but Wood | 1, 4 |
| Stakewall | `stake_wall` | Fine, Dark, Timber | 4 |
| Walkway | `stake_wall` | all but Core | 5 |
| ArrowSlit, Battlement, BattlementCorner | `woodwall` | all seven | 3, 3, 5 |

A unit is one of the wood's item (two Frostwood), and one Tar more in darkwood (`Tier.Cost`). Station, health, hold and
damage rules are the tier's: Yggdrasil wood at the black forge, the rest at the workbench.

## How it is built

- `Woodwork` (one timber), `Stretch` (a stretch of wall as each wood's own wall is made) and `Dvergr` (pales, bands, the
  game's unused `piece_dvergr_pole`) say how a wood looks; the shape files use them. `Joints`: finewood's stop-chamfered
  beam, bent braces.
- Reused from released sets: the darkwood gable's rafter and colliders (`DarkwoodGables.Plain`, `Inverted`), its stair and
  ramp, the log gable turned over (`LogWalls.Logged`), split logs, the walkway's weight. The released pieces were compared
  before and after: they look the same.
- **Fence gate**: the game's `Door` does everything (state in the ZDO, `UseDoor` RPC, ward check, sounds); `Swing.Dress`
  turns the one leaf, `door_right`, on every peer. No ZDO keys, RPCs or patches of our own.
- **Ladder**: keeps the wood ladder's three jump triggers, its steps stand where they do.

## Decisions

- **Rain.** The game's gables, roof crosses, rafters, fences and stakewalls are not worn by rain, though its walls are.
  `Traits` gives a piece its wood's walls' weathering, so `Outdoors` turns it off again for those shapes, and for the
  battlements, arrow slits and walkways, which always stand in the open.
- **Stakewall health** is 2.5 times the tier's (1125, 1000, 2000): the game's is 1000 to the wood wall's 400.
- **Wooden battlements** are as thin as a wood wall and stand on its line, with the stone one's rhythm (a merlon of 1 m, half
  a gap at each end). The corner runs along the +z and +x edges of a 2 m floor, its turn at +x +z like the stone one's.
- **Railing** posts stand half a metre in from the ends, so a run has no double posts. Its snap points are at x -1 and 1 (the
  roundpole fence's are at -1.1 and 0.9; both are 2 m apart).
- **Fence gate** has no iron and costs only wood: it turns on a wooden heel. Its foot is 1 m under the pivot as the game's; its
  upper snap points are at the railing's height, not 1 m over it.
- **Bands on Yggdrasil wood** are looks only: no copper in the cost, as walls are built by the hundred.
- **Rafters** are sawn upright at both ends and 0.3 m under the foot at the most, so ridges close. On a run of 67 degree
  rafters that leaves a small notch under each joint.

## Checked outside the game

Pictures of every shape, the kit's checks (no problems), and the game's support formula: all hold on a floor of their kind;
six more finewood walls or poles stand on the first, eight of Yggdrasil wood.

## To try in game

- [ ] Snap each shape to the game's wood pieces and to the same shape in another wood; switch the material with the key.
- [ ] A ridge of two rafters at each slope, a cross under it, gables both ways up beside it.
- [ ] Climb each ladder and stair, up and down; walk off the top onto a floor.
- [ ] A battlement round a 2 m floor: corners, straights, a stone one beside it. Shoot through the gap and the slit.
- [ ] A yard of railings with a gate: animals stay in, the gate opens both ways, a second player sees it open.
- [ ] The gate behind a ward; open, then leave and come back; the same on a dedicated server.
- [ ] Two arches as a 4 m gateway: the beams meet in the middle.
- [ ] Rain on a railing and a battlement: no wear. A worn and a broken look of each wood.
