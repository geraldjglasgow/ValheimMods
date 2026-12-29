# Bridges and Wheels (set 7, `src/Sets/Crossings`)

Built and checked outside the game only (shapes, compile). Nothing here has been run in game yet.

| Piece | Prefab | Copies | Cost | Station |
| --- | --- | --- | --- | --- |
| Rope bridge post | `EBP_RopeBridgePost` | `wood_pole_log` | 4 RoundLog, 2 LeatherScraps | Workbench |
| Rope bridge (not in the hammer) | `EBP_RopeBridge` | `wood_floor` | 1 Wood a metre, 1 LeatherScraps every 2 m | none |
| Waterwheel | `EBP_Waterwheel` | `wood_pole_log` | 30 Wood, 10 RoundLog, 20 IronNails | Artisan table (as the windmill) |

## Rope bridge

- Using it: a post at each end, facing each other. Looking at either one finds the post across by itself, shows the ropes in
  the air with length and cost, or why not; E hangs the bridge. Shift + E goes to the next post when several fit. Nobody has
  to walk back round the gorge to pick the other end (`BridgePost`, `BridgePlan`, `BridgeLine`).
- Limits: 3 to 30 m, 30 degrees, each post turned 35 degrees at most, nothing solid in the way, one bridge on each side of a
  post (so spans can be chained over islands or pillars). Wards and no-build places are asked at both ends and the middle.
- Cost goes through `Player.HaveRequirements` and `ConsumeResources` and the bridge through `Player.PlacePiece`
  (`BridgeHanging`), so mods that build from chests should work with it.
- Saved: ZDO string `ebp_bridge` on the bridge = `1|run|rise|turnA|turnB|seed` (`BridgeSpec`), and its direction in
  `ebp_bridge_yaw` (a saved world rounds a piece's turn to half a degree, 6 cm at a long bridge's ends). Every peer builds planks,
  ropes and colliders from it (`BridgeShape`), a server only the colliders. Posts save nothing. They are matched by place,
  never by ZDOID: the game gives every object a new id when a world loads.
- Coming down: a post destroyed or removed takes its bridges along (its owner calls `WearNTear.Remove` on them, the game's own
  RPC). Behind that the bridge's owner checks every 5 s and drops it once a post has been missing for 40 s with the area
  loaded, or when two players hung the same bridge at once (the higher ZDOID goes). No RPC of our own.
- Support and wear: `m_noSupportWear` off (the posts hold it, never what it touches), `m_supports` off (nothing can be built on
  it), no rain wear on bridge, post or wheel.
- Refund: all of it, on the bank behind the post nearest to a player (`Piece.DropResources` patch), not in the river.
- Hammer: taking it down or mending it needs ward access at both ends (`Player.CheckCanRemovePiece` patch).
- Walking: 1 m boxes along the curve, tagged leaky. The sag is tightened on steep bridges so no part passes 36 degrees (players
  slide from 38). Turned posts get two strips, so the slanted ends leave no gap. Hand ropes have no colliders.
- Sway (`BridgeSway`): the look rolls 1 degree while someone walks on it, on each screen by itself; colliders stay put.
- Breaking: loose planks along its length (`BridgeFall`) as the game's fragment root.

## Waterwheel

- Place it on the bed: the foot is where you aim, the axle 2.2 m over it. It turns in about 0.35 to 2 m of water.
- `WaterWheel` reads the calm water level (`WaterVolume` place + `m_surfaceOffset`, no waves) every 5 s. The level and the
  piece's place are the same on every peer, so nothing is saved or sent and waves cannot stop and start it.
- While it turns, `Windmill.GetPowerOutput` (postfix) gives at least 0.6 to every windmill within 10 m, covered or not. The
  windmill and any `Smelter` that names one read their power there.
- Its colliders are a still ring of boxes; only the look (node `wheel`) turns, 18 degrees a second.
- Sounds and foam are copies of the raft's (`WheelEffects`), made when it first turns, quieter and smaller.
- Hover text says whether it turns, why not, and how many windmills it drives.

## Decisions

- Rope is the cart's own rope material (`Cart`, `cart_rope`). Only the middle strip of its texture is used, because its bump map
  fakes roundness for a flat ribbon.
- The wheel's timber is the windmill's own (`WindmillPopeller_mat`), on core wood trestles.
- The bridge needs no workbench: with one at one end, the other end of a long bridge would be out of its range.

## To try in game

1. Hang a bridge over a river: ropes in the air first, right cost taken, walk, run and jump over it, jump off over the ropes.
2. A steep one (near 30 degrees) and one between turned posts: no sliding, no gap at the ends.
3. Each refusal: too far, too steep, turned away, taken, blocked, ward, not enough material.
4. Remove the bridge, then a post: everything comes back on the bank. Break one: planks fall.
5. Log out on a bridge and back in; a second player joining later sees and walks the same bridge.
6. Two players on a dedicated server: one removes a post whose bridge the other one owns.
7. Does the rope look round and lit evenly? Is the sway pleasant?
8. Wheel at a bank: turns, sounds and foam right; on land and in deep water it stands still and says why.
9. Windmill within 10 m in no wind: sails turn and barley is ground, for the other player too.
