# TODO - EliteBuildingPieces

Open items only; what is done is in the git history. Sizes: S, M, L.

## Next: pure building pieces

The user, 2026-12-29: "I am more looking pure building pieces", that are cool and fit Valheim's theme. So: what a house is built of and stands in the
hammer's building tabs; no gadgets, no furnishings, nothing that stores, moves or gives an effect. All thirteen items were chosen the same day; those no longer listed are merged. For all of them:

- Every rule of the workspace `CLAUDE.md` and of this mod's `CLAUDE.md`. Nobody runs Valheim until the user says so. No `features/<set>.md` for the new
  sets: what to try in the game is added here, under "To try in the game"; reasons go into the commit message.
- Checked by the offline check on the item's own worktree (build without warnings, no PROBLEM line, every picture looked at beside the game's
  piece), and by the game's support formula for every new piece.
- On the game's grid and snap points, so everything goes with the game's own pieces and ours. In every material that makes sense, one hammer entry a shape.
- The set's stub, section and switch exist already (`src/Sets/<Set>/<Set>Set.cs`); a lead changes nothing in another item's set.
- Only Claude Opus 5.6 at extra high effort (`claude-agent/opus#xhigh`) works on this mod, helpers too; GPT-6.3 Astra may review (the user, 2026-12-30). This goes before the model table in `AGENTS.md`.
- Released pieces keep their names, looks and costs. No game art is shipped: shapes from the game's meshes and materials at run time, as before.

All thirteen are in.

When all are in: README, wiki, Nexus text and `CLAUDE.md` (sets, numbers), changelog for the next version. Until then no release: a set without pieces has
a switch that does nothing.

## To change: does not fit well enough (seen in the game, 2026-12-30)

The user: "make sure that everything is very compatible", with the game's pieces, with each other, and as symmetrical as it should be. Found on test walls and roofs of all ten
materials, the game's pieces and ours turn about, and on the showcase buildings. Each item is proved by the same kind of picture in the game. Items marked (r) change the look of
released pieces; names, sizes, snap points and costs stay.

**Roofs** (the user: "a lot of those roof tiles do not go well with each other. they aren't seamless")

- [ ] **R1. Skylights and dormers, every material** (r, M). What covers the roof round the window is their own (`RoofOpening.Covering`), not the roof's: other tile sizes, plain boards over the
      window, a straight edge. Worst: Yggdrasil (nearly black in a light brown roof), core wood (thin logs among thick), thatch (a flat slab), darkwood, grausten. Lay it with the
      material's `RoofCover`, its rows and joints running on from the tiles around.
- [ ] **R2. Strips 1 m wide** (S). Darkwood's shingles are squeezed (0.5 m instead of 0.67 m), so the pattern breaks; keep the width and cut the pattern at the side. Grausten: R3.
- [ ] **R3. Grausten roofs** (r, M). The game's 45 degree tiles are small and rounded; ours (eave, strip, ridge, crest, the other slopes) are flat slabs with a coarse grain.
- [ ] **R4. Timberwood eaves** (S). Flat tabs stick out through the scales one row above the eave, one for each 2 m tile (45 and 67 degrees).
- [ ] **R5. Darkwood at 26 degrees** (S). The eave's row is ragged and does not go on from the game's shingles.
- [ ] **R6. Finewood roofs** (r, S). Some 2 m tiles look lighter or darker than their neighbours, so the squares show (inn, cloister). Find out why first.
- [ ] **R7. Ridge timbers** (S). The game's ridge and our 1 m ridge lie at different heights: steps along a darkwood ridge.
- [ ] **R8. Where two ridges meet** (new pieces, M). A house round a corner has open ends there: a ridge corner and a T are missing in every material and in turf.
- [ ] **R9. Turf ridge** (r, S). A black band runs along its top.

**Walls and doors**

- [ ] **W1. Grausten walls** (r, M). The game's are plain slabs; our 1x1 wall, arrow slit and round tower have brick joints. Plain where they stand in a plain wall.
- [ ] **W2. Saga stones in black marble** (S). Their white ground glares in the sun, the brightest thing in the wall.
- [ ] **W3. Colours of doors** (r, S). Timberwood round door: red brown frame and bright orange hinges. Yggdrasil doors: pale, almost white planks in a red brown wall.
- [ ] **W4. Rough stone** (r, S). The arrow slit is smoother than the wall round it; the lintel shows a black crack from top to bottom.
- [ ] **W5. Yggdrasil half walls** (r, S). Their metal bands lie at other heights than the full wall's, so no band runs through.
- [ ] **W6. Yggdrasil's dark metal** (r, S). In low sun bands, balconies and window bars shine like neon. Compare with the game's own metal beside it.

