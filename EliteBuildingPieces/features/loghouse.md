# Log House (section `3. Log House`, set `src/Sets/LogHouse`)

The rest of the core wood family, all in the game's `logwall` material (one draw call a piece). No game mesh is
borrowed: logs are generated with the log beam's own eight-sided oval section (0.55 by 0.52 m), so they can be cut on
the slant and to length and still run into the game's log beams without a step.

| Prefab | Copies | Cost | Size, snap points |
| --- | --- | --- | --- |
| `EBP_LogWall2x2` | `woodwall` | 4 RoundLog | 2 x 2, middle; corners |
| `EBP_LogWall2x1` | `wood_wall_half` | 2 RoundLog | 2 x 1, middle; corners |
| `EBP_LogWall1x1` | `wood_wall_quarter` | 1 RoundLog | 1 x 1, stands on the origin; corners |
| `EBP_LogCorner` | `woodwall` | 2 RoundLog | 2 m high; top, mid, bottom on the line two walls share |
| `EBP_LogGable26` / `45` / `67` | `wood_wall_roof_a` / `_45` / `_67_a` | 2 / 3 / 4 RoundLog | 2 wide, 1 / 2 / 4 high, the game's pivot and three snaps |
| `EBP_LogWindow` | `wood_window` | 2 RoundLog, 4 Wood | 2 x 1 like the half wall; corners |
| `EBP_LogFloor2x2` / `EBP_LogFloor1x1` | `wood_floor` / `_1x1` | 2 / 1 RoundLog | corners, top level with the wood floor's |
| `EBP_PalisadeWalkway` | `stake_wall` | 5 RoundLog | 2 wide, 2 deep, deck at 2.08 m; the stakewall's four points and the back edge |
| `EBP_LogLadder` | `wood_stepladder` | 2 RoundLog | the wood ladder's |

Station: workbench. Material HardWood and health 500 (the log beams'); the walkway keeps the stakewall's 1000. They
stand after `wood_log_67`, the last of the game's log pieces in the hammer.

## How it is made

- `Logs`: a whole log along a frame's x between two `Cut`s (square, or moving per metre up: the gables). Only a log's
  middle bulges, never its ends, so neighbours meet exactly at the snap points; a square end's sawn heart sticks out
  9 cm and disappears inside the next log.
- `SplitLogs`: half logs, flat side up, in the pale wood of the same picture (`Hewn`). `Hewn` and `Dark` have their own
  end swatch: the corners of the kit's round `LogEnd` are white, which shows on squared timbers.
- Walls: a course every 0.5 m, the log beams' height. Colliders are boxes tagged leaky like the game's walls and floors.
- Gables are sawn 3 cm above the roof's line, into the roof's boards. Colliders: a box a course and one along the slant.
- Corner: each course's log ends run about 0.6 m past the corner toward -x and -z; the walls stand toward +x and +z.
  The joint is hidden inside the crossing.

## Working parts

- Window: the game's `Door` on the root (use key, ward check, ZDO `state`, RPC `UseDoor`, sounds). `wood_window` keeps
  its Animator on the root (culling mode: always animate), so the kit's strip leaves it. The shutters `door_left` and
  `door_right` follow through `CoreWood/GateSwing`, away from the user, either way. Each has a kinematic Rigidbody like
  the game's shutter, so nothing built counts them as support.
- Ladder: the wood ladder's three `jump_trigger` children are kept, and the steps stand exactly where its steps do.
- Walkway: copied from the stakewall because that is placed by its foot (`m_clipGround`) and rain does not wear it. The
  posts reach 0.4 m into the ground. Its centre of mass is moved over the deck's middle for the support sums.
- No patches, ZDO keys or RPCs of its own.

## Decisions

- The window is 2 x 1, not 1 x 1: with a half wall under it, it fills a 2 x 2 wall and its logs meet both courses.
- Both walls at a corner have their courses at the same height (they must, to meet the log beams), so the crossing logs
  are cross-lapped rather than half a log apart.
- The corner's middle snap lets it start 1 m down, for walls an odd number of metres high.

## To try in game (nothing here has been run yet)

1. Corner: two walls at a right angle, the corner turned so its ends point out; no gap or flicker at the joint.
2. Walls beside a log beam, a half wall and a gable: the courses run on. Gables under the game's roofs, all three angles.
3. Window: open and shut from both sides, by a second player, after reloading, and behind a ward.
4. Walk over floors and from a wood floor onto a log floor: no bump.
5. Walkway on a stakewall and on a core wood wall, on flat and sloping ground; look and shoot over the stakes.
6. Ladder: hold forward from the ground to the deck.
7. Break a wall, the window and the walkway: fragments and wood back. Worn look at low health.
