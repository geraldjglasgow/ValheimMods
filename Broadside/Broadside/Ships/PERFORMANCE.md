# What launched ships and dockyards cost, and how it is kept down

Made 2026-12-25 (the user: "do all the performance fixes"). Tried in game 2026-12-28 (3840 x 2160): 11 ships
loaded, 5.6 ms a frame, riders 0.003 ms and sails 0.011 ms of it; one ship 3.7 ms; loot stayed on the deck in a full storm at
8.5 m/s, so the boxes' own layers hold items and no separate floors were made. To measure in game: `devcommands`, then `kwship perf` beside a ship, before and after a change.

## The ship's boxes

A launched ship is one body with many box colliders, and some of Unity's work on a body grows with the square of their number
(`PROBLEMS.md`, "Frame drops near a ship in multiplayer only"). Never move a launched ship by its transform.

**One set of boxes.** Dropped items used to land on a copy of every box on the UI layer. Now each box asks for the item layer itself
(`KwShipItemFloors.Meet`, `Collider.includeLayers`). Unity's rule for two colliders (Unity 6000.0 docs, `Collider.layerOverridePriority`):

1. both decide alike: that stands;
2. only one of them has an include or exclude override: its decision stands;
3. both have: the one with the higher `layerOverridePriority` decides;
4. at equal priority: no contact.

Nothing in the game overrides layers, so a ship's box meets an item (rule 2), and for every other layer its answer is the layer table's own.
Read from the game's files (6000.0.85f2): `vehicle` meets neither `item` nor `Water` (so the ship still never sits on the sea's surface),
and everything the UI copies met besides items (`piece`, `terrain`) `vehicle` meets already.

- An item now falls out through a shot hole, as shots pass it (the copies kept their floor over holes).
- Railings still let items through, as before; pieces built aboard are on `piece`, which meets items anyway.
- `KwShipItemCheck` tries the rule once a session, as the first ship is built, with three bodies 3500 m up: an item must stay on such a box
  and a body on the water's layer must fall through. If not, it logs a warning and every ship gets copies again (`KwShipItemFloors.Refuse`).
- The .cfg's `Performance` / `SeparateItemFloors` (off, each player's own) asks for the copies by hand. They now cover only boxes an item can
  lie on (leaning under about 70 degrees), so in that mode an item can slide out through a hull's side.

**Fewer boxes.** `KwSkinMerge` joins neighbouring hull boxes where one box holds to the same measures as each alone (every drawn point
within 2 cm of its plane, its edge within 3.5 cm of the drawn face). One side is worked out and mirrored. `KwLevelBoxes` joins level decks,
floors, keels and roofs that run on into each other (at most 2 cm narrower) and drops a box wholly inside another. Names, holes, openings and
the per-part lists sea edits replace are as before: hull and cabin walls are joined only within their own part.

Boxes of the ready-made ships (railings apart; before, the item copies doubled the total):

| Ship | Before, with copies | Now | Hull sides before / now |
| --- | --- | --- | --- |
| Black Gull | 3180 | 1111 | 1116 / 703 |
| Fjord Skiff | 770 | 253 | 349 / 223 |
| Fjord Wasp | 834 | 261 | 383 / 231 |
| Hearth Barge | 1034 | 288 | 418 / 199 |
| Little Gull | 2036 | 746 | 705 / 468 |
| Merchant Cog | 1486 | 468 | 522 / 288 |
| Sea Raven | 1054 | 387 | 491 / 355 |
| Skerry Sprite | 926 | 202 | 416 / 169 |
| Storm Petrel | 2102 | 753 | 725 / 468 |
| War Raven | 1114 | 411 | 521 / 379 |
| Wayfinder | 1754 | 605 | 631 / 396 |

Every drawn point of the planking is within 0.7 cm of a box, before and now. More of the boxes' faces lie 2 to 3.5 cm off the drawn hull
than before (up to 13.6% of points on the small boats, 5.5% before); past 3.5 cm it is at most 3.8% (2.5% before). 3,804 test holes shot
square through the planking of eight of the ships open the joined boxes as they opened the old ones, the wood beside them held as before.

## Pieces built aboard (riders)

