# CLAUDE.md - ValheimModLibs

Shared libraries for Valheim BepInEx mods, extracted from Elite Creatures Reborn, the reference consumer (`../EliteCreaturesReborn`, 2026-09-12). FeastMaster, Lockstep, OpenKeep, PackPanel and ShipConfig consume them as well.

## Layout

- `Directory.Build.props`: net48, nullable, game and BepInEx paths. All projects inherit it.
- `Charter/`: our own server-to-player configuration binding, written clean-room from `Charter/SPEC.md`. `Charter` (the per-mod object: `Clause`, `Binding`, `IsBound`, `IsAuthor`, `MayAmend`, `IsSteward`, `Install`), `Clause<T>` (a registered ConfigEntry with `AuthorValue`/`OwnValue`), `Article<T>` (a pushed value that is not an entry: `Assign`, `Changed`; ordinary articles travel only while bound, `standing: true` ones always). Internals, one class each: `Ledger` (registration), `PushBody`/`Parcel`/`Fragmenter`/`FragmentAssembler` (wire; a `Parcel` is a body serialised and compressed once and shared by every peer that gets it), `Publisher`/`Courier` (author side), `Receiver` (player side), `ChangeRouter` (what an entry edit means on each side), `Amendments` (steward edits), `Stewardship` (admin list), `ReadOnlyTags` (configuration manager tag), `Family`/`FamilyEntry`/`FamilyCheck`/`FamilyRpc` (the one-screen join check across all our mods), `RefusalScreen`, `ConsoleCommands` (`charter`), `GameHooks`/`Ticker`. See `Charter/README.md` for the decisions.
- `BundlePrefabs/`: a mod's own models in the game. `EmbeddedBundle.Load(assembly, name)` loads the embedded
  `<name>.windows` / `<name>.linux` asset bundle for the running platform (dedicated servers run the Linux player);
  `PrefabBench.Copy(prefab, name)` makes an inactive copy (no Awake, no ZDO) to build on; `NetPrefabs.OnSceneAwake` /
  `Register` add prefabs to ZNetScene after its Awake on every peer; `ItemPrefabs.Register` keeps item prefabs in every
  ObjectDB; `GameMaterials.Borrow` / `Apply` dress a model in the game's own materials, so no game texture ships in a
  bundle (`Borrow` takes the first mesh renderer's material: game items keep their sparkle, a particle renderer, on the
  root, and borrowing it made runes see-through; `anyRenderer: true` for an effect that wants a particle material); `GameMaterials.Dress(game, placeholder)` is a copy of a game material wearing a placeholder's own baked
  albedo and normal map, and `GameMaterials.Plain` strips the game maps that fit only the game model's UVs;
  `ModelBounds.In(model, space)` measures an inactive model's meshes; `CreatureBody.Wear` puts a workshop body made on
  a game skeleton onto a copy of that creature; `BundleEffects` dresses a workshop particle effect in the game's
  particle shaders and `EffectTint` recolours any effect copy; `SfxPrefabs` makes a mod's sound prefab from a game
  one with the bundle's clips (or the game's own clips at other settings). Bundles come from `../../ValheimAssets`.
  Consumers: EliteCrafting (the rune tablets), EliteCreaturesPack (the crypt mimic, the greydwarf slinger, the rime giant, the kraken and its loot),
  PackPanel.
- `LocalEffects/`: `LocalEffect.Attach(prefab, parent, position, endless, density)`, `Flash`, `FlashWhole`,
  `FlashScaled` (every part resized by its own numbers, `ScaleParts`, whatever its scaling mode), `Sound` and
  `SoundOnly` (an effect's own sound at a volume, nothing of it drawn) make local
  copies of the game's effect prefabs: instantiated with `ZNetView.m_forceDisableInit` (never ghost init,
  which registers a ZDO that ZNetScene then spawns as a networked copy on every peer), `Aoe`, `Projectile`,
  `ZSyncTransform` and `ZNetView` removed, colliders off; `density` 0 to 1 thins particles and dims lights, 0 spawns
  nothing, sounds are never thinned (`CloneParts` does the making and stripping); every call makes nothing on a dedicated
  server; spent one-shot bursts whose parts all restart when shown again (particles, renderers, plain meshes and
  lights, a root timer) are kept per prefab, sizing and density and reused (`BurstPool`, `PooledBurst`; radius and scale
  rounded to a 4 % ladder and density to 0.05 first, `BurstSizes`, so continuous radii share kinds; at most 8 per kind
  and 48 in all, the kind used longest ago dropped first), the rest are made and destroyed as before. Consumers: EliteCreaturesReborn
  (its `CosmeticClone` passes the player's `Effect density`), EliteCreaturesPack (the Rime Giant's ice and avalanche).
