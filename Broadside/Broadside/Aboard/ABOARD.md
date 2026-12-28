# Working fittings built aboard

Fittings built with the hammer on a launched Broadside ship, at a workbench, which then ride it (`Ships/KwShipRider`).
Asked for on 2026-12-25 ("do all of the decoration things", from a list of ideas: crew oars, a ram, a harpoon mount, a
towable rowboat, a deck hoist, climbable rigging). The harpoon mount is a weapon and lives in `Cannons/Harpoon/`; it is
described here with the rest. Built nowhere but on a launched ship; the recipe is given back when removed.

**Tried in game 2026-12-28, single player:** four benches laid on both sides of the longship and refused on the tall Merchant Cog;
one rower took her from 0.16 to 0.96 m/s with empty sails, 3 stamina a second; the rowing boat towed at 6 m/s 17 to 18 m astern,
through a turn and a stop, unhurt; the flint harpoon made a serpent fast and reeled it from 20 to 15 m; the Flametal ram took 63%
of a karve's health at 5.6 m/s, its ship unhurt (`KwRamSpare`, after a fix); the hoist lifted a crate off a rolling deck and set
it on the sea.

## How it plays

- **Harpoon mounts** (eight, one a biome, Meadows to the Deep North): a heavy bow on a swivel post, 110Â° each way, built
  on the deck close behind a rail, which it fires over. E mans it, attack fires, it reloads from the gunner's pack. A
  harpoon makes the creature or player it strikes fast on a line: past its length the line draws tight over 2 m, draws the
  creature in and pulls the ship toward it (a small boat is towed along, a big ship hardly feels it), and parts when
  stretched too far (4 m on the first tier, 9 on the last). With the line fast, holding attack reels in for stamina (not
  while it is strained past half), the secondary attack lets go. Bosses shrug it off. The captain's broadside, his loads,
  the shot arcs and the reload lines pass mounts over; ammunition piles do not take harpoons.
- **Rams** (eight, one a biome): snap to the stem at the waterline when the bow is aimed at; one a ship. At 3 m/s or more
  the first creature or ship ahead takes a blow by the closing speed, the ship's weight and the tier, half as hard again
  on a ship, then nothing for 2.5 s. The ship is spared the game's own knock for a second; the ram loses 3% of its health.
  Whom it hurts is the game's projectile rule for the helmsman; a ship only if someone aboard it may be hurt or, empty,
  when the helmsman has PvP on.
- **Rowing bench**: snaps beside the ship's side, its height and oar fitted to that side (refused where the side is over
  1.35 m tall, or the rowlock over 2.6 m above the water). Sit with E, move or jump to get up. The crew rows when the helmsman
  rows, ahead or astern, or when the sails are set and hang empty; 3 stamina a second, a spent rower rests to 40%. Oars add
  speed at the ship's middle, so an uneven crew does not turn her, and a turning push with the helm over.
