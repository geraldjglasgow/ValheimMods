# 5. Crystal Windows

Framed windows in the game's see-through crystal, and two roof skylights. Code in `src/Sets/Crystal`, words in
`translations/English.crystal.yml`. Not yet tried in the game.

| Piece | Prefab | Cost |
| --- | --- | --- |
| Window 1x1 | `EBP_CrystalWindow1x1Dark` / `...1x1Wood` | 1 Crystal, 1 Wood (dark: + 1 Tar) |
| Window 1x2 (1 wide, 2 high) | `EBP_CrystalWindow1x2Dark` / `...1x2Wood` | 2 Crystal, 2 Wood (+ 1 Tar) |
| Window 2x2 | `EBP_CrystalWindow2x2Dark` / `...2x2Wood` | 4 Crystal, 2 Wood (+ 1 Tar) |
| Round window in a 2x2 panel | `EBP_CrystalRoundDark` / `EBP_CrystalRoundWood` | 3 Crystal, 4 Wood (+ 1 Tar) |
| Skylight 26 | `EBP_CrystalSkylight26` | 2 Crystal, 3 Wood, 1 Tar |
| Skylight 45 | `EBP_CrystalSkylight45` | 2 Crystal, 3 Wood, 1 Tar |

All copy `crystal_wall_1x1` (sounds, shatter, hammer tab) and need a Workbench. No ZDO keys, no RPCs.

## How it works
- **Panes** (`CrystalPanes`): flat facets round an off-centre high point, rims sunk 2.5 cm in the timber, so one looks
  through a single see-through layer. They throw no shadow (`LetLightIn`), so sun comes in; the game's wall throws a thin one.
- **Strength**: the game's crystal wall has 10 health and carries nothing (`m_supports` off). These have a frame: 400
  health (1x1: 200), and they carry. Rain does not wear them, as the crystal wall. Heavy snow does not break the skylights,
  as it does not break the shingle roof; the windows it can, like the wood walls.
- **Colliders**: the windows' box is tagged `leaky` like the game's walls (no roof for what stands below). The skylight's
  is the roof tile's own box, tagged `roof` and not leaky: `Cover.IsUnderRoof`, `WearNTear.RoofCheck` and the others count it.
- **Rain one sees** (`RainCover`): rain and wet floors are drawn from a depth picture from above
  (`DepthCamera.RenderDepth`, once a second, layers `piece` and `static_solid`), whose shader draws opaque materials only,
  so rain would fall through crystal. Each skylight has an opaque sheet, off except during that call (prefix on, postfix
  off). Local drawing only.
- **Skylight fit**: measured against `wood_roof`, `wood_roof_45`, `darkwood_roof`, `darkwood_roof_45`: same pivot, slope and
  snaps. Neighbours above and below lap about 60 cm into the tile's place, so the window lies between them.

## Decisions
- Two frames (dark and plain wood) because it is one argument (`CrystalTimber`). Skylights only dark.
- The round window's surround is boards, not stone: one more material and much more code for stone.
- The round windows have about 2,100 corners and the skylights about 2,000, over the 1,500 for walls.

## To try in the game
1. Each window beside wood, darkwood and stone walls; a roof standing on a 2x2 window stays up.
2. A skylight in the middle of a thatch and of a shingle roof, 26 and 45: seams outside and inside, and at the eave and ridge.
3. Rain: no drops and no wet shine under the skylight, no "wet" on the player, workbench and fire count as roofed.
4. Sun through a window and a skylight onto the floor; two windows behind each other sort well.
5. Skylight never flashes dark once a second (the sheet must only show in the game's depth picture).
6. With HighSeatPlus: windows and skylights still draw once a building has settled.
