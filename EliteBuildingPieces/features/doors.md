# Doors (section 15, `src/Sets/Doors`)

A small door, a large one and double doors in every tier that lacked one, shuttered windows, and in every wood a round
door, a trapdoor and a livestock gate: 45 pieces. Never run in the game yet.

| Family | Tiers | Copies | Size | Cost (in the tier's item, and metal) |
| --- | --- | --- | --- | --- |
| `DoorSmall` | Finewood, CoreWood | `wood_door` | 2 x 2 m | 4, 4 bronze nails |
| `DoorSmall` | Yggdrasil, Ashwood | `darkwood_gate` | 2 x 2 m | 4, 1 bar |
| `DoorSmall` | Stone, Marble, Grausten | `darkwood_gate` | 2 x 2 m | 4, 4 wood of the leaf, 1 bar |
| `DoorLarge` | Finewood | `wood_gate` | 2 x 3 m | 10, 8 bronze nails |
| `DoorLarge` | Yggdrasil | `darkwood_gate` | 2 x 4 m (the hexagonal gate's height) | 8, 2 bars |
| `DoorLarge` | Stone, Marble, Grausten | `darkwood_gate` | 2 x 3 m | 6, 6 wood of the leaf, 2 bars |
| `DoorDouble` | Wood, Finewood | `wood_gate` | 4 x 3 m | 24 (8 nails), 18 (16 nails) |
| `DoorDouble` | Darkwood | `darkwood_gate` | 4 x 4 m | 32 Wood, 4 Tar, 8 Iron (two of the game's gates) |
| `DoorDouble` | Ashwood | `darkwood_gate` | 4 x 3 m | 10, 2 bars |
| `DoorDouble` | Timberwood | `darkwood_gate` | 4 x 6 m (its own gate's height) | 48, 8 bars (two of the game's gates) |
| `DoorDouble` | Stone, Marble, Grausten | `darkwood_gate` | 4 x 3 m | 10, 12 wood of the leaf, 4 bars |
| `Window` | Finewood, Yggdrasil | `wood_window` | 1 x 1 m | 4, nails or 1 bar |
| `Window` | Stone, Marble | `wood_window` | 2 x 2 m | 5, 2 wood of the leaf, 1 bar |
| `DoorRound` | all seven woods | `wood_door` | 2 x 2 m | 6 units, nails or 1 bar |
| `Trapdoor` | all seven woods | `wood_door` | 2 x 2 m floor | 6 units, nails or 1 bar |
| `LivestockGate` | all seven woods | `wood_fence` | 2 m wide | 4 units, no metal |

Prefabs `EBP_<Family>_<Tier>`; station, hold and damage rules are the tier's; health half as much again (livestock gate:
the tier's). Darkwood takes a tar. Leaves in the stone tiers: Wood, Yggdrasil wood, Ashwood.

## Looks

- `DoorPlan`: sizes, snap points, still colliders and hinges for all of them. The pivot is 1 m over the foot (the wood
  door's and gate's), so switching the material keeps a door in its place. A second leaf is the first turned round.
- `Outline` / `OutlineWork`: rims, boards and panels along a bulging outline (hexagon, arch, circle).
- Wood, darkwood and Timberwood doubles are two of the game's own gates set against each other (`GateHalves`): those gates
  are drawn as half a gateway. The ashwood and hexagonal doors' meshes are not readable, so those looks are shaped anew
  in the game's own materials (`ArchDoor`, `HexDoor`).

## How the working parts work

- **Doors, shutters**: the game's `Door` and `GateSwing` (state in the ZDO, `state`). Nothing new. The ashwood and hexagonal
  doors hold nothing up (`m_supports` off), so no piece copies them.
- **Trapdoor** (`Hatch`, postfix on `Door.SetState`): any state but 0 lifts the hatch upright, whichever side the user is on.
  Runs on every peer. The ladder's collider is off in the builder's ghost, which would else be laid 2 m too high.
- **Ladder** (`HatchLadder`): the use key moves the user up or down at once, as the game's ship ladders do. With the hatch shut
  it is the door's use key, ward check and all. No ZDO, no RPC.
- **Livestock gate** (`LivestockGate`): no door, no state. One still collider between the posts, on the `piece` layer on every
  peer. Players and creatures share the layer `character`, so a layer cannot part them: each game calls
  `Physics.IgnoreCollision` for its own player and that collider, again every 0.2 s while near. A character collides
  with pieces only on the peer that owns it (`character_net`, everyone else's, does not touch `piece` in the game's layer
  matrix), so an animal meets a whole barrier wherever it is owned, a dedicated server included. Paths are planned
  round it as round a fence. A ward the player has no access to keeps the player out as well. The leaves swing before
  whoever walks through, worked out by each game from the players' places.

## Decisions

- Lintels at 2 m have no collider; the hexagonal and round doors' lower rims are looks only, so nobody trips on them.
- The livestock gate has no metal: it is for the first boar pen. Carts and ridden animals do not pass.
- A hatch opens to 90 degrees, not 100, so it keeps within its own 2 m beside a wall.

## To try in the game

1. Each size: snaps between walls of its tier, opens from both sides, a wall on top holds, walk through without ducking.
2. Double doors: both leaves together, a cart through; Timberwood's 6 m gate placed on level ground.
3. Trapdoor: snaps level with floors, walked on shut, ladder up and down over a floor 2 m and 4 m below, with a wall right
   at its front edge; a stranger under a ward.
4. Livestock gate: walk and sprint through; a tame boar following, a wolf hunting, a ridden animal, a cart; the same with
   the animal owned by another player on a dedicated server; a stranger under a ward; after dying and coming back.
5. A second player sees doors, hatch and leaves as the first does, also when arriving later.