- **Tow cleat**: in the after part of the ship. E takes the nearest small boat within 14 m in tow (the game's raft or
  karve, or a Broadside ship of at most 40% of the ship's weight; not steered, anchored or towed already), E again casts it
  off. The rope parts 6 m past its length. A tow ends when the world is closed; the boat stays where it lies.
- **Rowing boat** (`assets/ships/Rowing_Boat.json`, "Ship: Ready-made/Rowing_Boat"): 6 x 2 m, 0.5 t, Meadows materials only
  (37 wood, 8 stone, 5 resin, 9 leather scraps), no mast. Room for benches one behind the other.
- **Deck hoist**: the cargo crane in small, worked with the same keys: a crate up to 5 m out from its mast, between the
  deck, a dock, the water and another deck. A crate let go more than 2 m up breaks, as from the crane.

## Code

- `KwAboard` (the prefabs and `KwAboardHammer`), `KwAboardDef` (one fitting as data; `IKwAboardSet` classes are found by
  reflection, so a new one is a file of its own), `KwAboardPlace` (only on a launched ship; snapping; why not),
  `KwAboardTier` (the eight tiers' looks), `KwAboardShip` (the ship a fitting rides), `KwHullProbe` (stem, side and rail
  felt out by rays on the ship's own boxes, at placing and boarding only).
- `Ram/`: `KwRamTier` (table, `KwRamBlow` the numbers), `KwRams` (piece, shapes, snap), `KwRam`.
- `Oars/`: `KwOarStroke` (the stroke, `KwOarPower` the push), `KwOarLay` (how an oar lies), `KwOars` (piece, shapes),
  `KwOar` (seat and rower, `KwSeatHeight`), `KwOarCrew` (on the ship: the call and the push), `KwOarLook`.
- `Tow/`: `KwTowPull` (the numbers), `KwTowBoats` (which boats; `KwTowStep`, the boat's step), `KwTowCleats`, `KwTowCleat`.
- `Hoist/`: `KwHoists` (the crane's parts by its contract), `KwHoistShapes`. The crane's own code runs it.
- `../Cannons/Harpoon/`: `KwHarpoonTier` (table), `KwHarpoons` (mounts, shots, items), `KwHarpoonShape`, `KwHarpoonWork`
  (moving parts), `KwHarpoonBody`, `KwHarpoonPull` (the numbers), `KwHarpoonLine`, `KwHarpoonShot`, `KwHarpoonLook`,
  `KwHarpoonWords`.

## Identity

| What | Names |
| --- | --- |
| Pieces | `BS_cannon_harpoon` (Meadows) and `_blackforest`, `_swamp`, `_mountains`, `_plains`, `_mistlands`, `_ashlands`, `_deepnorth`; `BS_aboard_ram_<biome>` (the same eight, `_meadows` too); `BS_aboard_oar`, `BS_aboard_towcleat`, `BS_aboard_hoist` |
| Items and shots | `BS_Harpoon_<biome>` (ammo type `$bs_ammo_harpoon`, 4 a craft), `BS_shot_cannon_harpoon` and `_<biome>` |
| ZDO | mount: `bs_harpoon_fish`, `bs_harpoon_length`, `bs_harpoon_at`, and the cannons' `bs_arm_*`; projectile: `bs_harpoon_from`; bench: `bs_oar_rower`, `bs_oar_tired`; ship: `bs_oars` (0 rest, 1 ahead, 2 astern); cleat: `bs_tow_boat`, `bs_tow_length`; hoist: the crane's `kwc_*` |
| RPCs | `BS_Harpoon_Struck`; `BS_Oar_Ask`, `BS_Oar_Answer`; `BS_Tow_Make`, `BS_Tow_Free`; the hoist the crane's `KWC_*` |
| Patches | `Player.PieceRayTest`, `Player.UpdatePlacementGhost`, `Player.TryPlacePiece` (postfixes), `Ship.CustomFixedUpdate` (prefix and postfix: a towed, empty boat keeps its way) |

## Multiplayer

- Harpoon: flown, and its strike found, on the gunner's game, which owns the mount while he mans it. What the line holds is
  the mount's ZDO; each body is pulled from that on the game that owns it (the creature's owner, the ship's owner), every
  screen draws it, a late joiner too. The mount's owner ends it.
- Ram: decided on the ship's owner alone; the hits go to each thing's owner the game's way. Its cooldown is not kept, so a
  ship changing hands may strike again at once.
- Oars: the bench's owner grants the seat and hands its ZDO to the rower, whose game spends his stamina. The ship's owner
  counts the rowers, writes the call and pushes. The stroke runs off the network clock, so every screen sees one stroke.
- Tow: the cleat's owner keeps the line; the boat's owner pulls the boat in its own step, the ship's owner feels the drag.
- A dedicated server registers everything and draws nothing.

## Numbers checked offline (the mod's own code, .NET 8)

- Rams, damage to a creature at rowing speed to top sailing speed: Meadows 14 to 132, Black Forest 25 to 214, Ashlands 88
  to 808, over the ready-made ships of 1 to 588 t; nothing under 3 m/s.
- Oars: 3.6 to 4.1 m/s with none, at most 7.0 to 7.6 with a full crew: 72 to 83% of the same ship's top speed under sail.
  A skiff is at its best with 4 or 5 benches; a 40 t ship with about 12.
- Harpoon line against a creature swimming straight off (100 t ship): Meadows holds 3 m/s and loses 6, Black Forest holds
  6, Mountains 9, Mistlands 12.
- Tow, at 50 Hz with a turn and a stop, both owners seeing each other 0 or 0.12 s late: never more than 1.2 m of stretch,
  no swing building up; a 1 t boat costs a 39 t ship 0.3 to 0.4 m/s.
- The new meshes were drawn from the code in an offline picture, one view each, and read as what they are.

## Left out

- Climbable rigging was left out here and built later the same day as a part of the masts: `../Sails/RIGGING.md`.

## Not checked yet (in the game)

- Harpoon: the rail height it fires over, the gunner's hands on the crossbar and string, the game's `projectile_chitinharpoon`
  with its own line taken off, how fast serpents really swim against the table, the line on a second screen, PvP.
- Ram: where the stem ray lands on each hull shape, the straps along the sides, striking before the hulls touch, the hole a
  ram makes in another Broadside ship.
- Oars: the seat's height (measured from the game's bench), feet on the stretcher, the hands' reach at both ends of the
  stroke, the oar clear of railings and shields, two rowers and a helmsman on three games.
- Tow: the game's raft and karve in tow, waves, a boat whose owner is another player or who logs out, the bow's place.
- Hoist: working it on a rolling deck, a crate lifted off its own ship while sailing, the console and the hands on it.
