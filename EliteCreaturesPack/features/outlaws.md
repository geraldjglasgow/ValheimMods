# Outlaws (Meadows)

Status: **released in 0.13.0 (2026-12-28), by the `spawn` command only: nothing spawns them yet. Seen fighting in single player;
no dedicated server or second player tried.** Four people who live by
robbing others, met at a camp in the Meadows. The first version, bodies of our own built from separate pieces, did not
look like Valheim; the user asked for the player's character to be studied and reshaped instead ("make the character any
shape we want ... but make it still feel and look like it's original asset").

They replace nothing: `ECP_Outlaw` in `Custom/Ready/creatures.yml` (the player's body in rags) stays as it is.

## The four

| | Shape | Look | Fights with | Part in the group |
| --- | --- | --- | --- | --- |
| Lookout | thin all over, long arms | moss hood, red scarf over the nose, soot round the eyes | flint knife, cow's horn | sees you first and sounds the horn; killed first, the camp stays asleep |
| Shieldman | short, thick, heavy legs | leather cap with tusks, shaggy fur, big red beard | flint-studded club, round board | stands in front; the bash knocks back |
| Archer | lean, broad back | a deer's head and antlers as a hood, spotted hide, soot run down the cheeks | crude bow | draws to the jaw and holds a third of a second; kicks and springs back when you close in |
| Chief | huge and fat, small head, arms like thighs | a boar's head as a hood, layered boar fur, bare belly, red sash | two-handed flint greataxe | the cleave clears 200 degrees; the chop sticks in the ground; his bellow drives the others on |

## How they are made

- **Body**: the player's own mesh, reshaped by numbers per bone and a few soft bumps (`src/body.py`, `SHAPES`). Only the
  numbers ship; the mod applies them to the mesh in the running game, as EliteEquipment reads it for its fitted armour.
- **Clothes**: an overlay in the player's texture layout (`ecp_outlaw_<who>_overlay.png`), laid over the game's skin.
- **Kit**: our own meshes, only where the outline changes (skirts, hoods, fur, belts), with a cut-out atlas of its own.
- **Taken from the game at run time**: beards 8 and 2, the deer and boar trophies' heads, turned, sized and cut.
- Triangles: kit 2,030 / 2,828 / 1,662 / 3,796; with the body and what is borrowed 3,544 / 4,496 / 3,859 / 6,368.
- The preview `.blend` files contain the game's art. They stay on this PC: never committed, never shipped.

## Clips

All at 30 a second; the body stays in place unless noted. `out/clips.json` in the workshop has every length, hit, event
and ground speed for the code. Each is baked on its own outlaw's body, whose joints differ from the player's. Nothing held
and no arm or shin passes through a body on any frame (tested by the workshop's `check.ps1`; run it after every change).

| Clip | Lookout | Shieldman | Archer | Chief |
| --- | --- | --- | --- | --- |
| idle, walk, run | yes | yes | yes | yes |
| stagger, sit (by the fire), rise (roused) | yes | yes | yes | yes |
| attacks (length, hit) | stab 1.30, 0.60; slash 1.10, 0.46 | club 1.57, 0.70; bash 1.20, 0.50 | shoot 2.00, looses at 1.20; kick 1.17, 0.44 | cleave 1.90, 0.90; chop 2.23, 1.07 |
| other | horn 3.40, sounds 1.10 to 2.70 | | hopback 0.80 (move him 2.5 m between 0.20 and 0.50) | rally 2.90, bellows 1.00 to 2.10 |

- Treading water, swimming and falling are the player's own clips, borrowed from the hidden player skeleton under each outlaw
  (`Look/OutlawBorrow`; not looked at in the water yet). Death needs no clip: the ragdoll.

## How they fight (proposed 2026-12-28, to be judged in play)

From the game's own creatures (`../ValheimAssets/Tools/creature_study`: `study.py` reads them, `balance.py` compares). Aim: a
step under the Black Forest a blow, no less warning than a Skeleton or a Greydwarf, the danger in being four.

| Attack | Damage | Warning s | Range | Angle | Ray | Height | AI range | Every s |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Lookout stab / slash | 12 / 10 | 0.85 / 0.75 | 1.15 / 0.9 | 16 / 170 | 0.25 | 1.2 / 1.3 | 0.92 / 0.75 | 3 |
| Shieldman club / bash | 16 / 8 | 0.90 / 0.80 | 1.35 / 1.1 | 24 / 32 | 0.25 / 0.35 | 1.1 / 1.2 | 1.12 / 1.0 | 3 / 8 |
| Archer arrow / kick | 14 / 5 | 1.20 / 0.70 | - / 0.75 | - / 12 | - / 0.2 | - / 0.8 | 11 / 0.6 | 4.5 / 5 |
| Chief cleave / chop (vertical) | 22 / 30 | 1.15 / 1.40 | 2.0 / 2.2 | 200 / 80 | 0.2 | 1.2 | 1.7 / 1.75 | 5 / 6 |

- Body capsules (radius, height): 0.38, 1.8; 0.45, 1.8; 0.38, 1.9; 0.6, 2.15. Health 40, 70, 45, 200. Least time between any two
  attacks 2.4 s (Lookout), 3 s (the rest). They run at 4.1, 3.5, 4.5 and 4.4 m/s as animated (Skeleton 4, Greydwarf 6, player 7).
- Tried on a standing player only. Not tried: the kick, dodging, blocking, a player on the move.
- The clips' wind-ups were quicker than a Fuling's (slash 0.42 s, bash 0.48 s). They are slowed up to the blow and the blow runs
  at full speed, as the game does with `Speed` events; `Hits.cs` has where each blow starts.
- The shapes were fitted to the weapons: a player's body on 598 spots round him, did the weapon pass through it, does the
  game's sweep find it. What is left differs by 9 to 36 cm at the edges (`bench.py agree`).

## In the mod (`Outlaws/`)

No bundle and no Unity: `Data` reads our own shapes, meshes and clips from `assets/outlaws` (written by the workshop's
`src/bench_export.py` into `out/mod`), `Build` makes the body, beard and animal head from the game's meshes as a world loads.

- Prefabs `ECP_OutlawLookout`, `ECP_OutlawShieldman`, `ECP_OutlawArcher`, `ECP_OutlawChief`, each with `_ragdoll` and one attack
  item a clip (`_stab`, `_slash`, `_horn`; `_club`, `_bash`; `_shoot`, `_kick`, `_hopback`; `_cleave`, `_chop`, `_rally`).
- Each is the player's body made hostile (`Custom/Humans/HumanShell`, `HumanAi`), its own look on top. The game times attacks by
  its animator; here `Fight/OutlawBody` keeps the clock, says InAttack and lands the blow. ZDO: `ecp_outlaw_act` (int, which
  attack), `ecp_outlaw_at` (long, world time it began); every peer poses him from those (`Look/OutlawPose`).
- The horn and the bellow rouse every outlaw within 40 m. The bellow does nothing more yet.
- Seen 2026-12-28: all eleven attacks, damage as in the table, the horn waking a calm camp, all four deaths and their loot.
- Placeholders: the drops (coins, leather scraps, flint arrows) and two sounds (horn `sfx_lox_shout`, bellow `sfx_goblinking_taunt`).

## Not decided

- What they drop, and whether they come only after Eikthyr.
- The camp: which abandoned houses, how many outlaws, how far from the starting stones, how a house a player has built
  in is left alone, and when a cleared camp fills again (the Crypt Executioner's chambers are the pattern to follow).
- What the rally does in numbers, and what they do when the Chief dies.
- Sounds: the horn, the bellow, grunts. The Executioner's sounds were chosen from the game's own recordings.

## Next

- [ ] The user's word on the look.
- [x] In the game's light, beside the player (2026-12-28, the workshop's `bench/`): reshaped body, overlay, kit, beards, props
      and all 35 clips, with no asset bundle. Soles within 1 cm of the ground in idle, walk and run. The camp scene ran with
      the user in it: the horn at 13 m, the camp getting up, the rally, a fight from three sides with the Archer at 11.5 m.
      Looks only: local, no damage, no network, a stand-in for the AI.
- [x] In the mod, without bundles; trophy heads cut from the game's at run time.
- [ ] Settings section, then the camp and where it stands; sitting by the fire (the clips are made, nothing plays them).
- [ ] In the water; dodging and blocking by hand; a dedicated server and a second player.
- [ ] Elite Crafting levels and loot (`Crafting/`), Elite Creatures Reborn stars (they have no star look of their own).
