# TODO - EliteBuildingPieces

Open items only; what is done is in the git history. Sizes: S, M, L.

## Next: pure building pieces

The user, 2026-12-29: "I am more looking pure building pieces". So: what a house is built of and stands in the hammer's building tabs; no gadgets, no furnishings, nothing that stores, moves or gives an effect. None may run Valheim until the user says so. For all of them:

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
- [ ] **3. Garden** (M, set `Garden`). Hedge (straight, corner, end) and hedge arch, trellis with vines (wall and free standing),
      pergola in the seven woods, stepping stones in the three stones, flat on the ground. Leaves and flowers from the game's own plants.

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
