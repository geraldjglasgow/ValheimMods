# Climbable rigging

A mast's shrouds as a fan with ratlines on each side, climbed hand over hand. A choice in the Sail tool's window, page
"Tops and rigging", row "Rigging": Plain (one shroud a side, as every mast had) or Climbable. On the dock and at sea, for
a new mast and in its edit window. Tried in game 2026-12-28: E on the ropes, up to the crow's nest in about 9 s and onto it by himself, Shift + E back down, let go 6 m up without harm.

## How it plays

- **The rigging.** Two to four shrouds a side, one of them where the plain one was if there is room, from deadeyes on
  chainplates along the ship's side up to the mast, ratlines about 0.38 m apart from just over the deadeyes. They end
  under the mast's lowest platform, or at the masthead without one. The mast above a platform has a shroud a side down to
  its rim.
- **Where it goes** (`KwFanFit`): behind the sails on a square rigged mast, before the mast where a boom swings behind it.
  Moved along the side round gunports, windows and cabins, at most about halfway to the next mast; a shroud fewer when
  there is no room. A side that takes none keeps its plain shroud, and the window says so.
- **Sails.** A boom swings out only until its sail would bear on the lee shrouds (50 to 62 degrees on the ready-made ships,
  82 without). A square sail blown back lies against the shrouds.
- **Climbing.** E on the ratlines, from the deck, the water, a dock or a boat alongside. Forward and back climb, run is
  faster, he stops anywhere and looks about. Climbing on past the top steps onto the platform, past the bottom onto the
  deck; E does the same near either end; jump lets go, inboard. With no platform he stops with his head under the yard.
  Shift + E on the platform goes onto the ratlines; the pegs still go up at once with E.
- **Letting go.** Death, a teleport, another hold, the mast shot down, the ship over on its side or going under, the ship or
  mast gone: he is let go where he is. Ropes tied on again by a sea edit are found again; if none come back in 3 s, or the
  game is left, he is put on the deck. The fall after a climb never hurts (`KwSoftLanding`).
- **Default.** A new mast given its first platform turns climbable by itself until the player picks the row; a mast already
  built keeps what it has.
- **Cost.** Leather scraps, one per 2 m of mast; from the Plains tier on, linen thread, one per 3 m (`KwRigCost`), so in the
  hammer, the table, refunds and putting a fallen mast back.

## Identity

- Saved text: the part `rigging,climbable` at the end of the mast's text; plain writes nothing, so old texts read, draw and
  cost as before.
- No new prefab, ZDO key, RPC or setting. Patches: `Player.FindHoverObject`, `Player.SetControls`, `Player.UpdateAttach`,
  `Game.Shutdown` (`KwRatlinePatches`).

## Multiplayer

- Every screen lays the same ropes from the blueprint, plain maths; a dedicated server lays none.
- The climber is held as the game holds a player to a ship's mast (`Player.AttachStart`, `attach_mast`) to a point under the
  ship that moves up and down the web, so the ship carries him and the game's own sync places him on every peer relative to
  the ship. Every peer sets his hands and feet from that place alone (`KwRatPose`, `KwRatGait`).

## No collider

Every layer the use ray meets also stops arrows, shots, blows or the build ray, `piece_nonsolid` among them, so the ratlines
have no box. Where the player aims is worked out against their shape (`KwRatlines.Aimed`), only while such rigging is loaded.

## Code

`KwShroudFan` (one side's ropes, the shrouds over a platform) + `KwFanFit`, `KwFanGround` (where it fits) + `KwFanBoom` (the
boom's swing); `KwRatWeb` (its geometry, read by all the rest); `KwSailShrouds` (the cloth kept off it); `KwRatlines` (aim, E),
`KwRatClimber` (the climb) with `KwRatWatchful`, `KwRatGlide`, `KwRatLanding`; `KwRatPose`, `KwRatLimb`, `KwRatGait` (hands and
feet). Drawn in the mast's one rope mesh (`KwRopeMesh`), on the dock too. In a fall the ropes' heads go with the mast and
their feet stay (`Ships/KwFallRope`), plain shrouds and braces too, which used to hang where they were; the ratlines part with
the first of their shrouds.

## Checked offline

On the 17 masts of the ready-made ships, with the mod's own code: all 34 sides take it; no rope crosses the hull, decks,
cabins, railings, platforms, other masts, a sail at four hoists in winds from all round, or a boom or gaff over its swing;
no chainplate over an opening, no fan over the boarding ladder. Hands and feet rest on rungs and are within the player's
reach (a fist up to 3 cm short in mid-step). Every old mast's text, cost and ropes are the same as the build before.

## Not checked: needs the game

The climb itself: smoothness on a moving ship for the climber and for others, the hold's animation under the hands, the
camera, landings on real decks, and going onto and off the web. A mast's fall with its ropes. The window's row.
