# Furnishings (set 10)

Code in `src/Sets/Furnishing`, words in `translations/English.furnishing.yml`. Fronts face -z.

| Piece | Prefab | Copies | Cost | Station |
| --- | --- | --- | --- | --- |
| Weapon rack, 2 m | `EBP_WeaponRack` | `itemstand` | 14 fine wood, 6 bronze nails, 2 leather scraps | Workbench |
| Bookshelf, 1 x 2 m | `EBP_Bookshelf` | `piece_table_oak` | 10 fine wood, 8 leather scraps, 2 bone fragments | Workbench |
| Pantry shelves, 2 x 2 m | `EBP_PantryShelves` | `piece_chest` (6 x 4) | 14 fine wood, 2 iron | Workbench |
| Mead barrel rack, 2 m | `EBP_MeadBarrelRack` | `piece_chest_barrel`, made 6 x 6 | 34 wood, 3 barrel hoops | Workbench |
| Antler chandelier | `EBP_ChandelierAntler` | `piece_brazierceiling01` | 3 deer trophies, 2 fine wood, 4 leather scraps, 6 resin | Workbench |
| Iron chandelier | `EBP_ChandelierIron` | `piece_brazierceiling01` | 4 iron, 1 chain, 8 resin | Forge |
| Crystal chandelier | `EBP_ChandelierCrystal` | `piece_brazierceiling01` | 10 crystal, 3 silver, 1 chain, 6 greydwarf eyes | Forge |

Comfort 1 each: rack in Display (as the item stand), bookshelf in Decor, chandeliers in Lantern while they burn. The
two containers give none, as the game's chests.

## Weapon rack
- `WeaponRack` (root) and `RackSlot` (on the nodes `slot_0`..`slot_5`) replace the item stand's component.
- ZDO, per place n: `ebp_rack<n>_item` (prefab hash, 0 empty), `ebp_rack<n>_variant`, `ebp_rack<n>_quality`, and the
  whole item under `<n>_itemData` through the game's `ItemDrop.SaveToZDO`/`LoadFromZDO`, as its armour stand does. That
  key is the game's name on purpose: the format's version is written and read by the game, never by us.
- RPCs: `EBP_RackAskOwner` (to the owner: give me the ZDO), `EBP_RackEmptied` (to all: stop drawing, before it breaks).
- Hanging and taking happen on the asking player's client once it owns the ZDO, inventory and ZDO in one step. It asks
  again every 0.5 s and gives up after 3 s with nothing changed. A rack just handed over waits 0.15 s first, so a change
  still on its way from the last owner is seen. Taking with a full inventory is refused; the weapon stays.
- Destroyed or taken down: the owner drops every weapon (`WearNTear.m_onDestroyed`).
- Every client compares the ZDO's data revision twice a second and redraws the places that changed.
- `WeaponPose`: the main mesh's long axis up, thin axis to the room, each the way round the item stand shows it (swords
  point down, the rest head up), foot in the trough, back on the rails. Over 2.25 m it is drawn smaller; wide things
  (shields, crossbows) stand a little in front of each other. Tried outside the game on 20 of its weapon models.
- Takes weapons, shields, tools and torches that do not stack and have a hand model.

## Pantry shelves
- The game's Container stores. `PantryView` listens to its inventory's `m_onChanged`, which fires on the user and on
  every client when the Container loads the ZDO's change (it looks once a second), and redraws only places that differ.
- Food and drink first, then the rest, by grid order; twelve places. `ShelfModel` rebuilds the look from the item's
  meshes and materials, so no item script, physics or particle exists. Small things show two or three for a stack.
- RPC `EBP_PantryEmptied`: as the rack's.

## Chandeliers
- The game's Fireplace unchanged: 5 fuel, 20,000 s each, as the hanging brazier. `ChandelierLight` empties its state
  children but for the light and adds the resin candle's flame at each candle. One light each.
- No heat, smoke, sparks, burning touch or crackle: they are candles. Resin, or greydwarf eyes for the crystal one,
  whose flame takes its colours from the game's blue torch.
- `m_disableCoverCheck` is on: the check would find the chandelier's own chain and put it out.

Patch: `ScenePrefabs` (ZNetScene.Awake prefix, first) keeps the prefab list for the Dress steps.

## Try in game
1. Rack: hang a sword, atgeir, bow, tower shield, staff and pickaxe; with E and with a hotbar key; look at the poses.
2. Hang a used, upgraded, crafted weapon and take it back: durability, quality, crafter name.
3. Two players use one place at once, both ways round. Take with a full inventory. Take the rack down full.
4. Relog, and walk in from afar: the same weapons hang. All of it on a dedicated server.
5. Pantry: store food, wood and armour; a second player watches it change; break it.
6. Barrel rack: 36 places show in the chest window.
7. Chandeliers under a floor and a beam: hold, burn, refuel, go out, comfort; the crystal one's flame is blue.