- `PlayerGrid/`: PackPanel's published grid. `GridContract` (`Key` = `PackPanel.mainGrid`, `Write(player, width,
  mainRows, blockedCells)`, `Clear`, `TryParse`) is the one definition of the `width|rows|blocked` custom data value;
  `PackPanelLink` finds PackPanel by GUID in the chainloader (`Present`, `LaysOutInventory` = loaded and `1. Inventory /
  Enabled` on, `Entry<T>` for its config entries); `PackPanelGrid` reads the key only while `LaysOutInventory`
  (`TryRead`, `InSlot`, `BlockedCells`, and `TryMainRows`, which is false when PackPanel is on but the key cannot be read,
  for callers that must hold back rather than touch a slot). Consumer: EliteCreaturesReborn (Thieving). PackPanel's
  `Layout/GridContract` and OpenKeep's `Core/PackPanelGrid` and `Core/PackPanelLink` are the same code and are to move
  onto it.
- `EliteCraftingLink/`: EliteCrafting's public API (`EliteCrafting.Api.EliteCraftingApi`, spec in
  `EliteCrafting/features/api.md`) bound by reflection, so a mod never references EliteCrafting. `ApiBinding` finds the
  plugin by GUID (`com.EliteCrafting`) in the chainloader, the type by name in its assembly and checks
  `GetApiVersion()` against `Required` (1); while BepInEx is still loading plugins it looks again on every call, once
  found (or found too old), or once the plugins have loaded without it (`FejdStartup` or `ZNet` exists), the answer is
  kept, so an absent EliteCrafting costs one flag test per call. `Endpoint<T>` binds one endpoint as a typed delegate
  (`Delegate.CreateDelegate`, by name, parameter types and return type; a missing one is logged once and stays null) and
  `Safe.Call` answers false, null or 0 when it is unbound or throws. The wrappers, by api.md section: `CraftingLink`
  (`Guid`, `Present`, `ApiVersion`, `PluginVersion`, `HasEndpoint`, `EndpointNames`), `CraftingClasses`,
  `CraftingInscriptions`, `CraftingItems`, `CraftingHooks`. Delegates handed in (classifiers, providers, filters,
  listeners) use game and BCL types only and pass through unchanged. Game types appear only in signatures
  (`ItemDrop.ItemData`, `Player`). A consumer loads after EliteCrafting (soft `BepInDependency` on `CraftingLink.Guid`)
  and registers the same things on every peer. Consumers: PackPanel (backpack class, Deep Pockets, worn
  pack provider) and EliteCreaturesPack (item levels, creature loot).
- `EliteCreaturesLink/`: Elite Creatures Reborn's public API (`EliteCreaturesReborn.Api.EliteCreaturesApi`, spec in
  `EliteCreaturesReborn/features/api.md`) bound by reflection, the same pattern as `EliteCraftingLink`: `ApiBinding`
  finds the plugin by GUID (`gglasgow.elitecreaturesreborn`) in the chainloader, the type by name and checks
  `GetApiVersion()` against `Required` (1); `Endpoint<T>` binds each endpoint as a typed delegate and `Safe.Call` /
  `Safe.Run` answer false, null or an empty array when it is unbound or throws. The wrappers: `EliteLink` (`Guid`,
  `Present`, `ApiVersion`, `PluginVersion`, `HasEndpoint`, `EndpointNames`) and `EliteTraits` (`MutationNames`,
  `AspectNames`, and per creature prefab `SetMutations`, `SetAspects`, `SetPortalAttacks`, `SetSummons`, `Clear`, each
  answering the problems ECR found). Only BCL types cross. A consumer loads after ECR (soft `BepInDependency` on
  `EliteLink.Guid`) and registers the same things on every peer. Consumer: EliteCreaturesPack (custom creatures'
  mutations and aspects).
- `Hotkeys/`: a mod's hotkeys read one way. `Hotkey.Pressed(entry)` (main key down this frame; with modifiers all of
  them held and no other Shift/Ctrl/Alt, other keys such as W allowed; a single key only with no Shift/Ctrl/Alt held),
  `Hotkey.Held(entry)`, `Hotkey.KeyHeld(key)` (Shift/Ctrl/Alt through the game's `ZInput`, which lets go of keys on
  focus loss; Unity's old `Input` kept Alt stuck after Alt + Tab), `Typing.Active` (chat focus, console, the game's text input, a selected `InputField` or
  `TMP_InputField`, or a window the mod registered with `Typing.AddWindow`, such as its YAML editor),
  `KeyNames.Short(shortcut)` (a key cap's text: `Z`, `Shift+Z`, `Ctrl+1`). Where a key works
  stays the mod's call. Consumer: PackPanel (Food Key, Mead Key); OpenKeep's `Core/Keys` is the same rules and is to
  move onto it.
- `WindowInput/`: a mod's own window treated like one of the game's while open. `GameWindow.Install(harmony)` (once;
  the patches go in once per merged copy, by hand, no attributes, so `PatchAll` never picks them up),
  `GameWindow.Add(isOpen, close)`, `AnyOpen`, `CloseOpen()`. While one is open: postfix `Player.TakeInput` false (no
  attacks, blocks, hotbar), postfix `PlayerController.InInventoryEtc` true (no mouse look), postfix
  `GameCamera.UpdateMouseCapture` (cursor shown and free unless the menu is up), postfix `ZInput.GetMouseScrollWheel`
  0 (no zoom; UI scroll views read the wheel themselves), prefix `Menu.Update` (Esc closes the window instead of
  opening the menu). Walking stays possible. Consumer: EliteCreaturesReborn (the death recap window); EarthWright's
  `Preview/PanelInputPatches` is the same rules and is to move onto it.
- `HaloRing/`: a radial ring a mod opens itself (taken out of the HaloMenu mod on 2026-11-02; the mod itself was then deleted the same day, so EliteEquipment is the only consumer). `HaloRingMenu.Install(harmony)`
  (once, the mod's own Harmony: this copy's WindowInput window), `new HaloRingMenu(owner, name, report)` (its canvas
  `"<owner> Ring [<name>]"`), `Style` (`HaloRingStyle`: radii, gap, start angle, dead zone, icons, UI scale, hover look,
  colours, centre label, gamepad stick; the retired HaloMenu's look by default; `TopFirst(n)`), `Open(items, segmentCount)`
  (`HaloRingItem`: id, label, icon, `Sublabel`, `Enabled`/`IsEnabled` asked every frame, `Tag`; segment 0 at the start
  angle, counter-clockwise, a null an empty segment; false when a game screen is up or another mod's ring is open),
  `Tick` once a frame while open (or its steps `CloseIfBlocked`, `CloseOnEscape`, `Track`), `Release(refuseDisabled)`
  (`HaloRingPick`: Picked, Refused with a shake and still open, Cancelled), `Cancel`, events `Cancelled` and
  `HighlightChanged`, `Blocked`, `HoldUntilReleased(button)`. The direction of the mouse from the screen centre, or of
  the stick, picks (past the rim too), with a 2 degree band against flicker; the hovered segment grows and brightens
  with a rim and its name and sublabel in the middle; a disabled one dims. While open: the cursor free (saved and put
  back), WindowInput holds attacks, hotbar and mouse look (walking stays), Esc cancels, the inventory, map, console,
  chat, text input, menu or death cancel. No config or keys inside. One ring open at a time per copy; across copies
  each leaves a `Func<bool>` check of its rings in the `AppDomain` slot `HaloRing.openRing`, asked by the next opener
  (nothing else shared). Internals: `OpenRings`, `Layout/` (`RingGeometry`, `RingLayout`, `SegmentGeometry`),
  `Rendering/` (`RingView`, `SegmentView`, `WedgeGraphic`, `HoverLook`, `RingUi`), `Pointing/` (`SelectionMath`,
  `HysteresisSelector`, `RingPointer`, `RingSlots`, `BlockingUi`, `CursorHold`, `GameUiScale`). Depends on WindowInput
  (merge both). Consumers: EliteEquipment (the casters' spell ring, right
  mouse held).
- `AreaLoading/`: arriving somewhere far, quicker. `AreaLoader.Install(harmony, report)` (once; two postfixes by name,
  `ZoneSystem.Update` and `ZNetScene.CreateDestroyObjects`, once per merged copy, no attributes) and
  `AreaLoader.When(busy)`: while a registered reason holds (on a connected, non-dedicated machine) the land around the
  player loads at 20 ms of the private `CreateLocalZones` per frame and the listed objects (`m_tempCurrentObjects`,
  read by reflection) are created at 15 ms per run through the game's `CreateObject` in its `ZDOCompare` order, only
  in zones whose land is in. `AreaSettle.Settled(point)`: on a server's client, the ZDOs in the point's 3x3 sectors
  (their count, the XOR of their ids and the sum of their data revisions) unchanged for 0.5 s, looked at every 0.1 s
  (callers ask every physics step). `QuickWait.Seconds/Speed/MapDistance`: waits that grow with distance, run as faster
  timers. Each mod's copy hurries only for its own reasons. Consumers: Wayfare (portal jumps), OpenKeep (respawns);
  moved out of OpenKeep's Homestead on 2026-10-04 when its quick portals went to Wayfare.
- `MapClicks/`: a click on a mod's own icon on the large map that leaves the game's pins working under it.
  `IconClick.Install(harmony)` (once; a prefix on `Minimap.OnMapDblClick` and a postfix on `Minimap.Update`, once per
  merged copy, by name, no attributes), `IconClick.Hold(action)` (from a left click on the icon: the action runs
  once the game's 0.3 s double click window has passed, and a double click drops it so the game places a pin there;
  it runs on a later frame, so it checks its own state again), `IconClick.PinUnderPointer(map)` (one of the player's
  placed pins under the pointer, as the game's private `GetClosestPin` within `PinInteractRadius` finds it: a right
  click on the icon lets the game remove it first), `IconClick.Drop()`. Consumers: Wayfare (portal icons while
  choosing a destination), OpenKeep (bed icons during the choice of bed).
- `RecipeCounts/`: starred eggs count for recipes. `AnyQuality.Install(harmony)` (once; a prefix and finalizer on the
  private `Player.HaveRequirementItems` by name and a prefix on `Inventory.CountItems`, once per merged copy, no
  attributes): while the game checks a recipe that needs every ingredient, `CountItems(name, 1)` for an item whose
  maximum quality is 1 counts every quality (the game counts each quality from 1 to the maximum and keeps the largest,
  so an egg carrying its starred hen's level never counted; paying takes any quality). Whether a name is single-quality
  is learned from the first item seen. Consumers: EliteCreaturesReborn, GrindstoneSkills (which had it as its own
  `Stars/IngredientCounting` for its star items only, so eggs counted only with Husbandry on).
- `Translations/`: a mod's player-facing words in the game's language. `Lang.Install(harmony, assembly, modName, log)`
  (once, after `PatchAll`; one postfix on `Localization.SetupLanguage(string)` by hand, once per merged copy) loads the
  embedded `<modName>.translations.English*.yml` (`WordSources`, flat maps read by `WordFile`); on every language setup
  the language's words are built from the embedded `<Language>*.yml`, then `<modName>.translations.<Language>.yml` under
  `BepInEx/plugins` and in `BepInEx/config` (each replacing the one before key by key; a loose English file replaces the
  shipped English, for a translation mod that writes into the game's English) and written into the game's private
  `m_translations` with its `m_cache` emptied (`GameTable`, by reflection). `Get`, `Format` (`$1`..`$n`), `Token`, `Has`,
  `Add`, `Language`, `Version`, `Changed`. `LangWire.Message(key, values)` / `Read(text)`: text for another peer as a
  key and values (unit separator), read in the receiver's language. Consumers: EliteCreaturesReborn, EliteCreaturesPack,
  GrindstoneSkills, OpenKeep, PackPanel, EarthWright, Wayfare, EliteEquipment, EliteBuildingPieces, Hearthhold, Party,
  ShipConfig, Lockstep, FeastMaster.
- `BlueprintShelf/`: a mod's blueprints in a window in the game's own panel look (OpenKeep's Blueprint Bench window,
  moved here on 2026-10-23). `Shelf.Create(settings, harmony)` on every machine (once per shelf; the patches go in once
  per merged copy, by hand: a postfix on the private `ZNet.Awake` registers each shelf's RPCs on every new network's
  table, and now when one is up; a prefix and postfix on the private `ConnectPanel.Update` keep the F2 panels as they
  were while a window is open, through `ConnectPanelHold` (public, OpenKeep's F2 rename uses it too: every
  `ConnectPanel` field holding a GameObject or component named `*root`, found once by reflection; Valheim 1.0.30
  replaced `m_root` with `m_connectRoot` and `m_performanceRoot`, and the direct read threw every frame, GitHub #46;
  with none found the method is not patched); WindowInput's), then `shelf.Open(station)` after the host's own checks; `IsOpen`,
  `Close`, `Station`, `Folder` and `PickedFiles` (the player's side), `Confirm` (the game's yes / no box), `Say` (top
  left). A hidden `ShelfTicker` ticks every shelf each frame (off on a dedicated server). The host gives everything of
  its own in `ShelfSettings`: `Name` (log), `CanvasName`, `RpcPrefix` (+ `List`, `Listing`, `Put`, `PutDone`, `Get`,
  `File`, `Remove`, `Move`, `MakeFolder`, `Say`, `Changed`), `PoolFolder` (the server's
  `BepInEx/config/<PoolFolder>/<world>/<name>_<character id>/**`, empty folders kept), `Extension`, `Files` (the
  player's side: `IShelfFiles`, or `ShelfFolder(root, extension, words, readable)` for a plain folder, with `Edited`
  for the host), `Words` (`ShelfWords`: `Key` maps a `ShelfWord` to the host's key, `Text` reads a key, by default the
  library's `ShelfEnglish`; `ShelfWords.English(own)` overrides some; a word the server sends travels as `$key` and is
  read only when it is one of the shelf's), `Limits` (`ShelfLimits`: 32 KB parts, 4 MB files, 64 parts, 250 a player,
  2 parts a frame, 3 takes at once, 30 s, names of 120), `Log`, `Enabled`, `Title`, `Icon` (null: the embedded
  folder, way up and blueprint PNGs, decoded by PlateColumn's `EmbeddedSprite`), `Accepts` (server: a JSON object by
  default), `Buttons` (`ShelfButton(word, enabled, run)`: a row under the two sides, the window 54 taller), `RenameKey`,
  `Reach`. `ShelfPrompt` is the game's name box. Inside: `ShelfWindow` + `ShelfUi` + `UiCopies` + `ButtonRow` (the
  window: copies of the crafting panel's wood, title, list, rows and buttons, PackPanel's timber shed), `PaneView` +
  `RowView` + `ListDrop` + `ShelfDrag` + `ShelfSelection` + `ShelfLine`/`IShelfPane`, `OwnPane` and `PoolPane` +
  `PoolEdits` (the two sides), `ShelfConfirm`, `ShelfPool` (the listing on a player's machine), `ShelfShare` /
  `ShelfTake` (files out and in, in parts), `ShelfRpc` (`GetServerPeerID` by name), `ShelfServer` + `ShelfRights`
  (`m_adminList`, `ListContainsId` by name) + `ShelfStore`, `ShelfZip` + `ShelfInbox`, `ShelfOwner` + `ShelfListing`,
  `ShelfPaths`, `ShelfFolderEdits`. Depends on WindowInput and PlateColumn (merge both). Consumers: OpenKeep (the
  Blueprint Bench: its own files over `BlueprintLibrary`, words `ok_bench_*` and `ok_bp_*`), Broadside (its
  ship blueprint table, `KW_Bench*`, `Broadside.Ships` / `Broadside.SharedShips`, four buttons of its own).
  OpenKeep's `BlueprintFiles` is the same rules as `ShelfFolderEdits` and is to move onto it.
- `BuildCamera/`: the local player's free build camera (made 2026-10-24 for Broadside from OpenKeep's section 11 build
  camera, which is the same rules and is to move onto it). `FreeCamera.Install(harmony)` (once; every patch by hand and
  by name, once per merged copy; nothing on a dedicated server; it returns the game members `GameTargets` could not find,
  and then patches nothing), `FreeCamera.Enter(player, CameraFlight)` / `Leave()` / `IsOut` / `IsOutFor` / `Flight` /
  `Position` / `Rotation`. `CameraFlight(ICameraBounds)` is one trip out, read every frame: `Speed`, `RunMultiplier`,
  `Reach` (metres from the camera along the game's 50 m build ray, asked with the player's own place distance still in
  the field), `Collide` (`CameraGround`: a 0.3 m sphere sweep and one slide against `terrain` and `static_solid`),
  `AboveGround` (terrain height, off for caves), `AboveWater` (`Floating.GetLiquidLevel` + 0.3 m, as the game camera),
  `EscapeLeaves`, `LeaveWhenHurt` (`Character.m_onDamaged`), `Stays`, `Ended(CameraEnd)`. Bounds: `BallBounds`,
  `SegmentBounds` (a capsule round a line), or the host's own `ICameraBounds.Clamp`. `CameraTool.Hold(player, accepts)`
  equips an accepted build tool from the inventory. Inside: `CameraTrip` (owner, flight, the game camera taken and its
  zoom, put back at the end; out only while its player is the local one, so a logout ends it), `CameraPose`,
  `CameraMotion` (`ZInput`: movement keys and left stick flat, Jump/Crouch and the triggers, Run), `CameraPatches`
  (prefix `GameCamera.GetCameraPosition`, postfix `GameCamera.UpdateListner`, prefix `LightLod.GetLightReferencePoint`,
  prefix `Player.SetMouseLook` and `Player.SetControls`, postfix `Player.Update`), `ReachPatches` + `CameraReach`
  (prefix at `Priority.First` and finalizer on `Player.PieceRayTest`, `RemovePiece`, `CopyPiece`,
  `UpdateWearNTearHover`: `m_maxPlaceDistance` lifted for the one call), `EscapePatch` (prefix at `Priority.First` on
  `Menu.Update`: Esc leaves only when nothing Esc closes was open this frame or the last, `TakeInput` being false for
  any mod's WindowInput window), `CameraMark` (an empty `BuildCamera_out` child under the game camera while out, so two
  mods' copies never fly at once), `GameAccess` (the private members by `AccessTools`). Consumer: Broadside (the
  blueprint table's Build ship camera, a capsule of 30 m round the dock's keel line).
- `LimbIk/`: two-bone IK for a character's limbs (made 2026-10-24 for Broadside's helmsman). `TwoBoneIk.Solve(upper,
  lower, end, target, hint)` bends a shoulder-elbow-hand (or hip-knee-foot) chain after the animator, in a `LateUpdate`:
  the law of cosines at the middle joint, the limb turned onto the target (as far as it stretches), then rolled about the
  root-to-end line so the middle joint points at the hint, a world point. A grip point off the end bone is reached by
  moving the target by the same offset, two passes. Pure Unity transforms, no game types and no Harmony. Consumers:
  Broadside (the helmsman's fists on a tiller's peg, `Helm/KwHelmArms`), Elite Creatures Pack (through MannedWeapons,
  and the hands on the Bone Crossbow and the greataxe's haft; its own copy `Core/TwoBoneIk` went on 2026-10-26).
- `MannedWeapons/`: a placed weapon a player mans with the use key, aims with the view and fires (made 2026-10-26 from
  the Bone Ballista; the AssetLab cannons, now Broadside's ship cannons, moved onto it the same day; `MannedWeapons/README.md` has the API and how the
  cannons use it). The mod derives its weapon's component from `MannedWeapon` (abstract; `Interactable`, `Hoverable`,
  `IDoodadController`) and gives it `Design` (`WeaponDesign(name, WeaponKeys(prefix))`: `Aim` = `WeaponArcs` (yaw limit
  each way, 180 all round; pitch; turn, tilt and view rates; the view's tilt; follow; write step; reach; stop at sea),
  `Reload` = `ReloadCycle(step seconds...)` (rest after a shot, ammo type, the step that takes it, whether letting go
  finishes a step or leaves it to run out), `Rest` = `WeaponRest(yaw, pitch)` (optional: a never-aimed weapon's lay, and
  with `Returns` (the default) the lay its owner turns it back to whenever nobody mans it, `RestLay`; `Returns = false`
  keeps the last operator's lay), `Body` = `OperatorBody` (feet and hands numbers, facing, `ElbowHint`),
  `Words` = `WeaponWords` (with `Unreachable`), `UseRange` (at most `MostUse`, 4.5 m: E works from anywhere within it,
  exactly where the hover offers it), `HolderRange` (from the stand point, at least `UseRange` + 0.5)), `FindFrame` (a
  `WeaponFrame`: yaw, pitch, stand point, grips) and `Shoot`; hooks `StandPoint`, `AimPivot`, `Kick`, `Steady` (the aim
  held still), `Draw`, `DrawAtRest`, `Pose` (an `OperatorPose`: lean, fist targets, hold), `Gripped`, `Released`,
  `FindAmmo`, `TakeAmmo`, `Free`, `Refusal` (why a player may not ask now), `OwnUse` (the use key taken for the weapon's
  own first), `ShootCalled`, `ShootOrdered`, `Buttons`, `HoverText(state, mine, takeable, barred)`; `Manned` (someone
  holds it, on any peer); `CallShot(player)`/`Callable` (a shot without an operator: the owner hands the ZDO to the
  caller, whose machine fires it); `OrderShot(player)`/`Orderable` (a shot whoever mans it: the owner decides, one its
  operator holds fired by his own trigger where he has it laid, any other a called shot; never twice); `GetPosition` is the stand point (the game's 5 m doodad reach measured from it). `MannedWeapon.Install(harmony)` (once; by hand and
  by name, once per merged copy: `Player.SetControls` prefix and postfix, `Player.SetMouseLook` postfix, the private
  `Character.UpdateRotation` prefix; returns the game members `GameTargets` could not find, and then patches nothing and
  no weapon can be manned), optional `InstallEscape` (a `Menu.Update` prefix at `Priority.First`: Esc lets go first).
  Inside: `WeaponHold` (the use key, `Barred`: too far, busy, the weapon's refusal or `OperatorReach`; the owner's grant
  with the ZDO handed over, the answer, the release; collisions off; never while sitting, steering or manning another),
  `WeaponHover` (E offered exactly where it works, the reach looked at four times a second), `WeaponCall` (the called
  shot, `_call`/`_called`, and the ordered shot, `_order`), `WeaponAim` (the operator's yaw from the view's, kept in the view's upright plane on a tilted
  base by `Bearing`, pitch on the crosshair's target from the plane the weapon stands on, written to the ZDO; turns the
  parts on every peer), `WeaponSight` (what the view's ray is on, past the weapon and its body; the pitch to a point),
  `ViewLimit` (the view held to the yaw arc and pace) + `ViewTilt` (`WeaponArcs.ViewTiltStops`, on by default: the
  view's tilt no faster than `TiltRate` and no further than the weapon can lay itself on the crosshair's target),
  `WeaponReload` (the steps, the trigger, a called shot, an ordered one, letting go), `OperatorReach` (public: what stops a player being
  brought to a spot: swimming, over 1.2 m up or 3 m down, something solid on the way round) + `QuickStep` (public: brought there in
  about a third of a second, round the weapon, in its space), `OperatorFeet` (the quick step first, then walk to the
  stand point by `m_moveDir`, settle, give up, face; in the weapon's own space), `OperatorHands` + `OperatorRig`/`OperatorArm` (lean and LimbIk fists after the animator, on every
  drawing peer; the lean only on a pose the animator wrote this frame, compared bit for bit), `WeaponState` (one read of
  the ZDO), `WeaponKeys` + `WeaponClock`, `WeaponShot` (`Launch`, `Hit`, optional `InstallPassThrough`: a
  `Projectile.OnHit` prefix letting a `FiredFrom` shot through its own body or weapon), `GameAccess` (the private look,
  movement, model, hand items and input by `AccessTools`), `Safe` (PatchGuard reports). Depends on LimbIk and PatchGuard
  (merge both). Consumers: Elite Creatures Pack (the Bone Ballista, `Ballista/`, keys `ecp_bal_*`) and Broadside's
  ship cannons (`Broadside/Broadside/Cannons/Arms`, `KwArm`, keys `bs_arm_*`; graduated from AssetLab on 2026-10-26).
- `PieceIcons/`: hammer icons rendered from pieces made at runtime (made 2026-12-25 for EliteBuildingPieces from Broadside's
  `Pieces/KwIcon*`, which stay there for now: they also cache saved ships' icons). `IconRenderer.RenderAll((prefab, behind)
  pairs, warn)` once after the prefabs are made, inside `ZNetScene.Awake` if need be; `IconRig` (the camera, on a layer the
  game leaves unnamed, from the front (-z) or behind), `IconSubject` (a copy of what draws), `IconLight` (the game's sun, fog
  and wetness set aside for the one render), `IconPicture` (alpha from a render on black and one on white).
- `StatusTemplates/`: a mod's own status effects (made 2026-10-25 from a dozen copies of the same code in five mods).
  `StatusTemplate<T>(name, setup, icon)`: `Get()` makes the template on first use (`StatusTemplate.Make<T>`: named,
  `HideFlags.DontUnloadUnusedAsset`, since every copy the game adds is a MemberwiseClone sharing its native object),
  runs `setup` once and asks `icon` again while the template has none; `On`/`Has`/`Add(character, resetTime)`/`Hold`/
  `Drop` (quiet) on a character's SEMan. `StatusTable.Register(harmony, template.Get, ...)` (postfixes on
  `ObjectDB.Awake` and `CopyOtherDB` by name, once per merged copy; the same delegate twice is one entry) puts effects
  that travel by name hash (hits, attack items) in every database on every peer; `Put(list, effect)` replaces a stale
  entry of the same name (an earlier load) and never adds twice. `GameIcons.Item(names)`/`Effect(hashes or names)`
  borrow the first icon the live database has. A local-only effect (a HUD icon, a mutation's aura) is never registered.
  Consumers: EliteCrafting, EliteCreaturesReborn, EliteCreaturesPack, GrindstoneSkills, EliteEquipment (`Make`/`Put`
  only, in its own `ObjectDB.Awake` prefix beside its items).
- `ConfigReload/`: single file. `ConfigReloader.Setup(config, log)` saves the .cfg and polls it every five seconds for edits (no FileSystemWatcher: Mono on Linux fed it with the mod's own reads). `HoldSaves(config)` first in Awake turns SaveOnConfigSet off until `Setup` (BepInEx rewrites the whole file on every Bind otherwise; SyncedConfiguration does it in its constructor), and a reload saves once, not once per changed entry.
- `ItemCopies/`: `Copies.Apply(prefabName, write)` and `Copies.ApplyAll(write)` call the mod's write for the prefab's `SharedData` and for every live copy of it (`ItemDrop.s_instances`, the local inventory, the player's foods, the open container; each object once); `Copies.Apply(prefabNames, write)` does several names in one walk (each `Apply` walks every prefab and live item, so batch changes rather than calling it per name); `Copies.HookSpawns(harmony, onCopy)` runs the callback for new copies (postfixes on `ItemDrop.Awake` and `Inventory.AddItem(ItemData)`, installed once per merged copy). `CopyScan` reaches the private game members by reflection, `SpawnHooks` keeps the callbacks.
- `PlateColumn/`: the stat readouts on the inventory's player panel (`InventoryGui.m_player`) as one column of small brown boxes. The column is one container, `PlateColumn_boxes`, a direct child of the panel right after its `Bkg` (drawn above the panel background), anchored to the panel's top-right corner with its pivot at its own top-left, at (`Column.Left` 8, -`Column.Top` 6), `Column.BoxSize` (64) wide; a `VerticalLayoutGroup` (spacing `Column.Spacing` 6, upper centre, children keep their size) stacks its active children in sibling order and a `ContentSizeFitter` makes it as tall as they are, so every copy only has to put the boxes in rank order and Unity closes the gap a hidden one leaves. A `SeatWatch` on the container (one an older copy made may carry a `ColumnWatch` too) runs every frame the column is shown: it re-lays the column out the frame any box is shown, hidden or resized (a box's root has no Graphic to tell the layout group), seats a known box of another mod when it appears and pins the seated boxes; the boxes it finds on the panel by name are kept (`PanelChild`) and looked up again only when the panel's children change, a kept one is destroyed or moved, or every half second (a box renamed after it was added), so a steady frame does no find by name. `Column.Arrange(gui)` (and `Column.Boxes(gui)`, which returns the container, null when the game's plates are missing) finds the game's armour and weight plates (walking up from `m_armor`/`m_weight` until the parent is the panel or the container), makes the container if needed, adopts every mod's box still a direct child of the panel (`PlateColumn_plate_*` made by an older copy, `OpenKeep_trash`) by moving the same objects in, seats the game's two plates (below), tips them, styles every member as a box (`BoxStyle`: 64x64, the largest child Image becomes `Skin.Box` sliced and stretched, the icon 30x30 at the top centre 6 px down, the text on a 22 px line 4 px above the bottom, 4 px in from each side, centred, TMP auto-size 10 to 16, no wrap; the game keeps writing its numbers into the same TMP objects), sorts members by rank into sibling order and lays out at once. `Column.Add(gui, PlateSpec)` makes (or finds) a mod's box, a copy of the restyled armour box (background, icon with the mod's sprite, optional emptied text) named `PlateColumn_plate_<rank:D4>_<id>` inside the container, tips it and re-arranges; the returned `Plate.Rect` is the box. Ranks: armour 100, weight 300; lower sits higher; `OpenKeep_trash` counts as 200. Each mod merges its own copy, so the scene is the only shared state. The game's plates never leave the panel: other mods find them there by name (`m_player.Find("Armor")`, `Find("Weight")`) to copy them or place their own boxes (Jewelcrafting, CurrencyPocket and OttoPay, TrashItems, Quick Stack Store Sort Trash Restock), and moving them into the container (OpenKeep 1.8.0 to 1.9.0, ECR 3.12.0 to 3.13.0, PackPanel 0.1.0 to 0.2.0) made Jewelcrafting's `InventoryGui.Awake` postfix throw, and with it every item drag and inventory close (GitHub #4, #5). Each gets a seat instead (`Seats`): an empty member `PlateColumn_plate_<rank:D4>_seat_<name>` with the plate's size and shown state, which the layout places, and the plate on the panel is pinned centre on centre over it and drawn after the container. Known copies other mods make of the armour box (`Guests`: `Jewelcrafting Synergy` 110, `Trash` 125, `CoinPocketUI` 200; only one with an `armor_icon` child) are seated the same way when they appear: moved, never restyled (TrashItems adds a clickable canvas to its can a frame later, which a restyle took for the background), stripped of the armour tip they copied, and their own override-sorting canvases lifted just above the inventory canvas (600; TrashItems' click layer sorts at 1 and otherwise loses every click to the column's clickable box backgrounds and PackPanel's stats panel). A plate an older copy moved into the container is moved back out. `Column.BoxesIn(boxes, list)` lists every box with each seat replaced by its plate, for a mod that dresses the boxes (PackPanel). The old `PlateColumn_mark_first`/`_last` markers are left alone and no longer made. `Skin` paints cached 9-slice sprites in code (no image files): `Skin.Panel` (dark line, bronze frame, dark line, #2E2014 fill at 0.94; radius 5, 32 px, border 8), `Skin.Cell` (#1F150D at 0.92, 1 px #5E4630; radius 4, 24 px, border 6), `Skin.Box` (#281B10 at 0.95, 2 px #7D5E3B; radius 5, 24 px, border 7), colours baked in (draw them white, sliced); `Skin.LabelColour` #D8C3A0 for captions. Every colour and shape is in `SkinPalette`. `EmbeddedSprite.Load(assembly, resource, name)` decodes an embedded PNG with mipmaps through the game's `ImageConversion.LoadImage`, found by reflection (its module targets netstandard 2.1, which net48 cannot reference). Tooltips are the library's own `PlateTip` (the game's `UITooltip` follows the mouse and cannot be pinned there): half a second after the pointer enters a box (anywhere on its background, which takes raycasts), `TipBox` shows an instance of `TipTemplate`: one copy, made once per session, of the game's inventory item tooltip prefab (`InventoryTooltip`, from the player grid's element prefab: a black 95% panel with Topic and Text) with a 2 px gold `Outline` border on the panel, kept under an inactive `DontDestroyOnLoad` holder (`PlateColumn_tiptemplates`) so it never wakes, made again if destroyed. `Column.DressTooltip(gui, tooltip)` hands the same template to one of the game's own `UITooltip`s as its `m_tooltipPrefab`, so a mod's tips elsewhere read like the boxes' while the game still shows and places them (another mod patching `UITooltip` can restyle those: in LocalTesting, with Epic Loot loaded, the skills panel's dressed tips came out as a black scroll box). `LinkTips.On(gui, text)` gives a TextMeshPro text tips on words: every `<link="id">` whose id got a topic and text through `Set` shows the same box 0.3 s after the pointer reaches the word, placed beside the word (`LinkBounds`: the link's characters on its first line) as a box's tip is beside its box, until the pointer leaves it; `Clear` before rewriting the text. It follows the pointer through UI pointer events (enter, move, exit), so it turns the text's `raycastTarget` on and needs no input API. A box tip is placed with its left edge 6 units right of the box, centred on the box's height, flipped left of the box or shifted vertically only to stay on screen; it never takes raycasts and goes when the pointer leaves or the panel closes. Another copy's tip is recognised by type name, and a `UITooltip` an older copy left on a box is removed on hover. `HudRow.Add(gui, PlateSpec)` puts a small copy of the restyled armour box (the mod's icon, an empty number line, no tooltip, no raycasts) in a column right of the minimap: the container `PlateColumn_hudboxes`, a child of `Minimap.m_smallRoot` (the framed square, which clips nothing; only its map child has a RectMask2D) anchored to its top-right corner, pivot top-left, `HudRow.Gap` (6) to the right, scaled `HudRow.Scale` (0.7), a top-left aligned `VerticalLayoutGroup` with a `ContentSizeFitter` and a `ColumnWatch`, sorted top to bottom by the same rank names; a row an older copy made (a `HorizontalLayoutGroup` under the map, ECR up to 3.13.3) is turned into the column when a newer copy looks it up. It hides with the small map. The game leaves the map only 40 units from the screen's right edge: PackPanel sizes the column (`HudRow.Container()`) and moves the map and the status effects left to make room. The mod writes its box's text itself (the game updates nothing there) and hides it with `SetActive(false)`. `HudRow.WeightIcon(gui)` is the game weight box's sprite. The column and the HUD row are PackPanel's look (the user's call, 2026-09-29: PackPanel is the inventory UI mod, OpenKeep and ECR add no UI of their own): `PackPanelOwner` finds PackPanel (`milkyteam.packpanel`) in BepInEx's chainloader on first use and reads its `1. Inventory / Enabled`; without it `Column.Active` is false, `Arrange`/`Boxes`/`Add` and `HudRow.Add` change nothing and return false or null, and the game's plates stay as the game draws them. Consumers: PackPanel (moves the container into its own stats panel beside the grid; the library places it only when it makes it, so the move holds), GrindstoneSkills (word tips in its skills panel's info pane, `LinkTips`), EliteCreaturesReborn (world tier, rank 400, only with PackPanel); in the HUD column PackPanel's armour (rank 100) and weight (rank 300) and ECR's world tier (rank 400). OpenKeep (since 1.11.0) uses only `DressTooltip` and `EmbeddedSprite`: its trash can is its own copy of the game's armour plate named `Trash`.
- `TraitSets/` is gone: no library of that name exists any more. Its only consumer, EliteCreaturesReborn, keeps its own
  `Traits/TraitStore` (a creature's traits to and from its ZDO, ECR's own keys) and `Traits/TraitRoller` (weighted rolls).
- `YamlConfig/`: `YamlModel` is the base a mod derives from (`Read(YamlNode root)`, `Verify()`; `Errors` reject the files, `Warnings` do not; `ReadGroups`/`ResolveGroups` via `YamlGroupTable` for the common `groups:` map). `YamlNode` is one value of the parsed tree: `Get` chains through missing keys, the typed `Try*` readers report with the YAML path, `WarnUnknownKeys` flags keys nobody asked for (`ErrorUnknownKeys` makes each one an error at its path; reporting lives in `YamlNodeReports`). For files of independent entries a model can opt in to `TrackLines` (each file parsed again for positions by `YamlLineIndex`: `YamlNode.Line`, and every message names its line), `CollectErrors(read)` (the errors raised inside are returned, not rejecting the files, so one entry is left out and the rest apply) and `CurrentFile` (the file being read); Elite Creatures Pack's custom creature files use all three. `YamlFileSet` describes one `Name*.yml` family (model factory, apply callback, default content, sync key, `SearchSubfolders`: the first search folder's subfolders at any depth too). `YamlFileHub` owns the sets: registration, one Charter `Article<List<string>>` per set for the server push, build and apply, write-back on the author, `HookGame` (load at menu or dedicated start, apply at first spawn). Its internals are split into `YamlFileStore` (discovery in the search folders, reading, default content, atomic write-back), `YamlFileWatcher` (five-second poll reload on a timer thread, handed to the main thread), `YamlGameHooks` (the three Harmony patches, installed once per assembly) and `YamlFileList` (the path/content list shape of the article). `YamlEditorWindow` is the IMGUI editor with live validation and save/apply/discard, drawn by a `YamlEditorHost` component that is enabled only while it is open (no always-on OnGUI; `SyncedConfiguration` adds one to the plugin's object). A model built to validate files being published is the one applied, so a load, reload or save parses the files once.
- `SyncedConfig/`: `SyncedConfiguration` facade over Charter, ConfigReload and YamlConfig; it hosts its `YamlEditor` on the plugin's object, so a mod has no OnGUI or Update for the editor.
- `PatchGuard/`: `Guard.Install(harmony, log, assembly)` records the mod's logger and assembly (it patches nothing and returns 0). `Guard.Run` / `Guard.Wrap` run an entry point and, when it throws, walk the exception's stack; when the mod assembly (or one of its root namespaces, from the trace text) is on it, the exception is logged under the mod's logger with the given context, then rethrown. `Guard.Report` only logs. `Profiler.Install` times every method the mod patched and reports the most expensive ones. Call Install last in Awake.

## Rules

- Public API changes must keep every consuming mod compiling (EliteCreaturesReborn, EliteCreaturesPack, FeastMaster, Lockstep, OpenKeep, PackPanel, ShipConfig, EarthWright). Build the mods after touching a library.
- Keep game coupling minimal and explicit. `YamlGameHooks` (behind `YamlFileHub.HookGame`), `ItemCopies`, `BundlePrefabs`, `LocalEffects`, `PlayerGrid`, `Hotkeys` (`Chat`, `Console`, `TextInput`, all public), `WindowInput`, `HaloRing`, `MapClicks`, `RecipeCounts`, `BuildCamera` and `MannedWeapons` (private members by name) are the only places that touch game types on purpose; use reflection (`AccessTools.Field`) instead of publicized assemblies so consumers do not need a publicizer for the library's sake.
- `YamlNode` readers are generic (scalars, lists, maps, enums): no mod vocabulary in the library, neither a consumer's domain nouns nor its setting names such as "world level"; that belongs in the consumer's `YamlModel`. Docs and examples use neutral words (rules, tags, tools).
- `YamlModel` reports problems through `Errors` (files are rejected, the previous configuration stays) and `Warnings` (files are applied). Use the right one.
- Consumers merge these DLLs with ILRepack `Internalize=true`; do not rely on public types being visible across mods.

## Build

`"/c/Program Files/dotnet/dotnet" build -c Release` from the repo root (there is a solution file). `dotnet` is not on PATH in Git Bash on this machine.
