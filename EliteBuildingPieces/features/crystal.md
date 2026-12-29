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

All copy `crystal_wall_1x1` and need a Workbench. No ZDO keys, no RPCs. They are the Darkwood and Wood members of the shapes
`CrystalWindow1x1`, `1x2`, `2x2`, `Round`, `Skylight26`, `Skylight45`; the other materials are in `glazing.md` and use this code.

## How it works
- **Bars** (`Fretwork`): one sheet with openings cut in it, not sticks laid together. Every opening is chamfered all round, so the chamfers
  mitre in the corners; uprights run through, cross bars are flush with them; the sheet's rim is the rebate inside the frame and
  reaches 4 cm into it. Skylights and the round window's spokes, hub and rim are the same. (The first release's loose bars were a
  fault the user reported.)
- **Frames**: `TimberCasing` (squared, log or hewn, by the wood) and `StoneCasing`. `RoofOpening` is the roof tile round a skylight or a
  dormer, `SkylightStuff` its covering in each material.
- **Panes** (`CrystalPanes`): flat facets round an off-centre high point, rims sunk 2.5 cm in the timber, so one looks
  through a single see-through layer. They throw no shadow (`LetLightIn`), so sun comes in; the game's wall throws a thin one.
- **Strength**: the game's crystal wall has 10 health and carries nothing (`m_supports` off). These carry, and have their wood's health
  (1x1: half), damage rules and sounds: rain wears the plain wood ones, as it does a wood wall. Neither rain nor heavy snow wears the
  skylights, as with the game's roofs.
- **Colliders**: the windows' box is tagged `leaky` like the game's walls (no roof for what stands below). The skylight's
  is the roof tile's own box, tagged `roof` and not leaky: `Cover.IsUnderRoof`, `WearNTear.RoofCheck` and the others count it.
- **Rain one sees** (`RainCover`): rain and wet floors are drawn from a depth picture from above
  (`DepthCamera.RenderDepth`, once a second, layers `piece` and `static_solid`), whose shader draws opaque materials only,
  so rain would fall through crystal. Each skylight has an opaque sheet, off except during that call (prefix on, postfix
  off). Local drawing only.
- **Skylight fit**: measured against `wood_roof`, `wood_roof_45`, `darkwood_roof`, `darkwood_roof_45`: same pivot, slope and
  snaps. Neighbours above and below lap about 60 cm into the tile's place, so the window lies between them.

## Decisions
- The round windows have about 2,100 corners and the skylights up to 1,800, over the 1,500 for walls; the straight windows are under 1,000.
## To try in the game
1. Each window beside wood, darkwood and stone walls; a roof standing on a 2x2 window stays up.
2. A skylight in the middle of a thatch and of a shingle roof, 26 and 45: seams outside and inside, and at the eave and ridge.
3. Rain: no drops and no wet shine under the skylight, no "wet" on the player, workbench and fire count as roofed.
4. Sun through a window and a skylight onto the floor; two windows behind each other sort well.
5. Skylight never flashes dark once a second (the sheet must only show in the game's depth picture).
6. With HighSeatPlus: windows and skylights still draw once a building has settled.
