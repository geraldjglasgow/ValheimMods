# 8. Fireplaces (Hearthside)

A stone wall fireplace with a real fire, and a chimney that carries its smoke out. Not yet run in the game.

| Piece | Prefab | Copies | Cost | Station |
| --- | --- | --- | --- | --- |
| Stone fireplace, 2 x 2 m | `EBP_Fireplace` | `hearth` | 25 stone, 4 core wood | Stonecutter |
| Chimney, 2 m | `EBP_Chimney2m` | `stone_pillar` | 6 stone | Stonecutter |
| Short chimney, 1 m | `EBP_Chimney1m` | `stone_pillar` | 3 stone | Stonecutter |
| Roof chimney 26 / 45 | `EBP_ChimneyRoof26`, `EBP_ChimneyRoof45` | `stone_pillar` | 10 stone | Stonecutter |
| Chimney cap | `EBP_ChimneyCap` | `stone_pillar` | 6 stone | Stonecutter |
| Iron flue, 2 m, and its hat | `EBP_IronFluePipe`, `EBP_IronFlueHat` | `stone_pillar` | 2 iron, 1 iron | Forge |
| Log basket with fire irons | `EBP_LogBasket` | `woodwall` | 10 wood, 1 iron | Forge |

No prefab name begins with another's: the game refuses to snap a piece where one stands whose name starts with its own.

## How it works

- **The fire** is the hearth's: its Fireplace (fuel in the ZDO, 20 wood, 5000 s each), comfort 2 in the group Fire while
  it burns, and its flames, embers, light, warmth and sound, kept by name and moved into the firebox (`FireplaceFire`).
  Warmth reaches 10 m (hearth 13, campfire 8). The burst of added fuel is the campfire's (`LentSparks`), the hearth's being
  3 m wide. No sparks fly out: the hearth has no cinder spawner and the box it may ignite lies inside the firebox.
- **The smoke** (`Draught`, `FlueSection`, `Vents`). A puff is a ball 0.84 m across that every piece stops, so it cannot
  pass a flue of believable size. The fireplace sets the game's own smoke spawner at the top instead: every 1.5 s it
  walks up the sections that stand on each other and takes the next vent with air round it (a cap has four). From there it
  is all the game's: puffs rise and gather under a roof, players cough in them, and the fire goes out when smoke stays
  round the spawner for 4 s. With every vent walled in, the smoke comes out into the room.
- **Peers.** Smoke is local to each player in the game, never networked. The sections are ordinary pieces, so every peer
  walks the same stack and finds the same way out. No ZDO keys, no RPCs. A dedicated server spawns no smoke, as with a hearth.
- **Rain** cannot reach the fire: the game looks for a roof straight above it, and the hood is one, with a cap or without.
- **Patches:** a postfix on `ZNetScene.Awake` (`LentSparks`).

## Decisions

- The flue is solid inside: stray smoke cannot get stuck in it, and it costs one collider a section.
- Two roof pieces, one a slope: one skirt for both would stand off one of them. They go through a roof piece that stays
  in place, so there is no hole and no leak; the skirt stands proud of the thatch (0.43 m over the roof's line).
- Only this fireplace uses the chimney. Smoke of a campfire under a hood is stopped by the stone like by any other.
- No cooking over it: a cooking station does not fit in the firebox. The part that burns stops 0.25 m behind the opening.

## To try in the game

1. The fire sits in the firebox: flames not through the lintel, logs and embers on the floor, light into the room.
2. Smoke with nothing on top, with 6 m of chimney, with a cap (all four sides), and with the top walled in (into the room).
3. A 26 and a 45 degree roof, thatch and darkwood: the skirt covers the joint all round.
4. Take a middle section out while it burns: the smoke leaves there within 2 s.
5. Rain and storm: the fire stays high indoors. Comfort 2 when lit, none on top of a hearth.
6. A second player and a late joiner on a dedicated server see the same smoke from the same place.