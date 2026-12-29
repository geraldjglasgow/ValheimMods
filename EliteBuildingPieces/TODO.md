# TODO - EliteBuildingPieces

**Parts 0 to 4 are built (2026-12-28): 706 new pieces, released as 0.4.0, checked offline only and not yet tested in the game.**

What to make next (user, 2026-12-28): every tier gets every basic piece another tier has, spiral stairs and all;
decorations may stay with one tier. Every tier has a small door, a large one and double doors. Metal parts come in the
game's metals. Health makes sense from tier to tier.

What the game has was read from its own hammer pieces (Valheim 1.0.32), with their health, cost and hold.

| Part | Pieces to make |
| --- | --- |
| 0. Fix the crystal windows | the 10 released ones |
| 1. The same basics in every tier | 371 |
| 2. Metal variants | 96 |
| 3. Health and traits | fixes to pieces already released |
| 4. New ideas, approved | 24 |

## 0. Fix first: the crystal windows' bars

The bars inside the frame look like loose sticks; they should read as one piece with it (user, 2026-12-28).

- [x] Why: `Shape.Beam` chamfers a bar's ends too, the uprights stop flush with the frame instead of going into it, and the
      cross bars are thinner (0.12 m to 0.15) and enter the uprights by 1 cm only (`CrystalWindows.Glaze`).
- [x] Chamfer only the long edges (`CrystalTimber.Plank` does), let every bar run 4 cm into the frame, and make uprights and cross
      bars equally deep, halved into each other where they cross, with the crossing cut as one block.
- [x] A narrow rebate all round inside the frame, so panes and bars sit in it and not against it.
- [x] The same for the skylights' bars (`CrystalSkylights.Glaze`) and the round window's spokes, hub and rim.
- [x] Look at it close up beside the game's own window pieces before it goes into eight more tiers (part 1).

## To decide first

- [x] **One hammer entry a shape, not one a tier.** The hammer holds 488 entries with ours. Parts 1 and 2 as separate
      entries would double that. Suggested: one entry for each shape and a key that changes its tier or metal, showing only
      those the player has found. Each tier stays its own prefab, so saves and other mods see ordinary pieces.
- [x] **Health by tier or by biome.** The game's darkwood and Ashlands ashwood have 400, the same as Meadows wood. Suggested: ours
      match the game's pieces of the same tier (part 3), so a wall is never stronger than the beam it hangs on. The other way,
      health rising with every biome, would mean changing the game's own pieces too.
- [x] **Yggdrasil wood as a full tier.** The game only has stakes, a hexagonal gate and spiral stairs in it. It is the
      largest single gap after finewood; leave it for last or out.

## Groundwork

- [x] `Tier` in the kit: look and swatches, item, health, hold, damage traits, station, its usual metal. One shape function then makes
      a piece for every wood tier, another for every masonry tier.
- [x] `Metal` in the kit: look, item, health, station. The game's bar stacks carry a material for each metal
      (`bar_bronze_stack` `bronze`, `bar_silver_stack` `silverbar`, `bar_blackmetal_stack` `blackmetal`, `bar_gold_stack` `BloodGoldBar_mat`...);
      try them on a large grate first, they are made for small bars.
