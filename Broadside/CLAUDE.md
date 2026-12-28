# CLAUDE.md - Broadside

Ship building: a dry dock, hull tools that make every keel, rib, plank run, deck, railing, ladder and mast to size,
fittings (post caps, hatches, rudders, a captain's wheel) and a blueprint table that saves, builds back and shares designs; and every saved
design in the hammer, built on the water as a real ship that floats on its own hull, sails, and is steered by a
helmsman at its rudder's tiller or at its captain's wheel; and ship cannons, built on a launched ship's
deck with the other pieces made for it and decorations, manned, fired, hauled about the deck and fired as a broadside from the helm (`Cannons/`, "Cannons" below). Version 0.1.0, unreleased, never run in game as its own mod. GUID
`milkyteam.broadside`, namespace `Broadside`. The .cfg (`milkyteam.broadside.cfg`, `KwSettings`, SyncedConfig: the
server's values bind every player while `Lock Configuration` is on) has these synced settings: `Ships` / `AllowBuildingOnShips`
(false), `Ships` / `AllowDecorationsOnShips` (true, 2026-12-25: decorations are built aboard, `KwDecorationRules`), `Pictures` /
`PlayerPictures` (true: players' own pictures on sails and flags are sent to everyone) and `PicturesPerPlayer` (20),
`Ships` / `SpeedMultiplier` (1, 0.5 to 3: every launched ship's pushes along it times this and its drag along it over
this, in `KwShipTrim`, so it sails and rows that many times as fast and gathers way as much sooner; the panel's top speeds and
the table's figures count it, the karve they are measured against stays the game's; 2026-12-03, players: "a config for
speed, it's a bit annoying having to stack sails" and "the boats feel very slow") and `Cart` / `KeepCartStorage` (true:
the game's cart keeps its own storage and carries crates as well; off, the cart carries only crates, `Cart/`; on by default
since 2026-12-03, after players found the cart useless without a cargo crane), and these each player's own, never synced: `Performance` / `SeparateItemFloors` (false,
`Ships/PERFORMANCE.md`),
`Ship panel` / `ShowShipPanel` (true), `PanelOffsetX` and `PanelOffsetY` (0, the panel moved from its place under the
minimap in the HUD's units, right and up; 2026-12-03, a player: "the inability to disable or move the speedometer hud
with the config"). Every value is read where it is used, so an edit applies at once. Required on the server and every client: the
pieces and the ship are networked prefabs and the server keeps the shared ships.

Built as the Broadside prototype ("fit kit") inside the dev-only AssetLab mod and moved out on 2026-10-24 with the
ship building only (the user's words: "Only have the custom ship building in it. Do not add any of the storage,
hammock, weapons in there at all." and "Let's make the keel block shipbuilding thing just for designing ships for
now. When it's destroyed nothing happens."). The same day the user asked "why can't I build my custom ships using
the hammer?", and the hammer's saved-ship entries and launched ships came back from the prototype (`Ships/`, `Helm/`,
the `KwBp*` entry files), with what they cost, the helmsman at a tiller and the prototype's later fixes. The prototype
stays on disk, gitignored and no longer compiled, in `AssetLab/AssetLab/Keelwright/` as the archive of what is still
left out: the weapon mounts and the other ship weapons (`Arms/`, with `ANIMATION.md`; its cannons came back as the ship
cannons on 2026-10-26, from the AssetLab Cannons bench that had tried them out), storage (and with it a ship's hold; two
storage crates came back on 2026-11-02, `Storage/`, the user's words: "make a large and small storage crate for broadside"), hammocks
(back on 2026-11-03 as the hammock, `Hammock/`, the user's words: "we need the ship hammock in broadside"; not the
archive's two hook pieces with a hammock spawned between them, but one piece placed by its two ends, each a post on a
floor or an iron hook in anything else),
lanterns, seats and benches, paddle ports, ship pushing and the table's Launch button. Anything from there comes
back only as a new, deliberate change: the captain's wheel came back on 2026-10-25 (the user's words: "We also need
the steering wheel back. We also need a way that the rudder connects to the steering wheel, so maybe on the underside
of the top decking where the rudder is, we have a system that connects to the wheel."), with a steering gear under the
deck in place of the deck tiller. The ship formulas are in
`AssetLab/AssetLab/Keelwright/FORMULAS.md` and in `KwShipStats`.

`PROBLEMS.md` keeps the problems met so far and how they were solved.

## Rules

- **Design mode on the dock.** Every Broadside piece costs nothing to build (`Piece.m_resources` empty, set in
  `KwPrefabs.Configure` for every prefab), and removing or breaking one gives nothing back and drops nothing. On the
  dock a biome tier is a look only. Destroying a dock piece or the
  blueprint table only removes that piece. A docked rudder's blade stands amidships, unless a captain's wheel steers it through its steering gear: then it follows
  that wheel's helm, so the gear is seen working; a docked sail still moves in the
  game's wind and can be raised and lowered.
- **Every biome, each stronger than the last** (2026-12-25, the user's words: "allow building materials for each piece of the
  ship to now have the ability to be built from any Biome So essentially through every stage of the game so things just get
  more powerful as you go on"; it lifts the rule of 2026-10-26 that offered only the first two). Eight tiers, Meadows to the
  Deep North (`KwBiomeTiers.All`, all of them `Offered`; ids saved in `kw_tier`): every hull part, cabin and railing, and since
  then masts, bowsprits, ladders and opening frames, wear and cost a tier's timber (`KwTimber`, `KwBiomeTier.Timber`, `Binding`).
  Hatches, the captain's wheel, the anchor windlass and name boards too (`Fittings/FITTINGS.md`: the tier of what they stand
  on, or Alt + wheel's; one saved before has none and stays plain wood at one wood). A part saved with no tier, or an unknown
  one, is Meadows. What a tier is worth, by the ship's average: health x1.3 a tier, at least 150 before that (`KwShipStats`), speed
  (`Pace`), what a shot must spend on a wall or spar (`KwBiomeTiers.Strength`, 1 to 2.82), less burning in the Ashlands sea, fire
  and frost resistance (`KwShipPerks`). Meadows and Black Forest hulls are as they were, but the smallest boats. Fittings that are
  whole bars or rare finds cost 0.24 of what nails would (`Trims`), so no hull is priced in solid silver. Eight sailcloths, raw
  hide to moose hide (`KwSailCloth`: `Drive`, `Hold`), dyed pennants, all eight rudders in the hammer, and every ship cannon and
  ball (`KwTiers.Offered`). A new table keyed by tier needs `deepnorth` too; never count on seven. The docks come in nine
  woods of their own (`KwPierKinds`, below), and so do the dockside decorations, the hammock and the trawl winch.
- **Real ships from the hammer.** A saved design (`KW_bp_<path>`) is built on the water like the game's own ships: a
  workbench in range (the game's own check, the karve's station), and its cost, what its parts would have cost built by
  hand (`KwBpCost`): each planking, deck, keel or rib part its tier's two materials by its size (`KwBiomeCost`); each
  railing by its length along the ship (half that for one side only; a roof railing by its railed edges' length) in the planking's materials of its
  own tier (`KwRailLooks`; one built before railings had a tier: of the tier of the planking it stands on, the blueprint's
  planking from the same clicks: same place, way and line; Meadows' wood and resin with none), 1 bulk per 2 m and 1
  fittings per 4 m; each ladder 1 of its tier's timber per metre of its height (at least 1); each mast 1
  of its tier's timber per metre of its height (at least 2) and its binding (`KwBiomeTier.Bound` a metre), ropes and rigging included, and each of its sails 1 of its cloth's item per
  2 m² (at least 1 a sail: raw hide `DeerHide`, linen `LinenThread`, scale hide `ScaleHide`, `KwSailCloth.Item`), a
  crow's nest 6 wood, a fighting top 8, a pennant 1 of its cloth's item; each bowsprit 1 wood per metre (at least 2)
  and 1 a jib's club, each jib 1 of its cloth's item per 2 m² (cut to the blueprint's foremast; none without one), all in
  `KwRigCost`; each cabin its tier's hull materials by the area of its walls and raised sides and its deck
  materials by its roof's, at the planking's rates, and 1 of the tier's timber a corner post (`KwHouseCost`); each opening
  (`KwOpeningCost`, hooked in `KwBpCost`): a frame one of the tier's hull bulk (two for a heavy one, iron one hull
  fitting more), a cover one of the tier's deck bulk, a door 2 of the tier's timber (a double door 4); each
  rudder its biome's recipe (`KwRudderTier.Recipe`), and with a saved steering gear its recipe's first item a metre per 2
  of shaft (at least 2) and its second a metre per 5 (at least 1, `KwRudderGear.Cost`); each Post cap tool cap one of its keel's tier's timber on the standard post, its size squared times its
  length rounded (`KwCapSpec.Cost`; a carved head the same, its lean and facing free); each hatch, captain's wheel, windlass or name board its tier's timber and binding by its size (`KwFittedCost`; one saving no tier, and each old hammer cap, one wood (painted bands and
  hung shields nothing). All from the
  saved part texts (a mast's sails as placed to fit it). The piece shows as many requirements as the build menu has
  slots beside the workbench; the rest are checked and taken at the click, the game's way (`KwGamePay`: `Player.HaveRequirements` and `ConsumeResources`, so a mod that builds from nearby chests counts there too; every Broadside cost, a mast put back and an edit at sea as well). The launched ship (`KW_ship`) broken up with
  the hammer's remove gives all of it back, in full, in the game's floating cargo crates (`KwShipBreak`, below), and so does a wreck (sunk or
  destroyed by damage, on its owner, `KwShipWreck`: its cost only; riders and hung shields drop where they were); cleared with `kwship clear` it gives nothing; its boarding ladder (the karve's own, remade) is not a saved part and costs nothing.
- **Built aboard once launched: Broadside's ship pieces and decorations, unless the .cfg allows any piece** (`KwShipRiderRules`).
  The dock designs the whole ship. Always built on a launched ship, which they ride (`KwShipRider`) at their own cost and with the
  game's own removal: `BS_cannon_*` (the harpoon mounts too), `BS_crate_*` (sea chests too), `BS_pile_*`, `BS_hammock`,
  `BS_trawl_winch`, `BS_deco_*` (`ShipDecor/`) and `BS_aboard_*` (`Aboard/`, the flags). With `AllowDecorationsOnShips` (on since
  2026-12-25, the user: "I want to have players have the ability to decorate ships well") the game's and other mods'
  decorations too, told by the build menu's flags, tab and components, never by name (`KwDecorationRules`): furniture, rugs,
  banners, lights, signs, stands; no structure, station, chest, bed, portal, ward or door. A new `BS_dock_` decoration that belongs
  aboard adds its id to `KwDecorationRules.Dockside`. Anything else is refused there and says so (2026-10-26, the user: "not allow
  building with the vanilla Valheim pieces on the ship"), unless `AllowBuildingOnShips` is on (2026-11-01, "if true players can
  place objects on the ship without restriction"): then every piece rides, but one that moves or floats itself or stands in
  water. The game's own checks still run. Turning either off takes nothing off a ship. Ship cannons and `BS_aboard_*` are built
  nowhere else (`KwArmPlace`, `KwAboardAim`). Broadside's dock pieces are never built there (its tools edit a launched ship their
  own way). A saved design may carry a fit-out, the pieces aboard, placed and paid for after the launch (`FitOut/FITOUT.md`).
- **Docks are real pieces, paid for** (2026-11-03, `Docks/DOCKS.md`, the user's words: "We also need some kind of dock
  tool that can be used to build docks ... Also needs to be able to be made from wood, core wood, fine wood."): the Dock
  tool builds docks on the shore and out over the water at a workbench, each costing its size in its material's item (and what binds it, `KwPierKind.Bound`)
  (wood, core wood or fine wood: Meadows and Black Forest), all of it given back when removed. Never on a launched ship (a
  start or end aimed at one is refused). Plain wood is the rough, cheapest tier (2026-11-03, "It's the crappiest tier of
  dock": uneven, crooked boards of odd sizes, pole pilings, rope lashings, an odd curb; its look only, `KwPierRough`).
  The kit's ladder tool aimed at a dock's edge (or a game floor's over the water) hangs a paid dock ladder down to under
  the water (2026-11-03, "if you place it kind of on the side of a dock, it will get a length that goes down to the
  water"; `Docks/DOCKS.md`, "Dock ladders"): one of the dock's material a metre, held up by its dock; the dry dock's
  design ladders are as before.
- **A hammock hangs by its two ends** (2026-11-03, `Hammock/`, the user's words: "I think the only way that there should
  be a free standing piece is if you are trying to put one end or both ends of the hammock on the ground. If you try
  putting it on the ceiling or a different freestanding piece, then it should actually just be a hook."): placed by two
  clicks, the points 2.2 to 4 m apart (level). An end aimed at the ground or at a face looking up (a floor, a deck, a
  walkable top) stands on a free-standing post; any other (a wall, beam, ceiling, post, mast, cabin side, rock) takes an
  iron hook fixed into it. So two posts, a post and a hook, or two hooks. A hook end comes down with what holds it (the
  hammock broken, its recipe dropped); posts stand on their own. One piece, one recipe, at a workbench, aboard too.
- **Own code only.** Nothing from another mod is compiled in (the prototype used Elite Creatures Pack's `Core`);
  logging is the mod's own `Log`.
- **Assets ship with the mod.** The textures and tool icons in `Broadside/assets` (copied from
  `ValheimAssets/Assets/Ships/Keelwright`) are embedded as `Broadside.assets.<file>`. A repainted texture is copied
  in again by hand. The planking's are long (`kw_<tier>_hull.png`, 2048 by 512 px, from `tier_planking/make.py` there):
  the albedo as 256 colours, its relief as 256 greys (`_h.png`, the normal map made from it on load, `KwRelief`), its
  metal mask and glow map; 5.7 MB for the seven tiers painted there; the Deep North's (`kw_deepnorth_*.png` and its
  rudder's icon, 2026-12-25) are painted from nothing by `tools/painter/deepnorth.py` (run it with the assets folder; its
  numbers are the design): peach timberwood boards with strips of red-brown bark, bloodgold rivets and butt plates, every
  fourth strake a carved frieze of frost ferns that glows a little, moose hide sewn inside, rime in the seams. The game's
  Timberwood is warm, not pale: bark about (118, 76, 62), planed wood (171, 122, 103), read from its own `frostwood_d`. The docks' atlases (`bs_pier_<material>.png` and `_n.png`,
  1024 px, from `PierPlanks/make.py` there) are 5.0 MB for the three (wood's repainted rougher with pole, rope and
  narrow board strips on 2026-11-03). The blueprint table's model is a bundle per platform in `Broadside/assets/bundles`
  (`kw_bptable.windows` and `.linux`, the dedicated server's; built in `ValheimAssets/Assets/Ships/Keelwright/BlueprintTable`
  with `build.ps1 -SkipBlender -Bundle` and checked with its `verify_bundle.py`), embedded as
  `Broadside.assets.kw_bptable.<platform>`; a rebuilt bundle is copied in again by hand, both files together. The
  Post cap tool's carved heads are the bundle `kw_postheads` (`.windows` and `.linux`, built in
  `ValheimAssets/Assets/Ships/Keelwright/PostHeads` with its `build.ps1` and `ph_split.py`, checked with its
  `verify_bundle.py`; embedded as `Broadside.assets.kw_postheads.<platform>`, copied in by hand the same way): prefabs
  `kw_head_dragon`, `_serpent`, `_wolf`, `_raven`, `_horse`, each a `model` mesh on the shared material `kw_postheads`
  (256 px atlas and normal map) and an empty `head_start` at the neck's top, the foot 0.40 by 0.30 m, +y up, looking
  along +z. The meshes of the 2026-10-25 build sit where the workshop laid the five out side by side, not at their
  prefab's origin; `KwCapHead` centres each on its foot's underside, so a fixed build needs no change. Only loaded where
  there is a screen. The Wooden Repair Kit's model, icon and hull patch are the bundle `kw_repairkit` (`.windows` and
  `.linux`, built in ValheimAssets, embedded as `Broadside.assets.kw_repairkit.<platform>` once copied in with its csproj
  line; `KwRepairKitLook`, loaded on every peer, the server's Linux one too); without it the kit wears fine wood's look and
  the patches are generated boards. The dockside decorations' tier albedos (`bs_dock_<id>_albedo_core.png` and `_fine.png`,
  256 px, from each piece's `out/` in `ValheimAssets/Assets/Ships/Keelwright/Dockside`, `wood_tiers.py`) and the dock
  lantern's head (`bs_dock_lanternhead.windows` and `.linux`, from the workshop's `out/bundles`) are copied in by hand the
  same way.
- The workspace rules hold: methods at most 24 lines brace to brace (lambdas count), classes at most 300 lines,
  prefix/postfix patches only, multiplayer when first built.

## Multiplayer

- Every prefab is made once on each peer when the network scene first wakes and registered with `NetPrefabs.Register`
  (`KwPrefabs`), the dedicated server included (icons are rendered only where there is a graphics device).
- A tool's part is spawned on the clicking player's game as an ordinary networked piece; what it is made from (its
  span, sizes, mast and tier) lives in its ZDO and every peer builds the same mesh from it (`KwGenerated`).
- Editing a part (`KwEdit`): the old part is removed the hammer's way (its owner destroys it) and the new one spawned on
  the editing player's game in its place, with the old one's other ZDO values; a part builds its mesh from its text
  once, so a rewritten text would never show on other peers. Nothing new is sent. While the edit's window is open the
  parts are hidden only on the editing player's screen (`KwEditHide`: their renderers' `forceRenderingOff`, colliders
  and ZDO untouched) and its preview is a local object (`KwEditPreview`); other players see the parts until they are replaced.
  A cabin edit carries the cabins on its roof and what stands on them the same way (`KwCabinFollow`): each removed by its
  owner and spawned again, raised or moved, on the editing player's game in the same frame; nothing new is sent.
- Hatches and masts keep their state in their ZDO, written only by the owner, asked by routed RPC (`KW_HatchToggle`,
  `KW_SailHoist`). A rudder's lay, and the ship's waterline on it, are measured by its owner and saved in its ZDO; every peer draws what the ZDO holds.
- Captain's wheel and steering gear: a dock wheel's helm is the prototype's (`KwWheelHelm`): E asks the wheel's owner
  (`KW_Helm`, answered with `KW_HelmReply`), who keeps the helmsman in its ZDO (`kw_helmsman`) and the helm the
  helmsman sends ten times a second while turning (`KW_HelmTurn`) in `kw_helm`; every peer turns the wheel, and the
  rudder linked to it (the blade following the wheel as drawn, `KwWheelHelm.Shown`), from that ZDO. The steering gear
  is measured by the rudder's owner with its lay, from the dock's pieces round it (`KwRudderGearDock`), again whenever
  their signature changes (a wheel, deck, planking, hatch, ladder, mast, keel, cabin or windlass placed, removed or
  loaded, a doorway or window cut, a cabin's text changed; looked at every 2 s), and saved in the rudder's ZDO (`kw_rudder_gear`, beside `kw_rudder_lay`), so it travels in a
  blueprint; every peer draws the shafts from it, each turned by the rudder's angle (`KwGearTrain.Spin`). On a launched
  ship it comes from the blueprint (laid out there from the blueprint when saved without one, the same on every peer),
  the wheel, the blade and the shafts turn from the ship's synced rudder value (the game's sculling wiggle left out),
  and the helmsman stands behind the wheel on his own feet, carried by his own sync. Only drawn: a dedicated server
  builds no wheel or gear.
- Blueprints: each player's ships are files on their own machine; the shared ships live on the server and travel in
  parts through the BlueprintShelf library's RPCs (`KW_Bench*`). Building a blueprint spawns ordinary pieces on the
  acting player's game, a few a frame; clearing the dock or removing a whole ship goes through the game's
  `WearNTear.Remove`, warded pieces kept. The hammer's saved-ship entries are client-side prefabs, never networked.
- Launched ships: one networked object each (`KW_ship`, a copy of the karve, registered on every peer), spawned on the
  building player's game; its ZDO carries its blueprint (`kw_ship`, gzipped JSON in the ship's own frame), and every
  peer builds the same ship from it (`KwShipBody`). The game moves, owns, syncs and saves it as its own ships; its
  physics run on the owner (`KwShipDrive`: the game's controls and pushes, the hull's own buoyancy, `KwShipHydro`).
  Its hatches keep their state in the ship's ZDO (`kw_hatch<n>_open`), flipped by the owner on `KW_Hatch<n>_Toggle`.
  Its holes, its parts' wear and the water in its hold are in its ZDO too (`kw_holes`, `kw_hull_wear`, `kw_flood`, and
  each compartment's water in `kw_flood_parts`; a ship with `kw_flood` alone has it spread at one level), written by
  the owner, where the game's wear takes the hits, the sea is let in and the water's weight pressed in the physics
  step; bailing (`KW_Bail`, the bucket and the bailer's compartment) and mending a hole (`KW_HoleMend`, by its number) are calls to
  it; every peer cuts the same holes from the ZDO (each hole's ragged outline seeded by its own number,
  `KwHullHole.Id`): through the hull's look where there is a screen (`KwHoleLooks`) and through the ship's boxes on every
  peer, a dedicated server too (`KwHoleBoxes`), and works out each compartment's water surface from the ZDO; the
  compartments come from the blueprint, the same on every peer. A shot that bursts is given the ship's hit at the
  burst's own place and the shot's way on the shooter's game, before the hit is sent to the owner (`KwHullBurst`; an
  area burst's, the game's `Aoe`, its middle).
  Heavy shots (2026-10-26; a projectile of 50 blunt or 300 pierce, a cannonball, never an arrow): on the shooter's game,
  where the game's projectiles hit, the game's hit on the ship's wear is not sent; `KW_ShipShot` (one `ZPackage`: the
  game's `HitData`, where it struck and its flight in the ship's frame as the shooter's game sees the ship's body, its
  speed, the range flown, its projectile prefab, the share a body takes) goes to the owner instead, passed on once if
  ownership moved, and the projectile's burst is held back. The owner traces the path through its ship's colliders as
  its body stands (`Physics.RaycastAll`) and runs each kind's taker in order (`KwShipHitRouter`): holes in its ZDO's
  `kw_holes`, broken railings in `kw_rails_broken`, the pieces built aboard and the characters hit the game's way
  (`WearNTear.Damage`, `Character.Damage`, to their owners), the ship's health once through the game's own damage path;
  then the burst where the shot stopped, or the projectile flying on past the far side, both networked objects the owner
  spawns. Every peer draws holes and broken railings from the ZDO and takes the railings' boxes away there (a dedicated
  server too). Mending a railing is `KW_RailMend(piece, part)` to the owner, from the hammer's repair over it.
  Repair kits and the hammer (2026-10-26, the user's words: "Create an item ... a ship repair kit ... the whole idea is to
  stop the water seeping in and sinking the ship further. Then, when a ship gets back to port and they start repairing it
  with the hammer, these wooden repair kits should just go away"): the Wooden Repair Kit (`KW_RepairKit_Wood`, a networked
  item prefab registered on every peer, its recipe in every ObjectDB). Patching: the player's game finds the hole aimed at
  (plain maths on the ZDO's holes, `KwHoleAim`; a ray through a hole meets no collider) and asks the ship's owner
  (`KW_HolePatch(id)`); the owner adds the hole's number and radius to the ship's `kw_hull_patches` and answers the asker
  (`KW_HolePatched(id)`), whose game only then takes one kit. Every peer reads the patches, lets no sea in through a patched
  hole (the owner's flood step takes `KwHullHoles.Leaking`) and draws the patch, hammered on with the game's sound as it
  appears; a patch whose hole is mended or widened past it is off at once on every peer (it breaks away and falls) and the
  owner then takes it out of the ZDO. The hammer: each click on a launched ship (the game's `WearNTear.Repair`, a workbench
  in range) mends one thing, chosen on the repairing player's game from the ship's ZDO as it reads it (what is aimed at,
  else the next step in order), asked of the owner by that thing's own call (`KW_HoleMend`, `KW_RailMend`, `KW_RigMend`,
  `KW_RigRaise`, a fallen piece's cost taken on `KW_RigRaised`); a step asked is skipped for 1.5 s so quick clicks go on to
  the next. What every peer sees (a patch falling, a mast growing back) is played from the ZDO's change.
  The helmsman stays on his own feet and the player's own sync carries him; his pose is worked out on every screen from
  synced state (`KwHelmsman`). What is only drawn (the ship's look, shadow, materials, water mask, its rudder, sail
  cloth, the ladder over the side's look, the helmsman's pose) is never built on a dedicated server (`KwShipBody.Drawn`); the
  hatches are, as the ship's owner answers their calls. The ladder over the side and its climb's place are worked out
  from the blueprint on every peer, a dedicated server too (`KwShipLadderFind`, plain maths, nothing sent or saved).
- Looks: a planking part's painted bands are the last segment of its span text (`paint=3-3:red,6-7:blue`), drawn on
  every screen. A name board's name is in its ZDO (`kw_name`); on a launched ship in the ship's (`kw_name`, set by the
  owner on `KW_ShipName`, also copied to the pin's `kw_ship_name`). Hung shields are whole items in one ZDO text
  (`kw_shields`): a dock railing's are changed the item stand's way (the acting game owns the railing, asked with
  `KW_ShieldOwn`, then writes the ZDO and moves the item itself); a launched ship's (its owner runs its physics, so it is
  never handed over) by the owner's confirmation: `KW_ShieldHang` / `KW_ShieldHung` (the item leaves the inventory only
  then, else `KW_ShieldUndo`), `KW_ShieldTake` / `KW_ShieldGiven`. A blueprint keeps `kw_shields` as data only, never
  given back to a built piece; a destroyed railing or ship drops its shields on its owner.
- Openings: each part's text carries an `open=id,wall,shape,u,sill,w,h,frame,cover;...` segment, so they travel with the
  ZDO, the blueprint and a launched ship's packed blueprint. In a planking part's text it sits before `|paint=` (the
  paint reader takes everything after it); in a cabin's it comes last. On the dock each opening's leaf state (one for all its leaves: a double door's two, a pair of shutters) is the int
  `kw_open<id>` in the part's ZDO, changed by the RPC `KW_OpeningUse(int id, int way)` to the part's owner; the game's
  wood_door sound plays on a change. On a launched ship the covered openings are numbered in blueprint order
  (`KwShipOpeningPlan`); state is `kw_ship_open<n>` in the ship's ZDO (0 shut, 1 or -1 open), written only by the ship's
  owner on `KW_ShipOpeningUse(int n, int way, int revision)`; every peer polls it every 0.1 s while the ship's
  `kw_ship_rev` is the revision its openings were numbered in. Leaves are drawn only where the ship is
  drawn; their colliders, the RPC and the leaks exist everywhere, a dedicated server included. Doors and windows cut,
  changed or filled in at sea (2026-10-26, `Sea/KwSeaOpening*`) are a sea edit of the planking parts' and cabins' texts:
  the owner checks only their openings changed, moves every covered opening's state to its new number in the same frame
  (a new one shut, numbers no longer used cleared; a call numbered in an older revision is ignored), drops the holes in
  the openings' places (with their patches; the part's other holes and wear stay); every peer then numbers the leaves
  again (`KwShipOpenings.Replan`: changed parts' leaves hung anew, the others renumbered) and draws and boxes only the
  changed parts again.
- Rig (bowsprit, jibs, tops, pennants): nothing new is sent or saved besides the parts' own texts. A bowsprit's jibs are
  cut on every peer to the stay found from the masts' texts (`KwJibStay`), set with the foremast's ZDO hoist on the dock
  and by the ship's synced speed afloat; the platforms are in the mast's mesh (its collider on the dock) and in a
  launched ship's boxes on every peer; climbing moves only the climber, whose own sync carries them; a pennant's shape
  comes from the game's wind and `ZNet`'s clock, the same on every screen. Jibs, pennants and climbs are only drawn.
  Where every rope ties on, and its fitting, is worked out on each screen from the pieces' saved shapes (`KwRigTies`, plain
  maths, no physics), so every peer draws the same; a dedicated server works out nothing.
- Sail patterns: in the parts' own texts only (a sail's fifth field, a bowsprit's sixth), so they travel with the ZDO,
  the blueprint and a launched ship's packed blueprint. Every screen paints its own textures from them (never a
  dedicated server, which keeps the plain cloth); a player's own picture is named by its file
  (`img/<name>.png` in `BepInEx/config/Broadside.Sails/`) and painted only where that file is.
- Sailing (`KwShipSailing`): the anchor's state is in the ship's ZDO (`kw_anchor_down`, `kw_anchor_at`), flipped by the
  owner on `KW_AnchorToggle`, held by the owner's physics step; the windlasses and the drawn anchor and cable are
  screens only. Where the cable leaves the ship (the first windlass's fairlead, `KwAnchorPlan`; with none clear, straight
  out abeam to the side nearest it, `KwAnchorAbeam`; never the bow) is worked out from the
  blueprint on every peer, the server too, plain maths only, so the owner lets go and rides to the anchor there; on the
  dock each screen works it out from the dock's pieces (`KwAnchorDock`); nothing is sent or saved for it. Cargo: each
  player's own game reports its inventory weight to the ship's owner (`KW_ShipLoad`, every 3 s while aboard), at most a full pack (450 kg, `KwShipCargo.FullPack`: a mod's unlimited weight would sink every ship to its lowest); the owner adds the carts on deck, changes the body's mass and the drag by what it added before,
  and keeps the sum in `kw_ship_load` for every peer's hover. Map pins: who launched a ship (`kw_ship_by`, written at
  launch) and who steered it last (`kw_ship_helm`, the owner copying the game's `s_user`) are in its ZDO; each player's
  game asks the server every 5 s (`KW_ShipWhere`), which looks the ships up among its own ZDOs (found once a session,
  plus `KW_ShipLaunched` from the launching game) and answers with places and names (`KW_ShipsAre`); pins are local
  and never saved. A ship with no anchor and nobody aboard keeps the game's behaviour: `KwShipDrive.Drag`, as the
  game's step, takes 90% of its level speed every physics step, so it stops at once and only rocks (the hull's lift is
  straight up), and with no player near it is not simulated at all.
- Sails by kind (2026-10-26, the user's words: "The normal square sails, like vanilla, need the wind behind them to give
  any speed. But the sails that start with G (gaff) ... can catch the wind too. Perhaps those sails could also move back
  and forth"): nothing new is sent or saved. The sails' push is worked out on the ship's owner in its physics step
  (`KwShipWind.Push`, from the game's wind and the body's own speed); every screen swings the fore-and-aft sails from
  the same game wind and the ship's speed as it sees the ship move (`KwBoomSwing`, `KwJibSwing`, never on a dedicated
  server); the ship's sails by kind (`KwSailMix`) come from its blueprint on every peer.
- Breaking up a launched ship (`KwShipBreak`, 2026-10-26, the user's words: "You should be allowed to break ships with
  the middle mouse button (the hammer's remove). All resources go in floating crates on the water."): the game's own
  removal, nothing new sent or saved. The remover's game checks as the game does (ward, no-build place, the karve's
  workbench in range) and refuses with "Everyone must leave the ship first" while any player is aboard (the onboard
  trigger, or over the hull's plan up to 25 m over its sheer: a cabin's roof, a mast), the remover included; the game's
  `RPC_Remove` goes to the ship's owner, who asks again whether anyone is aboard as it sees them (then the ship stays and
  the remover is told by the game's routed `ShowMessage`), else, before the game destroys the ship and its ZDO, makes
  the crates (networked `CargoCrate`s, the game's, so every peer sees the same) with the whole cost and the hung shields
  (the hooks emptied in the ZDO first, so the drop on destroy finds none), and the wood breaking effects along the hull
  (networked effects, made on the owner as the game makes them). A dedicated server owner does the same; nothing drawn.
  The pieces built on it (riders, below) are taken over by the owner and destroyed the game's way first, and every item
  they drop (resources, a chest's contents, an item stand's item) goes into the same crates (`KwShipRiderBreak.Gather`).
- Pieces built on a launched ship (riders, 2026-10-26, the user's words: "build things like cannons and the weapon mounts
  on the ship after it is built, and not while it is being built on the keel guide with keel blocks. I really want the
  keel guide and keel blocks to create the entirety of the ship"): since the ship cannons came in the same day, only
  those, or any piece with `AllowBuildingOnShips` (`KwShipRiderRules`; any other piece aimed at a launched ship is taken by the placement ray too, so its ghost
  stands on the deck refused, and placing it says why, `KwShipRiderGhost`, `KwShipRiderRefused`; pieces already riding
  stay and work as before). The game drops every placement hit on a collider with a
  body (`Player.PieceRayTest`), so nothing could be built aboard; for the local player a hit on a launched ship is taken
  (`KwShipRiderAim`), carried from the body's physics pose to its drawn one (the game's ships' bodies interpolate), and the
  piece the game then places in that frame is marked in its own ZDO (`KwShipRider.Place`): the ship's own id
  (`kw_rider`, the ship's `kw_ship_uid`, a random long the ship's owner writes once, since the game renumbers ZDOs each
  time the world loads) and its pose in the ship's frame (`kw_rider_pos`, `kw_rider_rot`), written by the placing game.
  The piece's owner may write a new pose at any time, as the game's synced transform works: it moves the piece itself
  (its local pose under the ship) and writes where it is; every other peer, seeing the ZDO's data revision change, takes
  the new pose as the record and eases the piece there from where it is drawn over 0.12 s (`KwShipRiderMove`; a ship cannon
  hauled about a deck writes its own ten times a second, `KwDeckHaul`). Every peer makes the piece the ship's child at that pose as soon as both are in its scene (`KwShipRiderWake`,
  `KwShipRiders.Take`): it follows the ship exactly, its colliders are part of the ship's body (players on it are carried;
  the body's mass, centre of mass and turning are put back as they were, so the hull's buoyancy never sees it), its own
  body, if it has one, is destroyed and its synced transform off, its support wear off. Its owner keeps its ZDO's
  position and rotation with the ship once a second (1 m or 5 degrees), from the piece, or, with no ship object in its
  scene, from the ship's ZDO found by its id in the nine sectors round it (`KwShipRiderFind`), so it loads and unloads with
  the ship and its ownership moves with the players near it. The game lets go of a ship's object in `ZNetScene.Destroy`,
  `OnZDODestroyed` and `RemoveObjects`; its riders are let go first (`KwShipRiderScene`), parked where they are, and come
  aboard again when the ship is loaded. A ship destroyed by its wear (sunk, wrecked) has each rider removed by its owner
  the game's way, drops where it was (`KwShipRiderBreak.Wreck`, from the ship's `m_onDestroyed` on its owner); a ship gone
  any other way (`kwship clear`, or no ship of its id near for a minute with the area loaded) leaves its riders as ordinary
  pieces, their owner clearing `kw_rider` and the game's support rules taking them back (`KwShipRider.Release`). The hover
  ray picks a body's own object for a collider of a body (`Player.FindHoverObject`), so on a launched ship it is cast once
  more and a rider's collider taken (`KwShipRiderHover`): chests open, cannons are manned at sea. Nothing new is sent; a
  dedicated server only keeps the ZDOs. Blueprints never carry riders: a ship built from one starts bare.
- Rig damage (2026-10-26, the user's words: "Holes through sails. If you hit wood, damage the mast that holds the sail,
  and the sail then droops ... If a cannon has a really lucky direct shot on the base of a post cap or the base of a mast
  ... the sail literally falls over"; and the rudder: "Very slight steering should still be allowed if basically the
  whole rudder is gone"): the marks (notches in spars, holes in sails, chips off caps, chunks off a rudder's blade, pieces
  fallen) are one text in the ship's ZDO, `kw_rig_damage` (`KwRigMarks`; never in a blueprint), written only by the
  owner: by its shot router takers (`mast`, `yard`, `sail`, `cap`, `bowsprit`, `rudder`, `KwRigDamageTakers`), by
  `KW_SailShot` (a hole a heavy projectile tore on the shooter's game, which flies on through the cloth: the sail's box
  is an `IHitProjectile` that says no, `KwSailDamagePierce`; the same hole from the router and the shooter counted once),
  `KW_RigMend(piece, part, type)` and `KW_RigRaise(piece)` from the hammer's repair (answered `KW_RigRaised` to the asker,
  who then pays). Every peer, a dedicated server too, polls the text (0.25 s), works out what it means
  (`KwRigCondition`: fastenings broken, droop, drive left, blade left), sizes its rig hit colliders and sets its
  steering; screens draw it. A fall seen arriving topples there (`KwMastFall`); one already in the ZDO when the ship
  loads is just gone. The sails' push is the owner's (`KwShipWind.Push` through `KwRigDamageDrive.Push`). The rig's hit
  colliders are on every peer under `ship/rig_hits`, on the "hitbox" layer, which collides with nothing (players walk
  through, the camera, building, removing and using rays pass them; the game's projectiles, melee and the router's trace
  meet them), tagged for the router (`KwShipHitRouter.Tag`), the body's mass, centre and inertia put back after each change.
- Ship cannons (2026-10-26, from the AssetLab Cannons bench; `Cannons/CANNONS.md`, "Multiplayer", has it in full): each
  cannon's state is in its own ZDO (`bs_arm_*`). E asks its owner, who hands the ZDO to the gunner's game (the
  MannedWeapons library), which aims, reloads and fires from then on; every other peer draws the aim, the reload, the
  recoil and the muzzle's effects from the ZDO. The ball is flown and its hits tested on the gunner's game, and each hit
  goes to the owner of what it struck (a launched ship's `KW_ShipShot`, as for any heavy shot). Shift+E asks the owner
  for the cannon to haul it (`BS_Arm_Tow`, the cart's way: the ZDO handed over unless it is manned or hauled); the
  hauler's game moves it about the deck in the ship's frame and writes its rider record's pose ten times a second, which
  every other peer eases to (`KwShipRiderMove`). The captain's broadside (U) is ordered of each cannon's owner through
  the library's ordered and called shots (`bs_arm_order`, `bs_arm_call`, `bs_arm_called`): one nobody mans is handed to
  the captain's game, fired there and reloaded from his pack in the same frame its ZDO is his; a manned one is fired on
  its gunner's game. An empty cannon another peer owns is asked for (`BS_Arm_Load`) before the captain's pack loads it.
  The captain's loads take from the ammunition piles riding the cannon's ship first: a pile his game owns directly, one
  another peer owns asked of its owner (`BS_Pile_Take`, answered `BS_Pile_Took` with what it took, waited for 1.5 s at
  most), never written by his game (`Cannons/CANNONS.md`, "Multiplayer").
  An unmanned cannon keeps its last gunner's lay in its ZDO (2026-11-02; nobody turns it back), drawn there by every
  peer, a late joiner at once; the hauler's game folds the lay's bearing into the piece as it takes the cannon up
  (`KwDeckHaul.Square`, the aim and the rider record's turn in one frame). Snapping a cannon's ghost into a gunport with
  Shift is the placing player's screen only. The helm key lines, the shot arcs and the reload lines are the
  captain's screen only, read from the cannons' ZDOs; nothing of them is sent or saved.
- Logging off aboard (2026-10-27, `KwShipLogout`): each save of the local player aboard a launched ship keeps the
  ship's id and his place on it in his own save, per world; spawning there again he is put back on that spot once the
  ship is built. Local only: nothing is sent, his own sync carries him.
- The hammock and beds aboard (2026-11-03, `Hammock/`): the hammock is a copy of the game's bed, so its owner is the
  bed's (`owner`, `ownerName` in its ZDO, set by the game's own `SetOwner` call to the ZDO's owner) and sleeping is the
  game's; built aboard it is a rider like a crate. It is placed through the game's own placement on the placing player's
  game (`Player.PlacePiece` where the plan stands as the ship is drawn, the recipe then taken by the game as any piece's)
  and its shape (`bs_hammock`: both ends in its own frame, each a post or a hook, and the bars' height) written to its new
  ZDO in the same frame; every peer builds it from that ZDO, its colliders everywhere (a dedicated server too: the game's
  support and the hook check need them) and its look where there is a screen. Its owner (a player's game or a dedicated
  server) looks once a second whether what each hook is fixed into is still there and, missing on two looks running,
  breaks it the game's way (`WearNTear.ApplyDamage` past its health: the game's destroy and drop). The two clicks, the
  preview, the panel lines and the cancel are the placing player's screen only. Its sling hanging plumb is each screen's
  own, from the ship as it draws it; nothing kept or sent. A spawn point on a bed riding a ship (the hammock, or any bed with
  `AllowBuildingOnShips`) is the local player's profile and save only (`broadside_bed_<worldUID>`): the ship's id and
  the point in its frame, the profile's point moved with the ship while his game has it. Respawning after death at such
  a bed while his game does not have the ship, his game asks the server once where it is (`BS_BedShipWhere`, the ship's
  id), and the server answers that game alone from its own ZDOs (`BS_BedShipIs`: found, place, turn; `KwShipFinder.ById`).
  Nothing else is sent; a dedicated server only answers.
- Crates on the game's cart and crates breaking (2026-11-03, `Cart/`, `Crane/`; `Crane/CRANE.md`, "Multiplayer", has it in
  full): a crate on a cart keeps the link in its own ZDO (`kwc_cart`: the cart's own id `kwc_cart_uid`, a random long the
  cart's owner writes once; `kwc_cart_slot`, `kwc_cart_yaw`), written by the crate's owner with its place in one ZDO write
  as the crane lets it go over the cart; every peer, a late joiner too, makes it the cart's child at that place
  (`KwCartRider`), so the cart's owner moves the cart the game's way and every screen draws its crates from it; the
  crate's owner keeps the crate's ZDO place with the cart (at once when it stands, every 8 m while pulled). Unloading
  (Shift+E) is one call to the crate's owner (`KWC_Unload`, the spot found by the asking game); hooking it off is the
  crane's handshake, the link cleared in the hook's write. The cart's crates are let go before the game destroys its
  object; a cart destroyed or gone 30 s has each crate's owner clear the link. Its mass is its owner's, counting the
  crates' inventories as that game has them. A crate let go from a crane over 2 m above where it lands is broken by its
  owner alone, once, at landing: its items dropped whole as the game's networked drops first (`kwc_heap` marking a stack,
  whose heap of model copies every screen draws from the drop's own synced stack), then the game's `WearNTear.Remove`;
  `kwc_break` in its ZDO tells every screen to let it fall there and shuts it meanwhile, and a new owner mid-fall
  breaks it. A dedicated server only keeps the ZDOs and places the crates.
- Docks (2026-11-03, `Docks/DOCKS.md`, "Multiplayer"): each section is placed through the game's own placement
  (`Player.PlacePiece`) on the building player's game and its shape (`bs_pier`: length, width, joined, seed, each
  station's piling feet, cast once by the builder) written to its new ZDO in the same frame; every peer builds its
  colliders and snap points from it (a dedicated server too: the owner's support check needs the pilings) and its mesh
  where there is a screen; its requirements are its own cost on every peer, so the game's removal and break drops refund
  it on whoever owns it. Where sections meet (a branch off a side) each peer cuts the curb itself from the sections it
  has loaded (`KwPierGaps`), when one builds and again when one meeting it comes or goes; never saved or sent. The tool's
  clicks, preview, wheel and cancel are the builder's screen only; nothing else is sent. A dock ladder (the ladder tool
  on a dock) is placed the same way, its length (found once by the builder from the water and the sea floor) and seed in
  its ZDO (`bs_pier_ladder`); every peer builds its climb box and look from it and cuts the curb round it itself; its
  support is checked on its owner from the sections loaded there (`KwPierLadderSupport`); climbing is the climber's own.
- Dockside decorations (2026-11-02 and 11-03, `Dockside/`): ordinary pieces, placed, paid, removed and saved the game's
  way. What moves or glows is each screen's own from what every peer already has: the vane from the game's wind, the
  lantern pole from the world's clock (`EnvMan.IsNight`), the tar pot's and steam box's fires and steam always; the
  beacon's fire is the game's Fireplace in its ZDO. The signal bell is the one call: `BS_dock_bell_ring`, routed to every
  peer that has the bell loaded, each swinging it and sounding the game's bell there; nothing kept. A dedicated server
  makes no effect, light or sound. The wood tiers are their own prefabs (the tier is the piece). The dock lantern's post
  (length, material, seed, dock or floor) is written by the placing player to its new ZDO in the placing frame
  (`bs_dock_lantern`) and built from it on every peer (its box on a dedicated server too, its requirements everywhere);
  its section holds it up on its owner (`Docks/DOCKS.md`, "Support"). A mooring post over a dock's piling is an ordinary
  piece; each peer cuts the curb round it itself from where it stands, nothing saved or sent.
- Sea edits (2026-10-26, the user's words: "I might want to edit the railing to add another cannon, so I want to remove some
  of my railing so there's a gap for the cannon on the deck. Or I might want to add in a porthole window": railings, doors
  and windows, ladders, masts and sails, post caps and the bowsprit, with the dock's tools and windows; nothing else, and
  never hauled back onto a dock): the editing player's game checks the game's building rules (reach, ward, no-build place,
  the karve's workbench in range, a rider's counting) and the cost on a copy, then asks the ship's owner
  (`KW_SeaEdit(ZPackage edit, int token)`: the kind, the revision it was planned on, whole pieces in the ship's frame). The
  owner refuses a stale revision, a gone entry or a piece no sea kind owns, else changes the blueprint the ship was built
  from in place: a change replaces its entry, an addition is appended, a removal leaves a tombstone (`KW_sea_gone`, no data)
  so no index ever shifts and every mark keyed by index stays on its part; the changed or removed indices' own marks are
  dropped (new wood), each kind keeps its own numbering right (shield hooks, openings' leaves), and `kw_ship` and
  `kw_ship_rev` are written together; it answers (`KW_SeaEdited(token, ok, words, ZPackage cost)`) with the cost, the
  whole blueprint's after less before (`KwBpCost`), which the asker then pays or is given back once (none with the world's
  free build key). Every peer reads `kw_ship_rev` five times a second; when it moves, the ZDO's blueprint is read exactly as
  packed (`KwBpFile.Exact`: no piece left out, none turned round), copied entry by entry into the live one and each kind
  redraws only its own changed parts; then the ship's figures at once, its ladder over the side and its shadow boxes a frame
  later each. A peer loading the ship later builds the edited ship. Ghosts and hiding are this screen's only.
- Trawling (2026-11-03, `Trawl/TRAWL.md`, "Multiplayer", has it in full): the net winch's state is in its own ZDO
  (`bs_trawl_*`: the step, when it began by the network clock, the catch, the way to the next fish, how it fares),
  written only by the winch's owner, who also decides the catch and spawns the fish; E is asked of it (`BS_Trawl_Use`,
  routed). Every peer draws the net from the ZDO's step and the time in it, and works the net's place in the water out
  itself from the sheave as drawn and the ship's speed as it sees it (nothing sent per frame); a late joiner sees the
  net out or the fish on the deck at once. The nets' drag is taken off the ship's speed on the ship's owner only. The
  fish landed are the game's own networked items, made once on the winch's owner, whose ZDO records the ship's own id
  and their place in its frame (`bs_catch_*`): on every peer each is held still out of the physics and put where the
  ship is drawn each frame, its owner keeping its ZDO's place with the ship, so it rides the ship until picked up. A
  logout with the net out keeps it out; it catches only while the winch's owner has the ship in its scene. Nothing is
  drawn and no net loaded on a dedicated server.

## Identity

| What | Names |
| --- | --- |
| Dock | `KW_dockguide` ("Dry dock: keel block guide (30 m)"), `KW_keelcradle` ("Dry dock: keel block"; both named so a player looking for the dry dock finds it) |
| Tools (hammer) | `KW_tool_keel`, `_rib`, `_planking`, `_deck`, `_rail`, `_ladder`, `_sail`, `_bowsprit`, `_cabin` (the Cabin tool: the castle tool renamed 2026-10-25), `_doorway`, `_window` (cut openings into planking and cabins; no part of their own), `_cap` (the Post cap tool) |
| Generated parts (never in the hammer) | `KW_gen_keel`, `_rib`, `_planking`, `_deck`, `_rail`, `_ladder`, `_sail`, `_bowsprit`, `_cabin`, `_cap` (a post cap, "cap|style|width|depth|length|lean|facing", lean in degrees, facing "out" or "in"; an older text without the last two reads as lean 0, out); `_castle` (castles built before the rename, kept so they load; they build as cabins) |
| Fittings | `KW_cap_scroll`, `_dragon`, `_tail`, `_finial`, `_plain` (out of the hammer since the Post cap tool, kept so built caps load; its edit rebuilds one as a `KW_gen_cap`; the old dragon wears the carved head); post cap styles `dragon`, `serpent`, `wolf`, `raven`, `horse` (carved heads, bundle prefabs `kw_head_<style>`), `scroll`, `tail`, `finial`, `plain`; `KW_hatch_small`, `_medium`, `_large`; `KW_rudder_<biome>` (meadows, blackforest, swamp, mountains, plains, mistlands, ashlands, deepnorth; all in the hammer since 2026-12-25); `KW_anchor` (anchor windlass); `KW_nameboard`; `KW_helm` (captain's wheel) |
| Blueprint table | `KW_bpstation` |
| Saved ships (hammer, client-side) | `KW_bp_<path>` (the file's path, "/" as "_"), named "Ship: <path>" |
| Launched ship | `KW_ship` (a copy of the game's `Karve`, never in the hammer); broken up into the game's `CargoCrate`s; `KW_sea_gone` (a removed part's tombstone in its blueprint, no prefab) |
| Ship cannons (hammer, Misc tab, after the dock pieces; only on a launched ship's deck) | `BS_cannon_bronze` ("Bronze ship cannon", Black Forest: 10 bronze, 20 fine wood; the small iron cannon's design in bronze on fine wood, firing stone shot) and `BS_cannon_small_iron` ("Small iron ship cannon", Swamp: 14 iron, 22 ancient bark; released 2026-10-28); all in the hammer since 2026-12-25: `BS_cannon_silver` (Mountains: 14 silver, 20 fine wood, 8 obsidian), `BS_cannon_dvergr` (Mistlands: 16 bronze, 24 yggdrasil wood, 10 eitr, 1 black core), `BS_cannon_gold` ("Bloodgold ship cannon", Deep North: 18 bloodgold, 26 timberwood, 4 frost cores, 6 linen thread; these three `KwShipCannonsLater`), `BS_cannon_small` ("Small ship cannon", Plains: 14 black metal, 8 tar, 24 wood, 4 linen thread), `BS_cannon_large` ("Large ship cannon", Ashlands: 18 flametal, 6 surtling cores, 26 blackwood, 6 linen thread); each a copy of `wood_floor` (a workbench in range), its cost refunded on removal; shots `BS_shot_cannon_bronze`, `_small_iron`, `_small`, `_large` and their bursts `BS_burst_<same>` |
| Cannon items | `BS_CannonballStone` ("Stone cannonball", the bronze cannon: 2 stone make 4 at the workbench; the game's `Stone` item's material), `BS_CannonballIron` ("Iron cannonball", the two small cannons: 1 iron makes 4 at the forge, level 2), `BS_CannonballFlametal` ("Flametal cannonball", the large cannon: 1 flametal and 2 grausten would make 4 at the black forge, level 2), all of ammo type `$bs_ammo_cannonball` (copies of `Catapult_ammo`); `BS_CannonballGold` (the bloodgold cannon: 2 bloodgold, 1 frost core and 4 grausten); every ball has its recipe since 2026-12-25; `BS_BlackPowder` ("Black powder": 2 coal and 1 resin make 4 at the forge, level 1; one, two or three a shot); recipes `Recipe_<name>` in every ObjectDB |
| Storage crates (hammer, Misc tab, after the cannons; on land or a launched ship's deck) | `BS_crate_small` ("Small storage crate", 4 x 2 slots, 8 `Wood` and 2 `LeatherScraps`) and `BS_crate_large` ("Large storage crate", 6 x 3, 10 `FineWood` and 4 `LeatherScraps`), `BS_crate_slat_small` ("Small slatted crate", 4 x 2, 10 `Wood`) and `BS_crate_slat_large` ("Large slatted crate", 6 x 3, 12 `FineWood`; each slatted crate's own marks from its ZDO int `bs_crate_seed`, rolled once by its owner), copies of `piece_chest_wood` at a workbench, their recipe given back when removed; looks the bundles `bs_crate_small`, `bs_crate_large`, `bs_crate_slat_small` and `bs_crate_slat_large` when embedded (the slatted ones also carry the readable `<bundle>_clean`, `<bundle>_marksmask` and `bs_crate_marks`) (resources `Broadside.assets.bs_crate_<size>.windows` and `.linux`: prefab of the bundle's name with `model`, `lid`, `col_box_body`; sprite `<bundle>_icon`) |
| Ammunition piles (hammer, Misc tab, after the storage crates; on land or a launched ship's deck) | `BS_pile_cannonballs` ("Cannonball pile", only items of ammo type `$bs_ammo_cannonball`, 8 `Wood` and 4 `Stone`) and `BS_pile_powder` ("Black powder pile", only `BS_BlackPowder`, 10 `Wood` and 2 `LeatherScraps`), 4 x 2 slots each, copies of `piece_chest_wood` at a workbench, their recipe given back when removed; anything else refused going in ("$msg_wrongitem"); the captain's broadside loads from those riding its ship first; looks the bundles `bs_pile_cannonballs` and `bs_pile_powder` when embedded (resources `Broadside.assets.bs_pile_<id>.windows` and `.linux`: prefab of the bundle's name with `model`, `fill_0` to `fill_9` (shown in order as it fills), `col_box_body`; sprite `<bundle>_icon`) |
| Hammock (hammer, Misc tab, after the ammunition piles; on land or aboard a launched ship; placed by its two ends) | `BS_hammock` ("Hammock": 6 `Wood`, 2 `DeerHide`, 2 `LeatherScraps`, at a workbench, given back when removed or broken), a copy of the game's `bed` (its Bed, comfort 1 in the bed group, health, wear and sounds kept, and its `PlayerBase` child as the bed has it: switched off, so a hammock marks no base, as a bed marks none) wearing a model made in code from its shape: each end a free-standing post in the plank wood (a round post on a foot across and a toe in, braced, its peg reaching to its rope point) or an iron hook in the game's iron (`model/hooks`: a washer, a shank and an eye), a hide sling on spreader bars roped to them (`model/sling`), its spawn point (`model/sling/spawnpoint`) over the cloth's middle; its origin on the floor (the ground, a deck) under the middle of the line between the two rope points, its forward along the span, level (a ship's up aboard); ZDO string `bs_hammock` (`hm1|bars|P;rope;base;face|H;rope;base;face`, `KwHammockSpec`: each end a post or a hook, its rope point, its base and its surface's way out, in the hammock's kit frame, metres); with no text two posts 2.6 m apart, pegs at 1.25 m (the prefab's look and icon, `KwHammockSpec.Standard`); in Broadside's build menu entry and the game's Furniture filter; hovered as "Hammock" |
| Trawl net winch (hammer, Misc tab, after the hammock; on land, working only on a launched ship's deck; `Trawl/TRAWL.md`) | `BS_trawl_winch` ("Trawl net winch", 10 `Wood`, 6 `FineWood`, 2 `Bronze`, 12 `LeatherScraps`), a copy of `wood_floor` stripped, its parts made in code (`KwTrawlShapes`: `model`, `drum`, `davit`), at a workbench, its recipe given back when removed; the towed net drawn from the bundle `bs_trawlnet` (resources `Broadside.assets.bs_trawlnet.windows` and `.linux`, the workshop's `va_trawlnet_v001` renamed; prefab `va_trawlnet_v001`, its tow eye `tow_attach`), a copy `bs_trawlnet` in the world, never networked; ZDO keys on the winch `bs_trawl_state`, `bs_trawl_at`, `bs_trawl_catch`, `bs_trawl_part`, `bs_trawl_fare`, on a landed fish `bs_catch_ship`, `bs_catch_pos`, `bs_catch_rot`, `bs_catch_fall`, `bs_catch_at`; RPC `BS_Trawl_Use` (on the winch, to its owner: 1 cast, 2 haul) |
| Dockside decorations (hammer, Misc tab, after the ammunition piles; Broadside's build menu entry and the game's Decoration filter; on land, aboard a launched ship those named in `KwDecorationRules.Dockside`, the rest only with `AllowBuildingOnShips`) | `BS_dock_mooringpost` ("Mooring post", 6 `Wood`, 2 `LeatherScraps`), `BS_dock_anchor` ("Stone anchor", 6 `Stone`, 4 `Wood`, 2 `LeatherScraps`), `BS_dock_oarrack` ("Oar rack", 12 `Wood`), `BS_dock_shieldrack` ("Shield rack", 10 `Wood`, 2 `Resin`, 4 `LeatherScraps`), `BS_dock_netrack` ("Net drying rack", 6 `Wood`, 4 `LeatherScraps`, 2 `Stone`), `BS_dock_creels` ("Lobster pots", 6 `Wood`, 3 `LeatherScraps`, 2 `Resin`), `BS_dock_vane` ("Weather vane", 6 `Wood`, 4 `Stone`, 2 `Bronze`); since 2026-11-03 the yard's `BS_dock_sawhorses` ("Sawhorses", 8 `Wood`, 1 `Bronze`), `BS_dock_dryingrack` ("Timber drying rack", 14 `Wood`, 4 `RoundLog`), `BS_dock_steambox` ("Steam box", 12 `Wood`, 2 `Bronze`, 4 `Stone`), `BS_dock_scaffold` ("Scaffold", 14 `Wood`, 4 `RoundLog`, 4 `LeatherScraps`), `BS_dock_hullribs` ("Hull frames", 20 `Wood`, 12 `RoundLog`), `BS_dock_leanto` ("Lean-to shed", 20 `Wood`, 4 `RoundLog`), `BS_dock_toolwall` ("Tool wall", 6 `Wood`, 2 `Bronze`), `BS_dock_shavings` ("Wood shavings", 2 `Wood`), `BS_dock_ropecoils` ("Rope coils", 2 `Wood`, 6 `LeatherScraps`), `BS_dock_ropespool` ("Rope spool", 8 `Wood`, 4 `LeatherScraps`), `BS_dock_ropewalk` ("Rope walk", 10 `Wood`, 6 `LeatherScraps`, 2 `Stone`, 1 `Bronze`), `BS_dock_sparrack` ("Spar rack", 14 `Wood`, 6 `RoundLog`), `BS_dock_sailbolts` ("Sail bolts", 6 `DeerHide`, 2 `Wood`, 2 `LeatherScraps`), `BS_dock_sailframe` ("Sail frame", 10 `Wood`, 4 `DeerHide`, 4 `LeatherScraps`) and the quay's `BS_dock_tarpot` ("Tar pot", 4 `Stone`, 2 `Bronze`, 4 `Resin`, 4 `Wood`), `BS_dock_nailbarrels` ("Nail barrels", 8 `Wood`, 10 `BronzeNails`), `BS_dock_ironanchor` ("Ship's anchor", 4 `Bronze`, 2 `Wood`), `BS_dock_fenders` ("Fenders", 6 `Wood`, 6 `LeatherScraps`), `BS_dock_pilings` ("Pilings", 6 `RoundLog`, 2 `Resin`, 2 `LeatherScraps`), `BS_dock_gangplank` ("Gangplank", 10 `Wood`, 2 `LeatherScraps`), `BS_dock_salvage` ("Salvage heap", 12 `Wood`, 4 `LeatherScraps`, 2 `DeerHide`), `BS_dock_hangnet` ("Hanging net", 3 `Wood`, 5 `LeatherScraps`, 2 `Stone`), `BS_dock_lanternpole` ("Lantern pole", 6 `Wood`, 4 `Stone`, 2 `Bronze`, 2 `Resin`; also the Lighting filter; on a dock near a side seated over a piling, its cairn left off), `BS_dock_bell` ("Signal bell", 6 `Bronze`, 8 `Wood`, 2 `LeatherScraps`), `BS_dock_pennants` ("Pennant line", 6 `Wood`, 3 `LeatherScraps`, 2 `DeerHide`), `BS_dock_noticeboard` ("Notice board", 8 `Wood`, 1 `DeerHide`); since 2026-11-03 the wood tiers (`KwDockTiers`): `BS_dock_<id>_core` and `_fine` ("Mooring post (core wood)", "Mooring post (fine wood)", ...) of the mooring post, stone anchor, net drying rack, lobster pots, harbour beacon, fenders and signal bell, each right after its plain piece, its recipe the plain one's with the `Wood` as `RoundLog` (core) or `FineWood` (fine), its metadata the plain one's, the plain bundle wearing the tier's albedo (`Broadside.assets.bs_dock_<id>_albedo_core.png`, `_fine.png`, point filtered, screens only), its icon rendered from the piece; and `BS_dock_lantern` ("Dock lantern", after the lantern pole: the bundle `bs_dock_lanternhead` 1.8 m up on a post of the dock's wood made in code, standing just off a dock's side, `Docks/DOCKS.md` "Dock lanterns"; one of the dock's item per 2 m of post (at least 2), 2 `Bronze`, 2 `Resin`, the hammer showing the aimed dock's; its icon rendered): all copies of `piece_table` without its comfort (the tar pot and steam box kept off wooden floors, `m_notOnWood`); `BS_dock_beacon` ("Harbour beacon", 10 `Wood`, 2 `Bronze`), a copy of `piece_brazierfloor01` with its Fireplace, fuel and comfort; all at a workbench, their recipe given back when removed; looks the bundles `bs_dock_<id>` (resources `Broadside.assets.bs_dock_<id>.windows` and `.linux`: prefab of the bundle's name with `model`, `col_*` boxes, the beacon's, tar pot's and steam box's `glow_embers` and point `fire`, the steam box's point `steam`, the lantern pole's and lantern head's `glass` (see-through, its own material), `glow_wick` and point `light`, the vane's part `vane`, the bell's part `bell`; sprite `<bundle>_icon`); the shavings' `hit_floor` and the bell's `hit_bell` boxes on `piece_nonsolid` made in code; a decoration whose bundle is missing is left out; the mooring post, the stone anchor, the ship's anchor, the fenders and the pilings (made for the water, `KwDecorFit.Wet`) also at the waterline and in water (`m_noInWater` cleared); RPC `BS_dock_bell_ring` (routed to every peer) |
| Sea chests (hammer, with the storage crates; `Storage/STORAGE.md`) | `BS_crate_sea_wood`, `_bronze`, `_iron`, `_silver`, `_blackmetal`, `_flametal`, `_gold` (10, 20, 24, 32, 40, 40 and 48 slots); ZDO `bs_chest_crew` (whom a locked one opens for); RPCs `BS_Chest_Lock`, `BS_Chest_Free` |
| Ship decorations (hammer; `ShipDecor/SHIPDECOR.md`) | 35 `BS_deco_*`; no ZDO keys or RPCs of their own |
| Working fittings aboard (hammer; `Aboard/ABOARD.md`) | `BS_aboard_ram_<biome>`, `BS_aboard_oar`, `BS_aboard_towcleat`, `BS_aboard_hoist`; the harpoon mounts `BS_cannon_harpoon` (Meadows) and `_<biome>`, their items `BS_Harpoon_<biome>` and shots `BS_shot_cannon_harpoon[_<biome>]`; ZDO `bs_harpoon_fish`, `_length`, `_at`, `_from`, `bs_oar_rower`, `bs_oar_tired`, `bs_oars` (on the ship), `bs_tow_boat`, `bs_tow_length`; RPCs `BS_Harpoon_Struck`, `BS_Oar_Ask`, `BS_Oar_Answer`, `BS_Tow_Make`, `BS_Tow_Free` |
| Carvings and flags (`Carvings/CARVINGS.md`) | `KW_carving_dragons`, `_sun`, `_scroll_port`, `_scroll_starboard` (design pieces); `BS_aboard_flag_ensign`, `_jack`, `_banner`; ZDO `bs_carving`, `bs_flag`; players' pictures: `BS_PicOffer`, `Want`, `Refused`, `Ask`, `Part`, `Who`, kept in the server's `BepInEx/config/Broadside.Pictures/<world>/` and each player's `BepInEx/cache/Broadside.Pictures/` |
| Fit-outs (`FitOut/FITOUT.md`) | a design file's optional `fitout` list; ZDO on a `KW_ship` `bs_fitout`, `bs_fitout_done`, `bs_fitout_by`, `bs_fitout_till`; RPCs `BS_FitOut_Claim`, `_Done`, `_Free`, `_Forget` |
| Woods of the dockside decorations, hammock and winch (`Dockside/KwDockWood*`, `Decorate/DECORATE.md`) | ZDO string `bs_dock_wood` (a dock material's id; none is plain wood), set in the frame it is placed; from it every peer takes the piece's recipe, name, health and look, so what it gives back is what it cost. The player's choice is saved with his character as `broadside_dock_wood`. The `_core` and `_fine` copies stay registered, out of the hammer. Wood masks `assets/bs_dock_<id>_wood.png`, made by `tools/dockwood` |
| Auto-decorate's ground work (`Decorate/DECORATE.md`) | RPC `BS_dock_ground` on the game's terrain compiler, to its owner; kept in the game's own terrain data. The decorations of 2026-12-25: `BS_dock_` + `pitsaw`, `figurebench`, `nailbarrels2`, `nailbarrels3`, `creels2`, `creels3`, `ropecoils2`, `mooringpost2`, `barrel`, `bucket`, `cratestack`, `fishbasket`, `plankpile`, `sacks`, `handcart`, `chopblock` (made in code, `KwDockMade`; `creels2`, `creels3`, `mooringpost2` also `_core` and `_fine`) |
| Auto-decorate (hammer, Misc tab, after the dockside decorations; Broadside's build menu entry and the game's Decoration filter; `Decorate/DECORATE.md`) | the tool `BS_tool_decorate` ("Auto-decorate", a copy of `wood_floor` stripped to its placing box, never placed itself, free, no station, not turning, so the plain wheel zooms); it places the dockside decorations as scenes (`KwDecorScenes`) and quay furniture along docks (`KwDecorQuay`: mooring posts over a dock section's pilings, dock lanterns beside its sides), those of a dock's wood in the tier going with where they stand (`KwDecorTiers`), each piece by its metadata (`KwDockDef.Decor`, a `KwDecorFit`), as ordinary pieces; no ZDO keys or RPCs of its own |
| Docks (hammer, Misc tab, after the dockside decorations; `Docks/DOCKS.md`) | the tool `BS_tool_pier` ("Dock tool", never placed itself) and the sections it builds, never in the hammer: `BS_pier_wood`, `BS_pier_corewood`, `BS_pier_finewood` ("Dock (wood)", ...; copies of `wood_floor`, health 1000, 1500 and 1200, at a workbench), and since 2026-12-25 `BS_pier_elderbark`, `_silverwood`, `_tarredwood`, `_yggdrasil`, `_ashwood`, `_timberwood` (health 1800 to 4600; no rain wear from tarred wood on, ashwood and timberwood do not burn; atlases painted by `tools/pier`), with ladders `BS_pier_ladder_<id>`, each costing its size in its wood, given back when removed; ZDO string `bs_pier` (`pier1|length|width|joined|seed|l,r;...`, `KwPierSpec`); the dock ladders, never in the hammer (the kit's ladder tool hangs them from a dock's edge): `BS_pier_ladder_wood`, `_corewood`, `_finewood` ("Dock ladder (wood)", ...; copies of `wood_floor` with the kit's `KwLadderClimb`, at a workbench), one of the material's item a metre, given back when removed; ZDO string `bs_pier_ladder` (`ladder1|length|seed|dock` or `floor`, `KwPierLadderSpec`) |
| Items | `KW_RepairKit_Wood` ("Wooden Repair Kit", a copy of the game's `FineWood`; 4 `Wood` and 2 `Resin` at a workbench of level 1, stacks of 10, weight 2; recipe `Recipe_KW_RepairKit_Wood`); its look the bundle `kw_repairkit` when embedded (resources `Broadside.assets.kw_repairkit.windows` and `.linux`: prefabs `kw_repairkit_wood`, `kw_hullpatch_wood`, sprite `kw_repairkit_wood_icon`) |
| ZDO keys | `kw_span` (a part's saved text), `kw_tier` (biome tier id: `meadows`, `blackforest`, `swamp`, `mountains`, `plains`, `mistlands`, `ashlands`, `deepnorth`), `kw_rudder_lay`, `kw_rudder_gear` (a rudder's steering gear to a captain's wheel, or why not), `kw_rudder_water` (the design waterline over a dock rudder's point, a float), `kw_helm` and `kw_helmsman` (a dock wheel's helm and who holds it), `kw_hatch_open`, `kw_sail_hoist`, `kw_ship` (on a piece: the build id of a ship built from a blueprint on the dock; on a `KW_ship`: its packed blueprint), `kw_hatch<n>_open` (a launched ship's hatch n), `kw_open<id>` (a dock opening's leaf, an int on its part); on a `KW_ship` also `kw_ship_open<n>` (a covered opening's leaf: 0 shut, 1 or -1 open), `kw_anchor_down`, `kw_anchor_at`, `kw_ship_load`, `kw_ship_by`, `kw_ship_helm`, `kw_ship_name`, `kw_holes`, `kw_hull_wear`, `kw_flood`, `kw_flood_parts` (its holes, its parts' wear, the water in its hold and in each of its compartments; never in a blueprint), `kw_rails_broken` (its broken railing stretches, "piece:part;..." with part = run × 1000 + stretch; never in a blueprint), `kw_hull_patches` (its patched holes, "id,radius;...", the hole's number and its radius when patched; never in a blueprint), `kw_rig_damage` (its rig's damage marks, "type,piece,part,a,b,c,d,seed;...", `KwRigMark`; never in a blueprint); `kw_name` (a name board's, and a `KW_ship`'s name), `kw_shields` (a railing's or a `KW_ship`'s hung shields; in a blueprint as data only); `kw_ship_uid` (a `KW_ship`'s own id, a random long its owner writes once); `kw_ship_rev` (a `KW_ship`'s sea edits' revision, written with `kw_ship`); on any piece built on a launched ship `kw_rider` (its ship's `kw_ship_uid`; 0 once it is an ordinary piece again), `kw_rider_pos`, `kw_rider_rot` (its pose in the ship's frame); on a hammock `bs_hammock` (its shape, `KwHammockSpec`); on a dock lantern `bs_dock_lantern` (`lantern1|length|material|seed|dock` or `floor`, `KwDockLanternSpec`); on a dock section `bs_pier` (`KwPierSpec`) and on a dock ladder `bs_pier_ladder` (`ladder1|length|seed|dock`, `KwPierLadderSpec`); on a ship cannon `bs_arm_user`, `bs_arm_yaw`, `bs_arm_pitch`, `bs_arm_loaded`, `bs_arm_step`, `bs_arm_load_at`, `bs_arm_shots`, `bs_arm_shot_at` (the MannedWeapons library's, from the prefix `bs_arm`), `bs_arm_kind`, `bs_arm_load_kind`, `bs_arm_ammo`, `bs_arm_tower` (who hauls it), `bs_arm_untied` (its breeching left unmade); the cargo crane's and its crates' `kwc_*` keys (`Crane/CRANE.md`, Identity), among them on a crate `kwc_cart`, `kwc_cart_slot`, `kwc_cart_yaw` (the game's cart it rides, its bed cells and turn), `kwc_break` (falling to break), on the game's `Cart` `kwc_cart_uid` (its own id, written once by its owner) and on a drop spilled from a broken crate `kwc_heap` |
| RPCs | `KW_HatchToggle`, `KW_SailHoist`, `KW_Helm`, `KW_HelmTurn`, `KW_HelmReply` (a dock wheel's helm), `KW_Hatch<n>_Toggle`, `KW_OpeningUse` (a dock opening's leaf), `KW_ShipOpeningUse` (a launched ship's), `KW_AnchorToggle`, `KW_ShipLoad`, `KW_Bail`, `KW_HoleMend` (one hole, by its number), `KW_HolePatch`, `KW_HolePatched` (a repair kit's patch, asked and answered), `KW_ShipShot` (a heavy shot, to the owner), `KW_RailMend`, `KW_SailShot`, `KW_RigMend`, `KW_RigRaise`, `KW_RigRaised` (the rig's damage), `KW_ShipName`, `KW_ShieldHang`, `KW_ShieldHung`, `KW_ShieldUndo`, `KW_ShieldTake`, `KW_ShieldGiven` (on a `KW_ship`), `KW_ShieldOwn` (a dock railing), `KW_ShipWhere`, `KW_ShipsAre`, `KW_ShipLaunched` (routed, the ship pins), `KW_SeaEdit`, `KW_SeaEdited` (a sea edit asked of a `KW_ship`'s owner and answered), `KW_Bench*` (BlueprintShelf: `List`, `Listing`, `Put`, ...); on a ship cannon `bs_arm_request`, `bs_arm_release`, `bs_arm_answer`, `bs_arm_call`, `bs_arm_called`, `bs_arm_order` (the MannedWeapons library's, named from its key prefix), `BS_Arm_Tow`, `BS_Arm_TowDenied`, `BS_Arm_Load`; on an ammunition pile `BS_Pile_Take`, `BS_Pile_Took` (a load's items asked of the pile's owner by the captain's game, and what it took answered); `BS_BedShipWhere`, `BS_BedShipIs` (where a bed's ship is, asked of the server by a game respawning at a bed aboard, and answered to it); the cargo crane's `KWC_Operate`, `KWC_OperateReply`, `KWC_Hooked`, `KWC_Hook`, `KWC_Release` and `KWC_Unload` (a crate on the game's cart set down beside it, to the crate's owner); `BS_dock_bell_ring` (the signal bell rung, to every peer: the swing and the bell's sound) |
| UI objects (the captain's screen) | `Broadside_HelmKeys` (the helm key list) with the cannons' `Broadside_FireBroadside` and `Broadside_ShotArcs` lines; `Broadside_CannonsTicker` (the broadside's keys and ticks); `Broadside_ShotArcLines`; the reload lines: rows `cannons.port` and `cannons.starboard` of Broadside's own ship panel (`KwShipPanel`) |
| Folders | `BepInEx/config/Broadside.Ships/` (the player's ships, `.json`, folders kept); the server's `BepInEx/config/Broadside.SharedShips/<world>/`; `BepInEx/config/Broadside.Sails/` (the player's PNG pictures for sail emblems); `BepInEx/cache/Broadside.Icons/` (rendered hammer and item icons, `KwIconCache`; the carried ones are `Broadside.icons.<name>@<hash>.icon`) |
| Player save | `broadside_aboard_<worldUID>` in the player's custom data: the launched ship he was saved aboard and his place on it (`KwShipLogout`); `broadside_bed_<worldUID>`: his spawn point on a bed riding a launched ship, "ship;x;y;z;x;y;z" (the ship's own id, the point in its frame, where the profile last had it; `KwBedSpawn`) |
| Console | `kwship clear` (every `KW_` piece within 40 m, launched ships too), `kwship perf` (what the ships near cost, then 5 s timed); cheats |
| Harmony ids | `milkyteam.broadside`, `.shelf` (BlueprintShelf's patches), `.form` (WindowInput's), `.camera` (BuildCamera's) |

## Code map

All in `Broadside/Broadside/`, one namespace. `Broadside.cs` is the plugin (patch classes applied one by one, then
`KwPrefabs.Install`, `Guard.Install` last); `Log.cs` the logger.

- `Pieces/`: making the prefabs and putting them in the hammer. `KwPrefabs` (copies of `wood_floor` with a generated
  mesh, the longship's hull material and the floor's wood, free; and the launched ship's prefab; `Anchor`, the 10 cm
  placing box on its own `kw_place` child, the only collider a piece's ghost keeps, `KwGhostPlace` on
  `Player.SetupPlacementGhost`: body boxes made ghosts jump corner to corner), `KwCatalogue` (every
  `KwDef`: dock, tools and parts, fittings), `KwFeatures` (caps, rudders, hatches, windlass, table), `KwHammer` (Misc tab, build
  order, the saved ships last), `KwBuildMenu` (the build menu's Categories tab: picking Transportation opens a
  "Broadside" sublist under it with every Broadside piece, the saved ships and cannons included; Transportation keeps
  the rest; an own tag id, `KwBuildMenu.TagId`, past the game's usage indexes), `KwSnaps`/`KwSnapRules` (snap points and which may meet), `KwIcons` (rendered hammer
  icons), `KwPaintedIcons` (painted tool and piece icons, `assets/kw_*.png`), `KwIcons` with `KwIconRig`, `KwIconSubject`, `KwIconLight`, `KwIconPicture` (rendered icons, isolated light), `KwTextures` (embedded textures; one over 256 px compressed on the
  graphics card and let go from memory, `Settle`), `KwRelief` (a normal map from an embedded relief, the workshop's
  way), `KwBuildView` (zoom out, pan, turn while
  building).
- `Dock/`: `KwDock` (the keel block guide and the keel block), `KwSupport` (keel blocks fitting the keel above
  them), `KwSolid` (timber solids), `KwDockCommand` (`kwship clear`), `KwDockWaterline` + `KwWaterlineLevel` +
  `KwWaterlineShape` (the waterline drawn on the dock's ship while designing or at the open table: where the launched
  ship will float, its trim included, worked out as `KwShipHydro` floats it; local, screens only; its weight and the
  weight's centre from `KwShipWeight`, as the launched ship's and the table's figures).
- `Tools/`: `KwTools` (the click tools: planking, deck, railing; spawning parts), `KwToolPieces` (the seven tools and
  their parts), `KwShapeTool` + `KwShapeSites` + `KwKeelPick` (keel and rib tools), `KwKeel`/`KwKeelSpec`/`KwKeelBody`
  (keels, their curve and thickness), `KwRibs`/`KwRibRow` (ribs, even rows), `KwSpans` + `KwSpanKeels` +
  `KwSpanEnds` + `KwStemEnd` (what a part between two clicks spans), `KwKeelRun` + `KwRunPieces` (keel end to keel
  end), `KwSpanForm` (the planking and deck window; `KwBandField`, its painted bands), `KwPreview` (see-through previews). Undo on the dock: `KwUndo`
  (the local player's last 30 actions this session, Ctrl + Z and Ctrl + Y; recorded in `KwTools.Spawn`, the parts
  spawned in one frame one action, and for ship pieces from the hammer), `KwUndoStep` (an action and its pieces' ZDO
  ids), `KwUndoWork` (removing the hammer's way, building again from the saved ZDO values), `KwUndoKeys` (the keys,
  and Z kept from the game's debug fly), `KwUndoHooks` (`KwUndoPlaced`, `KwUndoHammer`). Editing parts already built
  (2026-10-25: a tool's click on a part it makes, Shift + click every one of its kind on the dock; offered first in
  `KwTools.Click`, its preview first in `KwPreview`; before it the tool switch, the user's request 2026-10-25: a click on a
  part the tool in hand does not take selects that part's tool in the hammer, `Player.SetSelectedPiece` as the game's copy
  pick does, and opens its edit, `KwEdit.Open`, whatever that tool keeps its own way near it; a doorway or window on the
  part aimed at is the Doorway or Window tool's even where the held tool would edit the wall; fittings, the dock and a
  waiting first click left alone: `KwToolSwitch` + `KwSwitchTarget`, `KwSwitchRule` (the part's tool, the choice, the
  hint; plain data), `KwToolActs` (each tool's own aim and site logic asked without acting), `KwToolSwitchHint` (the
  hover's "Click: change this mast (switches to the Sail tool)" once on the hint line; every tool's last panel line
  `KwToolText.OtherParts`)): `KwEdit` (which clicks, the dock's parts, wards), `KwEditKind` +
  `KwEditKinds` (a kind of part: its values from its text and tier and back, refused past its tool's limits, its window,
  the note on what does not follow, `Over`: the part a click on something else stands for; a new tool's edit is one more
  kind in `KwEditKinds.All`), `KwPartValues` (values by the window's keys, the keys changed, the merge), `KwEditSession`
  (the open window: each part planned from its own values with only the changed keys, the note line, the preview of them
  all, a refused part shown as last planned so none vanishes; `KwEditKind.HoldsRefused`, the cabin's, keeps OK waiting while
  every part changed is refused, through `KwForm.Open`'s accept), `KwEditHide` (the user's request, 2026-10-25: while the window is open the parts are hidden on this screen, every
  renderer under them by `forceRenderingOff`, so only the new version shows; shown again on Cancel and every other end, the
  tool put away, no edit open, a throw; on OK the replaced parts stay hidden until gone, at most 3 s; ticked by
  `KwEditHideTicker`), `KwEditPreview` (the planned parts in their real looks, solid, gathered by `KwBpMeshSet` at their own
  places: bands, hold floors, openings, a cabin's three looks; the sail and bowsprit tools draw their own), `KwEditWork`
  (removed and spawned again in place through `KwTools.Spawn`, one undo step whose `KwUndoStep.Replaced` keeps the old
  parts; undo and redo swap them, `KwUndoWork.Swap`; the parts taken away told back for the hiding); the kinds `KwKeelEdit` (a click within 0.75 m along of a "Keel joint" is `KwKeelPick`'s),
  `KwRibEdit`, `KwPlankingEdit` (material, bands), `KwDeckEdit` (height, material; near its ends the tool's click),
  `KwLadderEdit` (length), and in `Sails/` `KwMastEdit` and `KwBowspritEdit` (the sail and bowsprit windows themselves,
  `KwSailForm.OpenOn`, `KwBowspritForm.OpenOn`, through `KwSailTool.Edit` and `KwBowspritTool.Edit`), `KwRailEdit` (post
  spacing, material, a hull railing's sides as port and starboard, read with the part's place, `KwEditKind.Read(piece, ...)`;
  a roof railing's edges and its ladder gaps; `KwEditKind.Read(saved, tier, tiered)` leaves the tier out
  for a railing built before railings had one; `Over`, the user's request 2026-10-25: a click on a roof railed already, or
  on the planking, a rib or a keel end under a hull railing's stretch on a side it has, `KwRailOver`, edits that railing;
  a rib or keel end at a railing's end with no railing past it still starts a new one). Railings (2026-10-25): the railing tool's window is `KwSpanForm`'s with
  `KwRailField` (post spacing, Sides: both, port or starboard, the roof's edges); `KwRailBow` (port and starboard to a part's
  own left and right by the way it runs to the bow, `KwCabinBow`'s bow, else the player's look); a click on a cabin is
  `KwRoofRailTool`'s (window, preview, build on the roof with gaps at the ladders there). The Cabin tool (2026-10-25: the castle tool renamed and reworked, the deckhouse
  cabin tool removed): `KwCabinTool` (two clicks on deck sections, or a cabin's roof twice; the hover preview, the window,
  the build), `KwCabinPick` (a deck part or a cabin roof's top under the crosshair), `KwCabinHull` (the decks and planking
  along the first section's keel line, read once; the range between two sections on one level deck without a gap, the
  hull's sections over it in the cabin's frame, its ends at the hull's end or open; `Over`, a cabin on a cabin's roof),
  `KwCabinRange` (`KwCabinSizes`, `KwDeckRun`, `KwCabinSite`, `KwCabinRange`), `KwCabinBow` (the bow from a rudder or the
  masts on the line, the cabin's front; else the way the player faces), `KwCabinForm` (the window's rows: height, front,
  back, left and right insets, material; its note), `KwCabinRails` (the hull railing a side at the hull would stand in:
  each part taken the hammer's way and built again on its other side only, cut at the ribs round the cabin's ends when it
  reaches past them, `KwRailCut`, all in the same undo step, `KwUndo.Taken`), `KwCabinRiders` (what stands on a cabin goes
  with it, `KwCabinLift.Removal`: in `KwUndoWork`'s undo and redo, kept in the step, nothing for a cabin swapped for another
  version of itself; `KwCabinRemoval`, with the hammer, the cabin and all it took one undo step, `KwUndo.Removed`,
  `KwUndoStep.Removal`), `KwCabinEdit` (the edit kind: a click on a cabin's
  wall, not its roof's top; `KwEditKind.Edits` takes old castles too, `KwEditKind.Rebuild` takes the railing after the
  parts are replaced), `KwHouseTools` (the dispatch from `KwTools` and `KwPreview`). Stacked cabins (the user's report,
  2026-10-25: a cabin raised grew into the cabin on its roof): `KwCabinFollow` (`KwEditKind.Follow`, the cabin edit's:
  the stack read, carried and given back as plans, an edited cabin on a changed one planned again in place, every other
  piece a `KwEditPlan.Follows` plan with its `Shift` or `Take`, built by `KwEditWork` in the same frame, shown by the
  preview, hidden by `KwEditHide.Follow`; `KwEditFollow` holds them; `KwStackWords` the note and message),
  `KwCabinLift` (bottom up: a cabin on a changed cabin set on its new roof, gone with nothing buildable there;
  `KwStackMove`; `Removal`), `KwCabinRebase` (an upper cabin on its lower one's new roof, `KwCabinHull.Over`: each wall
  kept where it stood, one on the lower's wall kept on it, a typed inset kept, drawn in onto the new edge, fitted;
  openings' sills raised, their places kept), `KwStackRiders` (roof railings moved or laid again on the new outline,
  pieces on a roof raised or taken off it, ladders keeping their foot and lengthened to the new top or taken),
  `KwCabinStack` (what stands on a cabin: `Stands`, `Railing`, `Standing`, a ladder's `TopOn`/`FootOn`; never the hull's
  parts or the posts' fittings), `KwStackPart` (a piece as read, `Near`), `KwStackFrame` + `KwCabinAt` (a level frame; a
  cabin where it stands, `OnRoof`, `FromEdge`, `Edges`). All pure numbers but `Near`.
- `Hull/`: the meshes. `KwMesh` (`KwDef`, `MeshBuilder`, decks and skins), `KwShapes`/`KwJoints` (stations, the joint
  table), `KwPlanks` (clinker boards, the transom board in level rows), `KwStrakes` + `KwGirth` + `KwClip` (strakes one
  texture row wide, cut from the stations' measure: level on the hull's sides, one every 0.5 m over the level keel line,
  `KwDef.Level` from `KwSpan.Level`; round the bottom by girth, blended at the turn of the bilge; numbered from the keel
  line, the bottom's below 0), `KwDeckBoards`/`KwDeckLayout`/`KwDeckHoles` (boards, hatch openings),
  `KwRailing` (a hull railing; posts at its stations, or evenly by `KwRailText`, its span's last segment "posts=0.9",
  `KwSpan.Rail`, with "sides=l" or "sides=r" for one side only, the part's own left or right; none: both),
  `KwRailCut` (a hull railing cut where a cabin stands: the sides left over its length, whole past the ribs round it), `KwRailLooks` (every railing wears the plank wood its planar UVs are made for; its tier is its cost only), `KwRailOver` (the hull railing a railing tool's click on the hull under it stands for), roof railings
  (`KwRoofRail`, its own `KW_gen_rail` text "roofrail|posts|sides|edges|gaps", never a span; `KwRoofRailShape` + `KwRoofRun`
  its mesh, rails cut and posts either side at each gap; `KwRoofSite` + `KwRoofFrame`, a cabin's roof from
  `KwCabinRoofs`), `KwFrame`, `KwRound`, `KwSpan` (a part's saved text), `KwGenerated` (a part in the world),
  `KwKeelLines` + `KwSeat` (a part seated on its ship's keels each time it builds, never saved: the dock's loaded keels or a
  blueprint's; ribs' heights count from the level keel line, so a rib a little up a keel end meets every part at one
  height, and a part between ribs follows the keel under it; `KwSeatAt` where a part stands),
  `KwSole`/`KwSoleDock` (hold floors). Cabins: `KwCabinSpec` (its saved text "cabin|c2|floor|top|ref|back|front|left|
  right|seed|sections": the hull's sections under its deck sections in its own frame, so it builds without the hull round
  it; `KwCabinEnd`, open or at the hull's pointed or flat end, and its inset; `KwCabinSide`, the edge it stands on and its
  inset; an old castle's "castle|c1|" text reads as a cabin; never a `KwSpan`, so the hull's measures, floors, slices and
  water mask leave it out), `KwCabinOutline` (the hull anywhere along it carried up to the roof, each side's reach, how
  wide it is across, which ends the hull closes, the roof's outline), `KwCabinFit` (the user's report, 2026-10-25: every
  spec read or made is the cabin asked fitted to its hull: height 1 to 3.5 m, insets 0 or more and leaving 0.5 m of deck,
  an end with a bulkhead moved on in to where the cabin is 0.3 m across, the sides limited, larger first, only where no
  place fits; what changed in `Fitted` for the note; the text keeps what was asked, `Asked`; a cabin nothing fits,
  `Unbuilt`, is a plain frame and an unreadable text wears the tool's mark, so no cabin part is ever invisible), `KwCabinWall` (one wall from its outline: its line across the plan
  and its outline in (along, up), cut in strake rows and straight segments for the look and a ship's boxes, so openings
  can be cut from the outline), `KwCabinWalls` (a bulkhead at each end the hull does not close, a wall along each
  drawn-in side), `KwCabinWallMesh` (both faces planked in level rows, the rim), `KwCabinRoof` (a raised deck over its
  footprint in its tier's boards, `KwDeckBoards.Lay` over pieces), `KwCabinPosts` (0.24 m corner posts where a bulkhead
  meets a side, centred on the bulkhead, from the deck to the roof's top; against the hull flush on the planking's inside,
  with an ear over a raised side's end out past the hull's outside; a cabin on a roof stands its posts on that roof's
  top, the same section, so stacked posts read as one; the plank wood, drawn only) + `KwCabinPostMesh` (a post's solid
  from its rings, the grain up it by height, caps inside its ends), `KwCabinShape` (the hull's sides raised to the roof on each side at the hull,
  a flat stern closed, a pointed end the hull closes boarded across over its post from the deck to the roof, the walls,
  roof and posts), `KwCabinRoofs` (a piece's cabin, a point on its roof's top, the roof's
  edges in world space for the railing and ladder tools). `KwHouses` (built in the world from the ZDO, one submesh a look;
  `KwHouseMeshes`), `KwHouseLayers` (hull, deck and plank-wood looks and what is walked on), `KwHouseCost` (by area in the
  tier's hull and deck materials, from `KwBiomeCost.Of`, and its posts).
- `Looks/`: `KwBiomeTiers` (the eight tiers, each part's two materials, its timber and binding, `Strength`), `KwTimber` (a tier's timber on spars, ladders, railings and frames), `KwBiomeCost` (a tiered part's or a railing's
  cost by its size), `KwBiomeLooks` (their materials, each dressed in its textures when first worn, never on a dedicated
  server), `KwBiomeField` (the "Material" choice: the offered tiers, and an edited part's own after them; read back by
  name), `KwBiomeDress` (a part wearing its
  tier), `KwTierMaterials` (the game materials rudders wear), `KwUv`/`KwKeelUv`/`KwPlankShift` (texture mapping: the
  planking's long texture, sixteen strakes outside and sixteen inside, 64 m along; `KwPlankShift` lays each part's
  planks along its ship from its start rib's place on the ship's axis, the part's heading folded to one half-turn and
  rounded to 2.25 degrees, run backwards for a part laid the other way, and starts each strake at its own place in its
  row, `KwUv.RowStart`, from the strake's number and its side on the ship, carried per vertex in the mesh's third UV
  channel, `MeshBuilder.Row`, and let go after; `KwGirth` brings a part's strakes out at its rib ends where the
  neighbour's start, `KwDef.RibStart`, `RibEnd`).
  Painted bands: `KwPaint` (the palette, the span text's paint segment), `KwBandMesh` (thin skins 6 mm off the painted
  strakes, cut as `KwStrakes` cuts them), `KwPaintLooks` (the tier's plank texture painted over), `KwBandsShown` (on the
  dock), `KwPartLooks` (from `KwGenerated.Build`: bands, and a railing's shield hooks); the ship's in `KwBpMeshSet`.
- `Fittings/`: post caps (`KwCaps` the nine styles in the wheel's order and the old hammer pieces). The carved heads
  (2026-10-25, the user's "create a few different options for post heads and remake the dragon more like the
  longship's, not as blocky"; the code's blocky dragon removed): `KwCapHeads` (the `kw_postheads` bundle read once on a
  screen: each head's mesh, head_start, the shared material; a piece's `model` wearing one, the old hammer dragon and the
  tool's placeholder), `KwCapHead` (one head as plain data, centred on its foot; its neck's middle line, measured from
  the corners at the neck's sides band by band), `KwCapWarp` + `KwCapJet` (fitted to the post: the neck stretched and
  bent by `KwCapBend`, the head above moved whole, the foot's underside scaled flush to the post's section, the rest by
  the cap's size, turned half round to face inboard; normals by the Jacobian's cofactors, tangents by the Jacobian),
  `KwCapMesh` (the cap's mesh anywhere: a head's warped corners kept by the cap's text, else the code's),
  `KwHeadLooks` (the plank wood's piece material in the bundle's atlas and normal map, tinted per keel tier as the doors
  are: Meadows light, Ashlands nearly black; a separate material group in `KwBpMeshSet`). `KwCapBend` (a neck's lean
  and stretch as a warp by its height as carved: the middle line stretched and turned by an angle easing in and out
  over a fifth at each end, `Share`, so no crease at the foot or the head; each point keeps its offset from the middle
  line, so the neck bends about its own middle; above the top everything moves whole, `Whole`). The code's caps:
  `KwCapCurls`, `KwCapSmall`, `KwCapSweep` their shapes, drawn for the standard post through `KwCapPen` + `KwCapForm`:
  the foot to the post's section, the carving scaled evenly by the base's size, a stem (scroll, tail) made longer and
  its line bent by the lean (`KwCapPen.Bend`) with its curl moved whole, the finial and plain cap stretched, all turned
  half round to face inboard; `KwTierCap` the look (`Look`: a head's tinted look, else the keel tier's) and the hover;
  the Post cap tool, 2026-10-25: `KwCapTool` the click and the post top aimed at, the wheel (style; Shift: length;
  Ctrl: lean, 5° a notch), `KwCapGhost` the cap shown solid in place, `KwCapSpec` the saved text and cost, `KwCapEdit`
  the edit kind (style, length, size, lean, facing), old hammer caps rebuilt as tool caps; the wheel
  through `Tools/KwToolNotches`: a stepping tool turns, so the game counts the notches into its placement rotation,
  taken back off before the ghost is placed), hatches
  (`KwHatch`, `KwHatchCover`, `KwHatchPlace`), ladders (`KwLadder`, `KwLadderClimb` (also the dock ladders', `IntoWater`:
  climbing down leaves the player facing it); `KwLadderTool` (aimed at a dock, `Docks/KwPierLadderTool` first), one click:
  `KwLadderAim` what is aimed at, `KwLadderSpots` the five spots an edge of a hatch's opening and the 0.25 m snap along an
  open edge, `KwLadderEdges` a deck's ends no other deck carries on and a cabin roof's sides, each a `KwLadderEdge` (a
  run of stretches, a side along the hull's line joined whole, its ends named hull side or corner), `KwLadderDrop` its
  length and what stands round an open edge, `KwLadderGaps` a roof railing's gap at its top, built with it in one undo
  step, the ragged step in `KwUndoWork.Swap`; centring on an open edge (2026-10-25): `KwLadderNear` the edge's bounds,
  worked out once an edge, from `KwLadderBelow` (looked under every 0.1 m: a solid in the way by name, no floor) and
  `KwLadderFinds` (doorways and windows with their frames in a wall right under the edge and along it, from
  `KwOpeningSurfaces`; cabins' corner posts; ladders on the edge), `KwLadderBound`, and `KwLadderSpans` (free spans a
  ladder fits with 5 cm each side; a span's middle snaps within 0.4 m, a span of 2.4 m or more its quarter points within
  0.2 m, else the grid; refused in front of a doorway, another ladder or a solid; "In front of a window" allowed). The
  hover says where it snapped, or why not, in the middle of the screen (kept out of the log) when that changes; the click's
  message says it too. Nothing new is saved: placement only; on a launched ship, 2026-10-26, the same click from the
  ship's blueprint, `Sea/KwSeaLadder*`: `KwSeaLadders` the sea kind (owns `KW_gen_ladder`, draws each ladder alone, the
  owner's check), `KwSeaLadderTool` (hover ghost, click, the length window with Remove, the hammer's pick, the edit with a
  roof railing's gap), `KwSeaLadderPlanner` (the aim: a hatch crossed or hit, a cabin, a deck's top, a ladder's box),
  `KwSeaLadderShip` (the ship as plain maths: decks, cabins, hatches, ladders, roof railings, cut planking, what is walked
  on, the hull's sides, fittings as `KwAnchorFixtures` solids by piece), `KwSeaLadderEdges` (deck ends and roof sides as
  `KwLadderEdge`s, `Part` their blueprint index), `KwSeaLadderNear` (the bounds, `KwLadderBelow.Runs`), `KwSeaLadderDrop`
  (`KwSeaLadderFoot`: the way down to a floor or a solid, the open edge's checks), `KwSeaLadderSolids`, `KwSeaLadderLook`
  (each ladder's climb box with its look as its child under `ship/fittings`, `KwLadderClimb.Piece`; made at build by
  `KwShipFittings.Climb`, again by the redraw)), the anchor
  windlass (`KwAnchor`, `KwAnchorShapes` (a flanged drum), `KwAnchorCoil` (the cable wound on it as rope: uneven turns,
  riding turns, one crossing over, about 2,600 triangles), `KwAnchorPlace`: on decks only; its lead overboard,
  2026-10-25: `KwAnchorPlan` (the clear place with the least cost: cable, 0.6 m a deck-lead turn, 0.3 per metre to
  the side of the drum, so straight out from the drum wins), `KwAnchorShip` (the ship round the windlass in its frame from blueprint
  pieces: `KwAnchorHull` planking girth in and out, `KwAnchorRail`, `KwAnchorDeck` + `KwAnchorCabin`, `KwAnchorRoofRail`
  (a roof railing's cap, top rail and posts), `KwAnchorFixtures` and `KwAnchorSolids`; `Roof`, the cabin whose roof the
  windlass stands on, solid only up to its roof's top, where any other cabin is solid a metre over it), `KwAnchorSpots`
  + `KwAnchorSpot` (chocks along the sheer, railing caps and transoms, snug
  beside each post; hawse pipes), `KwAnchorRoofSpots` (2026-11-03, the user's report: a windlass on a cabin's roof, a
  ready-made ship's forecastle, found "a cabin" in the way and its anchor went to the bow: chocks along that roof's edge
  where it is the ship's side, on the roof railing's cap reaching out over the raised side's top, or on that top where
  no rail stands; the main deck's rule), `KwAnchorRoute` (the cable on deck off the drum within 45 degrees of square to it,
  else a deck lead), `KwAnchorHang` (the weighed anchor plumb, leaning on the hull or on an arm; the cable let go clear
  of the hull down to the keel), `KwAnchorAbeam` (2026-11-03: with no clear place, the lead straight out abeam from the
  drum to the side nearest the windlass, through whatever is in the way: a chock on its roof's edge, a hawse pipe for one
  in a cabin, else a chock on the sheer, the anchor hung there and let go there like any lead; it keeps why, for the
  dock's hover; before, the anchor stayed stowed and was let go over the stem head), `KwAnchorLead` (the result, `Clear`
  or not; stowed only with no hull round it, when `KwShipAnchor` lets go abeam of the windlass at the sheer),
  `KwAnchorLeadShapes` + `KwAnchorLook` (drawn), `KwAnchorDock`
  (on the dock, its hover)), the name board (`KwNameBoard`, its mesh and
  frame; `KwNameText`, the game sign's TextMeshPro copied onto both faces; `KwNameBoardPiece`, E on the dock), shields
  on the railing (`KwShieldSlots`, a hook every 1.2 m a side; `KwShieldRecord`, the hung items as ZDO text;
  `KwShieldShow`, the item's model as the wall item stand shows it; `KwShieldRack` + `KwShieldHook`, the hooks;
  `KwRailShields`, a dock railing's, the item stand's ownership way); the captain's wheel (`KwWheel`: the piece, its
  turning "wheel" child, where the helmsman stands, its turn at full helm the steering gear's ratio times the rudder's;
  `KwWheelShapes`: the stand with its closed pedestal, where the gear's short shaft comes up out of sight, and the
  wheel; `KwWheelHelm`: its helm on the dock, the prototype's, E, A and D, the hover; on a deck or a cabin roof's top
  (`KwCabinRoofs.OnRoof`) only, by `KwAnchorPlace`).
- `Rudders/`: `KwRudder` (the seven, built to their post), `KwRudderTiers` (the seven in order; `Offered`, the two in
  the hammer, and `Held`, a registered rudder kept out of it), `KwRudderTier*` (each design), `KwRudderFit`/`KwRudderDrop`/
  `KwRudderSpan` (sizing: the blade from just over the keel bottom up to the ship's design waterline, 96% of its area
  under it, the stock alone above; `KwRudderWater` that waterline over the rudder point, from the blueprint on a launched
  ship, measured on the dock by the rudder's owner and kept in `kw_rudder_water`), `KwRudderLay` + `KwRudderLayFind` + `KwRudderLayTests` + `KwRudderSweep` (how it links to
  the deck), `KwRudderLink` + `KwRudderLinkShapes` + `KwRudderLinkage` (the deck tiller and links, and where the
  helmsman's hand holds them: `HandAt`, `BarAt`, `Turn`), `KwRudderKit`, `KwRudderShapes`, `KwRudderWindows`,
  `KwRudderPlace` (onto a post), `KwRudderBlade` (a rudder in the world; on the dock it follows the wheel it is linked
  to; its owner measures again when the pieces round it change). The steering gear to a captain's wheel (2026-10-25,
  a shaft and gears in place of the first tiller-and-ropes gear): `KwGearTrain` (sizes and how every part turns: a
  toothed quadrant on the stock facing aft over its head, outside the hull, a pinion rolling on its face 0.4 m aft
  and to port of the stock, so the line shaft passes the stock and goes forward through a bore in the post, 0.24 m
  under the deck; bevel pairs one to one; pinion to quadrant 8 to 1, so the wheel turns 280° at full helm; every shaft
  turns 8 times the rudder's angle about its way from the wheel), `KwRudderGear` (its saved text "shaft|wheel|corners|
  hangers", "|brackets" after it when it climbs to a roof, or why not, `KwGearWhy`; old "gear|" rope texts read as
  none; its cost by its whole length, climbs too), `KwGearShip` (the ship's pieces
  in the rudder's kit frame, plain maths only: `KwGearPose`, `KwGearDeck` the decks' tops and hatch openings,
  `KwGearHull` the hull's inside, masts and ladders as columns, keels, posts and cabins as solids, `KwGearSolids`; the
  wheels), `KwRudderGearFind` (the wheel, its deck, the stern's deck over the bore, the `KwRudderHelm.Gear` lay; the
  blade's top cut under the quadrant, refused under 60% of it), `KwRudderGearRoute` + `KwGearLine` (one straight run
  when the wheel is within 5° of the bore's line, the checks; the hangers), `KwGearGrid` + `KwGearSearch` (else the
  fewest bends: Dijkstra over places along and lanes across, a bend's cost, boxes where they fit), `KwRudderGearDock`
  (the dock's pieces read for it, their signature), `KwGearParts` (the shafts as turning parts, the hangers and bush
  as fixed ones), `KwGearShapes` (the quadrant, the pinion, bevel wheels, couplings; tooth places as functions for
  offline checks), `KwGearFittings` (the shaft, hangers, the post's bearings, the bush under the wheel's deck),
  `KwRudderGearLook` (drawn on the rudder, the shafts turned each frame the angle changes; the wheel's hover words).
  The quadrant is drawn on the blade by `KwRudderLinkShapes.Yoked`, the post's bearings by `KwRudderLinkShapes.Deck`.
  A wheel on a cabin's roof (the user's request, 2026-10-25): `KwGearClimb` (under the deck the lowest cabin stands on
  to a climb up its back wall, under its roof to the wheel, a cabin on a cabin climbed in turn, one straight climb
  where their backs meet; the best climbs tried first, refused only when none fits: `KwGearWhy.Climb`, `.Ceiling`,
  `.Route`), `KwGearRooms` (the cabins under the wheel, lowest first; what a climbing shaft must pass: rooms, openings'
  rooms, masts, ladders, windlasses; the first climb's foot box inside the hull), `KwGearRoom` (a cabin as a room in the
  rudder's frame: inside its walls, raised sides and hull less its posts, its roof over a place, its after end),
  `KwGearKeepOut` (a doorway's or window's room: across it and its frame, in as far as a door swings), `KwGearRisers` +
  `KwGearRiser` (the climbs best first: the back wall hugged in every clear lane, the shaft's own lane first, straight on
  up from the cabin below, else a side wall near the back; the brackets, each squared onto the nearest face, a pointed
  stern's slanting planking too), `KwGearCeiling` (`IKwGearWay` under a roof: an L forward first, else `KwGearGrid`,
  which takes any `IKwGearWay`, `KwGearWay`), `KwGearBracket` (a bracket in the gear's text, "x,y,z,dx,dy", its fifth
  part, only when it climbs).
- `Sails/`: `KwSailTool` + `KwSailForm` + `KwSailDraft` (the sail tool and window), `KwSailMast`/`KwSailSpec`/
  `KwSailFit`/`KwSailLayout` (a mast's sails), `KwSailShapes`/`KwSailCanvas`/`KwSailDrape`/`KwSailDress` (meshes),
  `KwSailRigging` (ropes drawn) + `KwRigRopes` (which ropes, where; `KwRigPlan` keeps each rope's tie by name, its feet
  at least 0.25 m apart), where they tie on (2026-10-25, the user's "ropes go straight through the deck floor"):
  `KwRigShip` (the ship round a rigged piece, in its kit, from blueprint pieces: the anchor's `KwAnchorShip` hull, rails
  and decks, `KwRigCabin`/`KwRigRoofRail`/`KwRigSails` solids, the cabin it stands on), `KwRigEdges` + `KwRigEdge` (tie
  places every 0.1 m along the sheer and each roof's outline, railed or not, none under a cabin or a higher planking
  part), `KwRigTies` (the rules: its side's sheer at the aim's place on a deck; its roof's edge on a roof, the hull past
  it when the roof's edge is out less than a quarter of the rope's height; where the sheer at the aim's place (within
  `Here`, 0.5 m) is under a cabin or not clear, for any mast, that cabin's top there, its roof's edge or roof railing
  (2026-11-03, the user's "ropes ... on the side/rail of the top of a cabin too"), before any wider search; the nearest
  clear and free place when blocked; a rope down the middle to the deck under it) + `KwRigClear` (sampled every 0.1 m with its sag against the
  solids), `KwRigTie` (the fitting's place), `KwTieShapes` + `KwTieLook` (deadeyes on a chainplate, cleats, eyebolts;
  drawn only, no colliders), `KwRigSource` + `KwRigState` (the pieces: a launched ship's `KwShipBody.Blueprint`, the
  dock's; on the dock re-tied when a piece round the mast comes or goes), `KwRigGhost` (ropes and fittings as meshes in
  a saved ship's ghost and the sail tool's preview), `KwSailAnchor.On` (any other rope, the jibs' sheets, by the same
  rules), `KwSailCloth` (the three cloths and the items they cost; `Offered`, raw hide, the one new work may pick, and
  `Default`, the cloth a new sail or jib starts in), `KwSailHide` (the raw hide cloth: the game's hide
  from the raft's sail, `sail_hide` and its normal map, copied at runtime and never shipped: its middle inside the
  outline and lacing holes, opaque, drawn out to 256 texels; tinted linen on a dedicated server or without the raft),
  `KwSailWear` + `KwWearTears` + `KwWearSewn` (raw hide worn, painted per sail shape and proportions by `KwSailLooks`
  over any pattern: holes with frayed rims, patches and a sewn tear, stains, the free edges torn (a square sail's sides
  and foot, any other sail's leech), laced edges and corners whole; fixed seed; a worn sail has no bolt rope,
  `KwSailRigging.Bolt`), `KwSailRig` (a mast in the world, hoist),
  `KwSailMotion` + `KwSailWind` + `KwSailNow` + `KwSailPoints` + `KwSailWeld` (the cloth in the wind), `KwSailClear` (a
  square sail's cloth and bolt rope kept off its mast after the motion, each frame), `KwSailSwing`
  (the cloth swinging after a launched ship). Sails by kind (2026-10-26): `KwSailPolar` (`KwSailKind`: square, gaff,
  triangle, jib; each kind's push ahead and to leeward by the apparent wind's angle off the bow, a table per kind: square
  0.70 dead astern, the game's own push there, nothing closer than 70°; gaff from 35°, triangle and jib from 30°, best
  on a reach, the jib weakest running), `KwApparentWind` (the game's wind, taken as 22 m/s in its strongest and slower by
  the square root of its push in a lighter one, less the ship's speed; the push's strength the game's, up to 1.25 times
  more when the apparent wind blows harder, never less), `KwSailMix` (a blueprint's sails by kind: areas, power at full
  and at half sail as `KwShipSail.Share` sets them, the drive as each kind's by its share), `KwSailSpeeds` (steady speed
  by the true wind's angle where push meets drag, the best and the closest a third of it reaches; the figures' and the
  offline checks'), `KwSailTrim` (the side to leeward with 6° of give across the bow and stern, a boom's angle, a jib
  foot's angle and its turn about its stay), `KwBoomSwing` (a launched ship's sail along the ship, its gaff, its boom with
  its lacing (left out of the ship's look and the lashings, `KwSailShapes.LooseBooms`, `Apart`), its halyards and lift
  turned about the mast, its boom sheet redrawn to its foot), `KwJibSwing` + `KwJibHung` (a launched ship's jibs turned
  about their stays, the leeward sheet taut, the windward slack), `KwSailWords` (the figures' Sails and Winds lines,
  the helm card's wind line). The window's second page, what a mast carries besides its sails, saved
  after them in its text: `KwMastTops` (crow's nest, fighting top, pennant; their parts "nest,h", "top,square,h",
  "pennant,colour"), `KwSailTopsForm` (the page, "Tops and rigging"), `KwMastTopFit` (heights clear of the sails, the window's note),
  `KwMastTopShapes` (their meshes and the climbing pegs, in the mast's mesh), `KwMastTopColliders` (a launched ship's
  boxes for them), `KwMastClimb` (E / Shift + E up and down the pegs), `KwPennant` + `KwPennantLook` (the streaming
  pennant, from the game's wind and the network clock alone; its hoist on the staff's face, its first tenth (at least
  the hoist's width) straight out square to the staff, the droop and waves building up past it; white vertex colours
  and tangents as the sails' cloth has, or the cloth shader draws it near black; offered none or the sails' cloth, a
  dyed one only on a mast saved with it), `KwPennantHoist` (its size, its head 1.2 cm under the staff's truck, its edge
  3 mm off the staff's face, `KwMastTopShapes.StaffRadius`; the rope lashings, a child of the pennant: two turns of
  1.2 cm line flush with its head and foot, and at its middle on a hoist 30 cm wide or more), `KwClothField` (the windows' cloth choice: the offered cloths, and a sail's own after them).
  Bowsprit and
  jibs: `KwBowspritTool` + `KwBowspritForm` (click a stem post's top; length, rise, jibs, cloth), `KwBowsprit`
  ("bowsprit|length|rise|jibs|cloth", the spar), `KwJibStay` (the stay's upper end, found from the ship's pieces when
  the jibs are built: the loaded masts on the dock, the blueprint's on a ship), `KwJibPlan` (the jibs' cuts, sized by
  the bowsprit's length and held clear of the foremast's sails, and area, their drive in `KwBpBow.Pull`), `KwJibShear` (a triangle sail's square-cornered cloth set into a jib's shape on three
  nested transforms), `KwJibUv` (the jib's own triangle in its cloth's texture, at one scale both ways, its foot on
  the texture's foot, as much cloth a metre as its foremast's lowest sail where it fits: the shear undone, nothing
  stretched), `KwJibDress` (jibs in the world), `KwJibRig` (on the dock: set with the foremast's hoist),
  `KwShipJibs` (on a launched ship: by its speed). Sail patterns (a sail's ",pattern" and a bowsprit's "|pattern":
  "vstripes:red:3", "border:black", "emblem:white:piece_banner02", "emblem:red:img/raven.png"; none for plain, so old
  texts read plain): `KwSailPattern` + `KwSailDye` (the six patterns, the seven colours), `KwPatternField` (the windows'
  rows: pattern, colour, stripes, emblem; the note about pictures), `KwSailEmblems` (the game's eleven banners drawn
  whole from their textures, and PNG pictures in `BepInEx/config/Broadside.Sails/`), `KwSailFrame` (where the cloth
  lies in its texture and its proportions: a jib's triangle placed in it, stripes spread over the cloth's reach), `KwSailPaint` (the pattern dyed into the
  cloth's texture at the cloth's own lightness), `KwSailPixels` (PNG decoding, textures read back from the graphics
  card), `KwSailLooks` (the patterned materials, made once per cloth, pattern and proportions and shared; the plain cloth
  on a dedicated server), `KwSailPreview` (the cloths in the tools' see-through previews), `KwSailGhost` (the sails and
  jibs in a saved ship's hammer ghost). `KwSailCanvas` keeps a reefed sail's texture on its cloth (a gaff's head on its
  gaff, a patterned triangle's after edge on its diagonal), so a pattern lies right set, reefed or furled.
  On a launched ship (2026-10-26, the user's "the sails, the post cap and that big long pole that goes out the front of
  the ship"), `Sea/KwSeaRig*`: `KwSeaRig` the sea kind (owns `KW_gen_sail`, `KW_gen_bowsprit`, every `KwCaps.Is` cap;
  serves the sail, bowsprit and Post cap tools; a fallen piece removed gives nothing of its own back, `Cost`),
  `KwSeaRigTools` (each tool's click: its own part aimed at first, by its rig hit box, else a deck's or roof's top for a
  mast, a post's top for a bowsprit or cap; any other rig piece opens its own window; the cap tool's ghost on a free post),
  `KwSeaRigWindows` + `KwSeaRigSession` (the dock's sail and bowsprit windows through `KwSailTool.Elsewhere`,
  `KwBowspritTool.Elsewhere`, `KwBowspritForm.StayElsewhere` (the stay to the ship's own foremast) and the forms' `Extra`
  row (Remove); the old piece hidden, `KwSeaHide.Until` on OK), `KwSeaRigCapWindow` (`KwCapEdit`'s rows, the post measured
  from the blueprint; an old hammer cap built again as `KW_gen_cap`), `KwSeaRigGhost` (spars through `KwSeaGhost`, cloths,
  ropes and jibs through `KwSailPreview.ShowOn` under `ship/visual`), `KwSeaRigSites` (`KwSeaPost`: each keel's post top
  from its spec as the snap point is placed; the post a ray passes within 0.6 m of; the cap or bowsprit on a post),
  `KwSeaRigPick` (the hammer's remove: the rig hit box met, else the nearest spar's surface, a fallen one's stump, for the
  0.2/0.75 m rule), `KwSeaRigCheck` (the owner: texts written again by the dock's edit kinds, one cap and one bowsprit a
  post, a change in place, a fallen piece only removed; the refund), `KwSeaRigRedraw` + `KwSeaRigLayers` (every peer: a
  changed index's platform boxes (`KwMastTopColliders`, each box marked `KwMastTopOf`) and fitting
  (`KwShipFittings.Sail`, `KwShipJibs`) made again, every bowsprit's jibs when a mast changed, then
  `KwRigDamage.Refit`: the rig read again, those indices' hit sets and looks remade (`KwRigDamageHits.Refit`,
  `KwRigDamageLooks.Refit`), the others kept with their piece as read now, the ZDO's marks read at once; `Dress`: ship
  materials, no shadow), `KwSeaRigRetie` (every other mast's ropes tied on again from the blueprint as it is now, a mast a
  step in `KwSeaShip.Later`, after a mast or a railing changed), `KwSeaRigWords`.
- `Forms/`: `KwForm` and its parts (`KwField`, `KwFormRow`, `KwFormBoxes`, `KwFormButtons`, `KwFormValues`,
  `KwFormView`, `KwFormCopies`, `KwFormTyping`): the small sizes window in the game's look.
- `Blueprints/`: `KwBlueprintStation` (the table piece; its generated table only without the bundle), `KwTableModel`
  (the table's workshop model from the `kw_bptable` bundle: its `model` and `col_box_*` boxes under the piece on every
  peer, dressed on screens in `piece_workbench`'s `high` body material with the bundle's maps and metal mask, gloss
  0.62; a `KwDef.Model` that `KwPrefabs.Make` uses before the generated mesh), `KwBpStation` (hover, Use), `KwBpStationRule` (stands only by
  a dock), `KwBpStationText`, `KwBpShelf` (the BlueprintShelf window), `KwBpStationActions` (its buttons),
  `KwBlueprint` + `KwBpFile` + `KwBpJson` + `KwBpData` (a design and its JSON), `KwBpLibrary` (the player's files),
  `KwBpDock` (which dock the table serves), `KwBpStrays` + `KwBpHull` (which pieces belong to the ship; the hull's
  measures for a launched ship), `KwBpBow` (the bow from the rudder or the sails' pull), `KwBpJobs` + `KwBpRunner`
  (building and removing over frames), `KwBpShipRemoval` (Alt + remove takes the whole ship), `KwBpCamera` (the table's
  Build ship camera, on the BuildCamera library). The figures panel beside the window: `KwBpFiguresPanel` (opened from
  `KwBpStation.Use`; `KwBpBuildBack`, the shaped build), `KwBpFiguresBuild` (its objects), `KwBpFiguresView` (its
  refresh: the dock's pieces' signature twice a second), `KwBpFiguresText` (its lines), `KwBpFiguresTyping` (its boxes
  take the keys); the figures, from the launched ship's own code: `KwBpFigures` (hull, slices, waterline, weight,
  `KwShipStats`, cost), `KwBpHandling` (top speed, the closest to the wind, rowing and the turning circle from `KwShipDrive`'s step, the sails by kind, `KwSailSpeeds`),
  `KwBpStability` (GM = KB + BM - KG, the word from the roll period). Building back longer, wider or scaled:
  `KwBpReshape` (`KwBpShape`, the order), `KwBpStretch` + `KwBpStretchZone` (amidships: the longest stretch only
  straight parts cover, spread, ribs added or thinned), `KwBpResize` + `KwBpPosts` (wider; scaled, caps and rudders
  onto their posts), `KwBpPartText` + `KwBpSpanText` + `KwBpHouseText` (the saved texts made again, cabins
  included, refused past each tool's limits).
  The saved ships in the hammer: `KwBpEntries` (the client-side
  `KW_bp_` prefabs), `KwBpHammer` (putting them in), `KwBpCost` + `KwRigCost` (what one costs; the ladders', masts'
  and sails' part), `KwBpGhost` + `KwBpMeshSet` (the
  ghost's look, the whole ship combined, its icon rendered by `KwIcons.RenderAll`), `KwBpWater` (the ghost on the
  water, too shallow refused), `KwBpPlace` (the click: the ship launched, the cost taken). Load (2026-10-27, the user's
  hammer lag: all fourteen saved ships' looks and icons made on the first hammer of every launch, about 1.4 s of 50 to
  400 ms frames): the entries are read one a frame from the local player's spawn (`KwBpWarm`); a look is made only
  when the hammer holds that ship or it has no icon yet (`KwBpGhost.Want`); icons, the pieces' and items' too, are kept
  by `KwIconCache` (a saved ship's by a hash of its file's text, so a player's own ship renders again only when it is
  saved again at the table, whatever the mod's version) and rendered only when new.
  Generated part meshes (a part's strakes, frames, cabin) are kept for the session by `KwPartMeshes` (keyed by tool,
  text, tier, covers shut and the part's seat in its own frame; each use a copy), so a previewed design builds, loads
  and repeats without generating them again.
  The ready-made ships (`assets/ships`, from the broadside-ships skill's designs) are written into each player's
  `Broadside.Ships/Ready-made` (`KwReadyShips`): never over a file the player made or changed, nor back after a delete;
  an untouched copy is written over when the mod's own changes (its hash in `.installed`; copies of 0.1.0 to 0.3.4 by
  `Superseded`, the old texts' hashes). A launched ship keeps the blueprint it was built from.
  The mod carries the icons that are the same for every player (`assets/icons`, gzipped: the 11 ready-made ships, the
  rendered pieces and items), so no player renders them. **Before a release** that changes how ships, the ready-made
  ships or a rendered piece or item look: delete `assets/icons/*.icon` (carried icons are found first, so they are
  never rendered while carried), build, launch LocalTesting, take up the hammer once, run
  `python Broadside/tools/bake_icons.py` and build again (it refuses while an icon is missing from the cache).
- `Ships/`: a launched ship. `KwShipPrefab` (the karve copy), `KwShipLaunch` (spawning it), `KwShipData` (its blueprint
  in its ZDO), `KwShipBody` (building it on every peer; where there is a screen its steps run over a few frames, about
  4 ms a frame, its colliders and tuning always on the first, `Built` once all have run: `KwShipFittings.Steps` a piece's
  fitting a step, `KwSeaShip.Steps` and `KwSeaKind.Building`, `KwSeaOpeningLooks.Building` a part's look a step; its body's
  centre of mass and inertia off automatic before a box is added, and the colliders made switched off and switched on
  once, 2026-10-27: a Little Gull from 906 ms in one frame to a few frames; what its damage draws and opens once built,
  its holes, rig marks and boxes, goes on in pieces within `KwFrameShare`, its long cuts off the main thread through
  `KwOffMain`, 2026-10-31: 100 players joining a HighSeat host made it load their areas' ships, whose first hole cuts,
  rig looks and sail poses took 15 to 66 ms in one frame), `KwShipParts` (a blueprint piece's sizes, prefab copies, the
  rudder's post), `KwShipTuning` + `KwShipHydro` + `KwHullSlices` + `KwSectionBlend` + `KwSectionMath` (how it floats:
  the hull in slices, each shaped as the hull is at its middle, Archimedes; over a zone not loaded, at the edge of the
  area round a player, the calm sea's height, so a long hull's end there keeps its lift), `KwShipWeight` (its weight, the water
  displaced to the design waterline, and the weight's centre straight over that water's middle, 35% up to the
  waterline, so it floats level; the one reckoning for the ship, the dock waterline and the table's figures), `KwShipDrive` (its physics step; its sails' push from `KwShipWind`), `KwShipStats` (speed, sail push, steering, health, its sails by kind; speed retuned 2026-11-03, the user: "we need to be more generous with the formula for ship speed": a full rig, half the karve's sail power for its length × depth, pushes 1.25 times the karve's sail, size and depth slow a hull only gently, so a big, well-rigged ship sails about as fast as a karve and a small light one 10 to 15% faster; the formula in its summary), `KwShipTrim` (since 2026-11-04 the build's figures, the load's drag, the rudders' damage, the health and the sail offset are kept there as shares of the karve's and multiplied onto the game's Ship fields where the step uses them, never written into the fields: ShipConfig's `KW_ship` values and other mods' raises of the fields for a step, such as Path of Valheiman's talents, carry over; `KwShipDrive`'s prefix runs last for that; since 2026-11-09 the full health is the build's times the health set on the ship itself (ShipConfig's with the world's level, GrindstoneSkills' shipwright bonus, a live edit taken in turn) against the karve's, no stored health is clamped on load, and `KW_ship`'s own Ashlands-ready (ShipConfig) keeps any hull ready, `KwShipPerks`), `KwShipAboard` (2026-11-09: the game's onboard lists tidied once a second and before a break-up or save check, of players dead, gone or outside the onboard box; `KwShipRiderTriggers` gives the triggers on pieces built aboard bodies of their own so a hammock's 20 m player base no longer counts players aboard), `KwShipWreck` (a wrecked ship's cost in floating crates), `KwShipSync` (2026-11-11, the multiplayer frame drops near a ship: the game moves an object another player owns by writing its transform, which makes Unity work out every collider of the body again against all the others, 5 to 91 ms a frame on a launched ship's thousands of boxes for every player but its owner; a launched ship is eased to its owner's place through its body instead, `Rigidbody.MovePosition` and `MoveRotation`, before the game's own step, which finds the frame done, and its hand-over to this game is taken the same way; never move a launched ship by its transform; `PROBLEMS.md`, "Frame drops near a ship in multiplayer only"), `KwShipTarget` (2026-11-11: a launched ship as a creature's static target answered cheaply: the game's `StaticTarget.FindClosestPoint` and `BaseAI.CanSeeTarget(StaticTarget)` loop over every collider of the target, thousands on our ships, twenty times a second for each creature that has turned on the ship, a percent or two of a frame each; prefixes answer for a launched ship from the boxes round the creature and from its body, the ship's middle set once from the hull box; `PROBLEMS.md`, "Creatures attacking a ship"), `KwShipWind` (the ship's sails by kind and apparent wind on every peer; the owner's sail push by kind, eased as the game's), `KwShipLook`
  (combined look), `KwShipColliders` (decks, hold floors, keels as boxes; the planking's sides and keel strip from
  `KwHullSkin`, boxes lying on the drawn strakes' face, named "hull": `KwSkinSheet` + `KwSkinQuad` (the face as the strakes
  are drawn, carried past rib ends and under raised sides), `KwSkinFit` + `KwSkinBox` + `KwSkinQuad2` (a box over a stretch,
  laid along the strakes, upright or along the sheer), `KwSkinPatch` (a stretch cut in two where no box fits), `KwSkinRuns`
  (one box over a straight run of gaps), `KwSkinOpenings` (cut round the openings' bores), `KwSkinCache` (once a shape);
  the ends `KwShipTransomWall`: transoms, keel ends, cabins' raised ends), `KwShipShadow`, `KwShipMaterials` (no
  strobing), `KwShipWaterMask` + `KwMaskShape` + `KwMaskSections` (the game's water mask as a thin slab round the sea's
  real surface in the hull, drawn in past the planking, over the hold's water, none where the sea has taken over; it
  must never show from outside: wherever it shows the sea is not drawn) + `KwShipSeaInside` (on every screen, every
  0.1 s: the sea's line across each section, and per compartment whether the sea is its water, `KwFloodHandover`),
  `KwShipCamera` + `KwShipCameraSwap` + `KwShipCameraCover` (in the open the camera passes through the ship and is lifted out of holds and cabins; under a deck or roof the hull blocks it), `KwShipSteady` (the camera's height lags the heave), `KwShipFittings` (rudder, hatches,
  sails, ladders), `KwShipHatch` + `KwShipDeckHoles` + `KwHoverForward` (hatches on a ship), `KwShipLadderLanding` (after the game's ladder climb on a ship, the player moved to the nearest spot their capsule fits, the fall reset), `KwShipLadder` (climbing
  aboard: the karve's ladder placed, dressed and its climb's place set, from `KwShipLadderFind`: a stretch of the hull's
  side with no cabin at the hull, near the widest section, port before starboard, clear of openings, shield hooks and
  posts, the anchor's lead, a rudder and fittings, with a deck inside the rail; else a doorway in a side; else the lowest
  cabin roof's edge over a raised side; the ship as it sees it `KwShipLadderShip` (the rope tie places of `KwRigShip`,
  decks and hold floors, fittings, `KwShipLadderHoles` openings, the anchor's lead), `KwShipLadderRoom` (what is in the
  ladder's way, where a person stands), `KwShipLadderSides` (the hull's outside), the result `KwShipLadderPlan`),
  `KwShipSail` (sails set by speed, mast by mast; dressed at the speed's share when built, `Stages`, so its first look
  poses nothing), `KwShipHelm` + `KwShipTiller` (where the helm is),
  `KwShipWheel` (a captain's wheel turned by the ship's helm; the helm at it when its gear reaches the rudder,
  `TakesHelm`) + `KwShipGear` (the rudder built with its steering gear, saved or laid out from the blueprint).
  `KwShipDress` (from `KwShipFittings.Fit`): `KwShipShields` (every railing's shield hooks, the owner's confirmation),
  `KwShipNameBoard` + `KwShipName` (the boards' name in the ship's ZDO; `KwShipNameHover`, the helm's hover starts with it).
  Breaking up (2026-10-26): `KwShipBreak` (the remove refused with anyone aboard; `KwShipBreakOwner`, the owner's
  `RPC_Remove`: asked again, then the crates and the look), `KwShipBreakRules` (the game's checks in its order, `Aboard`:
  the onboard trigger or `Over` the hull's plan up to 25 m over the sheer), `KwShipBreakSpill` (the cost from the packed
  blueprint, `KwBpCost.Of`, and the hung shields into `CargoCrate`s at the water's surface, or the keel's height on land),
  `KwShipBreakPlan` (plain numbers: stacks, crates, places in rows along the hull 1.4 m apart, centred across),
  `KwShipBreakLook` (wood_floor's destroyed effects along the deck, sounds at the ends and middle; `Kept`, the prefab's
  destroyed effect without the karve's broken hull), `KwShipBreakHover` (the hammer-mode hover line or why not).
  Pieces built on a launched ship (riders, 2026-10-26; Multiplayer above): `KwShipRiders` (on the ship: its id, its
  riders as children, `Take`/`Drop` keeping the body's mass with `KwBodyMass`, `LetGo`, `Shown`: a hit carried to the
  drawn pose), `KwShipRider` (on the piece: its record, aboard, parked, the owner's upkeep, `Release`, a pose written
  again taken), `KwShipRiderMove` (that pose eased to on every peer but its owner's), `KwShipRiderRules`
  (which pieces ride: the ship cannons, storage crates, ammunition piles and the hammock; which are refused aboard; when a parked one is let go; plain data), `KwShipRiderPose` (the pose maths, plain arithmetic),
  `KwShipRiderPlace` (`KwShipRiderAim` the placement ray, `KwShipRiderGhost` the rules on the ghost, `KwShipRiderPlaced`
  the piece placed, `KwShipRiderRefused` why a piece was refused aboard), `KwShipRiderScene` (`KwShipRiderWake`, and the riders let go before the game destroys the ship's
  object), `KwShipRiderFind` (a ship's ZDO by its id near a point), `KwShipRiderBreak` (broken up into the crates,
  wrecked with drops where they were), `KwShipRiderHover` (the hover on a rider).
  `KwShipHouses` (cabins' boxes, from `KwShipColliders.Add`: the roof's slabs named "cabin_roof", the raised sides on
  their strakes' face (`KwHullSkin.Raised`), the raised ends and each wall's boxes cut from its outline named "deck"; `KwShipEyes` puts the view at the eyes under a roof within 1.2 m
  of them). Sailing, all added by `KwShipSailing`: `KwShipAnchor` + `KwMooring` (the anchor's state and the ride to it) and
  `KwShipWindlass` (E at a windlass; the anchor and cable drawn through the lead's fairlead), `KwShipCargo` + `KwShipLoad` (the load aboard, the
  most a hull floats, the drag), `KwShipKeys` + `KwShipFinder` + `KwShipPins` (whose ship, the server's lookup, the map
  pins), `KwShipPerks` (by the hull's tier: the Ashlands sea's burning and the fire modifier, set from
  `KwShipStats.Apply`) and `KwShipCard` (the helm's hover: tier, health, fire, Ashlands, cargo, anchor; holes and the
  hold's flooding when there are any).
  Damage and flooding, all added by `KwShipDamage`: `KwHullHole` + `KwHullHoleText` (a hole; the holes and the parts'
  wear as ZDO text), `KwHullPartMap` + `KwHullPartCabins` (which planking, transom, deck or cabin face a hit strikes,
  from the seated spans and cabin texts: the nearest face that faces the shot best, the hole put on the outside line and
  square out of the face there on planking and raised sides, as an opening's tunnel is), `KwHullDamage` (the
  rule: wear to a threshold, then a hole, widened by more hits; at most 32 holes), `KwHullHoles` (a ship's holes on every peer, made on the
  owner, mended by RPC), `KwHullDamagePatch` (the game's `WearNTear.ApplyDamage` and `Repair` joined to them;
  `KwHullBurst`, a burst's hit given its own place and the shot's way),
  `KwShipFlood` (the water in the hold on the ship: let in by the holes, its weight in the buoyancy step, sinking, the
  ZDO), `KwFloodHolds` (the compartments' water: each its own flat surface, level across and a fifth of the pitch
  along, the sea into the holed one, passed slowly through the bulkheads), `KwBulkheads` + `KwFloodWall` (where the
  bulkheads go: the planking parts' ends, 1.2 to 4 m apart; seeping through under the waterline top, pouring over
  it), `KwFloodLevel` (a run of slices' level surface for a volume), `KwShipBail` (B in the flooded hold, the
  compartment stood in), `KwFloodSurface` + `KwFloodFaces` + `KwFloodWater` (each compartment's water drawn, its top
  in a still copy of the sea's own material, its underside opaque, its end against a bulkhead where the two sides
  differ; not drawn where the sea has taken over, its water within 5 cm of the sea or the ship sinking: the sea is the
  water there).
  Real holes (2026-10-26, the user's words: "Instead of a black spot there, can you literally have a hole? Make it look
  like there's a hole in the ship, and let objects pass through it"): `KwHoleShape` (a hole's frame square to its face and
  its ragged outline, 13 to 16 corners from its seed: rough round, split along the grain, notches with splinters; its
  inner radius), `KwHoleLooks` (on the look's holder: the hull's own looks, kept apart by `KwBpMeshSet.Apart`, packed by
  `KwHoleChunks` into a few meshes a material of at most 32000 vertices along the ship (decks; planking parts and cabins
  are drawn alone by `KwSeaOpeningLooks` and handed in by index, `Own`, so a sea edit replaces one part); a chunk a hole
  comes near is given its new holes and waits its turn: a step at a time within `KwFrameShare.Looks`, 3 ms a frame), `KwHolePart` (a chunk's
  renderer, whole mesh and bounds; `Want`, then `Step`: the mesh read at its first hole, each cut off the main thread through
  `KwOffMain`, at most 2 jobs at once, the cut mesh written on the main thread) + `KwHolePatches` (its holes cut a group at a time, the
  holes whose triangles meet together, each group's patch kept by its holes' keys, joined onto the whole mesh; pure, its
  index made at its first cut), `KwHoleCutLog` (a slow run of cuts told in the log: off and on the main thread, the most in a frame), `KwHoleCut`
  (`Patch`: the triangles within a hole's depths, 8 cm out of the face to 15 cm in, less its outline, `KwHoleClip`: the
  wedges outside the star, three cuts each; `Join`; `KwHoleIndex`, the triangles' bounding spheres; `KwHolePatch`),
  `KwHoleRim` + `KwRimProbe` + `KwHoleSplinter` (the broken board end through the thickness in the part's own wood, in 3.5 cm
  steps where the part's faces are found along the normal; splinters bent in through the hull at the notches),
  `KwHoleMesh` + `KwHoleMeshes` (a mesh as lists, read from and written to Unity's), `KwHoleBoxes` + `KwHoleGaps` (every
  box a hole's wall is, its thin side within 60 degrees of the hole and its middle plane within 0.25 m, stood in for by
  boxes round the hole's passage: three rectangles inside the outline seen on the box, carried along the normal through
  the box no deeper than the hole's cut; each hole's boxes worked out once, a hole a step within `KwFrameShare.Boxes`, 2 ms a
  frame, on a dedicated server too; the body's mass kept).
  The black mark (`KwHoleLook`) is gone.
  Patches and repairs (2026-10-26; Multiplayer above), added by `KwShipDamage`: `KwHullPatches` (on the ship: the patches
  from its ZDO, `Leaking` for the flood, the patch calls, the owner's tidying) + `KwHullPatchText` (the ZDO text; which
  holes are patched, which leak, plain), `KwHullPatchSpot` (the hole the local player aims at as a hover and use: E, or the
  kit from the hotbar; `KwHullPatchHover`, `Player.FindHoverObject` given it when it found nothing of its own) +
  `KwHoleAim` (a ray meeting a hole, plain), `KwHullPatchLooks` (drawn: a patch on or off) + `KwHullPatchBoard` (one
  patch on the hull's outside: the workshop's, or `KwHullPatchMesh`'s lapped boards) + `KwHullPatchFall` (hammered on,
  broken away and falling); the hammer: `KwShipRepair` (the one `WearNTear.Repair` postfix on a launched ship) +
  `KwShipRepairWork` (one click: the aim, the step, the owner's call, the corner message) + `KwShipRepairPlan`
  (`KwRepairStep`; every step in order: patched holes, holes, railings, rig marks, fallen pieces, nearest the aim first
  within each; plain) + `KwShipRepairAsked` (steps just asked); `KwRigRise` (drawn: a piece put back, or a rudder blade
  mended, growing back in about a second). In `Items/`: `KwRepairKit` (the kit's prefab, on every ZNetScene wake),
  `KwRepairKitRecipe`, `KwRepairKitLook` (the bundle `kw_repairkit` when the mod embeds it: the kit's model with a box
  collider, its icon, the patch model; else fine wood's look and the generated patch; dressed in a game material).
  Shots through the ship (2026-10-26, the user's words: "If the cannon is close enough to a ship, can the cannonball
  shoot through the ship: a hole in one side, through the ship, and a hole out the other side? ... Can it also do damage
  to railings? With a small iron cannon, maybe about 20 shots in total should sink a fairly large ship."): `KwShipShot`
  (the shooter's game: `Projectile.OnHit` first of all its patches, a heavy shot on a launched ship sent instead of the
  game's hit, its burst held back) + `KwShipShotData` (the `KW_ShipShot` package), `KwShipHitRouter` (on every ship:
  the takers by kind, `Register`, `Tag`, `Health`; the route on the owner; `Routing` keeps the wear's own hole rule out
  and the takers' hits from being sent as shots again) + `KwShipHitWalk` (each thing to its taker, plain), `KwShipHit` +
  `KwShipHitPart` (a tag on a collider's holder: kind, piece, part; the rig's are DMB's `KwRigDamage*`) + `KwShipHitMeet`,
  `KwShipHitTrace` + `KwShipHitClass` (the ray through the ship as its body stands, classed: a character, a tag, a rider,
  a box by the hull map facing as the struck face does, a planking box's normal taken in the section's plane as the
  map's are, the rudder's blade, a fitting), `KwShipHitEnergy` (heavy, the
  energy from damage, speed and range, what a wall takes), `KwShipHitTakers` + `KwShipWallHit` (walls through or stopped,
  fittings, riders, bodies), `KwShipHitAfter` (the burst where it stopped, or the projectile flying on), `KwHullDamage.Pierce`
  (a hole at once) and `KwHullHoles.Pierce`. Railings: `KwShipRails` (each stretch between two posts a box under
  `colliders/rails`, tagged; broken ones in `kw_rails_broken`, their boxes off; the taker; mending), `KwRailStretches` +
  `KwRailStretch` (where the stretches lie: hull railings seated as their look, roof railings' runs), `KwRailBroken` (a
  railing's look broken: top rail gone with splintered stubs, posts snapped where both sides are gone), `KwShipRailLooks`
  (railings drawn apart, `KwHoleLooks.Takes`, one renderer each, redrawn when broken). Numbers: a small iron ball (108 on a
  structure, 48 m/s) carries 96 at 5 m, 69 at 20 m, 28 at 60 m; Meadows planking takes 35 (5% more a tier, more at a
  slant, at most 3×), a deck 22, a cabin wall 25, a railing 12 and a tenth; a pass-through costs the ship 1.6 shots'
  health, a far wall stopping it 1.4 and its burst inside.
  Rig damage (2026-10-26; Multiplayer above), all added by `KwShipFittings.Add` (`KwRigDamage.Add`): `KwRigDamage` (on the
  ship: its marks from the ZDO, `Edit` on the owner, the RPCs, what changed handed on), `KwRigMark` + `KwRigMarks` (a mark,
  the text), `KwRigParts` + `KwRigPiece` + `KwRigPieceRead` (the rig from the blueprint: masts with their sails, bowsprits
  with their foremast and jib power, post caps, rudders; each sail's lashings, hoops and lacing along its spars),
  `KwRigSpar` (a spar in its piece's kit axes as `KwRound` draws it: radius, ways across, a shot's place, side and offset),
  `KwRigSection` (plain: a ball's band of a section, a notch's chord and scoop, the section lost, `Breaks` at half),
  `KwRigCondition` + `KwSailHurt` + `KwSailHurtRead` (what the marks mean: broken fastenings, broken yard arms, booms and
  gaffs, droop and holes' shares, the drive left), `KwRigDamageTakers` + `KwRigDamageCuts` (the owner's takers and the
  marks they write: notches deepened when they overlap, a fall past half the section, holes counted once, chips, chunks;
  `Bite` a ball's half-width, `Wood` 1190 energy a square metre of section), `KwRigDamageHits` + `KwRigHitSet` +
  `KwRigDamageBoxes` + `KwRigHitFrame` + `KwRigHitFind` (the hit colliders: capsules on spars, boxes on sails, caps and
  blades; sails sized to their hoist, booms' frames turned with the drawn booms, stumps, a fallen mast's platforms off),
  `KwRigDamageDrive` + `KwRigPower` + `KwRigSteering` (the push by the sails still working, whole exactly the mix's; the
  steering by the blade left, `Floor` 0.12), `KwRigDamageMend` + `KwRigMendAsk` (the hammer: its hover on the rig, and what a repair click asks, `KwShipRepair`),
  `KwRigBlade` (a rudder blade's box, area left, where a chunk broke it, ragged board by board). Drawn only:
  `KwRigDamageLooks` (on the visual holder; each look, mast's sails and rudder shown in turn within `KwFrameShare.Looks`, as
  the marks are when its turn comes, the jibs once all are), `KwRigLook` + `KwRigLookPlan` + `KwRigSparDraw` + `KwRigLookKey` (each mast,
  bowsprit and cap drawn on its own, `KwShipFittings.Moves`, cut by its plan: spars that go, broken hoops, spars drawn
  again, a fallen piece's high part), `KwRigDamageSpar` (a notched spar's mesh, splintered ends), `KwRigDamageMesh`
  (triangles kept, craters, joins), `KwMastFall` + `KwRigSound` (the fall, 6 to 9 s, the ropes' whip, the game's sounds made local, scaled in volume and pitch; the heavy gate's creak found in `darkwood_gate`'s door effects) + `KwMastCreak` (the wood creaking and splintering as it leans, most when about halfway over; a ship's timber crash where it lands) + `KwMastFallSplit` (only what is above the break goes),
  `KwRigDamageRudder` + `KwRigBladeCut` (the blade sliced by height and clipped, broken boards' ends); in `Sails/`
  `KwSailDamageCloth` (a mast's sails: holes, droop, rings; a sail a `Step`), `KwSailHoling` (each sail's holed copy of its
  material, cut again only when its own holes change, the pixels cut off the main thread through `KwOffMain`),
  `KwSailDamageHoles` (the texture place, the pixels read, the cut, the holed
  material), `KwSailDamageDroop` + `KwSailDroopAlong` (through `KwSailMotion.Bend`, `IKwClothBend`), `KwSailDamageRings`
  (lashings and lacing without the broken rings, booms and gaffs notched or broken), `KwSailDamagePierce` (a shot through a
  sail). Numbers: a small iron ball's bite 0.1 m each side; dead centre at 5 m it fells a 13 m mast (0.20 m at its foot),
  a 16 to 20 m mast takes two at 20 m; 0.14 m off the axis it does not; a yard arm goes in one; a hole's radius 1.6 bites
  and 4 cm.
- `Helm/`: the helmsman at a tiller or a captain's wheel. `KwHelmsman` (who holds it, his hands and feet; a ship's helm
  or a dock wheel's), `KwTillerGrip` (the peg, one or both hands, where he stands), `KwWheelGrip` (hand over hand on
  the wheel's handles, where he stands behind it), `KwHelmHold` (one frame's pose, and `IKwHelmGrip`, what he holds), `KwHelmPose` (his upper body turned and leaned),
  `KwHelmArms` (his arms by two-bone IK, the LimbIk library), `KwHelmFeet` (walking to the stand), `KwHelmPatches`
  (taking the helm on his feet, walking, facing). `KwHelmKeys` (2026-10-26, the helm key list: while a launched ship is
  steered, H push off and B bail listed at the bottom right in the strip where the game shows its key hints, which it
  hides at a helm; each line a copy of the game's own attack hint, laid out as its row; hidden off the helm and while
  the inventory, map, radial or game menu, chat or a pause is up; installed from `Broadside.Awake`, nothing on a
  dedicated server). Other mods add lines by name only: the list is `Broadside_HelmKeys` under the game's `KeyHints`,
  every child a copy of the game's hint ("Text" beside "key_bkg"/"Key"); a mod copies the first line, renames it and
  sets its words (the ship cannons' U broadside and J shot arcs, `KwHelmRows`).
- `Crane/` (2026-11-02, an Asset Lab bench until then; `CRANE.md` there has identity, controls, multiplayer): the cargo
  crane (`KWC_cargo_crane`, a land piece worked like a helm: turn, a boom sliding 0 to 8.5 m, hoist) and the crates it
  lifts: its own cargo crate (`KWC_cargo_crate`, 6 x 4) and, since the same day (the user's call), every storage crate
  (`Storage/`); no other chest. `KWC_`, not `KW_`: not ship parts. Not built on a launched ship (the rider rule refuses
  them there). `KwCrate` (on every liftable crate: the hook handshake, its box from `col_box_body` and its lift point from
  the model's `lift` or over the box's top; hooked anywhere over its top, 0.25 m round it; set down by its owner on what
  is under it, afloat, or aboard a launched ship), `KwCrateLook` (every peer: hanging under the hook, free at its ZDO's
  place, and the ship hand-off: a rider added or released at once as the crate's rider record says), `KwCrateRest` (where
  it comes to rest; `Board` and `Unboard`, the rider's own record, `KwShipRider.Place` and `Release`), `KwCrateSling` (on a
  screen while it hangs: two rope bands round the body like a parcel's, four legs to an eye over the top, the hook through
  the eye; three line renderers in the game's rope under `kwc_sling`) and `KwCrateSlingFit` (the bands' taut path over the
  model's latch, lid lip and handles, once per prefab). A crate riding a ship neither settles nor is drawn free: its rider
  keeps it. The crane's works and its operator's hands (2026-11-03, the user's words: "gears, poles, ropes, and controls,
  so when you do different things to the crane your character accurately is grabbing and moving controls"; `CRANE.md`,
  "The works and the operator's hands"): `KwCraneRig` (the parts posed from the pose, the drum by `DrumAngle`, winding in
  +X; `Arrange` hangs the works under the turret and each grip under its control; `Posed`, the pose drawn),
  `KwCraneWorks` (the controls `ctl_slew`, `ctl_boom`, `ctl_hook`, the crank `ctl_hoist` and the gears `gear_drum`,
  `gear_crank`, `gear_slew`, `gear_boom` turned from the pose and `kwc_crate`: the gear trains by their ratios, the hoist
  a step-up since 2026-11-03 (the crank's 21-tooth wheel on the drum's 7-tooth pinion: the crank a third of the drum the
  other way, about half a turn a second at the hoist's 1.5 m/s, the pinion whirling with the drum), the levers
  leaning up to 20° with the turn and the slide, the latch's flick; whether it is hoisting or the latch is worked),
  `KwCraneHands` (on a screen within 50 m, after the animator: the operator `kwc_operator` names, his fists on the grips
  by the helmsman's `KwHelmPose`, the LimbIk library: left on the slew lever or the crank while hoisting, right on the
  boom lever or the latch while it flicks; his lean over the console) and `KwCraneHand` (one fist's move over to another
  grip in 0.2 s, in the turret's frame). Nothing new is sent; a dedicated server adds no `KwCraneHands`.
  Breaking (2026-11-03, the user's words: "if a crate is dropped from a crane from higher than 2 meters, then it breaks on
  impact and the contents go all over. Stackable items should show as stacks"; `CRANE.md`, "How it plays"): `KwCrate.Rest`
  now `Rest(fromCrane)`, where it comes to rest worked out while it still hangs (`KwCrateRest.Find`, a `KwCrateTarget`:
  place, turn, afloat, a launched ship or a cart and its place) and put (`KwCrateRest.Put`); `KwCrateBreak` (a fall of
  more than 2 m from a crane's let-go, never onto water: the landing and `kwc_break` written, broken on the owner as its
  drawn crate lands; `Keep` for an owner changed mid-fall), `KwCrateSpill` (each slot dropped whole by
  `ItemDrop.DropItem` within 1.5 m of the landing: in sight of it, clear, on the surface, over water floating; then the
  inventory emptied), `KwCrateHeap` + `KwCrateHeapParts` (woken by `Pieces/KwItemDropWake`; a spilled stack's heap: copies of the
  drop's nearest-detail meshes, one per doubling of the stack up to four, under the drop on every screen, from the drop's
  synced stack; `ItemDrop.Awake` postfix for drops marked `kwc_heap`). `KwCargoCast`'s box casts also stop on the game's
  cart's load space (its storage's box over the bed, the "item" layer; any other hit there passed over).
- `Cart/` (2026-11-03, the user's words: "we also need to allow lowering a crate with the crane onto a cart, and the cart
  accepts the crate as cargo. The players could remove or add items to the crate on the cart. The cart wouldn't have
  storage anymore, just crates. Players need to be able to drop crates off from the cart, or use the crane again to remove
  them"; the user decided to change the game's own `Cart`; `Crane/CRANE.md`, "How it plays" and "Multiplayer"): the game's
  cart carrying crates. `KwCargoCart` (names, keys, the RPC, the numbers; not `KwCart`, the cannons' carriage maths),
  `KwCartShape` (the bed in the cart's frame, measured once from the first cart's own colliders, the game's numbers if
  that fails or is more than 0.25 m off; four cells, the shapes a crate takes, a footprint's fit and turn, a mask's
  middle; plain data but `Measure`), `KwCartBed` (on each game `Cart`, every peer: its id written once by its owner, its
  crates as children with the body's centre of mass kept, `LetGo`, their weight, the cells taken; its storage's inventory
  known, `Refuses`), `KwCartLoad` (`KwCartPlace`, `KwCartFit`: the place a crate takes, nearest where it hung, `Board`
  writing it with the link, `Refusal` for the operator's Block, `Onto` where a crate let go over a cart rests),
  `KwCartRider` (on a crate with a link, every peer: the cart's child at its place, eased there, parked while the cart is
  away, the owner's upkeep of the ZDO place, two crates on one place, `Release`; `Agree` from `KwCrateLook`, `Unload`
  from the hook and the unload), `KwCartFind` (a cart's ZDO by its id near a point, for a parked crate's owner),
  `KwCartUnload` (Shift+E: the spot beside the cart found by the asking game, `KWC_Unload` to the owner, `Apply`; `Off`
  for a crate whose place was taken; `Spot` also for a crate let go over a full cart), `KwCartHover` (a crate on a cart
  hovered through the cart's body and storage box, from `KwShipRiderHover`'s postfix), `KwCartStore` (the cart's own
  storage, closed only while the .cfg's `KeepCartStorage` is off, `KwCartBed.Refuses` reading it at each call: `Container.GetHoverText` postfix, a crate's unload line too; `Forward`, E on the empty storage the cart's own
  use, from `KwCratePatches`' `Container.Interact` prefix), `KwCartScene` (`Vagon.Awake` postfix: the bed; `Vagon.UpdateMass`
  postfix: the crates' contents in the mass; `ZNetScene.Destroy`/`OnZDODestroyed` prefixes and `RemoveObjects` postfix:
  the crates let go first), `KwCartText` (the words). The refusals of the cart's storage ride `KwPileFilter`'s inventory
  prefixes (one patch a method).
- `Storage/` (2026-11-02): the storage crates. `KwCrates` (the two crates as `KwCrateDef`s, plain data: prefab, bundle,
  name, slots, recipe; made once when the network scene first wakes, after the cannons, each a copy of the game's wood
  chest: its Container, items in its ZDO, placement, health, wear and sounds; registered every wake on every peer),
  `KwCrateModel` (the bundle's prefab under the stripped copy as `crate`, on the piece's layer, its box the collider,
  the wear states pointed at it, `m_wet` and `m_fragmentRoots` null; dressed on a screen in the wood chest's body
  material `woodchest` with the bundle's maps; the bundle's icon; without the bundle the wood chest's look and one
  warning), `KwCrateLid` (the lid eased open over 0.4 s while the crate is open: the Container on its owner, the ZDO's
  in-use value elsewhere; sends nothing, off on a server and a ghost), `KwCrateHammer` (into the hammer after the
  cannons with their recipes). The slatted crates (2026-11-02, the user's words: "have a texture like the cows, where
  every crate has a different pattern ... dark spots, wood knots"): `KwCrateCoat` (the seed `bs_crate_seed`, rolled
  by the owner in Awake, read by every peer, waited for a second at a time; one crate dressed a frame, its own material
  copies wearing its albedo; off on a server and a ghost, which wear the bundle's default-seed albedo), `KwCratePattern`
  (each bundle's readable sources read once, each seed's texture made, compressed, shared and counted, destroyed with
  its last crate), `KwCrateMarks` (the composite in plain integers, `seed.py`'s byte for byte: window, flips, tone).
  Slatted crates wear the materials' ship copies everywhere, and `KwShipMaterials.Ship` copies no material already
  set as a ship's, so a crate's own copies are never copied again aboard (and only the model's renderers are dressed, not
  the crane's sling). Aboard a launched ship a crate rides it like a cannon (`KwShipRiderRules`), its
  materials swapped for the ship's copies by the rider, its contents spilled into the cargo crates when the ship is
  broken up (`KwShipRiderBreak.Gather`). Every storage crate is liftable by the cargo crane (`KwCrates.Liftable`: the
  crane's `KwCrate` and `KwCrateLook`, `m_noSupportWear` off as the cargo crate's, a crate with nothing under it coming
  down instead; `Crane/CRANE.md`): off a ship's deck and onto one, which it then rides. `KwCrateLid` serves the cargo
  crate's lid too (the lid found anywhere under the piece).
- `Stores/` (2026-11-02, the user's words: "We also need a cannonball pile and blackpowder pile, where you can store
  blackpowder and cannonballs. When captain the ship cannons autoreloading should take from these stores"): the
  ammunition piles and the captain's loads from them (`Cannons/CANNONS.md`, "Ammunition piles"). `KwPiles` (the two
  piles as `KwPileDef`s, plain data: prefab, bundle, name, what it holds, recipe; made once when the network scene first
  wakes, after the crates, each a copy of the game's wood chest, 4 x 2 slots; registered every wake on every peer),
  `KwPileModel` (the bundle's prefab under the stripped copy as `pile`, its fill steps hidden in the prefab, dressed on
  a screen in the wood chest's `woodchest` material with the bundle's maps and the metal mask's shine; without the
  bundle the wood chest's look and one warning), `KwPileHammer` (into the hammer after the crates with their recipes),
  `KwPile` (on each pile with a ZDO: the loaded piles' list, `OnShip` the piles riding a ship as this game owns them or
  not; the owner's side of `BS_Pile_Take`/`BS_Pile_Took`), `KwPileFill` (on a screen, `fill_i` shown once the pile is
  (i + 1) / 10 full, at least `fill_0` with anything in it, from the inventory's change callback only), `KwPileFilter`
  (prefixes on the item-data `Inventory.AddItem` overloads, `Inventory.CanAddItem` and `InventoryGrid.DropItem`: a pile
  takes only its own sort, never refused while the Container loads it from the ZDO), and the captain's side:
  `KwPileStore` (the `KwAmmoStore` his loads take from: what piles handed over, then the piles aboard the cannon's ship
  his game owns, then his pack; planning counts every pile aboard and notes the asks), `KwPileAsk` (a cannon's round of
  asks to piles another peer owns: ids from a counter, answers checked against them, 1.5 s patience, a silent owner's
  pile left out 10 s; `KwReload.Asked` keeps the reload waiting) and `KwPileCredit` (what came and is unused, into his
  pack, or at his feet, once nothing waits).
- Added 2026-12-25, each with its own notes: climbable rigging (`Sails/RIGGING.md`: the shroud fan `KwShroudFan`, `KwFanFit`,
  its shape `KwRatWeb` read by all the rest, the climb `KwRatClimber`; saved as `rigging,climbable` at the end of a mast's
  text, plain writing nothing; no colliders, the aim worked out; such a mast's fixed ropes are one mesh on the dock too, and
  every mast's fixed ropes now follow it as it falls, `Ships/KwFallRope`); `Fittings/KwFitted*` and `Kw*Irons` (the deck
  fittings' tiers, `Fittings/FITTINGS.md`); `Storage/KwChest*`, `KwSeaChests`, `KwCrew*` (sea chests, `Storage/STORAGE.md`);
  `ShipDecor/` (the ship decorations, their snapping, what furniture needs aboard, `KwDecoAboard`; `SHIPDECOR.md`); `Aboard/` (rams,
  oars, towing, the deck hoist; `ABOARD.md`) with `Cannons/Harpoon/`; `Carvings/` (stern carvings, the sheer's carved strake,
  flags, players' pictures and their strict file form; `CARVINGS.md`; the carved meshes `assets/carvings/*.bin` are made by
  `tools/carver`); `FitOut/` (`FITOUT.md`: a piece with a look key of its own adds it to `KwFitOutKeys.Names`); the performance
  work (`Ships/PERFORMANCE.md`: one set of boxes, joined boxes, riders stepped by their ship, `KwFarLook.Fit(prefab)` for a
  code-made or bundle look, the sails' own thread, `KwShipFar`).
- `Hammock/` (2026-11-03, the user's words: "we need the ship hammock in broadside"; the archive's hammock between two
  hooks, `AssetLab/AssetLab/Keelwright/KwHammock*.cs`, gave the sling's shape and the cloth's material, written again for
  one piece; its ends since the same day, the user's words: "If you try putting it on the ceiling or a different
  freestanding piece, then it should actually just be a hook."): the hammock and beds aboard a launched ship.
  `KwHammocks` (the piece, plain data and its making: made once when the network scene first wakes, after the piles, a
  copy of the game's `bed`, in Broadside's build menu entry and the game's Furniture filter; registered every wake on
  every peer; no bed, no hammock, logged), `KwHammockSpec` + `KwHammockMount` (its shape as built and its ZDO text
  `bs_hammock`: the two ends in its kit frame, each a post or a hook, its rope point, base and surface's way, the bars'
  height; `Standard`, two posts 2.6 m apart, for the prefab and a hammock with no text; plain data), `KwHammockRules`
  (the limits and plain maths in the world: post or hook, the posts' pegs matched to the other end, the rope points, the
  bars' range from the ropes' least and longest drop), `KwHammockSling` (the sling's maths in the hammock's frame: the
  cloth's length for the span, the catenary solved once for its sag, cradling across, the bars, the four ropes, where a
  sleeper lies; its own frame on the rope line, `Rest` its turn along the line, `In`), `KwHammockShape` (the cloth and
  bars as meshes in the sling's frame, and in the hammock's for the preview; `Stamp`, raised with any change to the look
  so the kept icon is rendered again; `Kit`, Unity to kit axes), `KwHammockParts` (the ends: a post on its foot and toe,
  braced, its peg turned up at its tip, in the plank wood; a hook's washer, shank and eye in iron, `HookRope` the eye's
  bottom; their solid boxes, a hook's into its surface), `KwHammockModel` (the bed copy stripped but its `PlayerBase`
  child, switched off as in the bed; `Dress` from a shape, the parts it wore let go: `model` with the posts on its own
  mesh in the plank wood, `hooks` in the game's iron (`KwOpeningLooks.Iron`), the ends' boxes and a box over the cloth on
  `piece_nonsolid` (hovered there, walked through: a player waking falls from it to the floor); under it `sling` on the
  rope line with the cloth, the bars, the ropes in the game's rope (`KwSailRigging.Line`) and the bed's `spawnpoint`,
  level, no collider; the wear states the model, no wet, snow or fragments, the support's colliders read again; no
  placing box: the ghost is hidden while the hammock is in hand; meshes only where there is a screen), `KwHammockCloth` (a
  matte copy of the plank wood wearing a deer hide painted at load: mottle, grain, a seam across, stitched hems; plain on
  a server), `KwHammock` (on each hammock, every peer: its shape from its ZDO when it wakes, `Take` in the placing frame;
  once a second its rider looked for and `KwHammockHold` on its owner; on a screen, while it rides a ship, the sling
  turned about the rope line until plumb, at most 40 degrees, eased 0.35 s, within 40 m of the camera; at rest
  otherwise), `KwHammockHold` (on the owner: each hook's point looked at for a solid thing not the hammock, aboard at the
  ship's body pose; missing twice running, `WearNTear.ApplyDamage` past its health; never in its first 10 s or 10 s after
  boarding or leaving a ship, while the area loads, before its ship is built or while parked), `KwHammockHover`
  (`Bed.GetHoverName`/`GetHoverText` postfixes: "Hammock" for the bed's word), `KwHammockHammer` (into the hammer after
  the piles with its recipe). Placing it by its two ends (the Dock tool's pattern): `KwHammockTool` (`Player.TryPlacePiece`
  prefix for `BS_hammock`: the first click keeps an end and costs nothing, the second plans and hangs it through
  `Player.PlacePiece` with the game's building statistics, `KwHammock.Take`, `KwShipRider.Place` aboard, and returns true
  so the game takes the recipe), `KwHammockAim` + `KwHammockClick` (the aim: the first solid thing or the water within the
  game's reach, triggers passed; a post where the face looks up or on the ground, else a hook; on a launched ship kept in
  its body's frame; `Drawn` a body pose carried to the drawn one), `KwHammockPlan` (the hammock two ends make: rope points,
  the floor under the rope line's middle as its origin, bars, its shape; refused with the first reason and still laid out
  for the preview; kept in the ship's frame), `KwHammockChecks` (the floor, the clearance under the cloth, a sleeper's room,
  the ropes and the posts clear, the thing in the way named, no-build places and wards at both ends and the origin),
  `KwHammockPreview` (`Player.UpdatePlacementGhost` postfix: the game's ghost and marker hidden, the preview, the panel's
  lines as the hammock's description, the first end dropped when it is put away), `KwHammockView` (the see-through
  preview: the whole hammock, red while refused, or one end), `KwHammockCancel` (`Menu.Update` and
  `Player.UpdateBuildGuiInput` prefixes: Esc and right click forget a first end), `KwHammockWords` (what it says). Beds riding a ship, any bed: `KwBedAboard`
  (`Bed.CheckFire` prefix: no fire needed aboard; every other check the game's), `KwBedSpawn` (the spawn point kept with
  the ship: `Bed.Interact` postfix records it, `Bed.IsCurrent` prefix and once a second move the profile's point with the
  ship, a point set elsewhere or cleared ends it; saved at `Player.Save`, read at `Player.OnSpawned`), `KwBedRecord`
  (the record, plain data and its text), `KwBedRespawn` (`Game.FindSpawnPoint` prefix on a respawn after death: the ship
  here, the point moved with it and the respawn held until it is built and 0.5 s more; not here, the server asked once
  and the respawn held up to 3 s for the answer, the point moved there or, the ship gone, the record ended; never more
  than 20 s), `KwBedShipWhere` (the server's lookup, `BS_BedShipWhere`/`BS_BedShipIs`, and the once-a-second keeper; made
  in a `ZNet.Awake` postfix, `KwBedShipWhereWake`).
- `Trawl/` (2026-11-03, the user's words: "we need to have some kind of mechanism for casting out a net on a boat while
  sailing to trawl, then some mechanism to hoist the net up onto the deck and the fish drop out onto the deck for players
  to pick up"; `TRAWL.md` there has how it plays, the contract, multiplayer and the numbers): the net winch and its towed
  net. `KwTrawl` (the piece made once when the network scene first wakes, after the hammock, registered every wake on every
  peer; its recipe), `KwTrawlBuild` (a copy of `wood_floor` stripped, the parts under it: `model` with its boxes and
  placing box, the turning `drum` with its `roll` of net, the swinging `davit` with its `sheave`), `KwTrawlShapes` (their
  meshes in kit axes, the drum the anchor windlass's sizes), `KwTrawlHammer` (into the hammer after the hammock),
  `KwTrawlNet` (the bundle's net dressed in the game's `logwall` and copies wearing its hemp and stone maps, then the
  ship's copies; a template, screens only), `KwTrawlWinch` (on the piece, every peer: hover, E, the ship it rides, the
  speed, the tow, the owner's side, the look, a word when the net snags or fills), `KwTrawlState` (the ZDO keys, steps and
  fares), `KwTrawlTune` (the numbers and every step's timing: rope out, roll, swing, the net's size), `KwTrawlOwner` (the
  owner's steps), `KwTrawlCast` (E, and why a cast is refused: not aboard, the arm over the ship, too shallow),
  `KwTrawlCatch` (once a second: how it fares, the catch), `KwTrawlFish` (the game's fish by biome, by chance),
  `KwTrawlSea` (sea level, the floor, the biome), `KwTrawlTow` (where the net is in the water, plain maths) with
  `KwTrawlSpeed` (the ship's speed as this peer sees it move), `KwTrawlDrag` (on the ship: the nets' drag on its owner),
  `KwTrawlLook` + `KwTrawlLines` (screens: the drum, crank, roll, sheave and davit turned, the net placed, the ropes),
  `KwTrawlDrop` (the owner lands the catch, or spills it from a winch removed), `KwTrawlDeck` (a landed fish riding its
  ship on every peer; added by `Pieces/KwItemDropWake`, Broadside's one `ItemDrop.Awake` postfix) and `KwTrawlWords` (every word).
- `Dockside/` (2026-11-02, the user asked for the workshop's eight dockside decorations under Broadside's build menu;
  decoration only, no storage, no station; the models in `ValheimAssets/Assets/Ships/Keelwright/Dockside`, its
  `BRIEF.md` and each piece's `HANDOFF.md`; 26 more on 2026-11-03, the user's words: "also make all these decorations").
  `KwDockside` (the first eight as `KwDockDef`s, then `KwDockYard`'s and `KwDockQuay`'s, `Defs`; plain data: prefab, bundle, name,
  base piece, metal gloss, recipe, `Fit`; made once when the network scene first wakes, after the piles, each a copy of
  the game's `piece_table` (wood furniture: placement, health 100, wear and sounds; its comfort taken off) or, for the
  beacon, of the standing brazier `piece_brazierfloor01`; in Broadside's build menu entry (Transportation's flag, the
  copy's own flags replaced) and the game's Decoration filter (and Lighting, the beacon), at a workbench; registered every
  wake on every peer; one whose bundle or base is missing, or that throws, left out with a warning, the others made),
  `KwDockModel` (the bundle's prefab under the copy as `dock`, on the piece's layer, its `col_*` boxes the colliders;
  dressed on a screen in `piece_chest_wood`'s `woodchest` material with the bundle's maps and the metal mask's shine at
  the HANDOFF's gloss (post 0.4, anchor 0.6, shield bosses 0.3, beacon basket 0.4, vane 0.7), a `glow_` part in its own
  emissive material; then the def's `Fit`, then the base's children, root drawing parts and solid colliders stripped
  (a trigger on the root kept); `KwPrefabs.Anchor` for the placing box; the wear states the model, `m_wet` and
  `m_fragmentRoots` null; the bundle's icon), `KwDockFire` (the beacon's `Fit`: the brazier's Fireplace kept, with its
  fuel item, fuel and burn time; the objects the Fireplace switches (its fire, low and high flames, smoke spawner) and,
  of the rest of the brazier, the highest objects carrying a particle system, light, ZSFX, effect area or Aoe moved
  under the model's `fire` point at their height over the brazier's ash bed (`ashlayer`, -0.32 under its pivot), so
  none of its bowl comes along; the player base area kept at the foot; `glow_embers` under the Fireplace's
  enabled object so it glows only while burning; the roof and rain check (`m_coverCheckOffset`) 0.2 m over the fire point,
  since a ray up from the foot would hit the beacon's own post and put it out, the buried check at the fire's height, the
  ignite capsule raised with it; the hover named "Harbour beacon"; nothing sent but what the Fireplace syncs),
  `KwDockVane` (the vane's `Fit`: the `vane` part turned about the post's axis so its plate, toward -Z at rest, trails
  down the game's wind, `EnvMan.GetWindDir` read in the post's axes, turn = atan2(-x, -z); eased with
  `SmoothDampAngle`, 2.5 s in a calm to 0.8 s in a gale, at most 120 degrees a second, a few degrees of gust swing on a
  beat of its own from its position; every frame within 40 m, ten a second to 150 m, not at all beyond or out of view;
  nothing kept or sent; off on a dedicated server), `KwDockHammer` (into the hammer after the piles with their
  recipes, `KwHammer`; `KwBuildMenu.Owns` counts them). Not riders by name (`KwShipRiderRules`): refused aboard a
  launched ship unless the .cfg's `AllowBuildingOnShips` lets every piece ride. Each def's `Decor` (a `KwDecorFit`,
  `Decorate/`) is its auto-decorate metadata (footprint, kinds of place, spacing); a `Wet` one (the
  mooring post, the stone anchor) has its `m_noInWater` cleared in `Configure`, so it is placed at the waterline and in
  shallow water by hand too. Set 2 (2026-11-03): `KwDockYard` (the shipwright's yard, plain data: sawhorses, timber drying
  rack, steam box, scaffold, hull frames, lean-to, tool wall, wood shavings, then rope and sail: rope coils, rope spool,
  rope walk, spar rack, sail bolts, sail frame) and `KwDockQuay` (tar pot, nail barrels, ship's anchor, fenders, pilings,
  gangplank, salvage heap, hanging net, then lantern pole, signal bell, pennant line, notice board), all copies of
  `piece_table`, recipes of Meadows and Black Forest items only, each `Decor` DECORATE.md's entry sized from its HANDOFF
  (the gangplank none: placed by hand); the anchor, fenders and pilings `Wet`; the tar pot and steam box `NotOnWood`
  (`KwDockDef.NotOnWood`, `m_notOnWood` as the game's fires). `KwDockHearth` (the tar pot's and steam box's `Fit`: on each
  screen as the piece wakes, never a ghost or a dedicated server, a LocalEffects copy (`AttachScaled`, never networked)
  of the game campfire's full fire, `fire_pit`'s Fireplace `m_enabledObjectHigh`, at the model's `fire` point, scaled
  0.32 (tar pot) and 0.22 (steam box, its flames licking the kettle's bottom), its warmth and burn areas, area damage,
  smoke spawner, cinders and ground-glow quad destroyed before it wakes (no fuel, heat, burning, cooking, shelter or
  rest), its light shadowless at 4 and 3 m, 1.5 bright, `LightLod` within 40 m, its crackle at half; the steam box's
  `steam` point the game cauldron's `HaveFire/steam` at 0.6, its cone up; `glow_embers` always lit), `KwDockLantern` (the
  lantern pole's `Fit`, and the dock lantern's: since 2026-11-03 a small torch flame, a LocalEffects copy (`AttachScaled`,
  never networked) of the game wall torch's flames, `piece_walltorch`'s Fireplace `m_enabledObject`/`fx_Torch_Basic`
  (flame balls and their glow only: none of the torch's light, warmth or sound), at 0.2 under the `light` point in the
  lantern's oil cup, no particle wider than 0.17 m (the torch's 2 m glow held to the 0.215 m inside), its renderers'
  `sortingFudge` 1 lower so it draws after the glass round it (whole through the glass from every side), and a warm point
  light made in code under the same point (7 m, 1.3, no shadow, the game's `LightLod` within 40 m and `LightFlicker`,
  fading in 1.5 s), both on from dusk to dawn, `EnvMan.IsNight` read every 2 s: the world's shared clock, so every screen
  agrees; nothing sent; screens only; no flame, warned once, without the game's torch; the model's `glow_wick` ember
  always lit; until 2026-11-03 `glow_lamp` windows on horn panes), the lanterns' `glass` kept on the bundle's own
  see-through material by `KwDockModel` (Standard transparent mode built into the bundle; never the piece material; no
  shadow),
  `KwDockBell` (the bell's `Fit`: E rings it, `BS_dock_bell_ring` routed to every peer (`ZNetView.Everybody`; a peer
  without the bell loaded drops it), each screen swinging the `bell` part about its X axis, first toward the front
  (negative), 32 degrees dying away over 1.6 s at a 1.8 s beat, eased in from where it hung, settled after 7 s, and
  playing the game's own bell, `sfx_fader_bell` (the Fader's, pitched up by half, at 0.45 of its loudness; the metal
  clang `sfx_metal_blocked` without it) as a plain local copy of the sound prefab; a bell rung within 3 s is not rung
  again, a ring within 1 s of the last ignored; nothing kept; a dedicated server only registers the RPC; the bell and
  rope hovered and aimed at through `hit_bell`, a box on `piece_nonsolid`), and in `KwDockModel` `HitBox` (a box on
  `piece_nonsolid`: characters and items pass through, the hammer's, placing and hover rays hit it), `FlatBox` (the
  shavings' 2 cm box over their 1.9 by 1.86 m footprint, so the hammer can remove them), `Underfoot` (a piece with no
  solid box of its own, the shavings, has its 10 cm placing box on `piece_nonsolid` too: nobody trips on it, the ghost and
  the wear's ground check still use it) and `Flush` (a hung piece's,
  `KwDecorFit.Hangs`: the tool wall, the hanging net, the fenders, placed by a box in front of its origin, so aimed at a
  wall its back lies on the wall's face at the aimed height; the player turns it to face out). The pennants are still
  (one mesh, no parts to sway). The wood tiers (2026-11-03, the user's words: "We also need fine wood, core wood and
  regular wood mooring posts, those types of versions for things that do have wood, so the decorations that go on the
  docks match the dock"): `KwDockTier` + `KwDockTiers` (core and fine: the dock material each goes with, its words, its
  wood; the seven tiered decorations; `Expand` puts each tier copy after its plain def in `Defs`; `Albedo` the embedded
  tier albedo, loaded once, point filtered; `Icons` the tier pieces' and the dock lantern's hammer icons rendered from the
  piece), `KwDockDef.In` (a plain def's copy in a tier: prefab `_core`/`_fine`, "(core wood)", the plain `Wood` as the
  tier's, the rest shared), `KwDockModel.Dress` (a tier copy's dressed material wearing its tier albedo). The dock
  lantern (2026-11-03, `Docks/DOCKS.md` "Dock lanterns"): `KwDockLanternPiece` (one in the world: the prefab's `Fit` lifts
  the head 1.8 m and adds a short wood post and its box; built from its ZDO, `Take`, `Loaded`, `Held`), `KwDockLanternSpec`
  (its saved post and cost), `KwDockLanternShape` (the post per material: a lashed rough pole, a log, a planed post),
  `KwDockLanternLook` (the post in the hammer's ghost), `KwDockLanternSite` +
  `KwDockLanternEdge` + `KwDockLanternAim` (the aim's site on a dock section's side or end or a game floor's edge over the
  water, the rules, the post's cast; `At` for the Auto-decorate tool), `KwDockLanternClick` (`Player.TryPlacePiece`
  prefix and postfix: refused with its reason, the post written once placed; `Hover`, the ghost at its site and the
  piece's requirements its cost). Mooring posts on a dock (2026-11-03, `Docks/DOCKS.md` "Mooring posts on a dock"):
  `KwDockMooring` (the mooring posts' `Fit`, and the lantern pole's with its light: listed once placed, so the section
  under one cuts its curb round it, `KwPierGaps`, by its `Outward`; `Hover` and `Over`, snapped over the nearest free
  piling station: the lantern pole on the piling's axis, its lamp (-X) toward the dock's middle, a mooring post moved in
  until its back is flush with the deck's side; `Seated`), `KwDockTrim` (2026-11-03, the user: the lights "literally need
  to attach to the existing docks pole. And not create a brand new pole": the lantern pole over a piling without its stone
  cairn, a trimmed copy of its mesh made once and its cairn's box off, decided on each peer from where it and the sections
  stand, the ghost and previews set by their placing code). `KwDockPlace` (the one `Player.UpdatePlacementGhost` postfix
  for them: the dock lantern's site, a mooring post's or lantern pole's snap; any other piece left at once).
- `Docks/` (2026-11-03; `DOCKS.md` there has how it plays, the contract, reading a dock, multiplayer and what is not
  checked): the Dock tool and the docks it builds. `KwPierKind` + `KwPierKinds` (the three materials: item, health,
  sizes; plain data), `KwPierSpec` (a section's saved text), `KwPierCost` (its cost and requirements), `KwPierPrefabs`
  (the three section prefabs and the tool, copies of `wood_floor`; the tool's resting description and shown cost),
  `KwPierToolLook` (the tool's own small dock and rendered icon), `KwPierHammer` (into the hammer after the dockside
  decorations, from `KwHammer`; `KwBuildMenu.Owns` counts them), `KwPier` (a section in the world: built once from its
  ZDO; `Take`, written and built in the placing frame; `Loaded`; its curbs and timbers made again when its joints
  change), `KwPierGaps` (where other loaded sections meet its edges: the curb cut there, every peer alike, never saved;
  `Touch` tells the sections a new or gone one meets), `KwPierBody` (colliders, snap points, the support
  check asked again), `KwPierShape` + `KwPierMesh` + `KwPierUv` + `KwPierAtlas` (its timbers, the mesh, each
  part's strip of its material's atlas chosen from the seed, the atlas layout), the rough wood (2026-11-03): `KwPierRough`
  (its deck: rows of odd boards, offcuts; its draws the same whatever opens a side), `KwPierRoughFrame` (joists, caps,
  the odd curb), `KwPierRoughPole` (crooked pole pilings, rope lashings), `KwPierBlock` (a crooked board or timber by its
  eight corners), `KwPierRope` (rope tubes); `KwPierLooks` (the plank wood material
  dressed in each material's atlas), `KwPierDeck` + `KwPierEdges` (a loaded section's deck,
  read-only, for other code such as `Decorate/`), the tool: `KwPierTool` (the clicks, width and material, build and
  pay), `KwPierAim` + `KwPierStart` + `KwPierJoin` (what the aim means: a start on the ground, continuing or branching
  off a dock; the end), `KwPierPlan` + `KwPierChecks` (the dock a click would make, its sections, piling casts and
  limits; wards, no-build places, other docks), `KwPierBuild` (the sections placed the game's way), `KwPierPreview` +
  `KwPierView` (every frame: the preview at the tool's width and material, in the material's texture as tiled over a
  depth pass, the panel's lines, the shown cost), `KwToolWheel` (the wheel owned: material, Alt + width),
  `KwPierCancel` (Esc and right click), `KwPierWords` (what it says). Dock ladders (2026-11-03): `KwPierLadderTool`
  (the kit's ladder tool on a dock: hover and click, from `KwLadderTool.Click` and `KwPreview`), `KwPierLadderAim` +
  `KwPierLadderEdge` + `KwPierLadderSite` (the edge aimed at on a dock or a game floor, the rules, the length down to
  the water or the sea floor), `KwPierLadderSpec` (its saved text and cost), `KwPierLadderPrefabs`, `KwPierLadder` (one in
  the world: built from its ZDO, `Take`, `Loaded`, `Held`), `KwPierLadderBody` (its climb box), `KwPierLadderShape` (its
  look per material), `KwPierLadderSupport` (held by its section; since 2026-11-03 the one `WearNTear.UpdateSupport`
  prefix for every dock rule: a dock ladder and a dock lantern held by their section, a piece resting on a deck at its
  own full support, `KwPierRest`: its boxes as the game reads them meeting a built section's deck box, near ones only, a
  level distance from the section's middle first, `KwPier.Middle` and `Reach`); `KwPierGaps.Ladders` (the curb open round
  each, and round each mooring post over a side's piling, `KwPierGaps.PostSpan`); `KwPierDeck.PilingIn`, `CapFoot` and
  `Pilings` (the piling stations along a side, read-only, for the mooring posts).
- `Decorate/` (2026-11-03; `DECORATE.md` there has how it plays, the reading rules, the scenes and the quay with their
  rules, densities, the metadata, how to add a decoration or a scene, multiplayer, the offline checks and what is not
  checked; the user's words: "an auto decorate tool for a shipyard, where you kinda have an area selector like with the
  EarthWright area thing and it auto fills in decorations, maybe allowing the player to easily use the scroll wheel to
  have more or fewer decorations"; reworked the same day: "the alt scroll should then allow to add or remove the
  decoration density ... you need the regular scroll wheel to actually zoom ... We need it to look like an actual
  functioning shipyard ... way larger and also to work on docks ... The pieces need to make sense and be grouped"): the
  Auto-decorate tool. `KwDecorTool` (the hammer piece, not turning: the plain wheel zooms), `KwDecorInput` (`KwDecorClick`
  the click: read an area, or place its layout; `KwToolWheel` Alt + wheel owned; `KwDecorHold` the driver made;
  `KwDecorEscape` Esc), `KwDecorDriver` (the frame: keys, 4 ms of work, the aim, the square, previews, lines, the placing
  queue), `KwDecorSession` (size 6 to 64 m, density 1 to 5, `Turn`: Alt + wheel or [ ] the size before the click and the
  density after; the locked area's reading and layout, roll and seed), `KwDecorAim` (the aim, the frame from a dock
  section's way (`KwPierDeck`) or a piece's turn, the cells' anchor). Reading the area, a pass a step over frames
  (`KwDecorRead` into `KwDecorArea`): `KwDecorGrid` + `KwDecorCell` (0.5 m cells, 128 by 128 at 64 m), `KwDecorRays` +
  `KwDecorSurface` (a ray down each cell, the band growing with the area, the surface nearest the aim's height with
  headroom; floors, obstacles, the game's water level, painted paths), `KwDecorWalls` (wall faces), `KwDecorDecks`
  (floors: docks and walkways with their lane, edge band, end and tip, edges and access; open floors and boardwalks),
  `KwDecorGround` (paths, distance and way to water, the shore), `KwDecorRuns` (runs and the spread),
  `KwDecorKeepClear` + `KwDecorClearRules` (the pieces round the area, 48 a step: doors, ladders and stairs, stations,
  chests, beds, portals, signs, fires, ships and carts, the dry dock; decorations standing), `KwDecorClear` (the ways
  between path ends, the zones drawn into the cells), `KwDecorFields` + `KwDecorTable` (path and wall fields, the yard's
  heart, its entrances, summed tables). The layout (`KwDecorLayout`, tasks over frames, every piece carrying the density
  that first shows it): scenes, small hand-made arrangements placed whole or not at all (`KwDecorScene`, the eleven in
  `KwDecorScenes`: a carpentry yard, a fishing corner, a ship slip, steam bending, rope works, a ship gear store, a sail
  loft, a notice board, a weather vane, a salvage heap, a ship's anchor by the quay; `KwDecorShape` a scene as this game
  has it and at a place, `KwSiteSearch` + `KwDecorFacing` in `KwDecorSites` its search, `KwDecorLikes` its needs and
  likes, `KwDecorStage` it tried whole), and the quay along the docks' edges (`KwDecorEdges` the runs, `KwDecorQuay`
  posts, fenders and lights, `KwDecorMoorings` each mooring post over a dock section's piling station, else against the
  edge, `KwDecorLights` each lantern pole over a piling station of a water side or a narrow end's corner, facing the
  dock's middle, `KwDecorHeads` the pier heads' beacon, bell, end light and pilings and
  fishing gear on a wide pier), and last `KwDecorTiers` (each decoration of a dock's wood in the tier going with where
  it stands: the dock section it is on or beside, a game floor's wood, the nearest dock's on the shore, else plain). `KwDecorKind` (the decorations with metadata, `Find`, their solid boxes), `KwDecorPlan` (+ `KwSlot`,
  `KwDecorFoot`, `KwDecorPose`), `KwDecorFitCheck` (cells, a dock lane's reach, spacing), `KwDecorWorld` (+
  `KwDecorRules`, `KwDecorSolids`: the game's rules, the solid test, an edge's line by rays), `KwDecorBox`. Shown:
  `KwDecorGhosts` (see-through previews, only the difference stood, a few a frame), `KwDecorOutline` (the square),
  `KwDecorHud` (the lines), `KwDecorWords`. Placing: `KwDecorCost` (the sum, the game's check, the part that can be
  paid, the workbench), `KwDecorPlacer` (two a frame through `Player.PlacePiece`, paid through `KwGamePay`),
  `KwDecorUndo` (Ctrl + Z: the last batch removed the hammer's way, refunded).
- `Cannons/` (2026-10-26; `CANNONS.md` there has the behaviour in full): the four ship cannons, three graduated from the
  AssetLab Cannons bench (its mounts, mounted cannons and field cannons left out) and the bronze one made from the small
  iron one's design the same day; only the bronze and small iron cannons, stone and iron shot and black powder offered for
  now (`Arms/KwTiers` `Offered`, the Swamp since 2026-10-28: the others out of the hammer and without recipes, still registered). `KwCannonPrefabs` (the prefabs, after
  Broadside's own, copies of `wood_floor` stripped with `KwPrefabs.Strip`; the MannedWeapons library's patches and the
  broadside's ticker installed) and `KwCannonHammer` (their costs, added by `KwHammer` after Broadside's pieces).
  `Arms/`: the manned-weapon framework on the MannedWeapons library (`KwArm` the cannon, `KwArmDef`/`KwArmory`/
  `KwArmBuild`/`KwArmDesigns` its definition and piece, `KwArmMotion*`/`KwArmMover`/`KwTrack` its moving parts,
  `KwArmHands`, `KwArmReload`/`KwAmmoStore`, `KwArmTrigger`/`KwArmLaunch`, `KwArmLook`, `KwArmLink` its keys and calls,
  `KwArmWords` every word, `KwArmControls` the hauler's controls, `KwArmPlace` only on a launched ship's deck,
  `KwArmPortSnap` + `KwArmPortGhost` the ghost set square in a gunport while AltPlace (Shift) is held, `KwGunports` +
  `KwGunport` a launched ship's openings but doorways as cannon spots from its openings' plan, where a cannon stands run
  out behind one, the deck under it), the shots
  (`KwShot`, `KwShots`, `KwShooter`, `KwShotLook`, `KwShotHits`, `KwShotWater`), the captain's broadside (`KwBroadside`
  U, `KwBroadsideReload`, `KwBroadsideLoad`), the shot arcs (`KwShotArcs` J, `KwShotPath`, `KwBall`, `KwShotArcLook`), the
  helm key lines (`KwHelmRows`) and the reload lines (`KwReloadRows`, `KwReloadCount`: rows `cannons.port`/`cannons.starboard` of Broadside's own
  ship panel, `KwShipPanel.Row`). `Guns/`:
  the guns' shapes (`KwSmallIronCannonShape`, also cast in bronze for the bronze cannon, `KwSmallCannonShape`,
  `KwLargeCannonShape`, drawn long by `KwStretch`), `KwStone` (the game's stone on the stone ball and the bronze cannon's
  ball at the breech), `KwCannonBreech` (`KwBreech`, `KwCannonWork`), `KwCannonFiring`, `KwCannonParts`, `KwArmMeshes`, the
  shots (`KwCannons`) and items (`KwCannonballs`, `KwBlackPowder`, `KwItemDef`, `KwItemModel`, `KwItems`). `Ship/`: the
  ship cannons (`KwShipCannons`), the truck carriage (`KwShipSpec` with `KwCheeks`, `KwShipCarriage`, `KwShipIrons`,
  `KwShipRig`, `KwQuoin`, `KwBreeching`, `KwBreechingTie`, `KwCannonBody`: colliders and rear, no body of its own), its
  recoil (`KwShipRecoil`), its trucks (`KwWheels`) and its haul about a deck (`KwArmTow`, `KwTowHitch`, `KwTowHands`,
  `KwDeckHaul`, `KwDeckMath`, `KwDeckFloor`, `KwCart`), writing `KwShipRider`'s pose keys.
- `Openings/`: doorways, windows and gunports cut into walls (2026-10-25), one system for a planking part's sides, a
  cabin's own walls and its raised hull sides. `KwOpening` (one opening: its wall, shape, place along, sill, sizes, frame,
  cover), `KwOpeningText` (the part's text's "open=" segment: before the paint in a span, `KwSpan.Openings`; last in a
  cabin's, `KwCabinSpec.Openings`), `KwOpeningShape` (outlines: doorway, round, square, rectangle, arched top; limits;
  which covers each takes), `KwOpeningCut` (a convex piece less convex outlines, as convex pieces), `KwOpeningSkin` (the
  planking's and raised sides' strakes and painted bands cut, through `KwGirth.Holes` (the openings themselves), by
  `KwOpeningRing`: each cut straight through the board along its tunnel, its corners the lining's own (`KwFrameRing.Steps`)
  on the face line, a ring of quads round it turning back to the wall's own depth (`KwRingBand`: on the face line under
  the frame, then fading; worked out once an opening), outside it `KwOpeningCut`; points put
  on the piece's own two faces by `KwPieceFan`, every corner on its neighbours' edges by `KwRingSeal`; a segment scaled
  for a reshape), `KwOpeningTunnel` (2026-10-25, "almost a diagonal drill through the ship": an opening's straight bore,
  square to the face at its middle, `Way`; a depth goes along it as far as the wall's own depth reaches the same face, so
  faces, stand-offs and clearances keep their measures; its `Ring` and `Strength`, sized by `KwOpeningRings`: wide enough
  for the inside face's corners to slide, off the part's ends and other rings),
  `KwOpeningSurface` + `KwPlankSurface` + `KwWallSurface` (a wall as a surface: a point at (along, up, depth), its ways,
  thickness, reach; a planking's depth along the sections' normals, as its strakes stand off; true metres on the face:
  `Fit` an opening's own outline point onto the wall, up its middle line from the sill (`Upright`: on planking plumb, so
  sides stand plumb where the hull flares and turns at once) then along at that height, `Fibre` the planking's own depth,
  `Rise`, `Run`, `Metres`), `KwOpeningSurfaces` (a part's walls with the openings that fit them, each fitted to its wall,
  `KwOpening.On`/`Surface`, so its `Outline` is its true size on the face, cached; one left behind by an edit is
  dropped; the saved text unchanged, u the middle's place), `KwOpeningFrames` (lining boards through the cut, frames on
  both faces, an iron band; a doorway's open at the floor; stopped at a wall's top or foot; `Front`/`Back` the faces at
  least 1.2 cm past the wall's furthest face) + `KwFrameRing` (the cut and the outer edge in 8 cm steps on the wall's own
  face, each step's board: a straight side or a curve) + `KwFramePen`/`KwFrameGrain` (faces, rims sunk 1.5 cm into the
  wall, lining, the grain along each board), `KwPlankGrain` (the plank wood's density, a board's start in the wood),
  `KwOpeningLeaves` + `KwLeafPlan` (where each cover's or door's leaves hang and
  swing, `Pivot`: about the hinge edge of the face they swing toward; a cover lifted clear of a frame's face; a door's leaf lies flat from its jamb to the far jamb, a double door's (cover `door2`, `KwOpening.DoubleDoor`)
  two from their jambs to the middle, one state for both), `KwOpeningLeafMesh` (a cover's boards, `KwLeafBoards`: boards along the hinge on a backing, grooved, and iron straps; a door
  hands over to `KwDoorMesh`: upright bevelled boards, ledges and braces inside, and `KwDoorIron`: knuckles, strap hinges,
  straps or studded bands, ring pulls, by `KwDoorStyle`; drawn in `KwDoorSpace`), `KwDoorLooks` (the game's `door_wood`
  copied and tinted per tier; the style per tier: Meadows plain, Black Forest and Swamp strapped, Mountains and up banded),
  `KwOpeningLooks` (the frames as meshes in the railings' plank wood whatever the tier (2026-10-25: "so they don't look
  like the deck texture was reused") and the game's iron; leaves shut for a ghost, `KwBpMeshSet.Shut`, through `Dressed`;
  `Placed(leaf, stage)` a leaf swung as on the dock), `KwOpeningPart` + `KwOpeningLeaf` (on the dock:
  frames and leaves under the part's "kw_openings" child, from `KwPartLooks` and `KwHouses.Build`), `KwLeafSwing` (a leaf's
  object, pose, way, sound, hover, shared with a launched ship's), `KwOpeningCost`, `KwTurns` (LookRotation and
  AngleAxis in plain arithmetic, for offline checks), `KwOpeningBoxes` (a planking part's fitted openings; a slab less
  rectangles, `Apart`; a launched ship's hull boxes are cut round each opening's bounding rectangle with all its bore
  sweeps through the wall's thickness seen on the box, `KwSkinOpenings`, so a round port is square in the collider;
  `KwShipShadow` takes its shadows from the same boxes),
  `KwOpeningBands` (painted bands cut round openings). The cut faces get no rim of their own: the frame's lining boards
  cover the cut, which avoids z-fighting. Cabin walls are cut in `KwCabinWall.Pieces()`, raised sides in
  `KwCabinShape.Sides`, planking strakes by `KwOpeningRing` through `KwGirth.Holes`; frames, lining, leaves and hinges go
  by the opening's own surface (`KwOpening.Surface`: its tunnel). Walls are named `p`/`s` (planking),
  `back`/`front`/`left`/`right` (cabin walls), `hl`/`hr` (raised sides). Old texts read with no openings; blueprint
  reshapes carry them.
- `Tools/` (openings): the Doorway and Window tools (2026-10-25 reworked: one click places, the real ghost, the wheel; then
  rows on Shift, the E fill and Shift's free placing gone), `KwDoorwayTool` + `KwWindowTool` (a click on a bare wall
  places, Shift + click its row; on an opening its edit window, Shift + click its row's, `KwOpeningRowEdit`). Placing: `KwOpeningTypes` + `KwOpeningCurrent` (the fixed types, the player's own from the last edit, the current
  one per tool for the session; the wheel's notches from `KwToolNotches`), `KwOpeningPlace` (`KwOpeningContext`: what the
  world is asked, `KwOpeningPlacing`: the spot and its plan; a window's middle at the aim, a doorway from the deck inside,
  as high as the wall's room), `KwOpeningSnap` (sill level with the side's or the type's height over the deck; along,
  whole spacings from the nearest of the side's openings of the tool's kind or a free stretch's middle within 0.4 m, the
  nearer wins, the spacing when the two are within 0.15 m; both in the aimed part's section, a spot on a rib moved off
  it), `KwOpeningSpans` (free stretches between the
  wall's ends, openings and ladders, `KwOpeningLadders`), `KwOpeningLine` (the side's parts and openings in the aimed part's
  measures, `Held` the nearest place off a rib; `Section`: the planking from rib to rib is the middle, each part from a rib
  to a keel end, or from keel end to keel end, a section of its own; `KwOpeningSpacing`: the last two placed, else the
  nearest's neighbour, else the type's). Rows (Shift held): `KwOpeningRun` (a side's free stretches by section: the
  middle's joined across its ribs into one stretch from the first rib to the last, each end part's its own between its rib
  and keel end; a row, its edit's Number and the snaps keep to the aimed part's section, 2026-10-25), `KwOpeningRow` +
  `KwOpeningRowPlan` (N evenly spread, one in the middle of each equal share, as many as fit,
  the count the wheel set, else the side's spacing; a place on a rib moved off it within its share), `KwOpeningFill` (the
  type cut at given places, refused ones skipped, one plan), `KwOpeningRowShown` (the row the ghost shows, worked out
  again when its stretch, count, sill or type change, at most every 0.15 s), `KwOpeningRowSet` (the row an opening clicked
  with Shift is in: its kind, in line, sill within 5 cm, in the free stretch round it; its edit filled in, or laid out
  again evenly with the answers and the Number). In the world: `KwOpeningHover` (every frame from `KwHouseTools`:
  placeholder hidden by its renderers, the wheel (types, or with Shift the row's count), the ghost (one, or the row),
  message; `Unless` from `KwPreview` drops it with another tool), `KwOpeningAimed` (`KwOpeningSight`: one ray, an opening seen through), `KwOpeningReads` (each part's walls
  read once per text, the ship looked up at most once a second, lines, partners and decks inside kept while its pieces
  stay), `KwOpeningGhost` + `KwOpeningGhostLooks` (each changed part stood in for by its body built from its new text, its
  bands, frames and shut leaves in their materials; its own model hidden meanwhile; the edit window's plan too, its leaves
  hung part open so a cover's style shows, the openings as they are while nothing changes),
  `KwOpeningWords` (the placement message in the middle of the screen). The rest as before: `KwOpeningSession` (the edit
  window, its still plan), `KwOpeningForm` (only the rows that change the opening, by shape: a porthole's diameter, a
  square's size, a rectangle's width and height, the covers its shape takes; built again by `Reshaper` for another shape,
  door, frame or fill-in), `KwOpeningSite` + `KwOpeningAim` + `KwOpeningRays`, `KwOpeningHull`
  (partners cut, changed, filled in and undone together), `KwOpeningRules` (a door 0.8 to 2 m wide; an open doorway any
  size its wall takes), `KwOpeningPlan` + `KwDoorwayPlan` + `KwWindowPlan`, `KwOpeningAsk` + `KwOpeningForm`,
  `KwOpeningNotes`, `KwOpeningWater`, `KwOpeningWork` (cut, change and fill in as one undo step). Free on the dock,
  wards respected; on a launched ship at the openings' cost, below.
- `Ships/` (openings): `KwShipOpenings` (a launched ship's covered openings, on every ship, one with none too; `Replan`
  after a sea edit), `KwShipOpeningLeaf` (a leaf's pose and collider; `Renumber`), `KwShipOpeningPlan` (the openings
  numbered in blueprint order, the same on every peer; `Renumber`/`States` between two plans; each part's openings fitted
  once by its piece, `KwShipOpeningFit` + `KwShipOpeningCache`, so a sea edit fits only its parts again). Open openings in the
  hull's own sides, from below the waterline up to 1 m above it, let the sea in through `KwShipFlood`; a shut cover is
  watertight, and a cabin's own walls never flood.
- `Sea/KwSeaOpening*` (doors and windows on a launched ship, 2026-10-26, the user's "add in a porthole window to put in
  another cannon"): `KwSeaOpenings` the sea kind (owns planking and cabins, serves the Doorway and Window tools, draws
  each planking part and cabin alone, `NewWood` false; its redraw: the parts' looks, their boxes, the covers numbered
  again, timed in the log over 4 ms). The tools run their dock code at sea: `KwDoorwayTool.Clicked`,
  `KwWindowTool.Clicked`, `KwOpeningHover.Frame(player, tool, sight)` with the sight `KwSeaOpeningAim` makes (a ray in
  the ship's frame: an opening passed through before the box met, else the nearest wall of the parts the point is on),
  the context of `KwSeaOpeningShip` (`KwOpeningReads.Use`: the ship's reads from its blueprint, made again each redraw:
  `KwSeaOpeningPart` each planking part and cabin with its walls seated on the ship's keels and every site's `Of` the
  part; `KwSeaOpeningMaps` the planking in line and a doorway's partners through `KwOpeningHull.Mapped`;
  `KwSeaOpeningFloor` + `KwSeaOpeningDeck` the deck inside, decks an opening crosses and the waterline as plain maths;
  the ladders as `KwLadderPose`s for `KwOpeningLadders.Against`). OK and a click send the plan through
  `KwSeaOpeningSend` (each changed part's piece with its new text, `KwSeaPiece.With`, at the plan's revision, the rules
  asked at the opening's middle); `KwSeaOpeningOwner` the owner (only the openings changed, `Rest`; the states moved;
  `Cut`: the holes whose middle lies in an opening cut, changed or filled in, outline and frame, on its wall, dropped with
  their patches); `KwSeaOpeningPick` the hammer's remove (a leaf or an opening the ray passes through at 0, else the
  nearest opening's frame on the wall met; the fill-in edit, a doorway's partners with it). Drawn: `KwSeaOpeningLooks`
  (each part's look through `KwBpMeshSet`, one renderer a material under `ship/visual/parts`, the ship's materials, no
  shadow, handed to `KwHoleLooks.Own` so holes cut it and an edit replaces only it), `KwSeaOpeningGhost` (the tools'
  ghost on the ship: the part as it would be drawn under `ship/visual`, the leaves shown, its own look hidden through
  `KwOpeningGhost`; its meshes kept by `KwSeaOpeningPrepared` and taken by the redraw on the editing player's game, which
  so builds nothing when the edit lands). Boxes: `KwSeaOpeningBoxes` (each part's boxes its openings cut, kept by index from
  `KwShipColliders.Sides` and `KwShipHouses.Opened`, made again alone; `KwHoleBoxes.Rebox` told which went and came).
- `Sea/`: editing a launched ship where it floats (Multiplayer above). The core: `KwSeaShip` (on every `KW_ship`, made as the
  last step of `KwShipBody.Build`: the RPCs, the revision polled, `KwSeaDiff`, the redraw by kind, `Later` one queued step
  a frame), `KwSeaEdit` + `KwSeaPart` + `KwSeaPiece` (the edit and its wire format; pieces made, changed, compared),
  `KwSeaApply` (applied in place, tombstones, `Back`/`Yaw`/`OnShip` in plain arithmetic), `KwSeaChanges`, `KwSeaDiff`,
  `KwSeaMarks` (the new wood's holes, patches, wear, broken stretches and rig marks dropped), `KwSeaCost` (the whole
  blueprint's difference, each kind's `Cost` correction; given into the inventory or at the feet), `KwSeaOwner` (the
  owner's checks, apply, write, answer), `KwSeaAsk` (the asker: rules, cost tried, one edit in flight, paid once),
  `KwSeaRules` (reach, no-build, ward, workbench), `KwSeaKind` + `KwSeaKinds` (a kind of part: owns, serves a tool, draws
  its own, click, hover, pick, removal, check, new wood, owner, cost, redraw, after; `All` one line a kind), `KwSeaAim`
  (the camera's ray in the ship's frame: its box, name and tag, and the rig's hit box on the "hitbox" layer), `KwSeaTools`
  (from `KwTools.Click` and `KwPreview`), `KwSeaRemove` (the hammer's remove: a part within 0.2 m, a near miss within
  0.75 m refused, else the break-up; `KwShipBreak` leaves a click it took alone), `KwSeaGhost` + `KwSeaHide` (the ghost
  under `ship/visual`; hidden parts, kept hidden until the redraw, `Until`), `KwSeaWindow` (a `KwEditKind`'s window on a
  blueprint piece, `RemoveRow`, `Hold`), `KwSeaRedraw` (stats at once; the ladder over the side and the shadow later),
  `KwSeaWords`. Railings: `KwSeaRails` (the kind), `KwSeaRailSite` (`KwSeaSheer`: the planking's top edge nearest the aim;
  the railing over a planking part; a new one's text), `KwSeaRoofSite` (a cabin's roof from the blueprint, its railing),
  `KwSeaRailAdd` (the new railing's windows and hover), `KwSeaRailCut` (the hammer's removal: a side, a roof edge, the
  part), `KwSeaRailDraw` (the redraw: `KwShipRails.Refit`, `KwShipRailLooks.Swap`, `KwShipShields.Relay`), `KwSeaShields`
  (the owner's shields renumbered, the hookless dropped; `KwShieldSlots.Places`). Openings `KwSeaOpening*`, ladders
  `KwSeaLadder*`, the rig `KwSeaRig*` (their own entries above).
- `Panel/`: the ship panel (2026-10-26, the user's words: "the speed, speed multiplier, explore radius, ship health, the
  cannon load/reload stuff ... all of that stuff needs to be in the new mod"), on the HUD while the local player is aboard
  a launched ship, in ShipConfig's panel's place and look (the minimap's frame and font, the game's tooltip box), local
  only, off with the player's own `Ship panel` / `ShowShipPanel` (2026-11-09) and moved by their `PanelOffsetX` / `PanelOffsetY`
  (2026-12-03, applied in `KwShipPanelView.Place`), refreshed four times a second, writing only what changed. `KwShipPanelHud` (on the HUD from `Hud.Awake`, run in
  LateUpdate: shown, hover each frame, refresh), `KwShipPanelView` (the `Broadside_ShipPanel` object under the HUD root,
  its rows, layout, place under the wind indicator or the minimap), `KwShipPanelLines` (what they say: speed,
  `KwSpeedometer`; speed multiplier, `KwShipPace`: the ship's top speed against a karve's as the table's figures work it
  out, under oars its hull's speed factor, worked out once a ship and sea edit, times the helmsman's Sailing factor;
  explore radius; ship health from its wear; other code's lines; GrindstoneSkills' Sailing abilities and cooldowns),
  `KwGrindstoneLink` (GrindstoneSkills' `SailingApi` by reflection, ShipConfig's way), `KwPanelRow` + `KwPanelLook` +
  `KwPanelHover` (a line on screen, the look, the tooltips past the inventory's backdrop), `KwShipConfigPanel` (aboard a
  Broadside ship ShipConfig's `ShipConfig_ShipPanel` under the HUD root gets its Canvas and GraphicRaycaster switched off,
  on again when the player leaves; looked for only with `com.ShipConfig` installed and when the root's children change).
  Other code's lines: `KwShipPanel.Row(id)` gives a `KwPanelLine` (ask once, keep it): `Set(label, value, topic, tip)`
  or `Keep()` at least once a second while it should show, `SetBar(0..1)` a progress bar, `Hide()`; it hides 2 s
  (`KwPanelLine.Linger`) after its last set or keep. Lines show under the ship health in the order first asked for.

### The table's buttons

The row under the window's two sides is `KwBpStationActions.Buttons()`: one `ShelfButton(word, enabled, run)` each,
left to right (Save the dock's ship, Build on the dock, Clear the dock, Build ship). A new button is one more line
there, with its action as a method beside the others (`Act` gives it the local player and the table's position; `Dock`
finds the dock or says why not). The library makes the window 54 units taller for the row and checks each button's
`enabled` every frame the window shows (Build ship looks for its dock only twice a second, `KwBpCamera.Serves`).
Build on the dock builds the picked ship as the figures panel's three boxes shape it (`KwBpBuildBack.Shaped`: percent
longer amidships, percent wider, scale; refused with the part and its limits, or when it would reach past the dock).
The panel is a child of the library's window (`KW_ShipTable/Window`, found by name), which moves left to make room.

### The build camera

Build ship (the user's request, 2026-10-24: "When the user clicks build ship they go into free camera with a range of
30 m from the keel blocks, where they can build the ship."), on the BuildCamera library (`ValheimModLibs/BuildCamera`):

- Enabled while the table serves a dock, or while the camera is out (then it brings the view back). Pressed: the hammer
  is taken in hand from the inventory if it is not there (any tool whose piece table holds `KW_bpstation`; none: "You
  need a hammer to build the ship"), the window closes and the view flies free.
- Where: at most 30 m from the dock's keel line, the segment from its aft piece's origin to the end of its fore piece
  (`SegmentBounds`), so the whole dock is covered; swept against the ground and rock, held above the terrain and the
  water. It passes through pieces, so it can look inside the hull.
- Keys, the game's bindings: movement keys fly flat along the view, Jump up, Crouch down, Run three times as fast (10
  m/s, 30), mouse look turns it. Building, removing, repairing, the build menu and turning pieces work as usual; the
  build view's pan (`KwBuildView`) is off while it is out.
- Reach: the game's placement ghost, removal, copy and repair rays start at the camera; the library lifts the place
  distance for each of those calls when the hit is within 50 m of the camera (the whole ray), and puts the game's value
  back after the call. The kit's own clicks (`KwTools.Aim`, the ladder and keel tools) already cast from the game
  camera. `KwBpShipRemoval` reads the place distance inside `RemovePiece`, after the library's prefix (run first).
- Back: Build ship again (E at the table works from the camera when it looks at the table within reach of the body),
  Esc (only when it would open the game menu), death, a teleport, a seat camera, the game's free fly, the hammer put
  away ("The hammer is away"), or the body taking damage ("You were hurt"). The game camera's zoom is put back.
- The body stands at the table at rest (no walking, jumping, crouching, running, blocking or attacking); other players
  see it there. Local only, nothing on the server.

## Patched

`Player.TryPlacePiece` (prefix: the click tools; prefix: the table's dock check; prefix: a saved ship built,
`KwBpPlace`), `Player.UpdatePlacementGhost` (postfixes: the table's dock rule, hatch, windlass and rudder placement, previews, a
saved ship's ghost on the water), `Player.SetPlaceMode` (prefix: the saved ships into the hammer; postfix: the undo
keys' object), `Player.PlacePiece` (postfix: a ship piece from the hammer recorded for undo), `Player.Update` (prefix
and finalizer: no debug fly on Ctrl + Z),
`Player.FindClosestSnapPoints` (prefix: snap rules), `Player.RemovePiece` (prefix and postfix: Alt removes the whole
ship; prefix and postfix: what stands on a cabin goes with it, one undo step; prefix, low priority: a launched ship with
anyone aboard refused, `KwShipBreak`), `WearNTear.RPC_Remove` (prefix: the owner breaks up a launched ship into crates),
`Hud.UpdateCrosshair` (postfix: a launched ship's hover in hammer mode), `Hud.Awake` (postfix: the ship panel's
driver, `KwShipPanelHud`), `ObjectDB.Awake` (postfix: hammer), `ZNetScene.Awake` (BundlePrefabs' `OnSceneAwake`: pieces and the ship),
`ZNet.Awake` (postfixes: the table's window and its RPCs; the ship pins' calls), `ShipControlls.GetHoverText`
(postfixes: the ship's card; the ship's name first), `Terminal.InitTerminal` (postfix: `kwship`),
`Player.OnSpawned` (postfix: the dock waterline's drawer),
`WearNTear.ApplyDamage` (postfix: a hit holes a launched ship's hull part), `WearNTear.Repair` (postfix: one thing on a
launched ship mended a click, `KwShipRepair`), `ObjectDB.Awake` and `ObjectDB.CopyOtherDB` (postfixes: the repair kit's
recipe; BundlePrefabs' `ItemPrefabs`: the kit in the item list), `Player.UpdateWearNTearHover` (postfix: the hammer's repair finds a launched ship by its rig's
hit boxes, 12 m), `Projectile.DoAOE` and `Aoe.CheckHits` (prefix and finalizer: the
burst being made) and `WearNTear.Damage` (prefix: a heavy shot on a launched ship sent to its owner as `KW_ShipShot`
instead, skipping the game's; else a launched ship hit by a burst given the burst's place and the shot's way),
`Projectile.OnHit` (prefix at `Priority.First` and finalizer: a heavy shot striking a launched ship, its burst held back,
`KwShipShot`), `Ship.CustomFixedUpdate` (prefix: a launched ship's physics step), `Ship.UpdateSailSize` (prefix: skipped on a
launched ship), `ShipControlls.RPC_RequestRespons` (prefix: the helm taken on foot), `Player.SetControls` (postfix:
the helmsman walked to the tiller), `Character.UpdateRotation` (prefix: the helmsman facing the bow),
`Player.PieceRayTest` (postfix: a hit on a launched ship taken, for a piece that rides or is refused there), `Player.UpdatePlacementGhost` and `Player.PlacePiece`
(postfixes: the rules on a ghost aboard, the piece placed rides the ship), `Player.TryPlacePiece` (postfix: why a piece was
refused aboard, `KwShipRiderRefused`; why a cannon was refused off a ship, `KwArmPlaceMessage`), the ship cannons'
(`Cannons/CANNONS.md`, Identity: `Player.SetControls` prefix and postfix, the hauler's; `Player.UpdatePlacementGhost`
postfix, only on a launched ship's deck; `Player.PieceRayTest` postfix at low priority and `Player.UpdatePlacementGhost`
postfix, a cannon's ghost set square in a gunport with Shift, `KwArmPortSnap`; `Projectile.OnHit` prefix and postfix, a ball's hit on structures and under
water; `ObjectDB.Awake` and `ObjectDB.CopyOtherDB` postfixes, the cannon items and recipes; and the MannedWeapons
library's `Player.SetControls`, `Player.SetMouseLook`, `Character.UpdateRotation`, `Projectile.OnHit`), `Player.FindHoverObject` (postfix: a rider
hovered, not its ship; postfix, low priority: the hole aimed at with nothing else hovered, `KwHullPatchHover`), `Piece.Awake` (postfix: a rider rides), `ItemDrop.Awake` (one postfix, `KwItemDropWake`: a fish the trawl landed rides its ship; a broken crate's spilled stack gets its heap), `ZNetScene.Destroy(GameObject)` and
`ZNetScene.OnZDODestroyed` (prefixes), `ZNetScene.RemoveObjects` (prefix, finalizer) with `ZNetView.ResetZDO` (prefix; `KwCarrierUnload`): a ship's riders let go before its object goes,
`ZSyncAnimation.SetBool(string, bool)` (prefix: no empty pose name), `GameCamera.UpdateCamera` (prefix: the helm
view's zoom and the build view's; postfix: the eyes below decks, the steady height, the build view's pan),
`GameCamera.GetCameraPosition` (prefix, postfix and finalizer: the camera on a launched ship), `PlayerController.InInventoryEtc`,
`PlayerController.TakeInput`, `Player.CanRotatePiece` (the build view), `TextInput.IsVisible` and `InventoryGui.Update`
(the sizes window and the figures panel's boxes take the keys), `Inventory.AddItem` (its three item-data overloads),
`Inventory.CanAddItem(ItemData, int)` and `InventoryGrid.DropItem` (prefixes: an ammunition pile takes only its own sort,
and the game's cart's own storage nothing, `KwPileFilter`), the cargo crane's crates and the game's cart (`Crane/CRANE.md`,
Identity: `Container.Interact`, `RPC_RequestOpen`, `RPC_RequestStack`, `RPC_RequestTakeAll` prefixes, a hooked or
breaking crate shut, a crate on a cart unloaded with the alternate use, an empty cart's storage the cart's own use;
`Container.GetHoverText` postfix, a crate's unload line and the cart's storage; `Piece.CanBeRemoved` postfix; `Vagon.Awake`
postfix, the cart's bed; `Vagon.UpdateMass` postfix, its crates in its mass; `ZNetScene.Destroy(GameObject)` and
`ZNetScene.OnZDODestroyed` prefixes and `KwCarrierUnload`, a cart's crates let go first; `WearNTear.RPC_Damage` prefix (`KwRamSpare`); `ItemDrop.Awake`
postfix, a spilled stack's heap (in the one `KwItemDropWake`); the crate on a cart hovered through `KwShipRiderHover`'s
`Player.FindHoverObject` postfix), the hammock and beds aboard (`Hammock/`: `Bed.CheckFire` prefix, no fire needed aboard; `Bed.Interact`
postfix and `Bed.IsCurrent` prefix, a spawn point kept with its ship; `Bed.GetHoverName` and `Bed.GetHoverText` postfixes,
"Hammock"; `Game.FindSpawnPoint` prefix, a respawn held for a bed's ship; `Player.Save` prefix and `Player.OnSpawned`
postfix, the bed's record in the save; `ZNet.Awake` postfix, its server lookup; `Player.TryPlacePiece` prefix, the
hammock's two clicks; `Player.UpdatePlacementGhost` postfix, its ghost hidden, its preview and panel lines; `Menu.Update`
and `Player.UpdateBuildGuiInput` prefixes, Esc and right click forget a first end), the dock lantern and mooring posts (`Dockside/`: `Player.UpdatePlacementGhost` postfix, the dock lantern's ghost at its site and its cost shown, a mooring post snapped over a piling, `KwDockPlace`; `Player.TryPlacePiece` prefix and postfix, a dock lantern refused with its reason and its post written once placed, `KwDockLanternClick`), the Dock tool (`Docks/`: `WearNTear.UpdateSupport` prefix, a dock ladder or dock lantern held by its section and a piece resting on a deck at full support (`KwPierLadderSupport`, `KwPierRest`);
`Player.TryPlacePiece` prefix, its clicks; `Player.UpdatePlacementGhost` postfix,
its preview, panel and wheel; `ZInput.Internal_GetMouseScrollWheel` postfix (the inner reader: the 21-byte public one can be copied into the camera's zoom past a patch), the wheel owned (`Tools/KwToolWheel`, the one patch both tools share); `Menu.Update` and
`Player.UpdateBuildGuiInput` prefixes, Esc and right click cancel a first click), the Auto-decorate tool (`Decorate/`:
`Player.TryPlacePiece` prefix, its click; Alt + wheel owned while it is in hand through the shared `KwToolWheel`;
`Player.UpdatePlacementGhost` prefix, its driver made; `Menu.Update` prefix, Esc lets a locked area go); BlueprintShelf, WindowInput and BuildCamera add their own (BuildCamera's:
`GameCamera.GetCameraPosition`, `GameCamera.UpdateListner`, `LightLod.GetLightReferencePoint`, `Player.SetMouseLook`,
`Player.SetControls`, `Player.Update`, `Player.PieceRayTest`, `Player.RemovePiece`, `Player.CopyPiece`,
`Player.UpdateWearNTearHover`, `Menu.Update`).

## Not checked yet

The work of 2026-12-25 was tried in the running game on 2026-12-28, single player, through DevBridge with the user watching;
each folder's notes say what was tried ("Tried in game") and what is left. Worked: one ship in all eight tiers (150 to 941
health), loot on the deck through a storm, all 35 decorations and dismantling them, a save and reload with 51 pieces aboard,
the rigging climbed, rowing, towing, the harpoon, the hoist, the ram, sea chests afloat and locked, a fit-out saved and placed,
docks, Auto-decorate and its undo, the woods of dock pieces. Found and fixed: pieces dead after their ship was unloaded
(`KwCarrierUnload`), a rammer knocked to pieces by what it struck (`KwRamSpare`), a fender that could not be hung from the deck,
an error from a bench whose ship had gone. Still to check: two players and a dedicated server (locks, towing, pictures, the
fit-out's turns), the keys Alt + wheel and Ctrl + Z themselves (DevBridge cannot press them: their code was called), PvP, a mast
shot all the way down with a lantern on it, the looks, which are the user's to judge.

The three settings of 2026-12-03 (`SpeedMultiplier`, `KeepCartStorage`, `PanelOffsetX` / `PanelOffsetY`) are compiled only
(no warnings), built on a machine with no game profile to run them in. To check: a ship at 1.5 sails and rows half again as
fast (the panel's top speeds and the table's figures say so, the karve line counts it) and a live .cfg edit takes on a ship
already sailing, also on a server's client; at 3 the hull still floats and steers sanely and the trawl still slows it; with
`KeepCartStorage` on, the cart's storage takes items by every route (drag, shift-click, another mod's quick stack), crates
still load, ride, unload and weigh, and E on a crate opens the crate, E beside it the storage; turned off live, the
storage refuses again and drains; the panel offsets move it live and it stays the minimap's width.

The Dock tool and its docks (2026-11-03, `Docks/`) were first tried by the user on 2026-11-03 (docks and branches
build; the curb across a branch and the preview ignoring the wheel on a dock were fixed the same day, compiled only:
`Docks/DOCKS.md`, "Tried in game"); not checked yet (`Docks/DOCKS.md`, "Not checked yet"): the three looks and the
tool's icon, the preview's new look and panel lines, the joints in game, Alt + wheel, the wheel owned and Esc or right
click cancelling, the starts (shore, a dock's end, start and side), the piling casts and the
support, ships bumping the pilings, the cost shown, taken and refunded, snapping to the deck, and two players and a
dedicated server. The rough wood look and the dock ladders (2026-11-03) are compiled and checked offline only (built by
the mod's own mesh code outside the game and rendered with the atlases: `ValheimAssets/Assets/Ships/Keelwright/
PierPlanks/out/review/rough/`); not seen in game: the look under the game's light, the ladder's hover, click, cost,
length in waves, climbing from the water and the deck, the curb cut, its support and fall with its section, and the
kit's ladder tool on the dry dock unchanged (`Docks/DOCKS.md`, "Not checked yet").

The dockside decorations' wood tiers, the dock lantern, mooring posts over a dock's pilings, the Auto-decorate tool's
tiers, lanterns and posts, and the dock support fix (2026-11-03) are compiled (no warnings) and their patches checked
offline (104 patch classes, no problems); the lantern posts and the mooring posts over the pilings with the curb cut
round them were built by the mod's own mesh code outside the game and rendered with the workshop's lantern head and
mooring post (the session's scratchpad, `lanternharness/out`). Not seen in game (`Docks/DOCKS.md` and
`Decorate/DECORATE.md`, "Not checked yet"): the 14 tier pieces' looks (each tier albedo on its model under the game's
light, the metal shine kept), their rendered icons, recipes and hammer order; the dock lantern's ghost snapping beside a
dock and a game floor, its words, its shown and taken cost, its post's length and look, its light at night, its fall
with its section; a mooring post snapping over a piling and the curb opened and closed round it; the Auto-decorate
tool's tier choice, dock lanterns and posts over the pilings (previews, cost, placing); pieces far along a 12 m section
staying up, and falling once it is removed; two players, a late joiner and a dedicated server.

The lanterns' glass and flame (2026-11-03: the lantern pole and the dock lantern, both bundles rebuilt with clear glass on
the bundle's own Standard transparent material, read back clean, its premultiplied variants found in the Windows bundle;
`KwDockLantern`'s wall torch flame) are compiled (no warnings) and seen only in Blender (`ValheimAssets/Assets/Ships/
Keelwright/Dockside/<asset>/out/glass_close.png`). Not seen in game: the glass drawing (see-through, its sheen, not pink
or black, on Windows and Linux), the flame's size in the cup and that it stays inside the glass, the flame showing
through the glass from every side (its sorting bias) and against water and other see-through things behind, the flame
and light coming on at dusk and going out at dawn on every screen, the ember by day, a risen lantern pole's flame
moving with its lamp, the rendered dock lantern icon, two players and a dedicated server (nothing made there).

The trawl (2026-11-03, `Trawl/`) is compiled only, never run in game (`Trawl/TRAWL.md`, "Not checked yet"): the net
winch's generated look and icon, placing it at a stern and a side rail, the arm-over-water check, the cast, the
workshop net under water (its first use in gameplay: materials, bunched and whole, trailing, drooping, turning), the
tow rope, the drag (about 15%), the speed band and catch rate against real sailing, snags over shallows, the haul and
the davit's swing, the fish falling onto the deck and riding a sailing ship on two screens, picked up by E and the auto
pickup, a late joiner, a dedicated server owning the winch, a logout with the net out, and the spill from a winch
removed with fish in its net.

The hammock (2026-11-03) is compiled only, never run in game. Its first shape (two posts on a beam) was rendered offline
in headless Blender; its ends (placed by two clicks, posts or hooks, the same day) are compiled only, their patch targets
the Dock tool's (`Player.TryPlacePiece`, `Player.UpdatePlacementGhost`, `Menu.Update`, `Player.UpdateBuildGuiInput`).
Not yet seen in game: the two clicks, the see-through preview (whole, one end, red with its reason) and the panel lines;
which faces count as a floor (a beam's or a post's top takes a post, its side or underside a hook); a hook's look (washer,
shank, eye) in the game's iron and its rope from the eye; the posts' new foot and toe, a tall post (peg up to 2.2 m)
matched to a ceiling hook; the cloth level with long ropes from a high hook; the limits' messages (2.2 to 4 m, too low,
too high, uneven, in the way, no floor, wards); the hook check bringing a hammock down when its wall, beam or rock goes
(the 10 s settle, the area-loading guard, the drop) and not on a reload; on a launched ship: hooks in its beams, walls
and masts, posts on its deck, a first click on a rocking ship, riding, the sling swinging about a sloped rope line, a
mast falling with a hook in it; the game's support with hooks only (each hook's box against its wall); the painted hide
and plank wood under the game's light, the rendered icon (stamp `hammock-2`); claiming, setting the spawn point and
sleeping (the lying pose in the sagging cloth), the fire waived aboard and the roof check, waking after death on a ship
that has sailed on, a hammock removed and broken (the refund), two players and a dedicated server.

The ship cannons' kept lay and the Shift snap into a gunport (2026-11-02) are compiled only, not yet seen in game: a
cannon let go staying laid, on a second screen and after the ship is loaded again (drawn there at once); the haul folding
its bearing into its facing (nothing moving on the hauler's screen, the brief swing on others), hauled and let go; the
snap on a moving ship, with the ports read live from the test ship's plan (0.7 by 0.65 m ports: the spot works out
about 0.9 m in from the hull's outside, the muzzle 0.55 m out past it), the deck ray, a cabin window, a gamepad, and a
port with a cannon already in it.

The dockside decorations (2026-11-02) are compiled only, not yet seen in game: the eight models, materials, metal shine
and icons; placing each (the placing box), removing each with the hammer (refund, `m_fragmentRoots` null) and breaking
one; the beacon's fire at its basket (the brazier's flames, light, smoke and sound moved off its bowl, never seen: their
height and size in the 0.6 m basket, the embers glowing only while lit, rain and wind, its fuel by hand, its hover), and
the vane's turn to the wind (the sign, the easing) on two screens.

The 26 dockside decorations of set 2 (2026-11-03) are compiled only (no warnings; every bundle embedded; the game's
`fire_pit` fire, `piece_cauldron`'s steam, `sfx_fader_bell` and the layers read from the running game through DevBridge,
read only; the bundles read back clean by the workshop's `verify_bundle.py`), not yet seen in game: the 26 models,
materials, metal shine and icons; placing each (the wall pieces aimed at a wall, hung flush at the aimed height; the
gangplank against a dock; the pilings, fenders and anchor in shallow water), removing each with the hammer (the shavings
by their flat box, the bell by its posts or its bell) and breaking one; the tar pot's and steam box's fires (their size
under the cauldron and the kettle, the light, the crackle, the steam's size and rise at the pipe), the lantern pole lit
at dusk and dark at dawn on two screens, seated over a dock's piling (by hand, the ghost snapping and losing its cairn;
and by the Auto-decorate tool): the post on the piling's axis, the trimmed foot's look, the lamp over the deck toward
the middle, the curb cut round it, no cairn on a second screen or its box on a dedicated server; the mooring post flush
with the deck's side over its piling, the bell's swing (its sign and size) and the Fader's bell pitched up as a
signal bell's sound, heard by a second player, the cooldown, and nothing made on a dedicated server.

The Auto-decorate tool (2026-11-03, reworked into scenes and quay furniture the same day) is compiled, its patch targets
checked offline and its layout checked offline only (`Decorate/DECORATE.md`, "Checked offline": four synthetic places
laid out and rendered top down), never run in game (`Decorate/DECORATE.md`, "Not checked yet"): the tool and its icon,
the plain wheel zooming and Alt + wheel owned beside the Dock tool's own, the square up to 64 m, N, [ ], Esc and Ctrl +
Z, the reading's real time on a 64 m area, the reading on vanilla floors, the Dock tool's docks, walls, slopes, beaches
and paths, the keep-clear sides of stations and chests, every scene's look with the real models, the quay against real
curbs, the previews, the cost line, placing in a scene's order, Shift's partial placing, the undo's refunds, two players
and a dedicated server; and the mooring post and stone anchor placed by hand at the waterline and in shallow water.

The ammunition piles (2026-11-02) are compiled only, not yet seen in game: the models, icons and fill steps (their
bundles not yet embedded: the wood chest's look until they are), the item filter by every route (dragging both ways,
shift-click, placing stacks, another mod's quick stack), building one on land and on a launched ship's deck, the
captain's loads taking from piles his game owns and from piles another player or a dedicated server owns (the ask,
the answer, the 1.5 s fallback to his pack, a late answer going into his pack), and a pile on another ship left alone.

The cargo crane and its crate (2026-11-02) were never run in game, as the Asset Lab bench or here (its boom slides
8.5 m since that day). The storage crates on its hook, the rope sling and the ship hand-off (2026-11-02) are compiled
only (`Crane/CRANE.md`, "Not checked yet"). The remodelled crane with its works (2026-11-03: both bundles read back
against the workshop's contract) and the operator's hands on its controls are compiled only, not yet seen in Unity or in
game: the gears meshing as they turn, the levers' and latch's signs, the hands on the grips (the crank's low handle, the
45° bow), the crank at about half a turn a second (the step-up of 2026-11-03), a second player watching. The storage crates (2026-11-02) are compiled only, not yet seen in game: the models and icons, the lid's swing (seen by
a second player), building one on land and on a launched ship's deck, sailing with one full, removing and breaking one; the slatted crates' marks (each crate its own, the same on every screen, the composite against `seed.py`).

Crates on the game's cart, the cart's storage closed and crates breaking with their heaps (2026-11-03) are compiled only
(no warnings; the cart's colliders, storage box and mass numbers and the crates' boxes read from the running game through
DevBridge, read only; the game's classes decompiled for the patch targets); none of it seen in game (`Crane/CRANE.md`,
"Not checked yet", has the list: the bed measured at runtime, lowering and the drop onto the bed, riding a pulled cart on
two screens and for a late joiner, the pull and tipping with two large crates, hover, E and Shift+E through the storage
box, the crane lifting off, a cart removed or unloaded with crates on it, the old storage's refusals, the mass; the
fall, the break's effects, the spill's spots and the heaps' look).

The bronze ship cannon and stone shot (2026-10-26) are compiled only, not yet seen in game: the bronze and fine wood
looks, the stone material on the ball, its icon and the shot in flight, the hammer showing it alone. The ship cannons (2026-10-26) were tried in game as the AssetLab Cannons bench (`AL_` names, built anywhere) and
checked offline there (`Cannons/CANNONS.md`); as Broadside's (`BS_` names, built only on a launched ship's deck, no body
of their own, the building rule refusing every other piece aboard) they are compiled only, not yet run in game.

Never run in game as its own mod (built 2026-10-24); the prototype's pieces were tested in AssetLab, most of them not
yet in game. The Build ship camera and the BuildCamera library (2026-10-24) are built and untested. The saved ships
in the hammer, their cost and launched ships came back from the prototype the same day, untested as Broadside: the
entries, the ghost on the water, the cost split between the build menu and the click, the ship afloat and sailing,
the helmsman at a tiller with the LimbIk library, hatches on a ship, and a dedicated server skipping the drawn parts.
Railings, ladders, masts and sails priced (2026-10-25), built and not yet seen in game. Undo and redo on the dock
(2026-10-25) built, not yet tried in game. The table's workshop model
(2026-10-25) is built in and not yet seen in game: its look in the workbench material, placing it, removing it with the
hammer and breaking it (`m_fragmentRoots` null, every wear state the model). The dock waterline (2026-10-25) is
checked offline only (its line against a heave and pitch run of `KwShipHydro`'s force law, its band against the
stations), not yet seen in game. Sailing (2026-10-25: the anchor windlass and mooring, the ship pins, cargo weight,
the tier perks and the helm's card) is built and checked offline only (the mooring law in a 2D ride, the most load of
the saved Medium and Pirate_ship hulls, the perk tables, the patch targets), not yet seen in game. The anchor led
overboard (2026-10-25) is checked offline only (the saved Pirate_ship with a windlass at five places, Medium at three
and the user's bubba at the place it was saved with and three more, inside its castle too: the lead by the mod's own code, then the
cable every 0.02 m and the anchor's mesh against every part's own mesh; renders from outside and from the deck), not
yet seen in game: the dock's re-plan as pieces are added, the fairlead's looks, the hover, a launched ship lying to a
fairlead off the bow. Its lead straight out from the drum and the rope coil (2026-10-25, the user's report) are
checked the same way on the user's live dock (read through DevBridge), Pirate_ship (eight places), Medium (four) and
bubba: the place chosen, no deck lead where a straight one is clear, the cable clear of every part and of the coil, the
let-go cable plumb past the keel, the coil 9 mm or more from the flanges and frame; not yet seen in game. The lead from a
cabin's roof and the lead straight out abeam (2026-11-03, the user's report on the ready-made Wayfinder: "a cabin" was in
the way of the windlass on its forecastle roof, so its anchor was let go from the stem head) are checked the same way
offline: the five ready-made ships with a windlass on a forecastle roof all lead over the roof railing on the windlass's
side, 0.2 to 0.55 m forward of it, the Hearth Barge's on deck unchanged; the Wayfinder's forecastle roof at 100 places and
turns, each over its nearest side (a windlass standing over the railing still runs its cable through its own cheek, as
on the sheer); the abeam lead forced at five places; 1,420 places on the decks of Pirate_ship,
Medium, bubba, the Hearth Barge and the Wayfinder unchanged wherever a clear lead was found before. Not yet seen in game:
the fairlead on a roof railing, the dock's hover for an abeam lead, a launched ship riding to it. Holes, flooding,
bailing and the hold's water (2026-10-25) are checked offline only (the part map, the damage rule, the hole text, the
flood level, sinking times and the roll with the water sloshing on the saved Medium and Pirate_ship hulls; the
compartments the same day: trim with end and midships holes, flooded evenly, list, slosh, sinking times), not yet
seen in game: the hole and water looks, its ends at the bulkheads, B in the hold, mending with the hammer. The mask at
the sea's real surface, the hold's water in the sea's material and the sea taking over a flooded or sinking ship
(2026-10-26) are checked offline only (`ov_SK_harness` in the session's scratchpad, PROBLEMS.md "A sinking ship looked
dry below the sea"), not yet seen in game. Real holes (2026-10-26) are checked offline only
(`ov_DH_harness` in the session's scratchpad, the user's bubba and live Pirate_ship): see-through, nothing else opened,
mending, the hit mapping and the time a hit takes, in PROBLEMS.md; not yet seen in game: the cut look, the boxes'
gaps against the game's projectiles, a hammer's mend aimed at a hole's edge. Hull boxes on the planking's face
(2026-10-26) are checked offline only (`ov_HC_harness`, PROBLEMS.md "Shots between two holes passed through"); not yet
seen in game: walking the holds and cabins, the camera inside, the physics' cost of the larger box count. Ships floating level (2026-10-25: the weight over the centre of buoyancy, slices
shaped at their middle) are checked offline only (heave and pitch runs of the saved Medium, Pirate_ship and shared
Medium_Ship hulls and two synthetic ones, both ways round), not yet seen in game. The
table's figures panel and building back longer, wider or scaled (2026-10-25) are checked offline only (the figures
and every reshape of the saved Medium, Pirate_ship and shared Medium_Ship blueprints and a hull laid keel end to keel
end: parts read again, limits refused, caps and rudders on their posts), not yet seen in game: the panel's place and
look beside the window, its boxes taking the keys, and a reshaped ship built on the dock. The Cabin tool's rework
(2026-10-25) is checked offline only (on the saved Pirate_ship: a midships cabin over two sections, the same drawn in,
a bow cabin the hull closes, a cabin on the flat stern's poop deck, a cabin on a cabin's roof, an old castle's text;
texts read back, refusals, edits, reshapes, costs, the railings each takes, the walls' boxes; the corner post rendered at
a cabin's front; the thicker posts of 2026-10-25 on the user's two stacked cabins: flush with the planking at both ends,
the ear over the raised side's end, the upper posts meeting the lower ring to ring, a shorter or drawn-in upper cabin, a
cabin inside the hull's flare; the fit of the user's report, 2026-10-25, on the user's stern cabin read live: left, right
and back insets of 0.3, 0.5 and 1 m, both sides, a cabin on a walkway cabin, midships, odd and unbuildable texts, the edit's
asked values, the old texts' meshes unchanged), not yet seen in game: the two clicks and the hover preview, the window, the railing taken and given
back by undo, the edit, the eyes under a low roof, the ship's boxes. Stacked cabins carried by an edit (2026-10-25) are
checked offline only (the user's two stacked stern cabins read live with their roof railings, and a third tier with a mast
and two ladders made on them: the lower raised and lowered, its left, right, front and back insets, a Shift edit, the
round trip back, a material-only edit, the removal set; every tier on its lower roof, nothing of one in the other, no wall
past the roof; rendered before and after), not yet seen in game: the preview of the moved stack and the hidden originals,
the parts replaced with two players, undo and redo of the edit and of a cabin removed with the hammer. The bowsprit and jibs, crow's
nests, fighting tops and pennants (2026-10-25) are checked offline only (mast texts old and new, the jib shear through
Unity's own quaternion maths, the jib cuts on many bowsprits, the foremast's pick, the platforms' meshes, the pennant's
shape, the pull and the costs), not yet seen in game: the sheared jib cloth and its bolt rope under a stretched parent,
the jibs' sheets tying on, the window's two pages, climbing the pegs (the boxes on `piece_nonsolid`), standing on a
launched ship's platforms and the pennant's colours (the bowsprit tool has its painted icon since the sail patterns).
The pennant bound to its staff (2026-11-03) is checked offline only (its compiled shape for a 5 and a 10 m mast, calm and
strongest: the hoist on the staff's face, the straight part, the droop from there; the lashings' depths), not yet seen in
game: the lashings round the staff, the cloth's colour against the sky with tangents and vertex colours.
Sail patterns (2026-10-25) are checked offline only (every sail and bowsprit text old and new, reshaped; the patterns
painted on the three cloths for square, triangle, gaff and a 55° jib, laid on the reefed cloths' geometry; a banner
from the game's own texture), not yet seen in game: reading the game's linen and banner textures back from the
graphics card, the colours under the game's light, the window's rows, the preview, the ghost and a player's picture. Editing parts (2026-10-25) is checked offline only (every kind's
values read from saved texts and written back unchanged, the windows filled from them, the changed-fields-only merge on
ribs, keels, decks, planking, ladders, masts and bowsprits, limits refused, the keel tool's open end against its body and
the deck tool's end against its middle), not yet seen in game: the windows on a part, the see-through preview of several
parts, the parts replaced with two players and on a dedicated server, a ward leaving parts out, undo and redo of an edit.
The painted
bands, the name board and the railing's shields (2026-10-25) are checked offline only (paint texts old and new, every
strake of the saved Pirate_ship's planking painted: faces out, 6 mm off the strake; the hooks along its railings; the
board's frame), not yet seen in game: the paint's colours over each tier's planks, the sign's text on the board (its
side and size), the shield's facing on its hook (read from the game's wall item stand, its +z taken as its front), and
hanging and taking shields on the dock and on a ship with two players. The level side strakes (2026-10-25) are checked
offline only (the saved Pirate_ship and Medium rendered before and after, their seams, a painted band, a castle's sides
and rays from inside flat sterns and the pirate ship's hold), not yet seen in game. The long planking textures and the
planks laid along the ship (2026-10-25) are checked offline only (the saved Pirate_ship and Medium: u at every shared
rib, in the blueprint's frame and laid out as on a dock far from the world's middle with headings off by a hair; the
painted bands' u on their strakes; side and bow quarter renders before and after), not yet seen in game: the textures
compressed on the card, the normal maps made from the reliefs, the paint looks read from the files again, a tier's
hitch when first worn, the cabins' walls on the long texture. The captain's
wheel and its shaft-and-gears steering gear (2026-10-25) are checked offline only (laid out by the mod's own code on
the user's ship, the saved bubba with its rudder on the stern keel's rudder point: one straight 23.3 m shaft, its wheel
at the place the live rudder had saved; the saved Pirate_ship with a wheel at ten places, bends round its main deck's
hatch and ladder, refused with the reason too low, off the hull and 36 m ahead; the Medium at three; the teeth meshing
within 0.3 mm at every helm, the texts read back; a cabin over the user's stern closing on the post with nothing of the
rudder inside it; renders from under the deck and from aft at helm 0 and full helm), not yet seen in game: the wheel's
look and hammer icon, its helm on the dock with the rudder and the shafts following it, the gear under a real deck,
the re-measure when a piece is placed or removed, the helmsman walked behind the wheel and his hands on its handles
on a launched ship, and two players. The wheel on a cabin's roof (2026-10-25) is checked offline only (the user's
live dock, two cabins stacked over the pointed stern: one straight climb through both up the stern's inside, a wheel on
either roof, off the centre line, at the back, refused at the roof's edge; a bulkhead back with its corner posts, a door
where the shaft went, doors and windows across it, a mast, a ladder and windlasses in the way, the back filled; every
gear vertex clear of the walls, hull, roofs, posts, frames and door leaves swung both ways at three helms, the teeth
meshing within 0.7 mm, the same gear in any piece order and on a launched ship, 653 deck wheels' texts unchanged; a
render inside the cabins), not yet seen in game: the ghost on a roof, the climb and brackets in the game's light, the
helmsman on a roof. One-click ladders,
railing post spacing and roof railings (2026-10-25) are checked offline only (a hatch's twenty spots in three sizes, the
0.25 m snap, the saved Pirate_ship's deck ends open or carried on, old and new railing texts with their posts and cost, the
railing edit, a roof railing on the Cabin tool's own roof outline with a ladder's gap, rendered once; the centring on the
saved bubba's castle with a doorway in its bulkhead, a second ladder, a window, a drawn-in left wall and a turned front
bulkhead: the spans, centre and quarter snaps, the refusals, no aim covering a doorway), not yet seen in
game: the aim's spot on an open hatch, the open-edge checks against real walls and floors, climbing an edge ladder, the
roof railing window and its preview, the gap and the ladder undone together. One-sided
railings and cabins taking only the side at the hull (2026-10-25) are checked offline only (the saved Pirate_ship's railing
texts old and one-sided, meshes, hooks, costs, reshapes, the edit's port and starboard, walkway cabins midships and on the
poop deck, a railing cut at a rib), not yet seen in game: the Sides row, the cut parts and their undo, a roof railing
going with its cabin. The Doorway and Window tools (2026-10-25) are built and compile, not yet seen in game: the
tools' aim rays and preview, partner doorways as one undo step, the leaves and E on the dock and on a moving ship (the
swing and its sound), flooding through an open port, walking through a cut doorway, and two players or a dedicated
server. Checked offline: round trips of 17 openings on the saved Pirate_ship and the closure ray check in PROBLEMS.md.
Their one-click rework (2026-10-25) is checked offline on the saved Pirate_ship (the type cycle, a gunport's sill and
spot, equal spacing from the type's, the last two placed and the nearest's neighbour, Shift, refusals at a rib and a deck,
the E fill along the port run with the ribs skipped, door widths and heights, an open doorway 3 m wide, centring beside a
door and a ladder, the doorway window's rows), not yet seen in game: the real ghost (its
materials, the part's own model hidden and shown again, its cost on a long hull), the wheel through `KwToolNotches` in
the build camera, the placement message. Rows on Shift and the row edit (2026-10-25) are checked offline on the saved
Pirate_ship and the user's bubba (rows of 1 to 5 gunports along each port side, moved off the ribs, and of doors, windows
and portholes on the cabins' walls: even spread, centring, as many as fit, the stretch aimed at beside a door, gaps through
a deck, the ghost's openings the ones built; a row's members, laid out again with another number, a wider type or filled
in) and the edit window's rows by shape, each row's change seen in the preview's meshes (a square made a rectangle on a
low cabin wall is refused, said in the note); not yet seen in game: Shift's row ghost on a long hull (its rebuild cost),
the wheel with Shift held, the Number row's window rebuilt, the leaves hung part open.
The openings' plank wood look, their true size on a curving hull, frames clear of the wall and leaves turning about
their pivots (2026-10-25) are checked offline only (PROBLEMS.md, "Wall through the frames, windows stretched on a
curving hull"), not yet seen in game: the plank wood under the game's light, a leaf's swing on its pivot (a door's hinge
knuckles ride with the door) and a launched ship's openings.
Railings back in the plank wood (2026-10-25) are checked offline (the user's hull and roof railings rendered in both
looks); the parts hidden while an edit's window is open, its real-look preview, and the railing tool's click on a railed
roof or on the hull under a railing (the stretch and side check run offline on the user's railing) are built and
compile, not yet seen in game. The Post cap tool (2026-10-25) is checked offline only (each style on the standard, the
saved bubba and Pirate_ship, a thin and a wide post; lengths 0.5, 1 and 2; texts, edits, cost, scaling; the
Pirate_ship's old dragon read as its new form; a render), not yet seen in game: the wheel's steps in the hammer and the
build camera, the solid ghost, the edit window on old and new caps, two players. The carved heads, lean and facing
(2026-10-25) are checked offline only (the bundle's own meshes read with UnityPy, warped by the mod's code on the standard,
bubba, Pirate_ship, Medium and a wide post: feet flush, lengths 0.5 to 2 moving the head whole, leans of ±35° turning the
head and its normals whole with the warp never folding, inboard turned half round; the scroll's and tail's curls moved
whole; texts old and new, the window's rows, Shift's changed keys, cost, scaling; a render with the tier tints), not yet
seen in game: the bundle loading, the tinted piece material and its normal map under the game's light, Ctrl + wheel in
the hammer and the build camera, a launched ship's heads. At length 0.5 with the full lean the long edge strips of a
mane or ridge down the neck's back shade up to about 30° off. The tool switch (2026-10-25) is checked
offline only (every prefab's own tool, the choice, the hints and panel lines; each tool against each part kind of the saved
bubba, Pirate_ship and Medium with the tools' rules as data), not yet seen in game: the hammer's tab, selection, ghost and
panel after a switch, the hint line, the sail and bowsprit windows opened from another tool. Breaking up a launched
ship (2026-10-26) is checked offline only (the saved bubba and Pirate_ship: the cost from the packed blueprint equal to
the paid one, every item in stacks within the game's sizes, 9 and 5 crates of the game's 2 by 2 `CargoCrate`, read from
the running game, laid along the hull 3.4 and 3.1 m apart, 40 crates in rows 1.4 m apart; the aboard check at ten
places, the onboard trigger as sized; the patch targets), not yet seen in game: the hover line and its key name, the
crates at the water's surface and on land, the wood breaking along the hull, the refusal, two players. Sails by kind
(2026-10-26) are checked offline only (each kind's table; the saved bubba, Pirate_ship and Medium's steady speeds at every
angle to the true wind, against the game's push, in full and half wind: square sails nothing within 60°, every run no
faster than before, 93 to 96% of it; each kind alone on the pirate's hull; the launched ship's step run in the plane,
its speed and leeway; the boom's and a jib's turns, the jib's luff kept on its stay; a render of the pirate's gaff swung
on a beam reach and close-hauled), not yet seen in game: the feel at the helm, the boom, lacing and sheet on a moving
ship, a gybe, the jibs' clews rising as they are sheeted out, the figures panel's smaller words on a long body, the card's
wind line, two players. Pieces built on a launched ship (2026-10-26) are checked offline only (`ov_SP_harness` in the
session's scratchpad: the pose maths round trip over 20,000 random ships and pieces, a piece kept on its deck point under
a ship sailing, turning, heeling and pitching for 10 s, a hit on the interpolated ship carried to where it is drawn, the
write thresholds, which pieces ride, the release rule; the patch targets of both mods; the game's ships' bodies read
from its bundle: `Interpolate`), not yet seen in game: the ghost on a moving deck, a piece placed under way, players
standing on riders, a chest opened and a cannon manned at sea, the ship reloaded and the world restarted with riders,
two players and a dedicated server, breaking up and sinking with riders aboard. Rig damage (2026-10-26) is checked
offline only (`ov_DMB_harness` in the session's scratchpad, 71 checks on the saved bubba and Pirate_ship: the rig read,
the marks' text, the section maths, lucky shots and how many a mast and a cap take, fastenings and droop on the cloth's
own points, holes' texture places against the cloth's UVs and the cut, the drive whole equal to the sail mix and less as
damaged, the rudder's blade left and its mesh cut, the look plan against the mod's own rig mesh, notched rings' areas,
mending and putting back, the fall's turn; renders `out/DMB_droop.png` and `out/DMB_fall.png` there), not yet seen in
game: the colliders against real cannonballs, the hole textures read back from the cloth, the droop in the wind, the
fall, its sounds and the ropes' whip, the cut looks in the ship materials, the hammer's hover and repair on the rig, a
reloaded ship with a mast down, two players and a dedicated server. The Wooden Repair Kit and the hammer's step-by-step
repair (2026-10-26) are checked offline only (`ov_RK_harness` in the session's scratchpad, on the saved bubba and
Pirate_ship rebuilt as launched ships: holes on planking above and below the waterline, a deck and a cabin's wall made by
the owner's rule; every ZDO text round trip; each hole aimed at through its middle from outside and inside and at its
rim, not past the margin or along the face; the holes below the waterline patched let in nothing in 20 s against 0.72 m³
unpatched, one patch stopping just its own hole's water; a patched hole widened by a hit losing its patch; the plan in
order and 14 and 12 clicks mending everything one thing each, the patches falling first, the fallen mast back for 20
wood and 62 deer hide, and 19 wood and 40 scale hide; the generated boards wound outward and covering every hole's
ragged outline from 0.12 to 0.45 m), not yet seen in game: the kit, its recipe and icon, the hover and E, the patch's
look and sounds, the patch falling, the regrowth, the bundle's model once embedded, two players and a dedicated server.
Ladders on a launched ship (2026-10-26) are checked offline only (`ov_LAD_harness` in the session's scratchpad: every
dock ladder of bubba and Pirate_ship planned again from the blueprint at the same top and length, the hatch ladders
exactly; a hatch and an edge ladder added, lengthened and removed through the packed blueprint on bubba, Pirate_ship and
Medium, a second peer's blueprint the same, only the ladder (and a roof railing's gap) redrawn, its foot on the floor, the
cost and refund netting to nothing; the ladder over the side moving off a ladder added where it hung), not yet seen in
game: the see-through ghost riding the ship, the hover's words, the length window and its Remove, the hammer's remove,
climbing a ladder added at sea, two players and a dedicated server.
Masts, bowsprits and post caps on a launched ship (2026-10-26) are checked offline only (`ov_RIG_harness` in the session's
scratchpad, 92 checks on the saved bubba, Pirate_ship and medium: a mast with a sail added on a deck and removed, a course
re-specced, the bowsprit shortened, lengthened, turned up and turned inboard, a cap removed and put back, Pirate_ship's old
dragon cap built again as the tool's, all through the edit's package and the packed blueprint; the second mast's notches
and hole kept on it, and the hammer's repair finding them, after the first is removed; a fallen foremast refused a change
and removed for only its jib; the sails' pull, sails by kind and jib power following; cost and refund netting to nothing; a
second peer's blueprint and every mast's rope ties the same; a removed mast's tombstone reading as no piece to the ties,
cost, sails and rig; 0.4 to 5 ms of plain work a mast edit, most of it tying its ropes), not yet seen in game: the windows
and ghosts on a moving ship,
the rig remade (fittings, looks, hit boxes, platforms) and the other masts re-tied a frame apart, the hammer's remove on a
mast, two players and a dedicated server.
Sea edits' core and railings at sea (2026-10-26) checked offline only (`ov_SEA_harness` in the session's scratchpad, 93
checks on bubba, Pirate_ship and medium: the railing a click on the planking would add is the one the dock laid there,
roof sites match their railings, the edit's package, an owner and a second peer through three railing edits with every
mark, shield and cost checked, a break-up after them, the unpacking keeping every index; an owner's railing edit 1 to 5 ms
of plain work on bubba, a peer's 0.3 to 0.6 ms, the ladder over the side 11 to 27 ms a frame later); not yet seen in game:
the hover ghost and windows on a moving ship, a railing's look, boxes and shield hooks redrawn, the shadow made again, the
hammer's remove and its near miss, two players and a dedicated server.
Doors and windows on a launched ship (2026-10-26) are checked offline only (`ov_OPN_harness` in the session's scratchpad,
277 checks on bubba, Pirate_ship and medium: aimed from outside in the ship's frame, a gunport, a Shift row of portholes,
a door in a cabin's wall or the planking and a doorway through a cabin's raised side placed, edited, Shift-edited and
filled in through the edit's package, the owner's check (moved, reshaped or removed parts refused) and a second peer
numbering and flooding the same; rays through new openings pass the part's boxes, through filled-in ones are stopped;
states kept with their openings; holes in an opening's place dropped with their patches, the others kept; the cost the
frames', covers' and doors'; plain work a part 0.5 to 11 ms of boxes, 3 to 36 ms of look data in .NET 8 (more with more
openings on the part), 1 to 8 ms numbering the openings); not yet seen in game: the parts drawn alone and their ghost
hiding one, a part's look and boxes replaced and its holes cut again, the leaves renumbered, the hammer's remove on a
window, two players and a dedicated server.
The speed retune (2026-11-03) is checked offline only (`speed` harness in the session's scratchpad, the built DLL's
`KwShipStats.Of` and `KwBpHandling` on the 11 ready-made ships: the big, well-rigged Black Gull, Little Gull, Storm Petrel
and Wayfinder 95 to 103% of a karve's top speed under sail and 91 to 98% under oars, the small Fjord Skiff, Fjord Wasp
and Skerry Sprite 112 to 114%, the Hearth Barge 91%, the same hulls with only their aft mast 48 to 78%); not yet seen in
game: a launched ship's speed at the helm, the panel's and the table's figures, the turning circle at the new speeds.
No `thunderstore/icon.png` yet, and no wiki pages. The words are English in the code: the Translations library is not
used yet.
