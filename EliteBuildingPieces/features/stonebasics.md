# Stone Basics (section 13)

The shapes one stone has and another lacks: 49 pieces, all at the Stonecutter. Prefabs are `EBP_<Shape>_<Stone|Marble|Grausten>`; all
materials of a shape are one hammer entry. Cost is in the stone's own item. S, M, G: the stones made here.

| Shape | Stones | Copies | Cost | Size and use |
| --- | --- | --- | --- | --- |
| `Wall1x1` | G | stone_wall_2x1 | 2 | pivot at the foot, as the grausten walls |
| `Gable26`, `Gable45` | M G | stone_wall_2x1 | 3, 4 | the released stone gables' frame: tall side at x +1 |
| `Gable67` | S M G | stone_wall_2x1 | 6 | 2 m wide, 4 m high |
| `GableInverted26`, `45`, `67` | S M G | stone_wall_2x1 | 3, 4, 6 | the wood ones' pivots; upright side at x +1, flat top |
| `GablePeak26`, `45`, `67` | S M G | stone_wall_2x1 | 2, 3, 4 | 2 m wide, 0.5, 1, 2 m high: closes a gable whose ridge is in the middle of a wall |
| `Floor1x1` | S M | stone_floor_2x2 | 3 | 1 m thick; marble has a framed tile |
| `Lintel` | S M | stone_wall_2x1 | 4 | 2 x 1 x 1 m flat arch round a keystone |
| `Buttress` | S M G | stone_wall_2x1 | 5 | 2 m high, 1 m deep at the foot, in two steps; snaps to the wall behind it (+z) |
| `Ladder` | S M | Piece_grausten_stone_ladder | 5 | 2 m up in three steps, climbs toward -z |
| `Battlement`, `BattlementCorner` | M G | stone_wall_2x1 | 5, 7 | the released ones' frame and rhythm |
| `ArrowSlit` | M G | stone_wall_2x1 | 5 | 0.24 m outside (+z), 0.92 m (grausten 0.72 m) inside |
| `Walkway` | S M G | stone_wall_2x1 | 6 | deck 2 x 2 m on two corbels; the origin is the top edge of the wall it hangs on |
| `Railing` | M G | stone_wall_2x1 | 4 | balustrade on the stone fence's frame |
| `FenceGate` | S M G | iron_grate | 4 and 2 Iron, BlackMetal or FlametalNew | posts 1.2 m high, two leaves, 1.28 m clear |

## How they are made

- `Ashlar`: sawn blocks in courses for marble (0.5 m, uneven by a centimetre) and grausten (1 m, even). Chamfers only along edges
  seen from the front and back, so no hole opens where four blocks meet. It also holds each stone's wall thickness (1 m;
  grausten 0.38 m, box 0.4 m) and snap layout (both faces; grausten the middle).
- `Coping`: the stones along a slanted edge, for gables, peaks and the buttress, and the boxes under such an edge.
- Plain stone is always the game's rough block, cut (`Hewn`). The stone floor tile is the 2 m floor drawn in, its rim kept.
- Copings' ends lean in by a hair, and an inverted gable's band is flatter than an upright one's: no two faces share a plane.

## Support

Stone holds nothing sideways, so what holds a piece must lie below the point it is weighed from (`WearNTear.m_comOffset`):

- Inverted gables: from the top of their upright side (x 0.85). A lower course of the wall beside them, or the gable they lie on, then
  counts as below. Hung on nothing but their thin end they fall.
- Walkway: from 0.3 m over the wall's top edge. It needs a joint of the wall at deck height, which is where it snaps.
- Lintel and peaks over a gap: held by the game's rule for two supports on opposite sides.

Worked through the game's formula in whole structures 4 m and 8 m high, on small and large wall blocks: nothing falls. Least margin: the
marble inverted gable 26 beside 2x2x2 blocks, 8 m up (141, needs 100).

## Working parts

- Fence gate: the game's Door (state in the ZDO, `UseDoor` to the owner, ward check, iron gate's sounds) and the kit's `Swing`. No keys, RPCs
  or patches of its own. Health is the stone's and half as much again.
- Steep stair: the grausten one's three jump triggers are kept, its steps stand where the triggers expect them. Its `RandomMaterialValues` is
  removed: it shifts the texture per piece, which only suits grausten.

## Decisions

- The marble floor tile is 1 m thick like the marble floor. The game's `blackmarble_1x1` fits the same place; ours has a paved look.
- A lintel is 1 m high, not a thin beam: no stone piece of the game is 0.5 m high, a gap would stay above it.
- Grausten pieces of up to 2 square metres have 1000 health, larger ones 2000, as the game's go by size.
- The marble slopes and tiles of the Mistlands' dungeons are not in the hammer, so marble gables and tiles were made.

## Try in game

1. A gabled front in each stone: gables, a wall and a peak meet without gaps; the same with the released stone gables 26 and 45.
2. Inverted gables on both sides of an opening beside 2x1 and 4x2 walls, and on an upright gable: they stay up.
3. Walkways along a wall with battlements, one at a time and on a wall that goes on above; walk and fight on them.
4. Climb the steep stairs up and down, running; the jumps carry over each step.
5. Fence gate: both leaves open away from you from either side; a second player and one who joins later see it open; a warded one.
6. Grausten: battlements, corner, slit and gables flush on the thin walls; the corner over two walls that meet.
7. The switch key goes through all three stones for each shape, the released stone pieces included.