No rider has an `Update`. The ship steps them in one loop (`KwShipRiders`): each frame every rider's ZDO revision is compared (a cannon hauled
about the deck is followed the same frame, as before), and each has its upkeep once a second, a few a frame in turn. With no rider and its id
written the ship's loop is off. Parked riders and new ones wait in `KwShipRiderPark`: at the end of the frame a ship takes all of its own at once,
the body's mass kept once and their colliders joined once, in place. Parked upkeep is once a second (it was twice), a ship's ZDO looked for
once for all its pieces. Nothing saved or sent has changed.

## Far looks

`KwFarLook.Fit(piece)`: one line on a prefab once its look is on it. A placed piece then draws its full model near, thinned meshes
(`KwFarMesh`, made once a mesh off the main thread by `KwFarWork`) under 9% of the screen's height (a 2 m piece from about 17 m), no shadow
under 3% if smaller than 3 m (52 m), nothing under 1.2% (130 m); all times the game's object detail setting. Prefabs, ghosts, previews and
icons are untouched, a server adds nothing. Use `KwFarLook.Again(piece)` after making a placed piece's look again. Only meshes the prefab wears are thinned; one a
piece makes for itself (a dock lantern's post) is drawn whole. On the dockside decorations (the code-made ones too), storage crates, sea chests, ammunition piles and ship decorations. The lantern pole is drawn whole until it is gone (its meshes are trimmed as it stands). Docks are left out: 700 to
1760 triangles a section, thinned hardly less.

Triangles near and at the middle distance, one of each decoration, storage crate and pile (the lantern pole and dock lantern apart): 85,114 and
about 31,500 (37%). Among them
netrack 6552 / 821, creels 5810 / 2133, scaffold 5176 / 796, hanging net 4520 / 904, drying rack 3366 / 975, ship's anchor 2611 / 690,
steam box 2058 / 442, tool wall 2030 / 484. Hardly helped: rope coils 68%, mooring post 74%, tar pot 77%, small slatted crate 80%, cannonball
pile 96% (a mesh that keeps over 85% is drawn whole).

A launched ship past 120 m (back within 110 m) draws its hull, decks, railings, masts and sails only (`KwShipFar`): no fittings, ropes or
small pieces aboard. Railings stay because they are part of its outline. Ribs and other inside timbers stay: they share meshes with the keel.

## Sails and ropes

- A sail's cloth is worked out on a thread of its own (`KwClothStep`, `KwClothThread`; not `KwOffMain`, which makes a little garbage a job) and
  written into its mesh a frame or so later. 30 times a second within 35 m, 15 to 60 m, 7.5 to 100 m (it was 30 and 15, to 80 m); the sails'
  turns are spread over the frames. .NET 8, on a busy PC: a step took 77 to 326 microseconds, all of it on the main thread before; handing one
  over takes about 2 there (one in a hundred up to 0.7 ms while 45 other processes were building), plus writing the mesh, which only a run in the
  game can time. No garbage (the wind's own step made 40 bytes); the cloth comes out the same.
- `KwBoomSwing` keeps the parts it turns (`KwBoomParts`); a swinging boom's or jib's sheet makes no list.
- A launched ship's mast's fixed ropes are one mesh of thin tubes (`KwRopeMesh`), one a mast and not one a ship, so a falling mast can part its
  own: the line renderers stay, switched off, and come back on as it falls. The boom's sheet and lift, the ropes that follow a sail and the jibs'
  stays are still lines.

## Idle components

Ship door and window leaves are switched off at rest and woken when a state changes; ship hatches and crate lids look ten times a second at rest,
not every frame. Left as they are, in other areas: `KwWheels` rolls every cannon's four trucks each frame though it stands still, and
`KwShipWindlass` sets its cable each frame (it is drawn in the world's space).

## Not checked yet

Only a run in the game can show: items lying on decks of a moving ship, and the check's verdict in the log; frame times; the look of the thinned
meshes, of the tube ropes beside line ropes, and the steps between levels; riders boarding as a ship loads with many pieces, on a server with two
players; a mast falling and put back with its merged ropes; the cloth thread under the game's own runtime.
