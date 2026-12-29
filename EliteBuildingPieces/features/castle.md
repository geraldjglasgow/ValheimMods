# Stone Castle (section 4)

What the game's stone lacks for a castle. Built in code from the game's own rough blocks, on its snap points, 1 m thick.
All cost Stone at the Stonecutter unless said; all hold as Stone but the winch (core wood).

| Piece | Prefab | Copies | Cost | Size and use |
| --- | --- | --- | --- | --- |
| Stone battlement | `EBP_StoneBattlementStraight` | stone_wall_2x1 | 5 | 2 m wide, 1 m breast wall, 1 m merlon, half a gap at each end |
| Stone battlement corner | `EBP_StoneBattlementCorner` | stone_wall_2x1 | 7 | 2 x 2 m L, the merlon wraps the turn, same half gaps |
| Arrow slit | `EBP_StoneArrowSlit` | stone_wall_2x1 | 5 | 2 x 2 m, 0.24 m wide outside (+z), 0.92 m inside |
| Stone gable 26 / 45 | `EBP_StoneGable26`, `EBP_StoneGable45` | stone_wall_2x1 | 3 / 4 | the wood gables' frame: tall side at x +1, a half turn is the other hand |
| Round tower wall | `EBP_TowerWall` | stone_wall_2x1 | 6 | 45 degrees, 4 m outside radius, 3 m inside, 2 m high |
| Round tower battlement | `EBP_TowerBattlement` | stone_wall_2x1 | 6 | the same ring, one merlon a section |
| Round tower floor | `EBP_TowerFloor` | stone_floor_2x2 | 5 | 45 degree slice from the middle to the wall, 1 m thick |
| Stone spiral stair | `EBP_TowerStair` | stone_stair | 6 | 45 degrees, 1 m up in 5 steps, 3 m wide, clockwise going up |
| Portcullis | `EBP_Portcullis` | iron_grate | 14 Stone, 6 Iron | 4 x 4 m gate, 3 x 3 m opening |
| Portcullis winch | `EBP_GateWinch` | wood_pole_log | 4 RoundLog, 6 Wood, 4 LeatherScraps, 1 Iron | works the nearest portcullis within 10 m |

No prefab name here starts with another one's: the game would refuse to snap the shorter-named piece there.

## How the stone is made

`Hewn` takes a game block's mesh and cuts it by planes (`HewnCut`, cuts closed with wall stone) or bends it (`Map`), then
lays it. Cutting keeps the stone's grain at the game's scale, bending keeps its lumps. `TowerRing` is the round plan: a
section's pivot is the middle of its wall, the tower's middle 3.5 m behind it.

A storey of the round tower: 8 walls a course, 2 courses (4 m), 4 stair sections over half the tower, 4 floor slices over
the rest (their tops flush with the wall's), the next flight above the first. No slice over the first steps: a player going up
hits his head on it 1.2 m up (seen in game, 2026-12-28).

Support: stone holds almost nothing sideways, measured from `WearNTear.m_comOffset`. Gables, stair and winch have it
inside the body (their pivot is at the foot, where the game would miss what they stand on). The floor slice has it 3.2 m
out, by the wall, so it hangs on the wall (in game 521 of 1000 on the first storey and 283 on the second, 100 needed) and can also stand on pillars.

## The portcullis (`Portcullis`, shape in `CastleGate`)

- The game's Door does the use key, the ward check, the hover text and the state (ZDO `state`, set by its owner through
  the game's `UseDoor` RPC). No keys or RPCs of our own.
- Postfix on `Door.SetState`, which runs on every peer: any state but 0 is up. 3.75 s up, about 0.65 s down. The first
  state a peer hears is shown at once, so late joiners see a raised gate raised. Update runs only while the grate moves.
- The lintel is 1 m high, the grate 3 m: it is three bands (`grate_low`, `grate_mid`, `grate_high`) that rise together and
  each stop inside the lintel. Raised, only the points show, 2.7 m above the ground.
- Colliders move with the bands on every peer. They are moved by transform, so they have no speed to pass on, and the
  game limits how fast anything is pushed out of them to 2 m/s: someone under a falling grate is shoved aside, unhurt.
- Sounds: the iron gate's own from the Door, plus the Morkhalla gate's opening and closing (`CastleSound`: local copies,
  because those prefabs are networked and every peer plays its own).

## The winch (`GateWinch`, shape in `CastleWinch`)

- Using it calls the gate's own `Door.Interact`, so the gate's ward and owner count as if the gate had been used. The
  winch's own ward is checked first.
- It stores nothing. The drum's turn is worked out from how far the grate is up, so every client shows the same.
- Two gates in reach: the nearer one. Several winches on one gate all turn.

## Try in game

1. Battlements round a square of walls: even gaps, also at the corners. Gables on both slopes, meeting at a ridge.
2. Arrow slit: shoot through from inside, at an angle too; from outside, arrows beside the slit stop.
3. Eight tower walls close; the second course, floor slices and battlement snap. Do the first floor slices hold at 4 m and 8 m?
4. Climb the stair along the wall and near the newel, up and down, running. Stack 8 sections.
5. Portcullis between 4x2 walls: cart through, E by hand, drop it on yourself and on a cart, reverse it half way.
6. Winch: two players, the gate owned by the other one; a warded gate; join while it is up; the sounds' loudness.
7. Dedicated server, with and without HighSeat: a boar pushed against the closed grate stays out.
