# LESSONS.md - what we learned the hard way

Read the part for the job before starting it; add to it when something took more than one try. An entry is the problem,
then what works, in a line or two, with the date. Only things that were seen to be true; a guess is marked as one. Take
out what stops being true. Working in the running game has its own file: `DevBridge/AGENT-NOTES.md`.

## Characters and creatures (Outlaws, 2026-12-25)

- **A person built from tubes and shells looks like a doll.** The first Outlaws were separate pieces pushed into each
  other; the user saw at once that the feet did not belong to the legs. Use the game's own player body and reshape it:
  the game does the same (the Fallen Warrior is the player's mesh). Fat, thin, tall or broad is a few numbers per bone
  through the skin's own weights, plus a soft bump for a belly; joints may move too, if the clips are baked on that body.
- **Judge the bare shapes first**, beside the player, before any clothes. If they fail there, no costume saves them.
- **Ship the numbers, not the mesh.** The player's body is readable at run time (EliteEquipment's `BodySurface` does it).
  Exports of the game's meshes, textures and trophies are for fitting and previews and never enter a repository.
- **Clothes are mostly paint.** The game's rags and leather are textures on the body: tunic, trousers, belt, boots, all
  one skin. Add a mesh only where the outline changes: skirt, hood, fur, belt on a big man.
- **Muscle is broad soft light, never a line.** Drawn-on abs were the worst part of the first Chief. On a fat man paint
  the muscle out: one round light on the belly, shade under the chest and at the flanks.
- **Ragged edges are holes in the texture** (alpha cut), not zigzag geometry. **Fur is rings of flat strips** with ragged
  ends, each lying on the next; solid spikes look like shards.
- **Make what is worn on the standard body**, with weights taken from the skin beneath, then reshape both together. It
  then fits every shape. At the waist keep the skin's own weights, or the trousers come through the belt in a crouch.
- **Beards, hair and animal heads exist in the game** (26 beards, trophies). Use them. The Berserker set (a bear's head as
  a hood) is the pattern for a beast hood: upper jaw over the brow, lower jaw cut away, fur down the back.
- Measured budgets: player 1,514 triangles, Fuling 1,676, Draugr 2,910, Fuling Berserker 4,350, Jotun Warrior 18,000.
  Textures 128 or 256 px, no filtering, about 70 px to a metre, gloss 0.1 to 0.24.

## Animation

- Idle 2 s, walk 1.0 s, jog 0.87 s, run 0.67 s, all at 30 a second. A walk's hips rise and fall 8 cm.
- A blow: a slow wind-up with the chest turned away, then hips, chest and fist in that order; the fist is fastest (15 to
  29 m/s) a frame or two before the hit; the hips drop 20 cm; then a pause low down.
- Directions given in the chest's frame tip down as he leans: a level sweep needs the arms raised by the lean.
- **Look at the hands close up.** Fingers curled backwards went unseen in full-body pictures. Measure how far each fist
  is from what it should hold on every frame; a far hand on a haft should slide to where the arm reaches.