**Fences**

- [ ] **F1. A high fence for each material** (new pieces, M). Railings, balustrades and wattle are 1.1 m high, the game's fence 2.1 m. In a 5 minute test in the game boar, wolf and hen stayed in all
      of them; lox and asksvin got out of four of our six pens, and an asksvin out of the game's, with nothing broken.
- [ ] **F2. Names** (S). "Railing" and "balustrade" are not found by who looks for a fence: say fence or pen in the name or the description.

**From the code, not seen yet**

- [ ] **C1.** Ours carry no snow (`PieceModel` clears `m_snow`): bare beside the game's snowed-in pieces in the Deep North.
- [ ] **C2.** Ours have no distant look (`LODGroup`): from afar the game's pieces change to a simpler one and ours do not. Look at a mixed roof from 50 m and more.

Fits, measured and looked at: posts, beams and floors (within 2 cm of the game's), stairs, core wood walls, ashwood walls, black marble walls, gables.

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
- [ ] Diagonals: an eight sided house snapped together by hand in finewood and in stone (stone walls snap by their outer faces); thatch and shingle over a cut corner beside
      the game's roofs, dry under them; two diagonal walls in line, one turned round: does anything flicker?
- [ ] Stair rails: one on each side of a wooden and a stone stair, level ones at both ends, walk up and down; a spiral stair with rails both ways round. The game's
      ashwood stair is 1 m wide: with a rail on both sides a player does not fit through.
- [ ] Wattle: walls from 1 m and 30 m, by day and night (shimmer, dark gaps); shelter in a wattle hut, arrows through its window; the gate in a stranger's ward; whether
      a 1 m fence holds a boar.
- [ ] Turf walls: the sods' colours in sun and rain, near and far; doors in the turf doorway, both ways; a turf roof's eave right over it; whether the grass on a wall's
      top pokes through a wood floor laid on it; snapping to stone walls.
- [ ] Carved wood: two posts stacked and three beams in a row carry their pattern on; a head snaps onto a post, a beam's end and a rafter's end; the runes by day and by
      firelight; does the relief stand out in plain wood; a damaged piece of each shape.
- [ ] Roofs: a 6 x 6 m pyramid with tip and eaves in thatch and in stone, dry inside; a 4 m wide house with crest, crossed gable boards and a beast head; 1 m strips beside the
      game's thatch; the eave snapping to a slope's right end; released ridges from the gable end: no flicker.
- [ ] Foundations: push a footing into a slope, stack a second on it, a row round a house; walk along the tops; support colours of walls on them, also on one buried whole;
      the stones beside the game's fence in daylight and rain.
- [ ] Stave church: skirt roof and both corners snapped to walls by hand; a door in the carved doorway, both ways, the relief in sun and by torchlight; walk the 2 m gallery
      and shoot out of it; the spire on a 45 degree ridge with and without posts below; low sun along the joints: any flicker?
- [ ] Ship roofs: hull sections placed from inside aiming at the wall tops; the bow on the gable then stem and head, turned round for the other end;
      a hearth under the smoke opening, in rain; walk over the roof, the hood and the bow's deck; rivets and bands from 30 m in sun.
- [ ] Vaults: base, shafts and capital snapped, a cross vault on four columns and a second beside it; stone walls with their inner face on the grid line, a barrel vault on them,
      the end wall under its end; look up by torchlight for flicker; take out a column, then a wall; stone and wood floors over a vault, walked on and under.
- [ ] Saga stones: a wall with borders above and below by day, in rain and by torchlight - do the figures read at 10 m, is marble's ground too bright; snap blocks beside the game's walls and
      turn one round: does the plait run on; pick up a boss trophy (one message, the block appears, the trophy stays); the Y key on a picture in all three stones; a damaged block of each stone.
- [ ] Garden: a hedge row with corner, arch and end in calm and in storm (do the leaves stay on, does the inside show); walk into it and through the arch; hit, damage and break one;
      a wall trellis on wood and on stone, pergola bays end to end, the Y key on both; stepping stones on uneven grass, a hedge on a slope.
- [ ] Rib arches: snap one by its foot and by the ridge at both slopes, one on a post; take the floor from under one foot, on the ground and a storey up; put one under a roof that stands
      (does the roof's support colour change); look up at the peak by torchlight; how dark is the bone by day.
- [ ] A damaged 4 m wood pole, 4x2 wall and 4x4 floor look worn; a 4x4 marble floor held at one edge; 1 m beams snap.

## Left over

- [ ] Russian words for every set but the core wood.
- [ ] Wiki pages.
