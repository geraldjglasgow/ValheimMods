# Land and Water (set 20, `src/Sets/Grounds`)

Built and checked outside the game only (shapes, compile, numbers). Nothing here has been run in game yet.

| Piece | Prefab | Copies | Cost | Station |
| --- | --- | --- | --- | --- |
| Well | `EBP_Well` | `stone_wall_1x1` | 20 Stone, 10 Wood, 2 LeatherScraps | Stonecutter |
| Fountain, 3 stones (family `Fountain`) | `EBP_Fountain_<Stone>` | `stone_wall_1x1` | 30 of the stone | Stonecutter |
| Raised bed, 7 woods (family `RaisedBed`) | `EBP_RaisedBed_<Wood>` | `wood_floor` | 10 units of the wood | the wood's |
| Rope ferry post | `EBP_FerryPost` | `wood_pole_log` | 4 RoundLog, 2 LeatherScraps | Workbench |
| Ferry raft (not in the hammer) | `EBP_FerryRaft` | `wood_floor` | 20 Wood, 6 Resin, 0.3 LeatherScraps a metre | none |
| Zip line post | `EBP_ZipPost` | `wood_pole_log` | 4 RoundLog, 1 Iron, 2 LeatherScraps | Workbench |
| Zip line (not in the hammer) | `EBP_ZipLine` | `wood_floor` | 0.35 LeatherScraps a metre | none |
| Tree platform, trunks to 2.5 m through | `EBP_TreePlatform` | `wood_floor` | 30 Wood, 4 LeatherScraps | Workbench |
| Oak platform, trunks 0.9 to 4.8 m through | `EBP_OakPlatform` | `wood_floor` | 50 Wood, 4 LeatherScraps | Workbench |

## How they work

- **Well**: E washes off tar, fire and wet every time; once every 10 minutes also 40 stamina and 25% faster recovery for 3 minutes
  (`EBP_WellWater`, `WellDrink`). The wait is in the player's custom data (`ebp_well_next`, real clock). RPC `EBP_WellDraw` to all: the
  bucket goes down and up, for the eye only.
- **Fountain**: always runs, nothing saved or sent. Particles in the hot tub's splash material (`FountainFlow`), its water disc told the
  time (`WaterLook`), both only near the camera. Comfort 1; fountains of three stones count once (a comfort group number of ours, 7201).
- **Raised bed**: a seed's ghost goes to the free place nearest the crosshair (`BedPlanting`). The plant is the game's own; ZDO bool `ebp_bed`
  marks it, set when it wakes at a bed's place and passed on to the ripe crop (`BedCrop`). Marked: no tilled ground asked, room given by the
  bed, never sinks to the ground. Sun, biome, heat and cold count as always. Patches: `Plant.Awake`, `HaveGrowSpace`, `Grow`,
  `StaticPhysics.SUpdate`. Bed gone: its owner destroys the plants, ripe ones are picked first.
- **Lines** (`Lines/`): linked, priced, refunded and warded as the rope bridge is. ZDO `ebp_line_a`, `ebp_line_b` = the two posts' feet; the ZDO
  itself stays in the middle and never moves. Patches: `Piece.DropResources`, `Player.CheckCanRemovePiece`.
- **Ferry**: 10 to 80 m, posts within 7 m of the water and 4 m over it, 0.4 m of water all the way, nothing in the way. The raft's place is a
  movement, not a position: `ebp_ferry_from`, `_to`, `_since` (world clock), `_low`, `_high`. RPC `EBP_FerryGo` (way, all the way?) to the owner, who
  alone writes them; every peer moves its own raft along at 1.7 m/s. Riders: `Character.ApplyGroundForce` patch gives them the raft's speed on
  their own game; the game's own sync shows them to others at a place on the raft.
- **Zip line**: 8 to 100 m, 4 to 40 degrees, posts turned 50 degrees at most, rope and rider's way clear. `ZipRide` runs on the rider's game only: held by
  `Player.AttachStart` (`attach_mast`), steering taken by an `IDoodadController` so only jump, attack or E let go. ZDO bool `ebp_zip` on the player
  tells other peers to draw a hook over them (`ZipHooks`).
- **Tree platforms**: the trunk is measured where it is aimed at (`Trunk`), as many trunks bend metres away from their foot. ZDO `ebp_tree` (the
  tree's foot) and `ebp_tree_wide`. The platform asks for no other support and gives full support. Felled = the tree's ZDO is gone, checked
  every second, and the platform's owner takes it down. Not seen since loading: a minute with everything loaded, then down.

## Decisions

- Two platforms, not one: an oak is 3.5 m through, a birch 0.9. One deck for both would be all hole or all trunk.
- The well's roof, posts and windlass are plain wood in all worlds; it is no family.
- Wet is washed off too, as asked; in the rain the game puts it back at once.
- The raft carries carts and items by friction only.

## To try in game

1. Well: tar, fire, wet; a second drink within 10 minutes washes only; the wait after logging out; the bucket seen by a second player.
2. Fountain: is the falling water right (size, colour, speed)? Does the basin's water move?
3. Bed on the ground, on an upper floor, on a roof terrace: plant, leave, come back, ripen, pick, replant. Under a roof: no sun.
   Take it down with young and ripe crops in it. Everything again with the bed owned by another player on a dedicated server.
4. Ferry: hang it, hold E both ways, walk and jump on it while it goes, a rider beside the one who pulls, call it from both posts, call it with
   somebody on it. A second player: do they stand still on the raft? Log in while it is under way. Storm waves. A cart on it.
5. Zip: ride, jump off half-way, arrive (no damage), build something in the way, take the line down under a rider. Hands on the hook? A second
   player watches: hook over the rider, smooth?
6. Platforms on beech, birch, fir, pine, swamp tree, Yggdrasil shoot and oak; the ladder in the gap; build on it; fell the tree near, then
   again with the platform owned by the other player. Leave and come back: it must still be there.
