# Round Towers (section 14)

The stone castle's round tower and spiral stair in every wood and stone, and two roofs to close it. All on one plan
(`Kit/Stone/TowerRing.cs`): eight sections of 45 degrees, 6 m wide inside. Any material's stair, floor, wall or roof goes on any
other's. Code in `src/Sets/Rounds`, words in `translations/English.rounds.yml`. Not yet tried in the game.

| Shape (family) | Made in | Copies (wood / stone) | Units |
| --- | --- | --- | --- |
| `SpiralStair`, turning right going up | all but Stone (released) | wood_stair / stone_stair | 3 / 6 |
| `SpiralStairMirrored`, turning left | all ten | wood_stair / stone_stair | 3 / 6 |
| `TowerWall`, 2 m high | all but Stone (released) | woodwall / stone_wall_2x1 | 3 / 6 |
| `TowerBattlement`, 1 m breast wall and a merlon | all but Stone | woodwall / stone_wall_2x1 | 3 / 6 |
| `TowerFloor`, a slice | all but Stone | wood_floor / stone_floor_2x2 | 2 / 5 |
| `ConeRoof`, an eighth, 5 m high | all ten | wood_roof_45 / piece_grausten_roof_45 | 5 / 9 |
| `DomeRoof`, an eighth, 4.3 m high | all ten | wood_roof_45 / piece_grausten_roof_45 | 5 / 9 |

66 pieces, `EBP_<Shape>_<Material>`. Cost, station, health and hold are the tier's (`Tier.Cost(units)`); the Yggdrasil stairs cost what
the game's own do, 5 YggdrasilWood and 2 Copper. No ZDO keys, no RPCs,
no patches: they stand still. `CastleStair.Walk` was split out of the released stair for them; its look is unchanged (`same.py`).

## The plan
- **Wooden walls are 0.36 m deep where stone ones are a metre.** Their inner face lies on the ring's 3 m, so floors and stairs meet it
  without a gap; on a stone course they stand on its inner edge and leave a ledge outside. Pivot and snap points are the stone wall's.
- **Wooden floor slices** are as thin as the game's wood floor and lie with their snap points on the wall's top (their boards 8 cm above
  it); stone ones are 1 m thick with their top flush. A storey is 4 m: two wall courses, four stair sections, four slices.
- **The stair** uses `CastleStair.Walk` for all: ramps of at most 34 degrees, the newel's box and the snap points of the released stone
  stair. Newels are eight-sided so a stack, each section 45 degrees on, is one straight post. The left turning stair is the right
  turning one mirrored (`OtherHand`), colliders included.
- **Roofs** lie on a ring from 2.96 to 4.42 m, wide enough to close a stone wall and a thin wooden one. Outline in `RoofLine`, coverings in
  `RoofWork`, ring, ceiling, rafters, boss, finial and colliders in `RoofBody`, who wears what in `RoundRoofs`. The finial comes with the
  eighths (an eighth each), so there is no extra piece to place and the point always closes.

## Looks
- `Bent`: straight timbers and tiles measured out flat, then each corner moved to the ring or the roof. Sides stay flat, neighbours share edges.
- Walls: plank and rail (wood), braced frame (finewood), upright logs with hoops (core wood), tarred frame (darkwood), banded staves
  (Yggdrasil), level boards and posts (ashwood), staves with a hewn post (Timberwood), ashlar in courses (marble, grausten with a band).
- The Yggdrasil stair is the dvergr's: carved boards throughout and their own metal in a lipped band that steps over the treads, with a collar
  on the newel (`SpiralBand`). The bands of the Yggdrasil wall, battlement and roofs are of the same metal. The game's stair stays beside it: 2 m wide and 90 degrees a section, it does not fit the tower.
- Roofs: thatch over planks (wood, as the game's roofs of it), shakes, whole logs, pointed tarred shingles, banded planks, lapped boards with
  battens, rounded shingles with ribs, stone slates, marble slabs with ribs, grausten's red slabs with ribs.

## Support
- Worked through with the game's formula on whole towers of one material (scratch `rounds_support.py`): two storeys leave a third of the
  hold in plain wood and stone, four just stand (roof 10 of the 10 needed in wood, 100 of 100 in stone); core wood, Yggdrasil, Timberwood,
  marble and grausten have some left at four.
- A stone floor or roof does not hold on a wooden wall (67 and 60 of the 100 stone needs): wood carries too little for it, as in the game.
- Floor slices are weighed 3.2 m out, over the wall (`m_comOffset`), the wooden ones 10 cm above their pivot so that the wall's top is below
  them. Stairs are weighed at the newel, where they stand on each other, roofs 15 cm over the wall's top.

## Roofs and weather (`RoofDress`)
Colliders carry the game's `roof` tag and are not leaky, and rain does not wear the roof, as the game's. Heavy snow does not break the
darkwood one (nor the game's shingle roof); the others keep their material's rule.
Wooden walls, floors and stairs are leaky like the game's.

## Try in game
1. Snap eight walls into a ring in wood and in stone, and wood on stone. Turning is by 22.5 degrees: a section is two notches.
2. Climb both stairs along the wall and near the newel, up and down. A wooden stair in a stone tower, its last step to a wooden floor.
3. A cone and a dome snapped to the wall's top corners, on a wooden and on a stone wall; look up from inside for slits.
4. Rain: dry under the roof, no wet shine on the floor; a workbench there counts as roofed.
5. A wooden tower of three storeys stands; take one wall away and see what falls.
6. Yggdrasil: our stair beside the game's (the same boards and metal?), and that nobody mistakes one for the other in the hammer.
7. Eight eighths of a roof from a distance: frame rate beside a village.
