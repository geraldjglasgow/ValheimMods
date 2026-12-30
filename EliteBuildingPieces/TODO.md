# TODO - EliteBuildingPieces

Open items only; what is done is in the git history. Sizes: S, M, L.

## Next: nine additions

Chosen by the user on 2026-12-29 ("make it all except mine rails"). None may run Valheim until the user says so. For all of them:

- Every rule of the workspace `CLAUDE.md` and of this mod's `CLAUDE.md`. No `features/<set>.md` for the new sets: what to try in the game is
  added here, under "To try in the game"; reasons go into the commit message.
- Checked by the offline check on the item's own worktree (build without warnings, no PROBLEM line, every picture looked at beside the game's
  piece), and by the game's support formula for every new piece. Whatever moves, stores or talks to other players works on a
  dedicated server and for a player who joins later.
- The set's stub, section and switch exist already (`src/Sets/<Set>/<Set>Set.cs`); a lead changes nothing in another item's set.
- Released pieces keep their names, looks and costs.

- [ ] **1. Diagonals** (M, set `Diagonals`). In all ten materials, for a 2 m tile cut from corner to corner: a triangular floor (black marble has
      the game's `blackmarble_floor_triangle`), a wall 2.83 x 2 m and a half wall 2.83 x 1 m along the cut, a beam 2.83 m long, and the roofs over
      them at 26 and 45 degrees that close against our straight slopes and ridges without a gap. Snap points on the tile's
      corners. Proof beside the pictures: an eight sided house of our own pieces drawn whole, roof on, no gap wider than 1 cm.
- [ ] **2. More lengths** (S, sets `WoodBasics`, `StoneBasics`). Poles and beams 1 m and 4 m long in every wood that lacks them (finewood and Yggdrasil wood
      have only 2 m; plain wood and ashwood lack 4 m; core wood, darkwood and Timberwood lack 1 m: check the game's list), a wall 4 x 2 m and
      a floor 4 x 4 m in every material that lacks them (the game: stone and grausten walls, grausten floor). Cost and corners at most those of the
      small pieces they stand for. Health as the tier's, grausten by size.
- [ ] **3. Linked castle** (M, set `Defences`). A secret lever works up to eight doors at once, one linked after the other; a lever linked before
      keeps its door (`ebp_lever_door` is a save key). A pressure plate in the three stones: its doors open while a player the ward lets in stands on it
      and shut three seconds after; creatures never work it. The alarm bell can be linked to gates in the same way and shuts them when it rings, by itself or
      by hand; it never opens one, and a portcullis drops.
- [ ] **4. Hung lines** (S, set `Lines`). Three lines on the rope code of `Sets/Grounds/Lines`: a lantern string (lit at night, few real lights),
      bunting in cloth, and a washing line. Hung between two small hooks that go on a post, wall or beam, 2 to 12 m apart, sagging and
      moving a little in the wind. Nobody walks into them, nothing stops on them.
- [ ] **5. Fish tank** (M, set `Furnishing`). Crystal panes in a metal frame, 2 m long, water, sand and weed. Holds up to six fish, which are put in and
      taken out like the weapon rack's weapons and swim about inside on every screen alike, in their size by quality. Broken or taken down: the fish drop.
- [ ] **6. Furniture in every material** (L, set `Furniture`). Table, bench, bed and cupboard in all ten materials, one hammer entry each. Table and bench
      as long as the game's; the bed is the game's Bed (spawn point, roof and fire rules), the cupboard its Container with doors that open. Comfort and its
      group as the game's piece of that kind, so nobody gains by building two. Each material looks like its own houses, not one model painted ten times.
- [ ] **7. Garden** (M, set `Garden`). Hedge (straight, corner, end) and hedge arch, trellis with vines (wall and free standing), flower box for under a window,
      pergola in the seven woods, stepping stones in the three stones, flat on the ground. Leaves and flowers from the game's own plants.
- [ ] **8. Animal housing** (M, set `AnimalHouses`). Stall partition and manger with hay in the seven woods; the manger is for looks (feeding is
      GrindstoneSkills' Animal Feeder). A nest box: eggs tame hens lay within 8 m go into it, with their quality, until it is full, and do not hatch there. Works
      with GrindstoneSkills and Hearthhold installed and without.
- [ ] **9. Sauna** (M, set `Sauna`). A stove with hot stones that burns wood, two heights of benches to sit on, a bucket. Pouring water on hot stones makes steam. A
      player who sits under a roof within 4 m of a hot, steaming stove for 30 s gets five minutes of frost resistance as the frost mead
      gives it, once more only after it ran out.

When all are in: README, wiki, Nexus text and `CLAUDE.md` (sets, numbers), changelog for the next version.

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
