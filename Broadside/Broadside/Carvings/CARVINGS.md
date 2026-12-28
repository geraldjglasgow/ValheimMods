# Carvings, paint, flags and own pictures

## How it plays

- **Carved heads.** The Post cap tool has seven more: ram, bear, stag, boar, shield maiden, winged dragon, shield with crossed
  axes. They fit their post, lean, lengthen and face inboard as the bundle's five do, in their keel's wood. Every cap's edit
  window (on the dock and at sea) has "Paint": bare wood, the palette, gilded.
- **Stern carvings** (hammer, free on the dock as the name board is, one wood each on a ship built from the hammer): two
  dragons knotted (1.9 m), a sun wheel (0.96 m), a leafed scroll for the port and one for the starboard quarter (0.9 m). E sets
  size (0.5 to 2), wood and paint. They hang flat, front out, turned with the rotate key.
- **A carved strake** along the sheer is a choice in the planking's edit window: a rope, a plait or a rolling wave, bare or
  painted. It follows the hull and runs on from part to part; edit the after parts only for quarter strakes.
- **Paint.** Planking takes up to five bands, each 1 to 40 strakes wide (as wide as the side paints it whole), a later band over
  an earlier one. Fourteen colours and gilding. Decks, railings (at sea too), cabin walls and roofs, and the frames, lids and
  doors of openings each take a coat, in the edit window of the part they are in.
- **Flags** (hammer, a workbench): ensign staff, jack staff, hanging banner, built aboard a launched ship or on land, flying
  in the wind over the ship as the pennant does. E sets size, cloth dye and pattern, as a sail's. A fit-out keeps them.
- **Own pictures** (PNG files in `BepInEx/config/Broadside.Sails`) on sails and flags are now seen by every player, at most 128
  pixels a side. A sail saved with a picture by its file name still shows only where that file is: pick it again to share it.

## Identity

| What | Names |
| --- | --- |
| Post cap styles | `ram`, `bear`, `stag`, `boar`, `maiden`, `drake`, `shield`; a painted cap's text has its colour as an eighth field, `cap\|...\|out\|gold` |
| Dock pieces | `KW_carving_dragons`, `_sun`, `_scroll_port`, `_scroll_starboard`; ZDO `bs_carving` ("size\|colour") and `kw_tier` |
| Flags | `BS_aboard_flag_ensign`, `_jack`, `_banner`; ZDO `bs_flag` ("flag1\|size\|field\|pattern") |
| Paint | the `paint=` segment of planking, deck and railing spans, of cabins (after `open=`) and roof railings (after the gaps): bands `3-4:red`, coats `boards:`, `walls:`, `roof:`, `rails:`, `frames:`, `lids:`, `doors:`, the strake `sheer.rope:`, `sheer.plait:`, `sheer.wave:` with a colour or `bare`; new colours `ochre rust wine teal sky grey umber moss gold` |
| Pictures | emblem ids `pic/<40 hex digits>`; the server's `BepInEx/config/Broadside.Pictures/<world>/<hash>.png` and `givers.txt`; players' `BepInEx/cache/Broadside.Pictures/` |
| RPCs (routed, player and server only) | `BS_PicOffer`, `BS_PicWant`, `BS_PicRefused`, `BS_PicAsk`, `BS_PicPart`, `BS_PicWho` |
| Settings (synced) | `Pictures` / `PlayerPictures` (true), `PicturesPerPlayer` (20, 0 to 200) |
| Resources | `Broadside.carvings.<name>.bin` |

`KwPaint.Strip` cuts the paint segment out at the next `|` and keeps what follows it (before, everything after `paint=` was
paint), so it may stand before a railing's `posts=`. An older version reads the old bands of a new text and passes over the
rest, but does not read a painted cabin or roof railing at all.

## Multiplayer

Paint, heads and carvings are in the parts' own ZDO texts, blueprints and packed ships, drawn by each screen from them. A
carving's and a flag's window writes the sign's way: the player's game claims the piece, where the ward lets him. A flag's
motion is worked out on each screen from the game's wind, the ship's speed as seen there and the network clock.

**Own pictures.** The picture a player picks is drawn down to 128 pixels, written as a PNG of one strict form
(`KwPictureFile`) and named by its SHA-256. He offers it to the server when he presses OK or launches a ship wearing it; the
server asks for it in 16 KB parts, checks it and keeps it for the world. A screen that lacks one asks the server, which sends a
part every 0.08 s over all players, or, lacking it itself, asks every player once a minute. No peer is trusted:

- a file is read only by the mod's own reader: signature, three chunks in order, each length against what is there, sums, 1 to
  128 pixels a side before anything is unpacked, then exactly that many bytes unpacked; the game's decoder never sees it;
- it is kept only when its bytes hash to the name asked for, and every path is made from 40 checked hex digits;
- parts must come in order, of the right size, only for a picture asked for, from the one asked; calls are metered per player;
- at most 72 KB a picture, `PicturesPerPlayer` a player (by his connection's own name), 2000 a world.

## The carver

`Broadside/tools/carver` (Python, numpy, Pillow) makes the heads and boards from distance fields: `heads.py` and `boards.py`
hold the shapes, `mesh.py` meshes, simplifies and checks them. `python carve.py --rough --look <folder>` draws them quickly;
without `--rough` it bakes `Broadside/assets/carvings/*.bin` (one to six minutes each). It refuses a mesh that is not closed
and outward. About 5,000 triangles a head, 80 to 110 KB.

## Code

`KwCarved` (the baked carvings), `KwCarvings` + `KwCarvingPiece` (stern boards), `KwSheer` + `KwSheerMesh` (the strake),
`KwFlags`, `KwFlagShapes`, `KwFlagCloth`, `KwFlagLooks`, `KwFlagPiece`, `KwFlagSpec` (flags), `KwPictures` (ids, drawing,
waiting), `KwPictureFile`, `KwPictureParts`, `KwPictureStore`, `KwPictureServer`, `KwPictureClient`, `KwPictureNet`. Paint is
`Looks/KwPaint`, `KwPaintField`, `KwPaintLooks`.

## Not checked yet

Compiled; meshes, texts and pictures checked offline and the heads drawn by the carver's own renderer. Not seen in game: the
carvings in the game's materials, how the gilding shines, the painted game textures (read back from the graphics card), the
flags' cloth and rope, how a stern board lies on a raked stern, pictures passing between two players over a dedicated server.
A sail with a hole shot in it before its picture came shows
the picture when its holes next change.
