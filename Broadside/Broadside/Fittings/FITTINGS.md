# Deck fittings in every biome's materials

The three hatches (`KW_hatch_small`, `_medium`, `_large`), the captain's wheel (`KW_helm`), the anchor windlass (`KW_anchor`)
and the name board (`KW_nameboard`), made of any of the eight tiers' materials since 2026-12-25. (Post caps, ladders, shields
and the anchor's lead are in this folder too; the map is in `Broadside/CLAUDE.md`.)

## How it plays

- Placed from the hammer a fitting takes the material of what it stands on (its deck or cabin; a name board the planking or
  cabin it hangs on; Meadows on anything else). Alt + wheel picks another: "as what it stands on", then Meadows to the Deep
  North. The ghost wears it and the small line at the top says it.
- A click on one already standing, with any Broadside tool or any of these fittings in hand, opens a window with one row,
  Material; its note says what the material is worth and costs. Shift + click: every one of its kind on the dock (hatches of
  every size together). One undo step. What is in hand stays in hand. The ladder tool's click on a hatch stays the ladder's.
- **One saved before 2026-12-25 has no tier and stays exactly as it was**: plain wood, the old hover, one wood in a ship's
  cost, Meadows' figures. It takes a tier only when another than Meadows is picked in its window.

| | Timber, nails (bars a fifth as many) | What a later tier is worth |
| --- | --- | --- |
| Hatch | 3, 4 / 5, 5 / 8, 10 | takes 1.05 to 2.8 times as much from a shot through it (`KwBiomeTiers.Strength`, as planking does) |
| Captain's wheel | 4, 5 | swings the helm 3% quicker a tier, 21% at most; only while the ship is steered from it |
| Anchor windlass | 6, 10 | holds the ship closer: at most 4.25 m from its anchor in a full wind with a plain one, 2.7 m with the Deep North's (slack 0.15 m less and spring 10% more a tier) |
| Name board | 2, 2 | looks only |

The hover says the tier and its worth ("Hatch (Swamp)"); nothing for Meadows. None of them counts in the ship's average material.

Left out, as the code has no such thing: no sea comes in through a hatch, open or shut, so none lets in less; the anchor is
dropped and weighed at once, so no windlass is quicker at it; the windlass's drum is part of its frame and has never turned.
The steering gear wears its rudder's wood and metal, as before, not the wheel's.

## Looks

`KwFittedLooks` is the one table: a tier's timber (`KwTimber`) on the prefab's own meshes, and ironwork in its metal and accent
(bronze; iron; silver; black metal; black metal and eitr; flametal and embers; bloodgold and silver) over them, each part's a
child of that part, so lids and the wheel take it along. The designs are `KwHatchIrons`, `KwWheelIrons`, `KwWindlassIrons` and
`KwBoardIrons`, drawn with `KwFittedKit`; each tier adds to the one before. Only a few millimetres proud, so the anchor's lead,
the steering gear and ladders reckon with the same sizes. The anchor is of the tier's metal. A board's name is written in a
light ink on the dark woods, Black Forest to Ashlands (`KwNameInk`), in the sign's own nearly black on Meadows and Timberwood.

## Identity and multiplayer

- No new prefab, RPC or setting. The tier is `kw_tier` in the piece's own ZDO, as every hull part's, written by the placing
  player's game in the frame it is placed (`KwFittedPiece`), saved in blueprints and a launched ship's packed blueprint. A
  changed one is a new piece in the old one's place, its other values kept (a hatch's state, a board's name).
- Every peer dresses its copies from that tier; on a launched ship from the blueprint (`KwShipHatch`, `KwShipWheel`,
  `KwShipWindlass`, name boards in the ship's combined look, `KwBpMeshSet`). A dedicated server draws none of it.
- A hatch past Meadows is tagged with its place in the blueprint on every peer, for the ship's owner, who routes the shots
  (`KwShipHitTakers`). The anchor's hold is the first windlass's, worked out from the blueprint on every peer and used by the
  owner. The wheel's share is added on the helmsman's own game, where the game turns the rudder (`KwHelmSwing`, a prefix on
  `Ship.ApplyControlls`), and synced as the rudder always was.
- At rest `KwShipWindlass` looks at the ship's state ten times a second: a weighed cable lies in the windlass's own frame.

## Not checked yet

Offline only: costs, texts and figures of the ready-made ships against the build before (the same), every fitting in every
tier through a file, a launched ship's blueprint and a scaled one, the mooring law, the edit's values, pictures of every
fitting in every tier. Not seen in the game: the looks in its light, the ink on a real board, the ghost and Alt + wheel, the
window and undo, Shift, a launched ship's fittings and cable, the helm's swing, a second player's screen.
