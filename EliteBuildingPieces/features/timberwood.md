# 6. Timberwood

What the Deep North's Timberwood lacks beside its walls, beams and 6 m gate. Code in `src/Sets/Timberwood`, words in
`translations/English.timberwood.yml`. Not yet tried in the game.

| Piece | Prefab | Copies | Cost |
| --- | --- | --- | --- |
| Half wall, 2 wide 1 high | `EBP_TimberwoodHalfWall` | `stave_wall_2x2` | 2 Frostwood |
| Quarter wall, 1x1 | `EBP_TimberwoodQuarterWall` | `stave_wall_2x2` | 1 Frostwood |
| Shutter window, 2x2 | `EBP_TimberwoodWindow` | `wood_window` | 5 Frostwood, 4 IronNails |
| Door, 2x2 | `EBP_TimberwoodDoor` | `wood_door` | 6 Frostwood, 4 IronNails |
| Floor 2x2 | `EBP_TimberwoodFloor2x2` | `stave_wall_2x2` | 4 Frostwood |
| Floor 1x1 | `EBP_TimberwoodFloor1x1` | `stave_wall_2x2` | 1 Frostwood |

Workbench, the hammer's Deep North tab, after the game's stave wall. All hold like Timberwood, with the stave wall's
800 health (the 1x1 pieces 400).

## How it works
- **Shapes** (`Staves`): the stave wall's measured cross-section (boards 21 cm thick, rails on the -z side), with the game's
  own `stave_pole_2m` mesh cut down for the posts, so the pieces stand in line with it.
- **Floors and small walls** copy the stave wall, not the wood floor: that brings Timberwood's health, hold, damage rules and
  snow immunity. Floors keep the wood floor's height and corner snaps. All wall and floor colliders are `leaky`, as the game's.
- **Door and shutters**: the game's Door does everything (use, ward, sounds, `state` in the ZDO); `GateSwing` turns the
  nodes `door_left` / `door_right` on every peer. No ZDO keys, RPCs or patches of our own. Both sources keep their
  Animator on the root and always animating (culling mode 0), so the door never sticks after the change of look.
- `Leaves.Hang` also makes both immune to snow damage, as Timberwood is. The kit gives the leaves their kinematic body.

## Decisions
- The window is 2x2, not 1x1: the staves are too heavy for a 1 m window.
- The door's head beam has no collider: a player is 1.85 m tall and the doorway is 1.87 m high under it.
- The door is railed on the -z side and scaled like the stave gate on the +z side.
- Half and quarter wall stand on their pivot (y 0 to 1) like the game's Scalewood ones.
- Door and window have about 2,450 corners, over the 1,500 for walls.

## To try in the game
1. Half and quarter walls beside, under and on a stave wall: posts, boards and rails in line, no flicker at the joints.
2. Door and shutters from both sides: open away from the user, sound, close; walk through the door without catching.
3. Leave and come back, and join as a second player, with one open: it shows open at once, and blocks where it stands.
4. A ward stops a stranger from using both.
5. Floors level with the game's wood floor; walls and the door stand on them without a gap.
6. Deep snow does not break the door or the window.
