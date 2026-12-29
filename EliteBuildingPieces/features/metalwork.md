# Metalwork (section 18)

What the game has in iron or bronze only, in its other metals (96 pieces), and the gateway for a portcullis grate in all ten
building materials (10). Prefabs `EBP_<Shape>_<Material>`; the metal, its station and gate health are in `Kit\Metal.cs`.

| Shape | Copies | Metals | Cost | Health |
| --- | --- | --- | --- | --- |
| `Gateway` (wood) | woodwall | 7 woods | 12 units, 1 of the wood's metal | the tier's |
| `Gateway` (stone) | stone_wall_2x1 | stone, marble, grausten | 14 | the tier's; grausten 3000 for its size |
| `Grate` | iron_grate | all 7 | 6 | the metal's |
| `SwingGate` | iron_grate | not iron, flametal | 4 | the metal's |
| `BarsWall2x2`, `BarsFloor2x2` | iron_wall_2x2, iron_floor_2x2 | not iron (wall: nor copper) | 2 | half |
| `BarsWall1x1`, `BarsFloor1x1` | iron_wall_1x1, iron_floor_1x1_v2 | not iron | 1 | a quarter |
| `MetalRailing`, `MetalRailingGate` | iron_wall_2x2, iron_grate | all 7 | 2 | a quarter |
| `BrazierStanding` | piece_brazierfloor01 | not bronze | 5, 2 Coal | a tenth |
| `BrazierHanging` | piece_brazierceiling01 | not bronze | 5, 2 Coal, Chain | a tenth |
| `BrazierWall` | piece_brazierceiling01 | all 7 | 3, 2 Coal | a tenth |
| `ChandelierRing` | piece_brazierceiling01 | not iron (released: joins) | 4, Chain, 8 Resin | a tenth |
| `TorchStanding` | piece_groundtorch | not iron | 2, 2 Resin | a tenth |
| `LanternWall`, `LanternPole` | piece_walltorch, piece_groundtorch | not copper | 2 / 4, Chain, 2 Resin | a tenth |
| `FluePipe`, `FlueHat` | stone_pillar | copper, black metal (iron released: joins) | 2 / 1 | half |

## Shapes

`Smith` holds each metal's manner: the mark where bars cross (`Boss`), the end of an upright (`Tip`), a squared bar (`Bar`, twisted
in flametal). `Tracery` fills between rails, `Crown` stands on a bowl's rim, `Shaft` is a pole with a knot. Copper is riveted
sheet, bronze cast knobs, iron plain, silver lozenges, black metal spikes, flametal twists, bloodgold bosses and scrolls. Bars are
the game's own cage meshes; the standing brazier is the game's. Sizes, pivots and snap points are the game piece's.

## Grates and gateways

- A grate's pivot is the middle of a 4 x 4 m gateway, its bands have the released portcullis' names and rises, so the released
  `Portcullis` component moves it: game Door state, no keys or RPCs of ours. Two rails stay at the sides: they carry its support.
- Gateways have two snap points at the feet of the opening, where the grate's go. A head 1 m high hides a raised grate.
- `CastleGate.Gateway` is the released gate's stone (split out; the released piece is unchanged, compared corner by corner).
- The winch finds the nearest `Portcullis` of any metal; its cranks and bands take the material of that grate (`GateWinch.Match`).

## Fuel and flame colour

- The game's Fireplace knows one fuel item and only counts it. `FlameFuel` keeps the kind beside it: ZDO int `ebp_flame` (the
  place in `Fuels` + 1; 0: the usual fuel), set by the owner on RPC `ebp_burn` (int). Every peer reads it twice a second.
- The colour is that of the fuel put in last; the whole fire takes it. Resin and coal warm, greydwarf eyes blue, guck green.
- `m_fuelItem` is always the kind that burns, except inside the five patches (`Interact`, `UseItem`, `GetHoverText`, `CanUseItems`,
  `TryGetItems`), which set it to what the player adds and put it back. The owner is told only when an item left the bag.
- The use key adds what burns now, or the first fuel carried. OpenKeep's refuelling reads `m_fuelItem`, so it keeps the colour.
- Colours are copied from the game's blue and green torches, coals from its blue brazier (`FlameColour`); nothing on a server.

## Decisions

- Lanterns take fuel (the dvergr's burn for ever): the wish was that lights burn like the game's fires. They need no open sky,
  do not warm, frighten or ignite.
- The released iron chandelier also takes eyes and guck now; with resin it is what it was.
- Flametal pieces are immune to ash and lava; the game's own flametal gate only resists ash.
- Fires hold on as wood does, like the game's. Everything else holds as iron.

## Try in game

1. Grate into each gateway by its snap points, and between plain stone walls. By hand, from a winch, two players, join while up.
2. Winch beside a bronze grate, then a black metal one nearer: cranks change metal. A worn winch keeps its rust.
3. Each fire: resin, eyes, guck with E, hotbar and radial menu; the other player sees the colour; leave and come back; relog.
4. A fire with eyes in it and only resin in the bag: hover names resin, adding it turns the flame warm.
5. OpenKeep refuelling a blue fire from a chest with eyes and resin: stays blue.
6. Wall brazier and wall lantern on a wall: direction, flame inside the bowl and the cage. Hanging brazier's fire is not put out.
7. Icons, worn looks (worn silver is rusty until the kit is changed), a dedicated server's log.