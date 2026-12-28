# Decorate - the Auto-decorate tool

Built 2026-11-03 from the user's words: "We also need to consider an auto decorate tool for a shipyard, where you kinda
have an area selector like with the EarthWright area thing and it auto fills in decorations, maybe allowing the player
to easily use the scroll wheel to have more or fewer decorations. This would need to be really neat and be super
compatible: walkways and docks and player-made docks with vanilla pieces would all need to be decorated without
interfering with the purpose of the area. Also need to make sure decorations are not placed in water (unless they are
supposed to be)."

Reworked the same day after the user tried it: "after choosing the size of the area with the alt scroll and then
clicking, the alt scroll should then allow to add or remove the decoration density ... because you need the regular
scroll wheel to actually zoom in and out to see the whole area. ... We need it to look like an actual functioning
shipyard, and we also need the ability for this area to be way larger and also to work on docks. ... a sawhorse next
to a scaffolding, and there is a shed next to both of those pieces that is pointing away, and then there is an anchor
next to it; that makes no sense. ... The pieces need to make sense and be grouped. And you don't have to use all of
the pieces."

Reworked again on 2026-12-25 after the user found "issues with things being placed weird and not looking right": every
piece settled on all its feet and the ground levelled under big ones, scenes turned to the real shoreline and paths, one
preview changed by hand, worn ground, other looks of the repeated props and small clutter, lights on the land and on
docks of the game's floors.

It reads an area, then composes it from **scenes** (small hand-made arrangements of decorations that belong together:
a carpentry yard, a ship slip, rope works...) and **quay furniture** along the docks, shows them as see-through
previews, and places them as ordinary pieces through the game's own placement and pay path. Code in this folder,
classes `KwDecor*`; the tool's prefab `BS_tool_decorate`.

## How it plays

- **The tool.** Hammer, Misc tab (and Broadside's build menu entry under Transportation, and the game's Decoration
  filter): **Auto-decorate**, right after the dockside decorations. Free, needs no station itself; the decorations it
  places need their workbench, looked for where the player stands, as the game does.
- **The plain mouse wheel is never the tool's**: the tool does not turn, so the game gives the wheel to the camera and
  the view zooms as usual, to see a large area whole.
