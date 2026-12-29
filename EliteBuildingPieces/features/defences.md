# 19. Castle Works (Defences)

What defends a castle beyond its walls, and the bridge to its gate. Not yet run in the game.

| Piece | Prefab | Copies | Cost | Station |
| --- | --- | --- | --- | --- |
| Overhanging battlement, 2 m | `EBP_OverhangBattlement_<Stone, Marble, Grausten>` | `stone_wall_2x1` | 8 of the stone | Stonecutter |
| Its outer corner | `EBP_OverhangCorner_*` | `stone_wall_2x1` | 14 | Stonecutter |
| Half a bridge arch, 8 m span | `EBP_BridgeArch8_*` | `stone_wall_2x1` | 14 | Stonecutter |
| Half a bridge arch, 12 m span | `EBP_BridgeArch12_*` | `stone_wall_2x1` | 26 | Stonecutter |
| Bridge parapet, 2 m | `EBP_BridgeParapet_*` | `stone_wall_2x1` | 4 | Stonecutter |
| Tar cauldron | `EBP_TarCauldron` | `wood_pole_log` | 6 Iron, 10 Wood, 2 Tar | Forge |
| Alarm bell | `EBP_AlarmBell` | `wood_pole_log` | 8 Bronze, 6 RoundLog, 8 Wood, 4 LeatherScraps | Forge |
| Secret candlestick | `EBP_SecretCandlestick` | `Candle_resin` | 1 Bronze, 4 IronNails, 2 Resin | Workbench |
| Secret book | `EBP_SecretBooks` | `Candle_resin` | 2 FineWood, 4 LeatherScraps, 4 IronNails | Workbench |

## Stone (`Overhang`, `BridgeArch`)
- The overhang goes on a wall's top in a battlement's place; the top stays free to walk on. Holes 0.6 x 0.6 m between the corbels.
  Grausten's stands on the game's 0.38 m walls (`Overhang.Half`), the others on 1 m ones.
- A bridge: two piers with tops level, 8 or 12 m apart from middle to middle; a half on each, the second turned round; the
  road lies 2 or 3 m over the piers. Halves side by side widen it by 2 m each, more spans go on from the same pier.
- Hold: stone holds nothing sideways, so each is weighed over what it stands on (`CastleStone.Weight`): the overhang over the
  wall, a half arch over its foot. A half stands alone. Its pivot is in the middle of the road, which the game also measures
  from, so parapets hold out to the crown. Worked through the game's formula: 875 of 1000 for the overhang, 862 for a half,
  542 for a parapet at the 12 m crown (100 needed). A pier with less than 200 left does not carry the last parapets.

## Tar cauldron (`TarCauldron`, `TarPour`, `TarHarm`, `TarFire`)
- ZDO: `ebp_tar_pours` (0 to 5), `ebp_tar_when` (world time of the last pour), `ebp_tar_who` (the peer that tipped it).
  RPCs to the owner: `EBP_TarAdd`, `EBP_TarTip`. 2 tar a pour; 10.5 s from one to the next.
- The owner takes one off and writes who and when. Every peer shows the pour from that. Only the game of `ebp_tar_who`
  strikes: 40 fire, then 14 a second for 6 s, and the game's Tared, within 2.2 m of where the tar lands, not through walls.
- Who is hurt: the game's own rule for a player's blow. Friendly fire off: enemies only. Never the one who tips, never buildings.
- Effects are local copies: the tar blob's splash, the burning house's flames, sparks and crackle without its
  Fire script and its glare (which never fades).

## Alarm bell (`AlarmBell`, `BellWatch`)
- ZDO: `ebp_bell_when`, `ebp_bell_alarm` (world times), `ebp_bell_who` (the creature's name, empty by hand). RPC: `EBP_BellRing`.
- The owner looks every 3 s, not for 120 s after an alarm. It rings for a roused MonsterAI within 40 m that is after a player,
  a tamed animal or a building. Of a creature another peer owns only "roused, has a target, a player within 40 m" is known.
- Each peer that has the bell loaded swings and sounds it, and tells its player within 90 m, as far as it is heard.
  The sound is the game's boss bell (14 s, loud), made higher, shorter and quieter, struck twice.

## Secret levers (`SecretLever`, `LeverLink`, `LeverDoors`)
- Use the lever, then within a minute the door (or the portcullis' winch) within 20 m: that use links it and does not open
  it. Shift and use chooses another. ZDO: `ebp_lever_door`, `ebp_lever_pulls`. RPCs: `EBP_LeverLink`, `EBP_LeverPull`.
- **Not by ZDOID:** the game does not save an object's id and numbers all anew on load (`ZDO.Load`). The lever keeps the door's
  place in its own frame and finds the door standing there (within 0.4 m). A door built again on the spot works again.
- Pulling calls the door's own `Door.Interact`: its ward, key, owner and state. Any `Door` works, so new grates and doors do too.
- Who sees that it is a lever: as the hidden doors. Patches: `Door.Awake` (postfix, the list), `Door.Interact` (prefix, linking).

## Try in game
1. Overhang along a wall and round a corner on 2x1, 4x2, marble and grausten walls; shoot a troll at the gate through a hole.
2. Both spans in all stones over water; walk and drive a cart across; parapets to the crown; take one pier down.
3. Cauldron on a 4 m and a 10 m wall: where the tar lands, the fire's size and loudness, a fuling and a troll in it. A tamed
   wolf and a second player below, friendly fire off and on. Two players tip at once. Walk in while it burns.
4. Bell: a raid, a lone greydwarf, a deer, a tamed wolf fighting; its loudness at 80 m; the message on a second client.
5. Levers: a hidden stone door, a portcullis, a wood door; restart the world and pull again; destroy the door; a stranger
   with and without a ward; the candle's flame on the arm while it tips.
6. All of it on a dedicated server, with and without HighSeat.
