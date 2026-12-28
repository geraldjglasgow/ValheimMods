# Fit-outs

A launched ship saved as a design with everything built aboard it, and that design's ship fitted out again in one go.

## How it plays

- **Saving.** Shift + E at a launched ship's helm (tiller or captain's wheel) opens "Ship's plans"; "Save as a design" asks
  for a name. The blueprint table's "Save launched ship" does the same for the ship the player stands on, else the nearest
  within 60 m, into the folder its window shows. The design is the ship as it is now: changes made at sea are in it, removed
  parts are not, nor is any damage; its name boards say the ship's name. It also builds on the dry dock.
- **What is kept** of each piece aboard: its prefab, its place and turn, and only its looks and settings (`KwFitOutKeys.Names`):
  a sign's words, an armour stand's pose, a crate's marks, a hammock's shape, a dock lantern's post, a cannon's lay and
  whether its breeching is made, a flag's cloth. Never contents, owners, spawn points, locks, fuel, ammunition or items on
  stands.
- **Building.** The hammer's entry launches the ship at the ship's own price, unchanged, and says what the fit-out costs on
  top. The helm's hover then shows how many pieces are left and their whole cost, and "Ship's plans" has "Place the fit-out":
  every piece he can pay for is placed, a few a frame, each paid as it is placed at the piece's own recipe as the game has it
  now (never a price from the file). What is left stays on the ship for later or for a crewmate. The message names what was
  left out: not in this game, not built aboard on this server (`KwShipRiderRules`), away from the hull, no crafting station
  near, warded, not enough to pay. "Forget the fit-out" (pressed twice) drops the rest.
- **On the dock** a design builds without its fit-out. Saved again under the same name it keeps it while the hull's length,
  beam and top deck are the same (to 0.1 m); on a changed hull it is left out and the player told.
- Breaking the ship up gives back what was really paid, as before: the riders' own drops.

## Identity

| What | Names |
| --- | --- |
| Design file | an optional list `fitout` after `pieces`, the same rows in the same frame, at most 1000 (`KwBpFile.MostFitOut`); absent when empty, so older files read and write as before and older versions pass over it |
| ZDO keys on a `KW_ship` | `bs_fitout` (the pieces in the ship's frame, packed as `kw_ship` is, written once at launch), `bs_fitout_done` (which are done, hexadecimal bits, `KwFitOutMarks`), `bs_fitout_by` (whose turn it is, a session id), `bs_fitout_till` (until when, network time in ms) |
| RPCs on a `KW_ship`, to its owner | `BS_FitOut_Claim`, `BS_FitOut_Done` (package: a count and the numbers), `BS_FitOut_Free`, `BS_FitOut_Forget` |
| Patches | `ShipControlls.Interact` prefix (`KwFitOutHelm`), `ShipControlls.GetHoverText` postfix (`KwFitOutHover`) |

`kw_ship` never holds the fit-out, so no price, sea edit or figure sees it.

## Multiplayer

The launching game writes `bs_fitout` with the ship. To place it a player's game asks the ship's owner for the turn; the owner
writes his session and 20 s into the ZDO, lengthened by each report of pieces done, so two players never place at once and a
turn left by a player who logs off runs out. His game places ordinary networked pieces (`Player.PlacePiece`, then
`KwShipRider.Place`) and reports their numbers; only the owner writes the marks, a dedicated server too. Before each piece he
looks whether that prefab already rides the ship at that place (5 cm, 3 degrees): then it is only marked, not placed or paid,
so a crash between placing and reporting never doubles one. All of it is in the ZDO, so it survives a new owner, an unload and
a restart.

## For other pieces

A new piece built aboard whose look is in its own ZDO key: add the key to `KwFitOutKeys.Names`. If it reads it only as it
wakes, make its component an `IKwFitted`; `Fitted()` runs in the placing frame, after the values are written.

## Code

`KwFitOutKeys` (what is kept, given back), `KwFitOutSave` (a ship as a design), `KwFitOutKeep` (kept when a dock's ship is
saved over it), `KwFitOutStore` + `KwFitOutMarks` (the ZDO), `KwFitOut` (on the ship: the turn, the calls), `KwFitOutWork` +
`KwFitOutRun` (placing), `KwFitOutRules` + `KwFitOutTally` (what is refused, said), `KwFitOutCost`, `KwFitOutWords`,
`KwFitOutWindow` + `KwFitOutHelm` (the window, Shift + E, the hover).

Tried in game 2026-12-28: a Merchant Cog saved at the helm with 9 pieces, launched again, "Place the fit-out": all 9 at the same
places. Building free; paying for it not tried.

## Not checked yet

Compiled, and its texts checked offline (round trips, marks, corrupt text, turning with the ship, the price unchanged). Not
seen in game: placing on a ship in waves, the turn between two players on a dedicated server, a hammock whose hook is fixed
into another piece (hammocks are placed last for it), the window and the five buttons' width at the table.
