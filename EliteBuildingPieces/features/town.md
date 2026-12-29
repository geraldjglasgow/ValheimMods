# 21. Houses and Trade (`src/Sets/Town`)

55 pieces. Never run in the game: compiled, drawn offline, and worked through the game's support formula.

| Shape (family) | Materials | Copies | Cost (wood or stone units) | What it is |
| --- | --- | --- | --- | --- |
| `Balcony` | 7 woods, 3 stones | `wood_floor`, `stone_floor_2x2` | 6; 8 | 2 x 2 m floor on brackets, rail in front |
| `BalconyCorner` | 7 woods, 3 stones | same | 8; 10 | rails on two sides, hangs from its inner corner |
| `Lift` | 7 woods | `wood_floor` | 8, 6 leather scraps, 1 metal | platform 2 x 2 m |
| `LiftHead` | 7 woods | `wood_pole_log` | 8, 4 scraps, 2 metal | its upper stop |
| `LiftLarge` | 7 woods | `wood_floor` | 24, 10 scraps, 2 metal | platform 4 x 4 m, for a cart with its player |
| `LiftHeadLarge` | 7 woods | `wood_pole_log` | 14, 6 scraps, 3 metal | its upper stop |
| `EBP_MarketStall` | one | `piece_chest_private` | 16 fine wood, 8 scraps, 4 raspberries, 8 bronze nails | the shop |
| `Sundial`, `MoonDial` | 3 stones | `stone_wall_1x1` | 8, 1 bronze (marble: silver); 8, 2 silver | dials |

Metal is the wood's own (`Tier.Metal`). Stations, health, hold and damage rules are the tier's.

## Balcony
- z 0 is the wall's line (wood, grausten) or its outer face (stone, black marble), where the game's walls have their snap points.
- Weighed inside the wall (`BalconyWood.Weight`, `BalconyStone.Weight`), so the wall alone holds it. Worked through with walls at 60% of
  their strength, joints anywhere, with and without a wall above: at least 44% of full support left (needs 4 to 10%).
- The corner looks the same from either wall: right end, left end (turned a quarter) and round a house's corner.

## Lift
- `Lift` (use key, RPC, the owner's decisions), `LiftCar` (moves the platform on every peer), `LiftRun` (the run), `LiftHead`, `LiftSpace`
  (what is in the way), `LiftRiders`, `LiftRope`.
- ZDO: `ebp_lift_way` (from, to), `ebp_lift_start` (world clock, ms), `ebp_lift_up`. Height follows from those and the clock alone, 1.5 m/s with
  soft ends. RPC `EBP_LiftPull` (wanted stop) to the owner; both of two players who pull at once ask for the same stop.
- The lift takes a floor tile's place, level with the floor. The head stands on the upper floor at the shaft's edge, its beam over
  the shaft; the lift finds the lowest one 1 to 12.1 m above it, within 0.6 m of its middle. Head gone: it comes down.
- Down: whoever is under it makes it wait 0.7 m above their head; it goes on 1 s after they left. It does not start with something
  built in the shaft, or a cart sticking out. Near the upper floor, riders at the edge are eased inwards so it does not catch them.
- Riders are carried by the physics on the peer that owns them; other peers draw them standing on the deck (`LiftRiders.Stand`).

## Market stall
- The game's personal chest, 5 x 2 slots, each slot shown at its own place on the counter. `Container` stays private to the builder.
- Builder: E stocks, Shift + E opens prices and takings. Others: E opens the shop. Both are the game's own shop window (`StoreGui`) with
  `StallTrader`, a `Trader` with nobody behind it; `StallPatches` sends its buttons to the stall.
- ZDO: `ebp_stall_prices` ("Wood:1=5/20;SwordIron:3=250"), `ebp_stall_coins`, `ebp_stall_coins_cheated`, `ebp_stall_keeper` (name).
- Price per kind and quality: "5", or "5/20" for 5 coins for 20. No price: not for sale.
- Every deal: the player asks the ZDO's owner for it (`EBP_StallAsk`, refused by `EBP_StallTaken` while the chest is open), as the game's chests
  do, and once owner changes stall and bag in one step. Nobody pays before owning it.
- Broken: goods and coins drop. It cannot be taken down with the hammer while goods lie in it.

## Dials
- `DialFace`: the plate turns to the world's north, the shadow strip follows `EnvMan.GetDayFraction`, twice a second, clients only.
- The marks and the fin fit the game's light (`EnvMan.SetEnv`, sun angle 60), so the real shadow and the drawn one fall together.
- The game has no moon phases: here one moon lasts eight nights.

## Decisions
- Two lift sizes: a cart is 3.3 m long with its shafts and does not fit 2 x 2 m.
- Buying works inside a ward: a stall is there for strangers.
- Patched: `StoreGui` `Show`, `Hide`, `FillList`, `BuySelectedItem`, `SellItem`, `UpdateBuyButton`, `UpdateSellButton`. Each returns at once for other traders.

## To try in the game
1. Balcony on a wall of each material, both ends, round a corner; remove the floor inside: it stays.
2. Lift up and down with two players, an animal, a cart (large); stand under it; walk to the edge as it nears the upper floor; run off.
3. Send it, log out, come back; break the head while it is up; sleep through the night on it.
4. Stall: stock, price, buy with a second player, both buying the last one, with a full bag, while the owner has it open; break it.
5. Haldor's window after a stall's: title, buttons and trade as before.
6. Dials at dawn, noon, dusk and midnight, on a piece turned any way: both shadows on the hour's mark.
