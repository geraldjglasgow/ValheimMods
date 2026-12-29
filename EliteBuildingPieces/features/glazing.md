# 16. Windows and Greenhouses

Crystal windows and skylights in every material, stained glass, bay and dormer windows, and greenhouse parts. Code in
`src/Sets/Glazing`, on the joinery of `src/Sets/Crystal` (see `crystal.md`); words in `translations/English.glazing.yml`.
Not yet tried in the game.

| Pieces | Prefabs | Copies | Cost | Station |
| --- | --- | --- | --- | --- |
| Windows 1x1, 1x2, 2x2, round, in 5 woods and 3 stones (32) | `EBP_CrystalWindow1x1_<Tier>`, `1x2`, `2x2`, `Round` | `crystal_wall_1x1` | crystal 1, 2, 4, 3; wood 1, 2, 2, 4 or stone 2, 3, 4, 5 and 1 of the stone's metal | the tier's |
| Skylights 26, 45, in 6 woods and 3 stones (18) | `EBP_Skylight26_<Tier>`, `EBP_Skylight45_<Tier>` | same | 2 crystal; 3 wood, or 4 stone and 1 metal | the tier's |
| Bay window, 7 woods | `EBP_BayWindow_<Tier>` | same | 8 wood, 4 crystal | the tier's |
| Dormer window, 7 woods | `EBP_DormerWindow_<Tier>` | same | 6 wood, 3 crystal | the tier's |
| Stained glass: lozenges, sunrise, star, rose, compass | `EBP_StainedLozenges`, ... | same | darkwood window, 1 iron, berries | Workbench |
| Stained glass: 8 bosses | `EBP_StainedEikthyr` ... `EBP_StainedFrozenKing` | same | darkwood window, 1 iron, 1 or 2 things of the boss | Workbench |
| Greenhouse, 10 shapes in 7 metals (70) | `EBP_GreenhouseWall2x2_<Metal>`, `Wall1x1`, `Gable26`, `Gable45`, `Roof26`, `Roof45`, `Ridge26`, `Ridge45`, `Door`, `Casement` | `crystal_wall_1x1`, `wood_door`, `wood_window` | 1 to 3 metal, 1 to 4 crystal | the metal's |

## How it works
- **Stained glass** (`Stained/`): a design is signs, then ground panes, then lines; `PaneCutter` cuts away what a sign covers, so there
  is always one layer of glass. The colours are copies of the game's crystal material (`Look.Tinted`, which keeps its blending, keywords
  and queue); `StainedColours.Deepen` raises our copies' alpha from 0.38 to 0.62 on the prefab.
- **Greenhouse crops** (`Greenhouse/`): `Glasshouse` marks every glass piece, roofs with a flag. `Glasshouse.Over` casts the
  game's own roof ray (same layers and length): only our glass above, at least one roof of it, nothing else.
  - `Plant.UpdateHealth` prefix, last: under glass the plant gets every biome, heat and cold; the postfix puts its values back. Cultivated
    ground, room and vines' walls are still the game's question. Later than GrindstoneSkills' prefix, whose values it puts back.
  - `Plant.HaveRoof` postfix: such a roof is none.
  - `Plant.Grow` prefix: the game destroys a crop that is ripe but not healthy. One that stood under glass in a foreign land is
    marked by its owner (ZDO bool `ebp_under_glass`) and then waits, withered, while its roof is gone or has not loaded yet.
  - Every peer that has the plant loaded answers for itself, from colliders, so a dedicated server that owns it decides the same. With
    nobody near nothing runs, as in the game; the crop catches up when it loads.
- **Rain**: roofs, ridges and skylights carry `RainCover` sheets and the roof tag.
- **Doors**: the game's Door with `Swing`; no code of its own.
- **Bay seat**: two of the game's `Chair` on the sill, on `piece_nonsolid` like the bench's; counts as a chair for comfort.

No RPCs. The only saved key is `ebp_under_glass`.

## Decisions
- Stone and black marble windows are 1 m deep with snap points in the middle and on both faces; grausten 0.4 m, as the game's walls.
- 1x1 windows have half their tier's health. Greenhouse: 0.4 of the metal's gate (1x1 and casement 0.2); rain and snow do not wear it.
- Stained glass has one frame, darkwood. The greenhouse comes in all metals: `Metal.All` in `GreenhousePieces.Make` shortens that.
- Only greenhouse roofs help crops. Skylights and crystal windows stay roofs to them.
- Taking the glass off leaves a foreign crop withered, not destroyed.
- The round stone windows have up to 2,900 corners, dormers up to 3,700 and bays 2,600: single showpieces. Their opening is a ring of dressed
  stones; the rough wall ends inside it.

## To try in the game
1. Barley under a glass roof in the Meadows: healthy after 10 s, ripens; with a wood floor above the glass: no sun.
2. Take the roof off before it ripens: withers, stays; put it back: healthy again. Leave the area and return: still there.
3. The same on a dedicated server, planted by one player and watched by another.
4. Rain on a glass roof: none inside, floor dry.
5. Stained glass: colours by day, at night with a fire inside, two windows behind each other.
6. Sit on the bay's bench: the player's height and legs; get up again; the roof does not catch the head.
7. Walk into the dormer: room for the head; its ridge under the next tile, also at the top of a roof.
8. Greenhouse door and window from both sides; walls, gables and ridge snap to each other and to wood walls.