- [x] Keep rendered icons on disk between starts, as Broadside does: 85 are rendered at every start now.
- [x] Run the support check on every new piece (the game's formula, see `CLAUDE.md`), and look at each beside the game's own.
- [x] No prefab name may start with another one's, and released names never change.

## 1. The same basics in every tier

**G** the game has it, **O** ours, a number is how many to make, **-** not needed (masonry has its battlements instead).

| Piece | Wood | Fine | Core | Stone | Dark | Marble | Ygg | Graus | Ash | Timber |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| **Walls and floors** | | | | | | | | | | |
| Wall 2x2 | G | **1** | O | G | O | G | **1** | G | G | G |
| Half wall 2x1 | G | **1** | O | G | O | G | **1** | G | G | O |
| Quarter wall 1x1 | G | **1** | O | G | O | G | **1** | **1** | G | O |
| Gables 26, 45, 67 | G | **3** | O | O, **+1** | O | **3** | **3** | **3** | G | G |
| Inverted gables 26, 45, 67 | G | **3** | **3** | **3** | O | **3** | **3** | **3** | G | G |
| Gable peak / roof cross 26, 45, 67 | G | **3** | **3** | **3** | **3** | **3** | **3** | **3** | G | G |
| Arch | **1** | **1** | **1** | G | G | G | **1** | G | G | **1** |
| Round wall (45 degree section) | **1** | **1** | **1** | O | **1** | **1** | **1** | **1** | **1** | **1** |
| Floor 2x2 | G | **1** | O | G | O | G | **1** | G | G | O |
| Floor 1x1 | G | **1** | O | **1** | O | **1** | **1** | G | G | O |
| Round floor slice | **1** | **1** | **1** | O | **1** | **1** | **1** | **1** | **1** | **1** |
| **Posts and beams** | | | | | | | | | | |
| Pole or pillar | G | **1** | G | G | G | G | **1** | G | G | G |
| Beam or lintel | G | **1** | G | **1** | G | **1** | **1** | G | G | G |
| Slanted beams 26, 45, 67 (masonry: one buttress) | G | **3** | G | **1** | G | **1** | **3** | **1** | G | G |
| **Stairs** | | | | | | | | | | |
| Straight stair | G | **1** | **1** | G | O | G | **1** | G | G | **1** |
| Spiral stair, left and right turning | **2** | **2** | **2** | O, **+1** | **2** | **2** | G | **2** | **2** | **2** |
| Ladder or steep stair | G | **1** | O | **1** | **1** | **1** | **1** | G | **1** | **1** |
| **Doors and windows** | | | | | | | | | | |
| Small door, 2 x 2 m | G | **1** | **1** | **1** | O | **1** | **1** | **1** | **1** | O |
| Large door, one leaf, 2 m wide and 3 m or higher | G | **1** | O | **1** | G | **1** | **1** | **1** | G | G |
| Double doors, two leaves, 4 m wide | **1** | **1** | O | **1** | **1** | **1** | G | **1** | **1** | **1** |
| Window | G | **1** | O | **1** | O | **1** | **1** | G | G | O |
| Crystal windows 1x1, 1x2, 2x2, round | O | **4** | **4** | **4** | O | **4** | **4** | **4** | **4** | **4** |
| **Roofs** | | | | | | | | | | |
| Roof 26: slope, ridge, inner and outer corner | G | **4** | **4** | **4** | G | **4** | **4** | **4** | **4** | **4** |
| Roof 45: slope, ridge, inner and outer corner | G | **4** | **4** | **4** | G | **4** | **4** | G | **4** | **4** |
| Roof 67: slope, ridge, inner and outer corner | G | **4** | **4** | **4** | G | **4** | **4** | **4** | **4** | **4** |
| Skylights 26, 45 | **2** | **2** | **2** | **2** | O | **2** | **2** | **2** | **2** | **2** |
| **Defence** | | | | | | | | | | |
| Battlement, straight and corner (wood: a parapet) | **2** | **2** | **2** | O | **2** | **2** | **2** | **2** | **2** | **2** |
| Round battlement | **1** | **1** | **1** | O | **1** | **1** | **1** | **1** | **1** | **1** |
| Arrow slit | **1** | **1** | **1** | O | **1** | **1** | **1** | **1** | **1** | **1** |
| Stakewall | G | **1** | O | - | **1** | - | G | - | G | **1** |
| Wall walkway | **1** | **1** | O | **1** | **1** | **1** | **1** | **1** | **1** | **1** |
| Railing or fence | G | **1** | **1** | G | **1** | **1** | **1** | **1** | **1** | **1** |
| Fence gate | G | **1** | **1** | **1** | **1** | **1** | **1** | **1** | **1** | **1** |
| Gateway for a portcullis | **1** | **1** | **1** | O | **1** | **1** | **1** | **1** | **1** | **1** |
| **To make** | **14** | **57** | **38** | **36** | **18** | **47** | **53** | **40** | **33** | **35** |

Order: by shape, not by tier, as one shape function fills a whole row.

1. Spiral stairs, left and right (17 pieces): asked for by name, and only stone and Yggdrasil have one.
2. All of finewood: the only tier with nothing, and everybody has it early.
3. Round walls, floor slices and round battlements, so every tier can build the tower its stair goes in.
4. Doors: small, large and double in every tier (20 pieces). The core wood door is palisade high (3.6 m) and the game's
   ashwood door 3 m, so both tiers still lack the small one.
5. The odd ones out: Timberwood and core wood stairs, a stone window, the stone 67 degree gable.
6. Black marble and grausten castles: battlements, arrow slits, gateways.
7. Roofs. The largest job: slate for stone, tiles for marble, split logs, finewood shakes, ashwood and Timberwood shingles.
8. Crystal windows and skylights in every frame, once part 0 is done.

Doors in every tier:

- Small fits a 2 x 2 m wall's place. Large has one leaf, as high as the tier's own gate, or 3 m. Double doors are as high as the
  tier's large door and open both leaves at once.
- All three share one look in a tier: the same boards, bands and ring, only the size changes. Players (1.85 m) pass the small
  one without ducking, so its head beam has no collider.

### Wood (14)

- [x] Arch
- [x] Round wall (45 degree section)
- [x] Round floor slice
- [x] Spiral stair, left and right turning (2)
- [x] Double doors, two leaves, 4 m wide
- [x] Skylights 26, 45 (2)
- [x] Battlement, straight and corner (wood: a parapet) (2)
- [x] Round battlement
- [x] Arrow slit
- [x] Wall walkway
- [x] Gateway for a portcullis

### Finewood (57)

- [x] Wall 2x2
- [x] Half wall 2x1
- [x] Quarter wall 1x1
- [x] Gables 26, 45, 67 (3)
- [x] Inverted gables 26, 45, 67 (3)
- [x] Gable peak / roof cross 26, 45, 67 (3)
- [x] Arch
- [x] Round wall (45 degree section)
- [x] Floor 2x2
- [x] Floor 1x1
- [x] Round floor slice
- [x] Pole or pillar
- [x] Beam or lintel
- [x] Slanted beams 26, 45, 67 (masonry: one buttress) (3)
- [x] Straight stair
- [x] Spiral stair, left and right turning (2)
- [x] Ladder or steep stair
- [x] Small door, 2 x 2 m
- [x] Large door, one leaf, 2 m wide and 3 m or higher
- [x] Double doors, two leaves, 4 m wide
- [x] Window
- [x] Crystal windows 1x1, 1x2, 2x2, round (4)
- [x] Roof 26: slope, ridge, inner and outer corner (4)
- [x] Roof 45: slope, ridge, inner and outer corner (4)
- [x] Roof 67: slope, ridge, inner and outer corner (4)
- [x] Skylights 26, 45 (2)
- [x] Battlement, straight and corner (wood: a parapet) (2)
- [x] Round battlement
- [x] Arrow slit
- [x] Stakewall
- [x] Wall walkway
- [x] Railing or fence
- [x] Fence gate
- [x] Gateway for a portcullis

### Core wood (38)

- [x] Inverted gables 26, 45, 67 (3)
- [x] Gable peak / roof cross 26, 45, 67 (3)
- [x] Arch
- [x] Round wall (45 degree section)
- [x] Round floor slice
- [x] Straight stair
- [x] Spiral stair, left and right turning (2)
- [x] Small door, 2 x 2 m
- [x] Crystal windows 1x1, 1x2, 2x2, round (4)
- [x] Roof 26: slope, ridge, inner and outer corner (4)
- [x] Roof 45: slope, ridge, inner and outer corner (4)
- [x] Roof 67: slope, ridge, inner and outer corner (4)
- [x] Skylights 26, 45 (2)
- [x] Battlement, straight and corner (wood: a parapet) (2)
- [x] Round battlement
- [x] Arrow slit
- [x] Railing or fence
- [x] Fence gate
- [x] Gateway for a portcullis

### Stone (36)

- [x] Gables 26, 45, 67: only 67
- [x] Inverted gables 26, 45, 67 (3)
- [x] Gable peak / roof cross 26, 45, 67 (3)
- [x] Floor 1x1
- [x] Beam or lintel
- [x] Slanted beams 26, 45, 67 (masonry: one buttress)
- [x] Spiral stair, left and right turning: only the left turning one
- [x] Ladder or steep stair
- [x] Small door, 2 x 2 m
- [x] Large door, one leaf, 2 m wide and 3 m or higher
- [x] Double doors, two leaves, 4 m wide
- [x] Window
- [x] Crystal windows 1x1, 1x2, 2x2, round (4)
- [x] Roof 26: slope, ridge, inner and outer corner (4)
- [x] Roof 45: slope, ridge, inner and outer corner (4)
- [x] Roof 67: slope, ridge, inner and outer corner (4)
- [x] Skylights 26, 45 (2)
- [x] Wall walkway
- [x] Fence gate

### Darkwood (18)

- [x] Gable peak / roof cross 26, 45, 67 (3)
- [x] Round wall (45 degree section)
- [x] Round floor slice
- [x] Spiral stair, left and right turning (2)
- [x] Ladder or steep stair
- [x] Double doors, two leaves, 4 m wide
- [x] Battlement, straight and corner (wood: a parapet) (2)
- [x] Round battlement
- [x] Arrow slit
- [x] Stakewall
- [x] Wall walkway
- [x] Railing or fence
- [x] Fence gate
- [x] Gateway for a portcullis

### Black marble (47)

- [x] Gables 26, 45, 67 (3)
- [x] Inverted gables 26, 45, 67 (3)
- [x] Gable peak / roof cross 26, 45, 67 (3)
- [x] Round wall (45 degree section)
- [x] Floor 1x1
- [x] Round floor slice
- [x] Beam or lintel
- [x] Slanted beams 26, 45, 67 (masonry: one buttress)
- [x] Spiral stair, left and right turning (2)
- [x] Ladder or steep stair
- [x] Small door, 2 x 2 m
- [x] Large door, one leaf, 2 m wide and 3 m or higher
- [x] Double doors, two leaves, 4 m wide
- [x] Window
- [x] Crystal windows 1x1, 1x2, 2x2, round (4)
- [x] Roof 26: slope, ridge, inner and outer corner (4)
- [x] Roof 45: slope, ridge, inner and outer corner (4)
- [x] Roof 67: slope, ridge, inner and outer corner (4)
- [x] Skylights 26, 45 (2)
- [x] Battlement, straight and corner (wood: a parapet) (2)
- [x] Round battlement
- [x] Arrow slit
- [x] Wall walkway
- [x] Railing or fence
- [x] Fence gate
- [x] Gateway for a portcullis

### Yggdrasil (53)

- [x] Wall 2x2
- [x] Half wall 2x1
- [x] Quarter wall 1x1
- [x] Gables 26, 45, 67 (3)
- [x] Inverted gables 26, 45, 67 (3)
- [x] Gable peak / roof cross 26, 45, 67 (3)
- [x] Arch
- [x] Round wall (45 degree section)
- [x] Floor 2x2
- [x] Floor 1x1
- [x] Round floor slice
- [x] Pole or pillar
- [x] Beam or lintel
- [x] Slanted beams 26, 45, 67 (masonry: one buttress) (3)
- [x] Straight stair
- [x] Ladder or steep stair
- [x] Small door, 2 x 2 m
- [x] Large door, one leaf, 2 m wide and 3 m or higher
- [x] Window
- [x] Crystal windows 1x1, 1x2, 2x2, round (4)
- [x] Roof 26: slope, ridge, inner and outer corner (4)
- [x] Roof 45: slope, ridge, inner and outer corner (4)
- [x] Roof 67: slope, ridge, inner and outer corner (4)
- [x] Skylights 26, 45 (2)
- [x] Battlement, straight and corner (wood: a parapet) (2)
- [x] Round battlement
- [x] Arrow slit
- [x] Wall walkway
- [x] Railing or fence
- [x] Fence gate
- [x] Gateway for a portcullis

### Grausten (40)

- [x] Quarter wall 1x1
- [x] Gables 26, 45, 67 (3)
- [x] Inverted gables 26, 45, 67 (3)
- [x] Gable peak / roof cross 26, 45, 67 (3)
- [x] Round wall (45 degree section)
- [x] Round floor slice
- [x] Slanted beams 26, 45, 67 (masonry: one buttress)
- [x] Spiral stair, left and right turning (2)
- [x] Small door, 2 x 2 m
- [x] Large door, one leaf, 2 m wide and 3 m or higher
- [x] Double doors, two leaves, 4 m wide
- [x] Crystal windows 1x1, 1x2, 2x2, round (4)
- [x] Roof 26: slope, ridge, inner and outer corner (4)
- [x] Roof 67: slope, ridge, inner and outer corner (4)
- [x] Skylights 26, 45 (2)
- [x] Battlement, straight and corner (wood: a parapet) (2)
- [x] Round battlement
- [x] Arrow slit
- [x] Wall walkway
- [x] Railing or fence
- [x] Fence gate
- [x] Gateway for a portcullis

### Ashwood (33)

- [x] Round wall (45 degree section)
- [x] Round floor slice
- [x] Spiral stair, left and right turning (2)
- [x] Ladder or steep stair
- [x] Small door, 2 x 2 m
- [x] Double doors, two leaves, 4 m wide
- [x] Crystal windows 1x1, 1x2, 2x2, round (4)
- [x] Roof 26: slope, ridge, inner and outer corner (4)
- [x] Roof 45: slope, ridge, inner and outer corner (4)
- [x] Roof 67: slope, ridge, inner and outer corner (4)
- [x] Skylights 26, 45 (2)
- [x] Battlement, straight and corner (wood: a parapet) (2)
- [x] Round battlement
- [x] Arrow slit
- [x] Wall walkway
- [x] Railing or fence
- [x] Fence gate
- [x] Gateway for a portcullis

### Timberwood (35)

- [x] Arch
- [x] Round wall (45 degree section)
- [x] Round floor slice
- [x] Straight stair
- [x] Spiral stair, left and right turning (2)
- [x] Ladder or steep stair
- [x] Double doors, two leaves, 4 m wide
- [x] Crystal windows 1x1, 1x2, 2x2, round (4)
- [x] Roof 26: slope, ridge, inner and outer corner (4)
- [x] Roof 45: slope, ridge, inner and outer corner (4)
- [x] Roof 67: slope, ridge, inner and outer corner (4)
- [x] Skylights 26, 45 (2)
- [x] Battlement, straight and corner (wood: a parapet) (2)
- [x] Round battlement
- [x] Arrow slit
- [x] Stakewall
- [x] Wall walkway
- [x] Railing or fence
- [x] Fence gate
- [x] Gateway for a portcullis

## 2. Metal variants

| Piece | Copper | Bronze | Iron | Silver | Black metal | Flametal | Bloodgold |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Portcullis grate alone, for any 3 m gateway | **1** | **1** | **1** | **1** | **1** | **1** | **1** |
| Swing gate | **1** | **1** | G | **1** | **1** | G | **1** |
| Bars: wall 2x2 and 1x1, floor 2x2 and 1x1 | G, **+3** | **4** | G | **4** | **4** | **4** | **4** |
| Railing panel and its gate | **2** | **2** | **2** | **2** | **2** | **2** | **2** |
| Standing brazier | **1** | G | **1** | **1** | **1** | **1** | **1** |
| Hanging brazier | **1** | G | **1** | **1** | **1** | **1** | **1** |
| Wall brazier | **1** | **1** | **1** | **1** | **1** | **1** | **1** |
| Ring chandelier | **1** | **1** | O | **1** | **1** | **1** | **1** |
| Standing torch | **1** | **1** | G | **1** | **1** | **1** | **1** |
| Wall and pole lantern | G | **2** | **2** | **2** | **2** | **2** | **2** |
| Flue pipe and hat | **2** | - | O | - | **2** | - | - |

- [x] The released portcullis is iron in a stone frame. Split it: gateways in every tier (part 1), grates in every metal, any grate in
      any gateway. The old piece stays as it is for those who built it.
- [x] Doors, shutters and gates wear their tier's usual metal: bronze for finewood and core wood, iron for stone and
      darkwood, black metal for marble, copper for Yggdrasil, flametal for grausten and ashwood, bloodgold for Timberwood.
- [x] The winch works any grate. Its drum bands and crank follow the metal of the grate it works.
- [x] Flame colour comes from the fuel, not from separate pieces: resin warm, greydwarf eyes blue, guck green.
- Tin is left out: too soft for a gate, and it looks like silver.

## 3. Health and traits

Rule: a piece has its tier's health whatever its size, as the game does it; grausten alone goes by size, as the game does it.

| Tier | Health | Hold (up, sideways loss) | Rain wears it | Fire | Note |
| --- | --- | --- | --- | --- | --- |
| Wood | 400 | 100, 20% | yes | burns | game |
| Finewood | 450 | 100, 20% | yes | burns | ours, between wood and core wood |
| Core wood | 500 | 140, 17% | yes | burns | game |
| Darkwood | 400 | 100, 20% | no | burns, weak to fire | game |
| Stone | 1500 | 1000, 100% | no | does not burn | game |
| Black marble | 1500 | 1500, 50% | no | immune | game; resists weapons, not picks |
| Yggdrasil wood | 800 | 140, 17% | yes | burns | the game's spiral stair |
| Grausten | 1000 (1x1), 2000 (2x2), 3000 (4x2), 800 (arches, roofs) | 2000, 33% | no | resists | game |
| Ashwood | 400 | 100, 20% | yes | burns | game |
| Timberwood | 800 | 200, 20% | yes | burns | game |

Doors have their tier's health; with metal bands half as much again. Metal parts, with the game's own iron and flametal gates as the marks:

| Metal | Gate or grate | Brazier, torch, lantern, chandelier | Note |
| --- | --- | --- | --- |
| Copper | 1000 | 100 | the game's dvergr metal wall is 1000 |
| Bronze | 1250 | 125 | the game's bronze braziers are 100 |
| Iron | 2000 | 200 | the game's iron gate and iron torch |
| Silver | 2250 | 225 | |
| Black metal | 2500 | 250 | |
| Flametal | 3000 | 300 | the game's flametal gate; not hurt by lava or ash |
| Bloodgold | 3500 | 350 | |

Bars (wall and floor panels): 2x2 half the gate's, 1x1 a quarter, as the game's iron cage walls (1000 and 500).

Released pieces to put right. A piece nobody has damaged takes the new value at once; a damaged one shows worn until repaired.

- [x] Darkwood set: takes the plain wood's traits it was copied from. Give it darkwood's: weak to fire, resists picks.
- [x] Darkwood door 400, though iron banded: 600. The game's darkwood gate has 1000.
- [x] Timberwood door 800, iron nailed: 1200. Core wood doors 400 and 800: 500 and 1000.
- [x] Timberwood quarter wall and 1x1 floor 400: 800, like the rest of the tier.
- [x] Statue of the Queen (black marble) and of Fader (grausten) hold and break like plain stone: give them their own tier's.
- [x] Iron flue 1500 with stone's traits: 1000 with iron's.
- [x] Iron chandelier 100: 200. Antler and crystal ones stay at 100.
- [x] Pantry shelves 1000 (from the reinforced chest) beside a bookshelf of 200: 400.
- [x] A test that lists every piece with health, hold and traits against these tables, so none slips through again.

## 4. New ideas, approved

Chosen by the user (2026-12-28) from twenty-five; the aqueduct was left out. None of these is in the game, in this mod or in
Broadside. S, M, L: how much work.

**Houses**

- [x] 1. **Dormer window** (M): a small gabled window that sits in a 45 degree roof and gives headroom under it.
- [x] 2. **Bay window** (M): a window that stands out from the wall, with a seat inside.
- [x] 3. **Balcony** (S): a floor on brackets with a railing, held by the wall alone.
- [x] 4. **Trapdoor** (S): a hatch in a floor, with a ladder below, that opens like a door.
- [x] 5. **Round door** (S): a round door in a square panel, to go with the round window.
- [x] 6. **Turf roof** (M): grass and flowers on planks, for houses that vanish into a hillside.
- [x] 7. **Stained glass** (M): coloured crystal windows, one with a sign for each boss.
- [x] 8. **Lift** (L): a platform between two floors, raised with the portcullis winch, carrying players and carts.

**Castles**

- [x] 9. **Overhanging battlement** (M): stands out from the wall, with holes to shoot straight down at the gate.
- [x] 10. **Tar cauldron** (L): tipped over the wall, it slows and burns whoever is below. Filled with tar.
- [x] 11. **Alarm bell** (M): rings by itself when an enemy comes within 40 m, and tells everybody at home.
- [x] 12. **Secret lever** (M): a candlestick or a book that opens any hidden door or portcullis linked to it.
- [x] 13. **Bridge arches** (M): stone arches and parapets for a real bridge, 8 and 12 m wide spans.
- [x] 14. **Cone and dome roofs** (M): eighths that close over the round towers.

**Land and water**

- [x] 15. **Well** (S): drink for a short stamina bonus, wash off tar, fire and wet.
- [x] 16. **Fountain** (S): running water for a courtyard, a little comfort.
- [x] 17. **Greenhouse building pieces** (L): not one finished building but a set to build your own from, crystal in a slim metal frame,
      on the walls' and roofs' snap points: wall 2x2 and 1x1, gables 26 and 45, roof 26 and 45 with ridge, a small door, a window that
      opens. A crop under a greenhouse roof grows as if in the open and in its own biome; the rest of the house may be anything.
- [x] 18. **Raised bed** (M): four crops on any floor, roof terraces too.
- [x] 19. **Livestock gate** (S): players walk through it, animals do not.
- [x] 20. **Rope ferry** (L): a raft pulled along a rope between two posts, for rivers too wide to bridge.
- [x] 21. **Zip line** (M): from a high post down to a low one, hung the way the rope bridge is.
- [x] 22. **Tree platform** (M): a deck that wraps a living tree and hangs on it. Fell the tree and it comes down.

**Living together**

- [x] 23. **Market stall** (L): lay out goods, set a price in coins; others buy while you are away.
- [x] 24. **Sundial and moon dial** (S): show the hour and the day, with a shadow that really moves.

First five, for what they add against what they cost: trapdoor, livestock gate, cone and dome roofs, balcony, secret lever.

## To try in the game

Made 2026-12-28, never run in the game. Each set's `features/<set>.md` ends with its own list; these first:

- [ ] The material key (Y) in the menu and with a piece in hand; the search; one message for a new material.
- [ ] The crystal windows, the fireplace, the metals and the stained glass in real light.
- [ ] A tower with spiral stairs, a house with each roof, a greenhouse with a crop from another land.
- [ ] Lift with a cart, ferry, zip line, market stall (and Haldor's window after it), livestock gate, tar cauldron, bell, levers.
- [ ] The first start: every icon is rendered once.

## Left over from 0.3.0

- [ ] A dedicated server and two players: the weapon rack used at once, a bridge owned by another, a hidden door seen by a stranger.
- [ ] Rain on the skylights, damage and fragments, snapping by hand.
- [ ] Russian words for the ten new sets.
- [ ] Wiki pages.