- **Aiming.** A square is drawn on what is there (ground, floor or the water's surface) round the aimed point, within
  30 m of the player's eyes and half the area's size more: pale. It turns to the floor aimed at (a dock section's own
  way, else the piece's turn), else the camera's heading to 15 degrees. **Alt + wheel** or **[ ]** size it: **6 to 64 m
  across**, 2 m a notch, 24 m at first, kept this session. The lines at the top: "Auto-decorate: an area 24 m across /
  Click reads it · Alt + wheel or [ ]: its size (6 to 64 m) · the wheel zooms as usual".
- **Click: read the area.** The square is locked where it is (its cells laid out from the floor aimed at, or the nearest
  building piece, so floors' edges fall on cells' sides) and read over frames (the square goes warm; the lines count the
  reading's share), then laid out: the previews stand where each decoration would go (a few made a frame) and the square
  goes green (red when nothing fits).
- **Alt + wheel or [ ] with an area locked: more or fewer.** Five densities, 3 at first, kept this session: **a few
  touches, a light yard, a working yard, a busy yard, a bustling yard**. Each density shows the scenes and fillers that
  first come in at it and every one before (below), so turning it adds or takes away whole scenes and their fillers and
  never moves what stays. To change the size of a locked area, Esc and size it again.
- **The lines once laid out** say how busy, which scenes and how many pieces, the total cost against what the player
  has (what lacks in red), whether a workbench is in range, and the keys: "Auto-decorate: A busy yard (4 of 5): a
  carpentry yard, steam bending, a ship slip, rope works and quay furniture, 31 pieces / Cost: ... / Click places them ·
  Alt + wheel or [ ]: more or fewer · N: another layout · Esc lets it go". At a density below the top with nothing more
  that fits it says "nothing more fits".
- **N: another layout** for the same area (another roll of the seed). The same area, size and roll always give the same
  layout.
- **P: the ground worked or left alone** (worked at first, kept this session): "On the ground" and "Worn ground" below. What
  will change is drawn before it is (brown where dirt will show, pale where it is levelled), and the lines say so: "The
  ground will change: levelled a little in 6 places, worn to dirt where people work and walk · P: leave the ground alone".
- **One preview changed**: aim at it and it lights up ("Editing the previews" below).
- **Click inside the square: place.** All of them when the player can pay for all. If not, nothing is placed and the
  lines say what lacks; **Shift + click** places the ones he can pay for (the layout in order, each kept while the total
  is still paid for). Clicking outside the square reads a new area there.
- **Esc** lets the area go (instead of opening the game menu); so does putting the tool away.
- **Ctrl + Z** with the tool in hand takes the last change to a preview back while a layout with any shows, else the last
  auto-decoration placed (below).

### Editing the previews

With a layout showing, the preview under the crosshair (`KwDecorPick`: the camera's ray against each one's box, the
smaller of two in line first) is lit, and a line names it, its scene and the keys. None is a key the game reads there:

- **Middle click** (the hammer's own remove button): it is taken away, and nothing real behind it is touched.
- **Shift + wheel**: turned 15 degrees, on to the next turn it fits at. A piece against a dock's edge, over a piling or on a
  wall is not turned.
- **H**: another in its place: its family's other looks first ("Variety"), then any decoration that stands in such a place
  and is no more than 40 cm larger, each tried until one fits; its wood picked as always ("Woods").
- **Shift + N**: its scene laid out again somewhere else, with new clutter, the rest kept (`KwDecorAgain`); where it fits
  nowhere else it stays, and the player is told. The quay's furniture goes with the dock's rhythm and is not laid out again.
- **Ctrl + Z**: the last change back, one by one; forgotten when a layout or a scene is laid out anew.

Every change passes the layout's own checks, settles the piece on the ground (levelled anew where it must be) and is
refused where it would move the ground under another. A left click still places the whole layout, wherever in the square.

## Reading the area

The area is a square of 0.5 m cells (`KwDecorGrid`), turned to the frame: 12 by 12 cells at 6 m, 128 by 128 (16,384)
at 64 m. The reading runs a pass at a time over frames, at most 4 ms a frame (`KwDecorRead`): the rays down 128 cells a
step, the wall rays 128 cells a step, the floors, the ground and water, the pieces round the area 48 a step, the zones
kept clear, and the fields, each its own step.

- **Rays** (`KwDecorRays`): one down through each cell's middle from 4 m over the aim's height to 8 m under it (a large
  area's band grows with it: 35% of its half-size over, 50% under, so 11 m over and 16 m under at 64 m, for a slope far
  off), against the world, pieces and terrain (never water, ghosts, characters or vehicles), every surface listed top
  down (up to 32). The surface taken is the one nearest the aim's height among those with 2 m clear over them, one more
  than 1.5 m under the aim counted 3 m farther (a roof over a dock leaves the dock; a chest on a dock is what stands
  there; a high dock beside the water aimed at is the dock, not the sea floor under it). The water over it comes from the
  game's own water level (`Floating.GetLiquidLevel`, calm), never from a ray.
- **What a cell is** (`KwDecorSurface`): terrain, dry (ground) or under water (water, with its depth); a **floor**: a
  Broadside dock section's deck (`KwPierDeck`, `Docks/DOCKS.md` "Reading a dock"), or any piece's top that is flat
  (normal 0.9 up or more), of a slab at most 0.8 m thick, supporting (`WearNTear.m_supports`), no furniture and no
  comfort, working at nothing (no chest, station, extension, fire, oven, smelter, fermenter, beehive, bed, door, portal,
  sign, item stand, ladder, ship or cart), not a decoration and not the dry dock's; anything else is **blocked** (a
  chest, a table, a rock, a wall's top). A blocked cell with a floor within 2.5 m under it is **covered**: it counts for
  the floor's width. A floor under water is blocked.
- **Floors** (`KwDecorDecks`): floor cells joined across steps of 0.35 m or less are one floor; one under 3 m² is
  something standing (a table's top). Round each floor: a **drop** (water, nothing, or lower by more than 0.6 m), a
  **step** (ground or another floor within 0.6 m: where it is walked onto), or something **neutral** (a wall, higher
  ground). A floor with no drop, or with more steps than drops round it, is **open** (flush with the ground, or walled
  in): decorated as ground, but a strip 4.5 m across or less and at least 2.5 times as long is a **boardwalk**, kept
  clear. Any other floor is a **dock** or **walkway**, read across its width (the shorter of the two runs of its cells
  through each cell):
  - its **lane**: the middle, at least 1.6 m (`width / 2 - 0.8` from each side), or all but the outer 0.5 m rows when
    narrow: kept clear (a piece set against the dock's edge may reach into it only as far as the dock stays 1.6 m clear
    across with room for a post opposite, "The quay");
  - its **edge band**: the rest, up to 1.75 m in from each side: where deck pieces stand, their backs to the side;
  - a wide dock's (8 m or more both ways) middle past the bands is **open**, decorated as ground;
  - its **end**: the last 1.5 m before a drop along its length (a pier's end) is band, not lane; a cell as near its end
    as its side points to the end (**tip**), so a pier head's edge is its whole width, corners included;
  - its **access**: within 1.5 m of a step (where it is walked onto from the land or another floor): kept clear, the
    ground beside it too; the middle of each floor's access is its **entry** (a path end, the quay's root);
  - each band cell points to its nearer side (or end); the outer row at a drop or a neutral side is an **edge**, at
    water a **water edge**, which is also the shore.
- **Ground** (`KwDecorGround`): ground painted dirt or paved (the hoe's path, a road) in a strip 4.5 m across or less is
  a **path**, kept clear; a wider painted yard is open ground. Every cell's distance to water as the crow flies (up to
  16 m); dry ground within 1.5 m of water and the waterline itself (water 0.4 m deep or less beside dry ground) is the
  **shore**. Steeper than 20 degrees is never stood on (the cell's normal, 0.94 up).

- **Walls** (`KwDecorWalls`): from walkable cells every metre, a ray 1.2 m up along each of the frame's four ways, 0.9 m
  long, against building pieces: an upright face of a wearing building piece, working at nothing, its collider 1.4 m
  tall or more, is a wall face facing that open cell.
- **Kept clear** (`KwDecorKeepClear`, `KwDecorClearRules`, then `KwDecorClear`), from the pieces round the area (the
  game's own list, `Piece.GetAllPiecesInRadius`, once a reading, read 48 a step): a door's front and back (2 m, as wide as
  the door and 0.3 m more); a ladder or stairs (a name with "stair" or "ladder", or a `Ladder`) and 1.5 m round; a
  crafting station 2 m round and a 2.4 by 3 m patch in front of it; a station extension 1 m round; a fire, oven, smelter,
  fermenter or beehive 1.6 m round; a chest 0.5 m round and its front; a bed and 1 m round; a portal's front and back (3 m
  each side); a sign's front; an item stand 0.6 m round; a ship or cart and 1.5 m round; the dry dock (its keel block
  guides and keel blocks and 4.5 m round, the ship designed on it and its fittings and the blueprint table and 2 m round,
  as one box turned as its guide lies, `KwDecorDock`, also kept as the area's dry dock); and a 1.6 m way between each door side, ladder or stairs, station front,
  portal side or dock entry and its two nearest others within 18 m (the paths between them). Each zone is drawn only
  into the cells it can reach. The dockside decorations already standing keep their spacing.
- **Fields** (`KwDecorFields`), worked out last, one a step: from every cell the nearest path or path end, water and wall
  (`KwDecorNear`, as the crow flies); the true ways to the water and to the paths (`KwDecorFlow`: the area blurred over about
  3 m, the way the blur rises, so along a straight shore it is square to it at any angle and along a crooked one it follows
  the bays and not every stone; a dock over the water counts as water); the yard's **heart** (the dry dock, else a ship or
  workbench, else the open ground's middle); its **entrances** (dock entries and painted paths crossing the area's side; else
  the path ends); the walkable heights' range; and where a standing piece may stand (dry level ground or a wide floor's open
  middle, nothing kept clear), the same on the land alone, where people walk, and where people walk or the water is, each as
  the distance to the nearest failing cell (`KwDecorReach`), so a rectangle turned any way is mostly one look.

## Scenes

A scene (`KwDecorScene`, the list in `KwDecorScenes`) is a small hand-made arrangement of decorations that belong
together, in its own frame: its front +Z (the side people work from), x to its right, metres from its middle, each piece
at a place and a turn in it. The gaps written there are the real gaps between the pieces' footprints, sized for a
Viking to work in. A scene is placed **whole or not at all**: its core pieces all fit, or nothing of it is placed; its
**fillers** (pieces that come in one or two densities later) are left out where they do not fit, and every filler stands
against a core piece, so none is ever stranded. A piece not in the game is left
out of its scene until it is; a scene missing a core piece is never placed. A scene is settled in this order: its core, then
the big rigid fillers, then the loose ones.

**Finding its place** (`KwSiteSearch`, a row of the area a step): every metre a middle is tried, its front turned by the
scene's rule at any angle (`KwDecorFacing`), mirrored and not (a piece whose two ends differ, the steam box's kettle or the
rope walk's jack, is turned round in a mirrored scene instead of mirrored). A place goes on only when the scene's needs are
met (`KwDecorLikes.Meets`), every core piece's footprint is on standable cells, its working spaces (aprons: the space in
front where people work, a kettle's end) are walkable (or water, for a scene facing it), and nothing of it reaches into
another scene's room (its footprint grown by its margin, 1 to 2 m, and its aprons). The 16 best by what it likes (with a
little chance, a scene of big pieces 4 less a metre the ground rises under it, and never two within 2 m facing much the same
way) are then tried whole, one a step (`KwDecorStage`): the ground levelled where it must be, each piece where the frame puts
it, settled on the surface there, a degree or so off at random, through every check below; a wall piece on the nearest
building wall within 7 m that faces the scene; the core within 1.2 m of height (never across a terrace). The first that
fits is taken.

**Facing rules**, each the true way there: **Water**, square to the shoreline; **Path**, square to the nearest path within
12 m or toward a path end (else Open); **Heart**, square to the side of the dry dock it stands along, else toward the yard's
heart; **Slip**, the water within 8 m, else the dry dock's side; **Open**, square to what it stands by (a building's wall
within 5 m, the floor under it, the dry dock within 12 m, a path within 6, the shore within 10, else the area) and of those
four ways the one with the most open walkable ground (a 6 m square 4.5 m out, the fewest cells nobody walks on, the area's
outside counted as such; ties toward the heart).

**Needs** (yes or no, `KwNeed`): **WaterFront**, its front within 1.5 m of the water; **Slip**, its front within 3 m
of the water or 6 m of the dry dock; **NearWater**, its middle within 14 m of the water; **Quay**, within 7 m of a dock's
entry; **PathFront**, its front within 2.5 m of a path or path end; **Land**, its core on the land itself, never on a
floor. **Likes** (scores, `KwLike`): **Yard** (+3 with the dry dock within 12 m or a ship or workbench within 14),
**BackToWall** (+1.5 with a wall face within 3 m behind), **Dry** (-3 within 4 m of the water, -1 within 7), **Central**
(-0.06 a metre from the heart), **Outskirts** (+0.08 a metre from the heart, +2 within 5 m of the area's side), **High**
(up to +2, the higher the better), **Entrance** (up to +3 near a way into the yard), **Path** (+1.5 within 4 m of a
path), **Quay** (up to +3 near a dock's entry), **Wet** (+1 within 8 m of the water), **Beside** another scene (up to
+2.5 within 14 m of it); plus up to 1.5 at random. A second copy stands at least its scene's apart from the first; a
scene of one piece (a vane, a heap, an anchor) never within 16 m of the same piece placed by another scene.

### The scenes

In the order they are placed (the pickiest and largest first); the density each first shows at in brackets, its fillers
one or two later.

| Scene | Pieces (frame metres; turn) | Where | Facing |
| --- | --- | --- | --- |
| **A carpentry yard** (1; a second at 5, 20 m from the first, large areas) | lean-to (0, -1.6), its open front to the yard; wood shavings and sawhorses on them (-0.5, 2), 1.5 m in front of the eave; fillers: timber drying rack (3.55, -1.6; 90°) 0.8 m off its side, nail barrels (-3.15, -0.3) at its front corner, the pit saw (-5.3, -1.6; 90°) off its other side, the figurehead bench under its roof (0, -2.05), a plank pile (3.3, 1.9; 90°), the tool wall on a building wall within 7 m (behind the shed when its back is to a building) | Land; likes the yard (dry dock, workbench), a building at its back, back from the water, near the heart; working space 4.8 by 2.5 m in front | Open |
| **A fishing corner** (1; a second at 4, 16 m off) | net drying rack (0, -1), lobster pots (-1.1, 0.6); fillers: the stone anchor (1.1, 0.7) and a mooring post (2.5, 1.9) at the water, the hanging net on a building wall, a fish basket (-2.4, 0.85), a second stack of pots (-2.7, -0.7; 90°) | WaterFront; likes a dock's entry near | Water |
| **A ship slip** (3) | hull frames (0, 0.4; 90°) lying along the water or the dry dock, the scaffold (0.4, -2.45) on the land side 0.45 m off the hull, its toe board to it; fillers: shavings and sawhorses (-3.7, -4.3) behind the scaffold, nail barrels (3.3, -4) at its far end, a plank pile (-0.6, -4.4) | Slip, Land; likes the yard; its launching side may be water | Slip |
| **Steam bending** (2) | steam box (0, 0), its kettle's end kept clear (a 1.9 by 1.6 m space), the spar rack (0.2, -2) behind, the tar pot (4, 1) 1.8 m off its open end; filler: a crate stack (-2.9, -1.9) | Land; likes the yard, dry ground, near the carpentry yard | Heart (the dry dock) |
| **Rope works** (3) | rope walk (0, 0), its jack's end to the rope spool (-3.4, 0; 90°, facing along it), rope coils (3.2, 0.1) at its sledge's end; fillers: spare coils (-3.3, -1.65) behind the spool, a crate stack (2.9, -1.35); people walk along its front | Land; likes a path beside, dry ground | Path |
| **A ship gear store** (2) | oar rack (-3.4, 0), shield rack (-1, -0.05) and spar rack (2.65, 0.15) in a row, backs in line; fillers: the ship's anchor (-5.6, 0.35; 90°) at the oar rack's end, the handcart (-7.4, 0.1) past it, nail barrels (6, 0.15) 0.3 m off the spar rack | NearWater; likes a dock's entry, a path | Path |
| **A sail loft** (4) | sail frame (0, 0) facing its working side, sail bolts (2.45, 0.2) beside it; filler: the pennant line (0.8, -1.5) strung behind | ground or a wide dock's open middle; likes a wall at its back, near the rope works | Open |
| **A notice board** (2) | the notice board | PathFront; likes a way into the yard (a dock's entry, a path at the area's side) | Path |
| **A weather vane** (3) | the vane, 2 m clear round it | Land; likes high ground | Heart |
| **A salvage heap** (4) | the salvage heap | Land; likes the outskirts, near the water | Heart |
| **A ship's anchor by the quay** (4) | the ship's anchor | Quay, Land | Water |

The gangplank is not in any scene: its top (1.5 m) does not reach the scaffold's platform (2.0 m), and the scaffold has
its own ladder; it is placed by hand against a dock or a ship's side.

### Variety and clutter

- **Variety** (`KwDecorVariety`): the props a yard has most of come in other looks made in code: nail barrels (three), lobster
  pots (three), rope coils (two), mooring post and mooring bitt; the crate stack's places also take sacks, a barrel or a
  chopping block, the fish basket's a bucket. The look a layout has least of is taken. Each fits the footprint of the one
  the scenes are measured with.
- **Clutter** (`KwDecorFill`): after the scenes, beside a piece of each scene of several pieces, a barrel, bucket, crate stack,
  sacks, chopping block or plank pile (at the shore a fish basket, bucket, barrel or crates): up to two a scene, one more a
  density; never between the scene's own work pieces, in a working space or another scene's room, or within 9 m of its
  like, three of a kind at most.
- **Lights** (`KwDecorLamps`): a lantern pole at a corner of the working space of the first scene that takes one and of every
  third after it, its lamp in toward where people work, 9 m from any other lantern or beacon (density 2). It goes with its
  scene.

## On the ground

The models have flat undersides, so a piece set at the height of one point hung at one end on any slope (2026-12-25: the
lean-to 22 cm at 6 degrees). Now (`KwDecorSettle`) the ground is measured under the whole footprint, 40 cm apart, on the
game's own terrain points (one a metre, flat between them as its collision mesh is; a floor's top on a floor), and the piece
set on the lowest of it, at most 1.5 cm over it, so no foot hangs. Its uphill side is let in by its `Sink` at most. By kind
(`KwDecorFit.Rest`):

- **Loose** things (pots, coils, anchors, barrels, sacks, shavings, salvage) are tilted to the slope, by their `Lean` at most (6
  to 20 degrees).
- **Upright** ones (posts, racks, the scaffold on its poles) stand plumb.
- **Level** ones (the shed, hull frames, rope walk, spar and drying racks, steam box, net rack, sail frame, pit saw, figurehead
  bench) have the ground levelled under them when it is not level to 6 to 10 cm.

**Levelling** (`KwDecorPad`, `KwDecorSoil`), for any piece of a scene that would not settle otherwise: the footprint and 1.05 m
round it brought to the middle of the heights there, easing out over 1.9 m more. No point moves more than 55 cm, none is
brought down to the water, and any point beside a floor, a building, a rock, the water, a zone kept clear or the area's side
stays as it is; where one of those would have to move more than 12 cm, or the ground under a piece already settled would
move, the place is refused. Pads whose flats meet share a height. With the ground left alone (P) big pieces are let in up to
15 to 25 cm instead, and places too steep for that are refused.

## Worn ground

`KwDecorTrails` (with `KwDecorRoute`), `KwDecorWorn`. Dirt, by the game's own paint: over each scene's working space, a little
round each piece, and along **trodden paths** from each scene's front to the nearest way people already go (a painted path, a
dock's entry, a door, a path to a scene of an earlier density), docks and doors linked first, each the way a person would
walk: round what stands, off the steep, not across the dry dock. Soft at its edges and broken up by a noise fixed to the
place; over about half strength the grass goes, under it the grass stays. Paved and cultivated ground keeps its paint. Only
what goes with the decorations placed is done.

## The quay

Along the docks' edges (`KwDecorEdges`: each dock's outer band row at a drop or a wall cut into straight **runs**, by
floor, by the way out and by row, split at a gap, an access or a step; a run mostly facing the water is a **water run**,
one mostly pointing to the dock's end a **pier head**; each run's usual width across, the middle of its cells' widths so
a branch joining it is not counted). Laid out before the scenes (`KwDecorQuay`, `KwDecorHeads`), every piece set
against its edge with its back to it and facing in (the line found to 2 cm by rays, a dock's curb counting as the end,
`KwDecorWorld.Line`), each searching half a metre either way, then a metre, when its spot is taken:

- **Pier heads** (a dock's end over the water at least 2.4 m wide), ranked by how far they are from where their dock is
  stepped onto: the **harbour beacon** (2) at the outermost one's far corner; the **signal bell** (3) at the next pier
  head's corner, or the outermost one's other corner when it is 4.6 m wide or more; a narrower outermost end (a
  walkway's) gets a **lantern pole** (2) over a corner's piling instead (as below); **pilings** (4) in the shallows 1.8 m off the
  outermost head's corners. The middle of every pier head stays clear.
- **Fishing gear on the pier** (3), on a dock 4 m wide or more: lobster pots and the stone anchor along a water side,
  nearest its outer end, placed together or not at all, the net drying rack beside them (4).
- **Mooring posts** (1) every 7 m along the water sides, and **fenders** (3) hung on the dock's side between them,
  staggered: one side's posts start 1.5 m along, the other side's half a stride on, so one side's post faces the other's
  fender. On a dock section each post stands over the free piling station nearest its place in the rhythm, as one placed
  by hand on a dock (`KwDecorMoorings`, `Dockside/KwDockMooring`, `Docks/DOCKS.md` "Mooring posts on a dock"): over the
  piling, moved in from its axis until the post's back is flush with the deck's side (nothing of it hangs past the edge),
  square to the edge, its rope coil in over the deck, the curb cut round it once placed (so its solid
  test passes over the dock's own curb and timbers, and its spacing is kept from the others); on a game floor dock it is
  set against the edge as before. Fenders need the water deep enough under them (their 1.2 m); nothing stands in the
  water alongside, where a ship moors.
- **Lantern poles** (2) every 11 m along the water sides, alternating sides (one side from 4.5 m along, the other half
  a stride on), each over the free piling station nearest its place in the rhythm, as one placed by hand on a dock
  (`KwDecorLights`, `Dockside/KwDockMooring`, `Docks/DOCKS.md` "Mooring posts on a dock"): its post on the piling's axis,
  so the dock's own piling reads as rising through the deck into it, turned so its lamp (the model's -X) hangs in over
  the deck toward the dock's middle, without its stone cairn (`Dockside/KwDockTrim`), the curb cut round it once placed.
  Its lamp is clear glass with a small torch flame lit inside from dusk to dawn (`Dockside/KwDockLantern`). A station a branch, a ladder, a mooring post or another lantern holds (or is planned at) is passed over. A game floor
  dock has no pilings of its own: there, on one 3 m wide or more (or at a narrow one's end), it stands on the deck against
  the edge, cairn and all, its lamp in over the deck (2026-12-25). The same day these were lantern poles risen from the sea floor beside the dock and
  then dock lanterns on posts of their own beside it; the user: "it literally needs to attach to the existing docks pole.
  And not create a brand new pole."

- **Cargo** (4) every 9 m along the sides of a dock 3 m wide or more: a crate stack, barrel, sacks or fish basket.

A piece set against a dock's edge may reach into its lane (`KwSlot.Reach`) as far as leaves the dock 1.6 m clear across
with 0.5 m more for a post opposite: a 2 m walkway takes only its posts (`KwDecorFit.Reaches`: past the post is only its
rope's coil). A fender hung over
the water and a piece standing on the deck are either side of the edge, so they keep no spacing between them; a mooring
post or lantern pole over a piling (right over where a fender would hang) keeps its spacing from both. The ends where a dock is stepped onto (its access) are never used.

### Woods

Every decoration with wood to be seen in it (47; not the rope coils, sacks, fish basket or dock lantern) comes in all nine dock
woods (2026-12-25, `Dockside/KwDockWoods`; the user's words: "to be built from any Biome, so essentially through every stage of
the game"), and so do the hammock and the trawl net winch.

- **By hand**: with one in hand, **Alt + wheel** steps through the woods the player has come across (`KwDockWoodHand`; the plain
  wheel still turns it). The ghost wears it at once, a line says what it costs, the build panel and the menu show it. The choice
  holds for every decoration, and is kept with the character (`broadside_dock_wood` in his save).
- **Cost** (`KwDockWoods.Cost`): all its wood (Wood, core wood, fine wood) becomes that wood's item, as many, with what binds
  it; the rest as it was; at most five items, as the build panel has six slots and the workbench takes one. Given back whole.
- **The piece** keeps its wood in its ZDO (`bs_dock_wood`, a dock material's id; none is plain wood, as in every older world).
  Every peer sets its recipe, name, health (1.8 times for ancient bark to 4.6 for timberwood; the first three as before),
  weather and fire rules and look from it (`KwDockWood`). A beacon's fuel lasts a quarter longer for each wood past the first
  three, a lantern pole shines a little brighter and farther, a net winch's net holds 2 more fish (12 to 24).
- **The look** (`KwDockWoodLook`, `KwDockRepaint`; only on a screen, once a decoration and wood, when first worn): each bundle
  has a mask of its wood (`assets/bs_dock_<id>_wood.png`, four greys: not wood, grain down, grain across, bark; 36 KB for the 33),
  and those texels take the wood's own grain at the shade the workshop painted them. Fittings (mooring bands, shackle, shield
  bosses, fire basket, vane, lantern arm) take its silver, black metal, flametal or bloodgold; tools, kettles, anchors and the
  bell never do. Code-made ones wear the wood's grain directly.
- **The tool**: each decoration goes with where it stands (`KwDecorTiers`): on or beside a dock section (its deck within 1.5 m)
  that dock's wood; on a game floor the wood going with it (`KwPierKinds.OfFloor`); on the shore within 12 m of a dock section the
  nearest one's; plain anywhere else. **I** makes them all in one wood instead, through those the player knows and round to the
  docks' own again, on a layout showing too.
- The core and fine wood copies of before (`BS_dock_<id>_core`, `_fine`, `KwDockTiers`) stay registered and look and cost what
  they did, out of the hammer; stepped to core or fine wood, the seven the workshop painted wear the same paint.

### Support

The game holds a piece up (`WearNTear.UpdateSupport`, on its owner) by the pieces its boxes touch, each giving its own
support less a loss for the distance between the two pieces' origins (or centres of mass): wood loses 20% of it a metre
sideways (12.5% straight down) and falls under 10. A dock section's origin is at its start, up to 12 m away, so a piece
standing on its deck had full support only near the section's start and none past about 4.4 m along it (7 m straight
down): that is why half the lantern poles the tool stood on docks broke. Since 2026-11-03 a dock section holds anything
resting on its deck at that piece's full support, wherever along it it stands (mooring posts, the beacon and bell at a
pier head, fishing gear, fenders hung on its side, the mooring posts and lantern poles over its pilings, a player's own
pieces), and holds its ladders (`Docks/DOCKS.md`, "Support").

## What a decoration needs

`KwDecorFitCheck`, cheapest first:

1. Its kind of place is one of its piece's (`KwDecorFit.Places`).
2. Every point of its footprint (every 0.25 m, 5 cm in from its sides; the 0.2 m strip along the back of a piece set
   against an edge or wall is left to that line and the solid test) on a cell of its kind of place, never kept clear,
   and not in a path, lane or access unless it may lie in one (`InPath`), it hangs, or it is a piece set against a dock's
   edge within its reach into the lane: **deck**, that floor's band at the slot's height (15 cm); **ground**, ground no
   steeper than 20 degrees and no terrace, or an open floor (how it stands there is "On the ground"'s); **shore**, the same or the dock's band, and for a
   piece made for water the waterline (0.4 m deep at most); **shallows**, water between 0.15 m and its `MaxDepth`;
   **edge**, off the dock and clear down to its height under the deck; **wall**,
   nothing standing under it.
3. Apart from every planned decoration of another scene and every one standing, by the larger of the two spacings
   (pieces of one scene are where the scene puts them; a hung edge piece and a deck piece keep none; a mooring post or
   lantern pole over a piling keeps it from both).
4. The game's own rules (`KwDecorRules`, as the placement ghost's): no no-build location
   (`Location.IsInsideNoBuildLocation`), a ward the player may build in (`PrivateArea.CheckAccess`), not in a dungeon
   unless the piece or the world allows, its biome when it has one, a fire the game keeps off wood (`m_notOnWood`) off a
   wooden floor, and nothing in water whose piece refuses water (`m_noInWater`).
5. Nothing solid in the way (`KwDecorSolids`): each of the piece's own colliders' boxes at its pose (the placing box left
   out), 4 cm smaller all round and lifted 6 cm (a hung piece moved 4 cm off its wall), against the world, pieces,
   vehicles and characters (`Physics.OverlapBoxNonAlloc`); a piece without boxes uses its footprint to its height.

Rules 4 and 5 and the edge's line are the only parts of the layout that ask the world (`KwDecorWorld`); the rest is
plain arithmetic on the reading.

## Densities

Every decoration carries the density that first shows it (its scene's, a second copy's later, a filler's one or two
later, the quay's by piece), worked out once for the whole layout; a density shows those up to it, in the order they
were laid out (`KwDecorLayout.Shown`). When nothing found room at the first densities, all are shifted down so the first
always shows something. In short: **1** a carpentry yard, a fishing corner and mooring posts; **2** steam bending, a ship
gear store, a notice board, the beacon, lantern poles, the carpentry yard's fillers; **3** a ship slip, rope works, a
weather vane, the bell, fenders, fishing gear on the pier; **4** a sail loft, a salvage heap, a ship's anchor by the
quay, pilings, a second fishing corner; **5** a second carpentry yard and the last fillers. A small area holds only what
fits: a 16 m area usually one or two scenes.

## Placing

`KwDecorPlacer`: the ground work first (`KwGroundWork`, asked of the game once), then the pieces, each once the ground under it
is as it will stand (at once where this game keeps that ground, a moment later where another player's does; 4 s at most,
then a piece still more than 25 cm off is left out), two a frame, each through `Player.PlacePiece` (the game's own placement: a networked piece with the
player as its creator, its placing effect and sound, the same as one placed by hand), then paid with `KwGamePay.Take`
(`Player.ConsumeResources`, the game's). Before each, the game's rules, the solid test and its cost are asked again;
one that no longer fits (something moved in) or cannot be paid is left out and counted. A scene's pieces are placed in
its own order (the shavings before the sawhorses on them). It pauses while the player's placement ghost stands on a
launched ship (the rider rule would take a piece placed then as built aboard). Free with the game's no-cost cheat or
the world's no build cost. The player swings once. A mooring post or lantern pole over a dock's piling is tested past
the dock's curb it will cut. A
decoration is then an ordinary piece: removable with the hammer (its recipe given back), worn, warded, saved and
replicated as any.

## Undo

`KwDecorUndo`: the pieces placed in one go are a batch (their ZDO ids). **Ctrl + Z** with the tool in hand removes each
of the last batch still standing the hammer's way (`WearNTear.Remove`: its owner removes it and drops its recipe, the
usual refund), each checked as the hammer checks: this player made it, it may be removed now, no no-build place, a ward
he may build in, the workbench in range. The ground is put back with them: every point's own values from before, where it
still is as the work left it (someone's later digging or paving stays). Where anything else now stands on or beside a
levelled place, or a piece was kept, the levelled ground stays and only the dirt goes; the message says which. Only the last
batch, once, this session.

## Cost of a large area

At 64 m (16,384 cells) the reading casts 16,384 rays down (each through a band 27 m deep) and at most 16,384 wall rays
(four from each walkable cell every metre), 128 cells a step; at a few microseconds a ray that is about a tenth of a
second of rays, spread over some 30 frames at 4 ms (not measured in game). Its passes after the rays, measured offline
(.NET 8, best of five, 2026-12-25; the game's Mono is slower): each step under 2 ms. The layout: 8 to 18 ms in some 640 to 930
steps, each under 1 ms on a quiet machine, within the same 4 ms a frame. The ground work's map and its drawing: about 1 ms,
once each time what shows changes. An edit: 0.5 ms (3 to 4 for the slowest). The previews are stood 6 new or 24 from the pool
a frame, and a density change only stands or puts back the difference. The square's outline has 16 points a side, up to 32
on a large area, laid again only when it moves.

## Decoration metadata

Each dockside decoration the tool may place has a `KwDecorFit` in its `KwDockDef.Decor` (in
`KwDockHarbour.cs`, `KwDockYard.cs`, `KwDockQuay.cs` and `KwDockClutter.cs`, together `KwDockside.Defs`); a def without one (the gangplank) is never placed by the
tool. Where it goes and with what is the scenes' and the quay's business; the metadata is the piece's size and rules.

```csharp
new KwDockDef("ropecoils", "Rope coils", "...", 0f, ("Wood", 2), ("LeatherScraps", 6))
{
    Decor = new KwDecorFit(-0.77f, 0.6f, -0.52f, 0.66f, 0.4f, Deck | Ground | Shore) { Spacing = 0.5f, Rest = KwDecorRest.Loose, Lean = 16f, Sink = 0.06f },
},
```

`new KwDecorFit(minX, maxX, minZ, maxZ, height, places)`, the mesh's real bounds from its origin, or `(width, depth, height,
places)` for a centred one; then any of:

| Field | Meaning | Default |
| --- | --- | --- |
| `width`, `depth` | the footprint on the ground along the piece's own x and z (the BRIEF's W and D, not its H): what it covers visually, including a coil or offcuts lying round it | |
| `height` | its height (the BRIEF's H): a wall piece needs a wall this tall over its lift; an edge piece hangs this far under the deck's top | |
| `places` | any of `Ground` (open ground, open floors), `Deck` (a dock's edge band, back to its edge or a wall), `Edge` (hung on a dock's side over a drop), `Wall` (hung on a wall), `Shore` (the water's edge: ground within 1.5 m, the waterline, a dock's water edge), `Shallows` (standing in water) | |
| `Rest` | how it takes uneven ground: `Upright`, `Loose` or `Level` ("On the ground") | Upright |
| `Sink` | metres its uphill side may be let into the ground | 0.1 |
| `Lean` | a `Loose` piece's steepest tilt, degrees | 12 |
| `Reaches` | set against a dock's edge it may reach this far in whatever the width | 0 |
| `Spacing` | metres kept clear round its footprint from decorations of other scenes and standing ones | 0.6 |
| `InPath` | may lie in a path, lane or access (a flat floor scatter) | false |
| `Wet` | made for the water: may stand at the waterline and in shallow water. **Also clears the piece's `m_noInWater`** (`KwDockside.Configure`), so it is placed there by hand too | false |
| `MaxDepth` | a `Shallows` piece's deepest water | 1.6 |
| `Lift` | a `Wall` piece's origin this high over the floor | 0.4 |

Conventions (the BRIEF's): a standing piece's origin is on the ground at its footprint's centre, its front +Z; a piece
that hangs (`Wall` or `Edge` only) has its origin at the foot of the face behind it, its back on that face (z = 0), the
piece in front. A piece is either standing or hanging: never give one both a standing place and `Wall`/`Edge`. Its
colliders are read from the piece itself for the solid test (its `col_*` boxes), so no collider sizes go here. The
models' own ends, read from their HANDOFFs and used by the scenes: the lean-to open at +Z; the steam box's kettle at -X,
its open end at +X; the rope walk's jack at -X, its sledge at +X; the scaffold's toe board at +Z, its ladder at +X; the
hull frames' bow at +Z; the sail frame's patched face and bench at +Z; the lantern pole's lamp hanging toward -X
(over a dock's piling, -X toward the dock's middle and the cairn left off, `KwDockTrim`); the dock lantern's origin where
its post's axis meets the deck's top, its arm and lamp toward +Z (in over the deck); the mooring post's rope coil at +Z.

Each one's footprint, rest and spacing are in its def. The footprints are the meshes' own bounds, measured from the bundles on
2026-12-25 (before, they were the briefs' round sizes, centred: the mooring post's coil reached 20 cm past its own, the lobster
pots 17, the vane's plate 23). Made in code (`KwDockClutter`; shapes in `KwDockBarrels`, `KwDockGoods`, `KwDockTackle`, `KwDockWork`
and `KwDockCart`, drawn with `KwDockPen`, in the looks of `KwDockLooks`):

| Prefab | What | Recipe |
| --- | --- | --- |
| `BS_dock_pitsaw` | Pit saw, 4 x 1.7 x 2.1 m | 12 Wood, 6 RoundLog, 2 Bronze |
| `BS_dock_figurebench` | Figurehead bench, the ships' carved dragon head on it | 10 Wood, 6 FineWood, 1 Bronze |
| `BS_dock_nailbarrels2`, `3` | Nail barrels, one lying; nail kegs, stacked | 8 Wood, 10 BronzeNails |
| `BS_dock_creels2`, `3` (and `_core`, `_fine`) | Lobster pots, stacked; tipped | 6 Wood, 3 LeatherScraps, 2 Resin |
| `BS_dock_ropecoils2` | Rope coils, stacked | 2 Wood, 6 LeatherScraps |
| `BS_dock_mooringpost2` (and `_core`, `_fine`) | Mooring bitt, over a dock's piling as the mooring post | 6 Wood, 2 LeatherScraps |
| `BS_dock_barrel` | Barrel | 4 Wood, 1 Resin |
| `BS_dock_bucket` | Bucket | 2 Wood |
| `BS_dock_cratestack` | Crate stack | 8 Wood, 1 LeatherScraps |
| `BS_dock_fishbasket` | Fish basket | 3 Wood, 1 Resin |
| `BS_dock_plankpile` | Plank pile | 10 Wood |
| `BS_dock_sacks` | Sacks | 4 LeatherScraps, 1 Wood |
| `BS_dock_handcart` | Handcart (it only stands there) | 14 Wood, 1 Bronze, 2 LeatherScraps |
| `BS_dock_chopblock` | Chopping block | 4 Wood, 1 Stone |

The bucket, fish basket, sacks and rope coils have no solid box (people walk through them; the hammer finds them).

## Adding a decoration or a scene

- **A decoration**: add its `KwDockDef` to the list it belongs with (`KwDockYard.Defs` for the yard's work, rope and sail,
  `KwDockQuay.Defs` for ship gear, light and signal), with `Decor = new KwDecorFit(...)` from its BRIEF size (W, D, H in
  that order) and its kinds of place; `Wet = true` for anything made for the water's edge or shallow water. Then put it
  in a scene, a family or the clutter (`KwDecorVariety`) or the quay: the tool places nothing that none of them names. One made
  in code sets `Made` (a `KwDockMade`: what the pen draws, its boxes) instead of having a bundle; another look of a piece must
  fit that piece's footprint.
- **A scene**: one more `KwDecorScene` in `KwDecorScenes.All`, where in the list says how early it is placed (pickiest
  first): an id, the player's words for it ("a ..."), the density it first shows at, a facing rule, its needs and likes,
  its pieces with `M(piece id, x, z, turn, extra densities, place, ends differ)` in its own frame (front +Z), measured
  from the pieces' footprints so the gaps are real, every filler against a core piece; its aprons (where people work,
  in its frame), `ApronWet` when it faces the water, its margin, and `Copies`/`Later`/`Apart` for a second one in large
  areas. List a piece that must stand on another after it (the sawhorses after their shavings): the placer places in the
  scene's order. Check it in the offline harness (below) on a shore, open ground and a dock before trying it in game.
- **Quay furniture** is code, not data (`KwDecorQuay`, `KwDecorHeads`): a rhythm along the runs or a pier head's corner.

## Docks

The Dock tool's sections (`Docks/`, `BS_pier_*`) are read through `KwPierDeck` (`Docks/DOCKS.md`, "Reading a dock"): a
section's deck is always a floor whatever its deck box's depth, the area turns to its `Forward` (a dock section in the area before any other building piece), and its cells are laid
out from its right edge (`Start + Right * Width / 2`) so both sides fall on cells' sides at every width the tool makes.
Its curbs are found by the edge line's rays: what stands on the deck goes inside them, what hangs goes on the outer
side. Sections joined end to end or by a branch are one floor (no edge at the joint). The game's floors and any other
mod's are read by the same floor rules: a 4 m dock of the game's 2 m floors gets the same quay as a Broadside one.

## Multiplayer

Everything before the click to place is on the player's own game: the aim, the reading (rays and the game's piece
list), the layout, the previews and the drawn ground work (on the ghost layer, never networked), every edit, the square and
the lines. The one new call is the ground work's, `BS_dock_ground` (`KwGroundOwner`), on the game's own terrain compiler of
each zone touched (made first where a zone has none, as the hoe makes it), routed to its owner as the hoe's own is: the
owner changes the points in the compiler's height and paint values the way the game's level and paint tools do, saves them
to its ZDO once and rebuilds; every other peer, a late joiner and a dedicated server load the ground from that ZDO as after
the hoe, and it stays without the mod. The asking game keeps to wards and no-build places and sends each point's target, not
a change, so nothing is done twice. Putting back is the same call. Each decoration is placed through `Player.PlacePiece` and paid through `Player.ConsumeResources`, so every peer
and a dedicated server see an ordinary piece placed by that player; the undo removes through `WearNTear.Remove`, the
hammer's own call to each piece's owner. A dedicated server never makes the driver (it is made when the tool is first
taken in hand).

## Code map

| File | What |
| --- | --- |
| `KwDecorFit` | the metadata: `KwDecorPlace`, `KwDecorFit` |
| `KwDecorTool` | the hammer piece (not turning), `Held`, `AddTo` (from `KwHammer`), `Made` (for `KwBuildMenu`) |
| `KwDecorInput` | `KwDecorClick` (the click), `KwToolWheel` (Alt + wheel owned), `KwDecorHold` (the driver made), `KwDecorEscape` (Esc) |
| `KwDecorDriver` | the per-frame driver: keys, work budget, aim, square, previews, lines, the placing queue |
| `KwDecorSession` | size, density, the locked area's reading and layout, the roll and seed, `Turn`, `Version` |
| `KwDecorAim` | the aim ray, the frame and the cells' anchor |
| `KwDecorGrid`, `KwDecorCell` | the cells and what each is |
| `KwDecorRead` | one reading over frames, a pass a step |
| `KwDecorArea` | what a reading found (`KwWallSpot` too) |
| `KwDecorRays`, `KwDecorSurface` | each cell's surface; floors, obstacles, water, paint |
| `KwDecorWalls` | wall faces |
| `KwDecorDecks` | floors: docks, open floors, lanes, bands, ends and tips, edges, access |
| `KwDecorGround` | paths, distance to water, the shore |
| `KwDecorRuns` | runs along rows and columns, the breadth-first spread |
| `KwDecorKeepClear`, `KwDecorClearRules`, `KwDecorClear` | the pieces round the area a batch at a time, what each keeps clear; the ways between and the marking |
| `KwDecorDock` | the dry dock and its ship as one box turned as it lies |
| `KwDecorFields` | the fields, one a step: `KwDecorNear` (nearest of some cells), `KwDecorFlow` (the smoothed way), `KwDecorReach` (a turned rectangle clear), `KwDecorTable` (cells counted), heart, entrances |
| `KwDecorBox` | a turned rectangle on the ground: containment, overlap, distance |
| `KwDecorKind` | the decorations with metadata (`Find` by id), their solid boxes |
| `KwDecorScene`, `KwDecorScenes` | a scene's data (`KwSceneMember`, `KwFacing`, `KwNeed`, `KwLike`) and the list |
| `KwDecorShape` | `KwRect`, `KwScenePiece`, `KwSceneShape` (a scene as this game has it), `KwSiteFrame` (a scene at a place) |
| `KwDecorSites`, `KwDecorFacing` | `KwSiteSearch` (a scene's search); which way it faces |
| `KwDecorLikes` | needs and likes |
| `KwDecorStage` | a scene tried whole at a place; `KwDecorStand`, one free piece settled |
| `KwDecorSettle`, `KwDecorSoil`, `KwDecorPad` | a piece on all its feet; the ground with the layout's pads; one pad |
| `KwDecorVariety`, `KwDecorFill`, `KwDecorLamps` | families of looks, clutter, land lights |
| `KwDecorTrails`, `KwDecorRoute`, `KwDecorWorn`, `KwGroundMap` | trodden paths, the way walked, dirt and pads as points of the terrain |
| `KwDecorAgain`, `KwDecorEdits`, `KwDecorEditKeys`, `KwDecorPick` | one scene laid out again; one preview changed, its keys (and `KwDecorRemove`), which is aimed at |
| `KwDecorEdges` | the docks' edges as runs (`KwEdgeRun`) |
| `KwDecorQuay`, `KwDecorHeads` | the quay's furniture, the pier heads and fishing gear on a pier; `KwRunTask`, `KwOnceTask` |
| `KwDecorLights` | the lantern poles over the docks' piling stations (`KwDockMooring.Over`), facing the dock's middle |
| `KwDecorMoorings` | the quay's mooring posts: over a dock section's piling stations, else against the edge; their solid test past the dock's curb |
| `KwDecorTiers` | the layout's last step: each decoration in the player's wood, or the one going with where it stands |
| `KwDecorLayout` | the layout's tasks over frames, densities, scene names |
| `KwDecorPlan` | `KwSlot`, a planned decoration, `KwDecorFoot` (footprint, test points), `KwDecorPose` |
| `KwDecorFitCheck` | the cell test and spacing |
| `KwDecorWorld` | the world's part: `KwDecorRules`, `KwDecorSolids`, the edge's line |
| `KwDecorGhosts`, `KwGroundShow`, `KwDecorOutline`, `KwDecorHud` | previews (one lit), the ground work drawn, the square, the lines |
| `KwGroundWork`, `KwGroundEdit`, `KwGroundOwner` | the ground work sent and asked back, as it is sent, done on the terrain compiler's owner |
| `KwDecorCost` | sum, can pay, the part that can be paid, the station, the cost line |
| `KwDecorPlacer`, `KwDecorUndo` | placing over frames, the last batch taken back |
| `KwDecorWords` | every word |

## Patched

`Player.TryPlacePiece` (prefix: the tool's click; the tool is never placed), `Player.RemovePiece` (prefix: a preview aimed at
taken away), `TerrainComp.Awake` (postfix: the ground work's call), `ZInput.GetMouseScrollWheel` (postfix: 0
for the game while Alt + wheel is the tool's, read past it by the tool; the Dock tool's `KwToolWheel` is a second
postfix on the same method, each owning the wheel only while its own tool is in hand), `Player.UpdatePlacementGhost`
(prefix: the driver made when the tool is first in hand), `Menu.Update` (prefix: Esc lets a locked area go). Shared lines elsewhere: `KwHammer` (the tool after
the decorations), `KwBuildMenu.Kit` (in Broadside's entry), `KwToolHint.Takes` and `KwToolPanel.IsTool` (its messages
on the tools' hint line, its description in the tools' taller box), `Broadside.InstallPieces` (`KwDecorTool.Install`
after the decorations), `KwDockDef.Decor` and `KwDockside.Configure` (`m_noInWater` cleared for a `Wet` piece).

## Checked offline

2026-12-25, the woods: the layout harness again on five places with four seeds, every place and turn the same as before (521 of
521 plans), every decoration in its dock's wood or the one chosen, edits and undone edits too; all 47 in all nine woods costed
(what is paid is what is given back, never over five items, never an item twice; stepped to core or fine wood the same as the
old copies); each drawn from its bundle's own mesh in at least five woods with the mod's own repaint, and looked at.


An offline harness (the session's scratchpad `decorharness`, 2026-11-03) compiles this folder's plain-arithmetic files
(the grid, cells, floors, ground, keep-clear marking, fields, tables, scenes, sites, stage, edges, quay, layout, fit
check) against small stand-ins for Unity's vectors and the world (`KwDecorWorld` with no wards and the scenario's solids;
the decorations' metadata read from the Dockside files), reads four synthetic places the way the rays would (a 64 m
shore with the dry dock, a Broadside dock 3 m wide with a branch, a path, a longhouse, a shed and a workbench; 48 m of
open ground with houses, a shed, paths, a workbench and rocks; a 40 m harbour with a 16 by 21 m dock of the game's
floors; a 40 m beach with a 2 m walkway pier 32 m long), lays them out with two seeds and renders each top down at
densities 2, 3 and 5 (cells by kind, lanes, access and kept-clear zones, paths, the dry dock, every piece's footprint
coloured by scene with an arrow to its front). What the images showed and changed: posts placed first crowded the
beacon off its pier head (pier heads now go first); a 3 m dock's half-metre bands took no lantern (the measured reach
into the lane); a pier head's corners went to its sides (a corner now points to the end); a salvage heap stood on a
wide dock's deck (scenes that belong on the land need it); the gear store's anchor stood alone where its spar rack did
not fit (every filler now stands against a core piece); the notice board went to a workbench (entrances are now dock
entries and paths at the area's side); a fender kept a lantern pole's spacing across the edge (hung and standing pieces
keep none). The timing above is from the same harness.

Again on 2026-12-25 (the same way, in the scratch folder): the terrain a mesh with a point a metre as the game's, each scene
settled on it, on five places: a rough 6 degree shore turned 25 degrees off the area, with a dock, a house and a path; an 11
degree shore; rolling open ground with houses and a winding path; a crooked round bay with a dry dock; a 5 m dock of the
game's floors with a head. Over 80 layouts, at every density with only that density's ground work: the largest gap under any
foot 3.3 cm; scenes facing the water within 5.5 degrees of the shoreline in front of them, under 2 on straight shores; no
footprint in another and no solid box in another's as the placing test would find; no point of the ground moved more than
0.55 m. 3,000 random edits and 700 scenes laid out again: the largest gap 3.6 cm, every edit taken back whole. The code-made
models were drawn from their icons' side with one-sided faces and measured against their footprints.

Tried in game 2026-12-28: a yard of 9 pieces read, placed and taken back again on a shore with a pier; barrels in eight woods, each
with its own cost; a hammock's and a net winch's wood changed.

## Not checked yet

The woods, compiled and checked offline only: Alt + wheel with a decoration in hand (no turning, no zoom) and its line; the ghost
changing; the choice after a reload; the repaint read back from the graphics card, and its short hitch when a wood is first
worn; another player and a dedicated server seeing the wood; one built aboard; the old core and fine wood copies beside new ones; I.

From 2026-12-25, compiled and checked offline only: the ground work in the game (the levelling and dirt as drawn and as made,
the grass, a zone's seam, another player owning the ground, a dedicated server, the undo putting it back); the keys on a
preview and its light; the drawn ground; the new pieces' looks, painted textures, tints and rendered icons, the figurehead on
its bench; the lantern poles on the game's floors; how a tilted or let-in piece looks; the time of it all in the game.


Compiled and checked offline only (2026-11-03), never run in game: the tool in the hammer and its icon; the plain wheel
zooming with the tool in hand and Alt + wheel neither zooming nor turning (beside the Dock tool's own wheel postfix); the
square on ground, docks and water up to 64 m; [ ], N, Esc and Ctrl + Z; the reading's real time on a 64 m area (the rays
and the piece list, estimated above) and whether a frame ever hitches; the reading itself on the game's floors, the Dock
tool's docks (curbs, joints, branches as the Dock tool now opens them), walls, a house, a slope, a beach, a painted path,
a wide yard; the keep-clear zones' sides (whether a station's and a chest's working side is the piece's +Z, as assumed);
every scene's look with the real models (the gaps written from the footprints; the lean-to's roof over the nail barrels,
the tool wall inside the shed's back against a building, the hull frames along the water, the steam box turned round in
a mirrored scene), the quay's pieces against a real dock's curbs, the lantern poles over the piling stations (the
post on the piling's axis, no cairn in the preview or placed, the lamp over the deck toward the middle, the curb cut
round it), the mooring posts over the piling stations (flush with the deck's side, their curb cut once placed, their
solid test past it), the woods picked on each dock
material, on a game floor and on the shore near a dock (and their previews and cost), none broken far along a section
(the support fix, `Docks/DOCKS.md` "Support"), the fenders over shallow water, the pilings off a pier head; the previews' see-through look and their spread over frames;
the lines' length with many scenes; the cost line's colours; placing two a frame in a scene's order (the sawhorses on
their shavings), the partial Shift + click, refunds on undo; a dedicated server and a second player seeing the pieces.
The mooring post and stone anchor placed by hand at the waterline and in shallow water (`m_noInWater` cleared) are not
checked either. Aiming the tool at a launched ship says the ship refuses it (the rider rule's message): not tried.
Placing pauses while the player's placement ghost stands on a launched ship: not tried.

## Decisions to confirm

- 2026-12-25: the ground is levelled (55 cm at most) and worn by default, free, P turning both off together; loose things tilt
  with the ground; middle click, Shift + wheel, H and Shift + N on one preview; the ground put back by the undo.

- Alt + wheel and [ ] size the area before the click and set the density after it; resizing a locked area is Esc and
  size again.
- The area 6 to 64 m across, 2 m a notch, 24 m at first; 0.5 m cells at every size (spread over frames, no coarser cells).
- Five densities named a few touches, a light, working, busy and bustling yard.
- The scenes, their pieces, gaps, densities and facing rules above; a second carpentry yard (density 5) and fishing
  corner (4) only in large areas; the gangplank in no scene; steam bending facing the dry dock (or the yard's heart).
- Quay rhythms: posts every 7 m staggered, fenders between, lantern poles every 11 m alternating; the beacon at the
  outermost pier head, the bell at the next; fishing gear only on docks 4 m wide or more; a lantern at a narrow pier's end.
- Lantern poles over the docks' own piling stations (2026-11-03, the user's words: "it literally needs to attach to the
  existing docks pole. And not create a brand new pole."): the post on the piling's axis, the cairn left off, the lamp
  toward the dock's middle; a station holds one mooring post or lantern; on game floor docks it stands on the deck. The dock lantern
  (`BS_dock_lantern`, its own post beside the dock) is placed by hand only.
- Woods (2026-11-03, as tiers of three; since 2026-12-25 any wooden decoration in nine; "when auto decorating it should automatically select the items that fit wood-wise with the
  dock"): a deck within 1.5 m decides; on a game floor the wood going with it (tarred for darkwood); on the shore
  (in the water or within 4 m of it) the nearest dock section within 12 m; anywhere else plain.
- Mooring posts on a dock section over its piling stations, the free one nearest each place in the rhythm (a station
  with a branch, ladder or post passed over).
- A piece against a dock's edge may reach into the lane while 1.6 m plus 0.5 m stays clear across.
- Spacings lowered for the quay's rhythm (mooring post 2 to 0.8 m, beacon 4 to 1.5, vane 3 to 1.5, lantern pole 3 to 1,
  bell 2 to 1, pilings 1.5 to 1); the old themes, "most an area" and weights removed with the old scatter.