- The game's humanoid clips can be decoded and played on our rigs: the quickest proof that a rig is right.
- **Test every frame for things passing through each other** (user, 2026-12-25: "the shield glitches through the leg ...
  pay attention to things like that"). Pictures of a few moments had missed 96 cases in 35 clips. The Outlaws' `check.ps1`
  tests what is held, the arms and the shins against the body on every frame and eases fists and elbows clear; run it
  after any change to a clip, a shape, a prop or a garment, and make the same test for the next creature.
- **Mend the pose, not the symptom.** The shield was simply carried too low; raised, it needed no correction at all. When
  the automatic easing wants to move a fist more than about 15 cm, the pose is badly written. Usual causes: an elbow that
  bends the wrong way (through the head, into the belly), a haft with a long butt, a hand asked to reach past its arm.
- Whether a point is inside a body: the nearest face alone is fooled beside sharp edges (it put a club 25 cm deep in a
  head). Ask how far the surface winds round the point.
- What stands on the ground while he sits (a shield, a bow) is placed from the ground, not from the chest.

- Say where the prop is and what the hand holds on it at every moment, and solve the arm for that. The three crossbow
  reloads came out right in two tries that way; keyed poses for the same thing took the Bone Crossbow many (2026-12-25).
- Search for a pose that reaches before drawing it. A few hundred tries by a script showed no arm reaches a crossbow's string
  with the muzzle down and the other hand on the stock; with the muzzle up it does.
- The game's stances face different ways (knives at rest 46 degrees right, a run straight ahead), and an upper body rides on
  them. A throw that must go ahead has to turn the chest itself.
- An animator state may leave by itself part-way through its clip (the charged staff's cast at 0.741). Pad the clip.
- Moves that chain must lie in one clip: changing the clip in a slot while its state still fades out makes the body jump.
- The animator steps with the physics, not every frame. Bones turned by hand add up on the frames between: put them back first.

## Making a creature fight fairly (Outlaws, 2026-12-28)

- **Read the game's creatures before giving numbers** (`..\ValheimAssets\Tools\creature_study`; user: under- or overpowered, "people
  will notice and get mad"). What makes one hard is a mix: a blow's share of health after armour, seconds of warning, attacks a
  minute, speed against the player's 7, how many come at once. Troll 56% but 1.15 s; Wolf 23%, 0.43 s, speed 8, in packs;
  Fuling 27%, 0.65 s, every 2 s, in threes; Skeleton 17%, 0.80 s, every 3 s; Greydwarf 7%, 0.85 s, in groups.
- Early people warn 0.8 to 0.9 s. Only beasts bite within 0.5 s, and then rest 4 to 5 s. A clip that looks good is usually too quick.
- `GetTotalDamage` counts damage to trees and rocks: a Skeleton's or a Troll's real damage is the sum of the other kinds.
- **Set the hit shape from the weapon's path, not by eye.** Guessed shapes hit players the weapon passed by 40 to 70 cm; the slash
  did its damage when the knife was already 61 degrees past.
- His AI range must be a little under the attack's range, and he must stand inside it: 5 cm too far and the bash was never used.
- A blow that takes no health looks like a miss. Show the number and the game's hit effect even in a trial.

## Painting textures (Broadside, 2026-12-25)

- **Read the game's own texture before choosing a colour; a name misleads.** Timberwood was painted pale and grey from its
  name; it is red-brown bark and peach wood. UnityPy finds it in seconds (`frostwood_d`, in `StreamingAssets\SoftRef\Bundles`).
- **Recolouring another biome's art shows.** Beside the others it was plainly the same boards. Give each set one idea
  readable from afar (plates, scales, bands, a carved frieze) and paint that first.
- Hide with dark square stitches reads as riveted metal: uneven pieces, soft short hair, thin light thread instead. Frost
  as white noise reads as gravel: a smooth thin crust, here and there.
- A glow is added to the lit colour in daylight and washes out to white: keep glow maps dark and saturated.
- Look at it on the real mesh, drawn offline with the mod's own mesh code, before calling it done.

- Paint for the sun: Valheim's daylight and bloom blow anything lighter than about 0.5 out to white, and full metal in shade
  draws black. Hold light paint back, bring metal to the middle and make it three quarters metal (seen in game, 2026-12-25).

## Building pieces (EliteBuildingPieces, 2026-12-25; seen in game 2026-12-28)

- **The game builds its own pieces from a few shared meshes**: a unit plank stretched to size (`woodwall`
  `New/high/plank`), a log, a stake, a stone block; the crystal wall is the stone block in another material. New pieces made
  from the same meshes and materials in code match without Blender or bundles (`EliteBuildingPieces/src/Kit`).
- **A piece whose pivot is at its foot can fall at once**: the game weighs it from the pivot, which then lies on the piece
  below and is not seen as below. Stone loses all its hold. Raise `WearNTear.m_comOffset` 0.4 m. 14 of 85 pieces had this
  and no picture showed it; working the game's support formula through every piece did.
- **No prefab name may start with another one's**: `Player.IsOverlappingOtherPiece` compares by the start of the name.
- **A server deletes placed pieces, and what they hold, whose prefab is missing.** Register a piece even when building it
  failed half way.
- Keep a borrowed mesh's own winding: soft normals lean away from a few faces of the stone block, and turning faces to
  their normals leaves holes.
- Visible rain is drawn from a picture taken from above that skips see-through materials: a crystal roof needs a hidden
  opaque sheet, shown only while that picture is taken. `crystal_wall_1x1` has 10 health and holds nothing up.
- Runestones and other location parts are not in `ZNetScene`'s list: they cannot be borrowed at run time.
- An item's hand model faces the right way only with its `attach` child's own rotation.
- **Look for faces in one plane with a script** (closer than 1 mm, same direction, overlapping), inside a piece and between neighbours, free ends included: they flicker.
  Pictures of single pieces and a gap check both missed six kinds of them (2026-12-30).
- **Draw the whole building in perspective, not only the pieces** (2026-12-30): a hall rendered whole from a few fixed cameras
  showed three faults that single-piece pictures and the measurements had all passed.
- **A vault's colliders must stop short of its feet** (2026-12-30): a box touching below the weigh point lets neighbouring vaults carry each other,
  so a hall stood with its walls missing; the feet stop 17 cm short.
- **A low relief needs its ground in another shade** (2026-12-30): figures cut a few centimetres deep read only against a cut-back ground, darker in stone and
  lighter in black marble; lumpy stone wants its lumps flattened where a pattern runs on from block to block.
- **A hole test that looks only for hollow insides misses a gap that goes clean through** (2026-12-30): check where the ray exits, not that it stays inside.

## Game rules that surprise (Broadside, 2026-12-25)

- The `piece_nonsolid` layer lets players walk through, but arrows, blows, cannon shots and the build ray all stop on it.
  Something only meant to be aimed at (ropes, a net) needs no collider: work the aim out from its shape.
- `Ship.m_rudderSpeed` is read only in `Ship.ApplyControlls`, on the helmsman's own game. Check where the game reads a field
  before scaling it: ours was scaled in the wrong place and did nothing.

- A thrown item's projectile carries the very item in the hand. For a stack, give each its own single, unworn copy: shared, it
  is lost with EliteCrafting and marked as worn when picked up (found in review, 2026-12-25).
- A clip put in an animator's slot must come out before another mod's weapon swaps the controller, and never while its state
  still plays: the state goes on with whatever is in the slot, and an attack state holds the player still until it ends.

## Checking work

- **Have the finished code read by someone told to break it.** Two reviewers found 13 real faults in work that compiled,
  passed its checks and looked right in every picture.

- **Play it.** An hour in the game found four faults that two offline checks and a code review had passed. When Valheim may run,
  drive it with real clicks (`/mouse`) and count what comes out: thrown, landed, spent, dealt.
- DevBridge's director camera (`/cue`, a camera key on `"cast": "player"`) films the player from any side without moving them.
  Spells aimed at the ground follow that camera, so use the game's own for those. `SetLookDir` cannot look up or down: move the mouse.
- **A person at the PC breaks a DevBridge test.** A nudge of the real mouse cancels `/mouse?click`: check that each click did
  something, and send it again if not (2026-12-28; `GetLastInputInfo` tells when the real mouse last moved).
- Where a thing lands is a height too: knives counted as landed were 15 m under the ground. Statics are set by the type's name
  (`Player.m_enableAutoPickup`), not through the player: `/eval` answers with an error that is easy to miss.
- **Shown to a person, go slowly:** a line on screen first (`Player.Message`), 2 s to read it, 2 s after. Switching weapons after
  every shot looks like a fault (each crossbow reloads twice); keep one in hand.
- **Show, do not describe.** When there is something to see, open it for the user, textured (user, 2026-12-25).
- When something looks wrong, find out what it is before fixing it. Dark squares on cloth were taken for paint, then for
  shadows; a ray through one showed the lining in front of its cloth. Cause: a four-cornered face turned over is split
  along its other diagonal. Split both sides the same way.
- A checking script deletes its old logs first and stops loudly when a run fails. One of ours failed to start and showed
  the last run's answer as if it were new.
- Never ask for a picture in the same step that makes it: the read can run first and find nothing.
- Blender's EEVEE takes seconds a frame at its default samples; `scene.eevee.taa_render_samples = 16` takes half of one.
- Do not name a script after a Python module (`numbers.py` broke numpy).

## This PC

- Blender 5.3 is in `C:\Program Files\Blender Foundation`. Unity was not found (2026-12-25), but bundles can be made without
  it: `..\ValheimAssets\bundlekit` copies and changes a finished bundle (models, humanoid clips, particle effects, Windows and
  Linux; its `README.md`). They load in the game.
- `ValheimAssets` was missing and `..\ValheimAssets` was made new for the Outlaws; the real one is elsewhere. The workshop as
  it was on 2026-10-02 was put back into it from this repository's history (`6784070c~1:AssetWorkshop`). No git there: back it up.
- `dotnet` is `%USERPROFILE%\.dotnet\dotnet.exe`, not in Program Files. `tcli` needs `DOTNET_ROOT` set to that folder, and
  `pack.ps1` the folder on `PATH` and `BepInExCore` set to the `LocalTesting` profile's `BepInEx\core`. With the game open, set
  `TestPluginsPath` to a folder that does not exist: the build then leaves the profile's DLL alone.
- The game's characters are in the bundle `StreamingAssets\SoftRef\Bundles\c4210710`; `manifest_extended` lists every
  asset with its bundle. UnityPy reads it in about 15 seconds.
- PowerShell drops the quotes inside an argument to `curl.exe`: an `/eval` with a string in it goes through Python.

## Sounds and effects

- Not every `sfx_` in the game's files can be played: only those in `ZNetScene`. Ask the running game
  (`/prefabs?filter=...`) before naming one; a name it lacks is silent, with no error (2026-12-25).
- A sound can hang on an event in the game's clip (a knife's swish, the Arbalest's winding): our clip in its place is silent.
  Read which effects an item has and what fires them; `sfx_spear_throw` even waits 0.45 s for the spear's own motion.
- A weapon's `m_hitVariant` picks which of the game's burning, frost and lightning looks a target gets. Most game weapons have
  -1, which draws all of them: fire on a copied club or crossbow burns orange, blue and green at once. Set 0 (2026-12-25).
- Alpha-blended particles need the renderer's "Apply Active Color Space" on, or brown draws almost white.
- A lot of one picture looks stamped. Roots needed three shapes and a random tilt before they looked grown (2026-12-25).

## Testing in the running game (Broadside, 2026-12-28)

- **A new creature can be seen in the open game without Unity, a bundle or a restart** (Outlaws, 2026-12-28): a small DLL built
  under a new name each time, loaded with `/eval` `Assembly.LoadFile("...")` (not `System.Reflection...`: a type called
  `System` hides it), makes the meshes, bones and clips from our own data. `ValheimAssets/.../ecp_outlaws/bench` is the pattern.
- **A creature with its own skeleton and clips can ship without Unity or a bundle** (Outlaws): the player's prefab made hostile,
  its animator left running unseen for stagger, water and falling, our bones posed over it, and InAttack and the hit moment given
  by our own clock (`EliteCreaturesPack/Outlaws`). The player's swimming and falling come free: the bones are the same.
- The console's `goto x z` put the player at height 30, under a hill. Set `$player.transform.position` with the ground's height,
  and put creatures on the ground too: one set down inside a hill falls to sea level first and spoils the test.
- **Look where the player looks before showing anything.** The Outlaws stood behind the user for the first minutes. Give the user
  keys to start it themselves, and take check pictures with a camera of your own, so their view is never touched.
- Measure contact instead of judging it from a picture: seats that looked slightly off were 10 to 14 cm above their logs.
- Several attackers need a place each round the player, or they queue behind the first.
- **Unity's Destroy switches off every component under an object at once**, not at the frame's end. Take children out before
  the call, or they stay in the scene dead. Offline checks and two code reviews missed this; the game showed it in minutes.
- Test what players do between features: leave and come back, save and reload. Those found the worst faults, not the features.
- DevBridge's /light takes the wind as angle,strength (310,0.2). The other way round is a full storm.
- DevBridge's keys reach the game's own input only. Code that reads Unity's Input.GetKeyDown (Ctrl + Z, Alt + wheel) must be
  called through /eval, or tried by hand. Never send real Windows keys: the user is often in another window.
- Name ships and pieces by their ZDO id, never by their place in a list; ids change on a reload. Moving a ship over about 100 m
  unloads it: go there first.
- Something odd in one spot may be the test's own doing: two ships moved into each other looked like three bugs.
- The use key does nothing while the character holds a hammer: put it away first (`UnequipAllItems`), or every `E` seems broken.
- The crosshair's ray starts at the camera over the shoulder and the camera lags a second behind a moved player: aim from the camera,
  wait, aim again. Aim at the front of a thing, not at its pivot.
- The game ignores a teleport asked for too soon after another: check the place before trusting what is "missing" there.
- Walk through what you build. A tower's stair looked right and passed every check; a head hit the floor above it at 1.2 m.
- Someone watching the game wants captions and a slow pace, not screenshots (user, 2026-12-28).
