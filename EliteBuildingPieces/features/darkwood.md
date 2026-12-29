# Darkwood (section "2. Darkwood", `src/Sets/Darkwood`)

What the game's darkwood lacks beside its beams, roofs and gate, on the plain wood pieces' sizes, pivots and snap points,
in the game's `DarkWood_mat` (the door's fittings in `metalwall`). All need a workbench and stand after `darkwood_gate`.

| Piece | Prefab | Copies | Cost |
| --- | --- | --- | --- |
| Wall 2x2 | `EBP_DarkwoodWall2x2` | `woodwall` | 2 Wood, 1 Tar |
| Half wall | `EBP_DarkwoodWall2x1` | `wood_wall_half` | 1 Wood, 1 Tar |
| Wall 1x1 | `EBP_DarkwoodWall1x1` | `wood_wall_quarter` | 1 Wood, 1 Tar |
| Gable 26, 45, 67 | `EBP_DarkwoodGable26`, `45`, `67` | `wood_wall_roof_a`, `_45`, `_67_a` | 2 Wood, 1 Tar |
| The same inverted | `EBP_DarkwoodInverted26`, `45`, `67` | the same three | 2 Wood, 1 Tar |
| Floor 2x2 | `EBP_DarkwoodFloor2x2` | `wood_floor` | 2 Wood, 1 Tar |
| Floor 1x1 | `EBP_DarkwoodFloor1x1` | `wood_floor_1x1` | 1 Wood, 1 Tar |
| Stairs | `EBP_DarkwoodStair` | `wood_stair` | 2 Wood, 1 Tar |
| Door | `EBP_DarkwoodDoor` | `wood_door` | 4 Wood, 1 Tar, 4 IronNails |
| Window | `EBP_DarkwoodWindow` | `wood_window` | 4 Wood, 1 Tar, 2 IronNails |

## How they work

- No ZDO keys, RPCs or patches of our own. The door and the window are the game's `Door`: its `state` in the ZDO, its
  `UseDoor` RPC, its ward check. Its animator sits on the root of `wood_door` and `wood_window`, always animates, and its
  tags time the use key; its clips move a child `door` that the copy no longer has, which does nothing.
- `GateSwing` (CoreWood) turns the leaves (`door_right`, `door_left`) on every peer, the server included. It opens 100
  degrees in 0.7 s; the game's door opens 90 and its shutter 135, in 0.5 s.
- `DarkwoodSwing` gives each leaf the kinematic Rigidbody the game's own leaf has. By it the game refuses to build onto a
  leaf (`Player.PieceRayTest`) and leaves it out of the support search (`WearNTear`).

## Decisions

- **Rain.** The game's darkwood has `m_noRoofWear` off, its plain walls, floors, stairs, door and shutter have it on:
  `DarkwoodSet.Tar` turns it off for the whole set. Support material and health stay the wood pieces' (Wood, 400), which
  are the darkwood beams' too.
- **Names.** The game does not snap a piece to where one stands whose name starts with its own
  (`Player.IsOverlappingOtherPiece`), so no prefab name here is the start of another.
- **Cost.** The wood piece's own wood and one tar, as the game's darkwood; nails for what swings.
- **Door height.** A player is 1.85 m tall. The lintel is only drawn (no collider), as the wood door has nothing there.
- **Rafters.** The shingles' top is 0.17 to 0.25 m above the snap line and their underside close to it, so the rafter
  ends 0.07 m above the line and stays under them. (The plain wood gable stands 0.3 m out.) Its foot reaches 0.19 m below
  the gable, over the sill of a wall there. Inverted gables are sawn level at the top instead.
- **Colliders.** Walls, floors, stairs, door and window let rain past ("leaky") and the gables do not, as the game's.
- **Stairs.** Walked on through the wood stairs' own four boxes, a ramp; the treads are only drawn.
- **Window.** Same 1 m place, pivot and snap points as the wood shutter, but a frame with two leaves instead of a post
  that stands into the neighbouring wall. The opening is 0.78 m.
- **Tab.** The game keeps its 67 degree pieces in the Deep North tab; these stay in the building tab with the set.
- **Carving.** The beams' twisted strands, only on the gables' rafters and the door's posts. They cross at both ends of a
  piece, so they run on along a longer slope.

## To try in game

1. A house of the set under each darkwood roof: do the rafters stay under the shingles, and meet at the ridge?
2. Snap an upright 67 gable on top of an inverted one, and walls, beams and floors of plain wood to the set.
3. Walk through the door from a floor on both sides; with a wall right above it; as a second player while it swings.
4. Use the door and the window from both sides, and behind a ward without access; leave, come back, join late.
5. Try to hang a torch on a closed leaf: it must not go. Open and close the leaves beside a piece that needs support.
6. Walk up and down the stairs, and off them onto a floor; damage a piece below half health (the worn look).
7. Stand a wall in the rain without a roof: its health must not drop.
