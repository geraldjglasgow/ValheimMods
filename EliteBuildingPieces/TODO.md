# TODO - EliteBuildingPieces

Open items only; what is done is in the git history. Sizes: S, M, L.

## Next: pure building pieces

The user, 2026-12-29: "I am more looking pure building pieces", that are cool and fit Valheim's theme. So: what a house is built of and stands in the
hammer's building tabs; no gadgets, no furnishings, nothing that stores, moves or gives an effect. All thirteen items were chosen the same day. For all of them:

- Every rule of the workspace `CLAUDE.md` and of this mod's `CLAUDE.md`. Nobody runs Valheim until the user says so. No `features/<set>.md` for the new
  sets: what to try in the game is added here, under "To try in the game"; reasons go into the commit message.
- Checked by the offline check on the item's own worktree (build without warnings, no PROBLEM line, every picture looked at beside the game's
  piece), and by the game's support formula for every new piece.
- On the game's grid and snap points, so everything goes with the game's own pieces and ours. In every material that makes sense, one hammer entry a shape.
- The set's stub, section and switch exist already (`src/Sets/<Set>/<Set>Set.cs`); a lead changes nothing in another item's set.
- Released pieces keep their names, looks and costs. No game art is shipped: shapes from the game's meshes and materials at run time, as before.

**Gaps**

- [ ] **1. Diagonals** (M, set `Diagonals`). In all ten materials, for a 2 m tile cut from corner to corner: a triangular floor (black marble has
      the game's `blackmarble_floor_triangle`), a wall 2.83 x 2 m and a half wall 2.83 x 1 m along the cut, a beam 2.83 m long, and the roofs over
      them at 26 and 45 degrees that close against our straight slopes and ridges without a gap. Snap points on the tile's
      corners. Proof beside the pictures: an eight sided house of our own pieces drawn whole, roof on, no gap wider than 1 cm.
- [ ] **2. More lengths and stair rails** (M, sets `WoodBasics`, `StoneBasics`, `Metalwork`). Poles and beams 1 m and 4 m long in every wood that lacks them (finewood
      and Yggdrasil wood have only 2 m; plain wood and ashwood lack 4 m; core wood, darkwood and Timberwood lack 1 m: check the game's list), a wall
      4 x 2 m and a floor 4 x 4 m in every material that lacks them (the game: stone and grausten walls, grausten floor). Cost and corners at most those of
      the small pieces they stand for. Health as the tier's, grausten by size. Rails that follow the straight stairs, left and right, in the ten
      materials and seven metals, meeting our level railings at the top and the foot; one for the spiral stairs' outer edge, both ways round.
- [ ] **3. Roof finishers** (M, set `Roofing`). For every roof covering we have, and for the game's thatch and shingles where they look right: the tip where four
      slopes meet (26, 45, 67), a slope and a ridge 1 m wide, eaves that reach out past a wall, and gable boards for the roof's ends, plain and
      with carved ends. Proof: a square house with a pyramid roof and a 3 m wide one with gable boards, drawn whole without gaps.

**The first days**

- [ ] **4. Turf walls** (S, set `TurfHouses`). Stacked sods about 1 m thick with grass on top: wall 2 x 2 and 2 x 1, corner, gables 26 and 45, a doorway framed in wood.
      They go under our turf roofs. Built with a workbench from stone, wood and what our turf roofs cost. Look: `Roofing/TurfSods`, sods laid in herringbone.
- [ ] **5. Wattle** (S, set `Wattle`). Branches woven between stakes: wall 2 x 2, 2 x 1 and 1 x 1, gables 26 and 45, a low fence and its gate, a window opening.
      The cheapest walls there are, and the weakest. The weave closes the wall: rain and wind stay out as with the wood wall.
- [ ] **6. Boulder foundations** (S, set `Foundations`). Rough fieldstone: a footing 2 x 1 and 2 x 2 m with a sloping face, its corners in and out, a retaining wall 2 x 2 m, a
      footing stone under a post. They reach 1 m into the ground, so nothing hangs in the air on a slope, and carry stone walls as the ground does
      for stone.

**Viking**

- [ ] **7. Carved posts and beams** (M, set `CarvedWood`). In the seven woods: post 2 m, beam 2 m and wall panel 2 x 2 with cut knotwork, a post with runes, and
      ends for posts and beams with a dragon, a raven, a wolf and a serpent. The carving is cut into the mesh, not painted; at most 2,500 corners.
- [ ] **8. Upturned ship roof** (M, set `ShipRoofs`). A longship keel up on the walls of a hall 6 m wide: hull sections 2 m long for the middle, narrowing ones and a carved stem for
      each end, any length. Clinker planks outside, ribs and thwart beams to be seen inside, a smoke opening. Keeps the rain off. In the seven woods.
      Proof: a hall 6 x 14 m drawn whole, from outside and from inside.
- [ ] **9. Stave church** (L, set `StaveChurch`, after 3 and 7: it uses their gable boards and carving). A skirt roof that leans on a wall (straight, corners in and out) so roofs stack in tiers, a
      doorway with twisting beasts, an open gallery with St Andrew's crosses, a spire in two parts and a small ridge turret. In the seven woods. Proof: a whole church
      of three tiers drawn from our pieces.

**Grand halls**

- [ ] **10. Columns and vaults** (M, set `Vaults`). In the three stones: round and square column (base, shafts of 1 and 2 m, capital), barrel vault and cross vault
      over 4 x 4 m, a half vault for along a wall. Stone holds nothing sideways: weighed so that a vault stands on its walls or columns alone.
- [ ] **11. Rib arches** (M, set `RibArches`). Giant ribs as hall supports: half arches of 2, 3 and 4 m reach that meet at the top (4 to 8 m wide), a rib post, a
      spine piece along the ridge, a jaw as a gateway. They carry a roof, cost bone fragments and look like the game's own giant bones.
- [ ] **12. Saga stones** (M, set `SagaStones`). Wall blocks 2 x 2 and 1 x 2 m in the three stones with scenes cut into them: a ship, warriors, a hunt, a feast, and one for the
      fight with each of the eight bosses, a border of knotwork that runs on from block to block. A boss' block shows up in the hammer with its trophy, as its statue.

**Outside**

- [ ] **13. Garden** (M, set `Garden`). Hedge (straight, corner, end) and hedge arch, trellis with vines (wall and free standing),
      pergola in the seven woods, stepping stones in the three stones, flat on the ground. Leaves and flowers from the game's own plants.

When all are in: README, wiki, Nexus text and `CLAUDE.md` (sets, numbers), changelog for the next version. Until then no release: a set without pieces has
a switch that does nothing.

## To try in the game

Everything in sets 12 to 21, the reworked crystal windows, the fireplace, the material key and the new health values has only been checked offline. Each
set's `features/<set>.md` ends with its own list; these first:

- [ ] The material key (Y) in the menu and with a piece in hand; the search; one message for a new material.
- [ ] The crystal windows, the fireplace, the metals and the stained glass in real light.
- [ ] A tower with spiral stairs, a house with each roof, a greenhouse with a crop from another land.
- [ ] Lift with a cart, ferry, zip line, market stall (and Haldor's window after it), livestock gate, tar cauldron, bell, levers.
- [ ] The first start: every icon is rendered once.
- [ ] A dedicated server and two players: the weapon rack used at once, a bridge owned by another, a hidden door seen by a stranger.
- [ ] Rain on the skylights, damage and fragments, snapping by hand.

## Left over

- [ ] Russian words for every set but the core wood.
- [ ] Wiki pages.
