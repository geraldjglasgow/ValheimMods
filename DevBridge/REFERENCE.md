# DevBridge

A dev-only BepInEx plugin that lets an agent (or a script) see and drive the running game over HTTP on localhost:
screenshots, the live UI tree, clicks, key presses, mouse, console commands, the log, reflection on any object, and
the ZDOs of nearby objects. It exists to test the mods in this workspace in the real game, and to look at new assets
from `ValheimAssets` there: load a freshly built bundle, stand its models beside the game's own under the game's
lighting and shaders, play its effects and sounds, frame it all for a screenshot, then rebuild and reload without
restarting the game (see "A stage for new assets"). Beyond looking, it slows or freezes the game clock, captures
motion on one image, draws what has no look of its own (AI senses, paths, colliders, wards), streams game events,
traces any method's calls, measures what each mod costs per frame, runs scripted tests, compares a client with a
server, tunes values on live creatures, swaps a real prefab's look and hot-reloads a mod's DLL.

It is an internal tool, never released to a store (the release scripts refuse it), and installed in development
profiles only, never a play profile: no mod depends on it. In this workspace it lives in the `LocalTesting` profile.
`README.md` is its short overview; this file is the full reference.

## Install

Build it:

```
dotnet build DevBridge/DevBridge/DevBridge.csproj -c Release
```

The build copies `DevBridge.dll` into the `LocalTesting` profile's plugins folder. Start the profile from r2modman;
the log shows `DevBridge listening on http://127.0.0.1:7780/`. A rebuilt DevBridge takes effect on the next start:
BepInEx does not reload plugins, and `/reload` refuses DevBridge itself (it reloads other mods: see "Reloading a mod
without a restart").

The port is set in `BepInEx/config/com.DevBridge.cfg` (default 7780). A second game, or a dedicated server with
DevBridge on the same machine, gets the next free port up to 7789. On a dedicated server everything except
screenshots and input works.

## Using it

`curl -s http://127.0.0.1:7780/help` lists every endpoint with its arguments. Arguments go in the query string or a
form body, so text with spaces is easiest as `curl -s -G --data-urlencode "cmd=spawn Troll 1" .../console`. In
PowerShell call `curl.exe`, not the `curl` alias.

| Endpoint | What it does |
| --- | --- |
| `/status` | state (`starting`, `menu`, `loading`, `ingame`, `server`), world, network role, player, open screens, time, plugins |
| `/wait` | `seconds=N`, or `for=menu`, `for=player` (in the world, loading screen gone), `for=log&grep=text` |
| `/screenshot` | writes a PNG or JPG (`out=`, `maxWidth=1600`, `crop=x,y,w,h`), replies with the path and sizes |
| `/ui`, `/find` | indented tree of the live hierarchy with components, text, sprites and screen rectangles; search by text, name or component |
| `/click`, `/hover` | UI pointer events on an element by `path=` or at screen pixel `x=&y=` (top-left origin) |
| `/key`, `/type` | real key presses through the Input System (`tap=E`, `hold=W&seconds=2`, `down=`/`up=`); set an input field's text |
| `/mouse` | the mouse device: move to `x,y`, turn with `dx,dy`, `click=left`, `down`/`up`, `scroll` |
| `/console` | runs a console command (several, one per line, in order) and returns what the console printed |
| `/log` | numbered recent log lines (`since=`, `level=warning`, `grep=`), or the console's (`buffer=console`) |
| `/eval` | reflection: `Player.m_localPlayer.m_runSpeed`, `$hover.Character.GetLevel()`, `Terminal.m_cheat = true`, `members=1` |
| `/nearby` | networked objects near the player with creature, item, container and piece details and ZDO ids |
| `/zdo` | every value a ZDO stores (`id=`, `hover=1`, `nearest=Troll`), key names recovered from the game's and plugins' strings (read on the first `/zdo`, kept in `BepInEx/cache/DevBridge.zdonames`, read again only for a changed file); owner id and revisions; `full=1` leaves strings uncut |
| `/bundle` | load an asset bundle from a file (`load=`), list its assets by type (`assets=`), `reload=` it after a rebuild, `unload=` |
| `/prefabs` | the game's prefabs by name text and kind (`filter=sfx_`, `kind=creature`, `piece`, `item`, `sfx`, `vfx`) |
| `/place` | a still, local copy of a bundle prefab in a row in front of the player, dressed in a game material (glow parts kept) or worn by a game creature; `colliders=1` makes it solid to walk on |
| `/lineup` | still, local copies of the game's own prefabs beside it (`prefabs=Skeleton,Battleaxe`), creatures with their gear |
| `/placed`, `/dress`, `/clear` | what is placed (size, triangles, materials, shaders, glow left, colliders); dress one again; remove them |
| `/animate` | a placed object's Animator: its clips and parameters; play a state, triggers, parameters, speed, swap in a bundle's clips |
| `/effect`, `/sound` | a bundle or game particle effect at the row; a game sound, or a bundle clip played through a game sound |
| `/frame` | the game's free camera framing the row (or one placed object, or a point) from a set angle; HUD off |
| `/light` | fixed time of day, weather environment and wind, on this machine only |
| `/hitbox` | `on=1`/`off=1`: flash each melee swing's or area attack's hit shape and mark each hit on the player; replies with their distances |
| `/time` | this machine's game clock: slow motion `scale=0.25`, `pause=1`, `resume=1`, `step=N` frames or `step_seconds=` game time then frozen again, `reset=1` hands it back |
| `/burst` | a run of frames (`seconds=2&frames=12` or `every=N`) on one labelled contact sheet; `crop=`, `cell=`, `keep=1`, `video=` through ffmpeg |
| `/overlay` | persistent debug lines round the player: colliders, AI senses and targets, AI paths, wards, portal links, edited terrain, spawner ranges, the zone grid (`show=`, `off=`, `radius=30`, `every=0.5`, `max=`, `layer=`) |
| `/events` | game events as they happen (hits, deaths, spawns, the player, bosses, log warnings, console lines, hitbox records, other features' kinds): a long poll (`since=`, `kinds=`, `grep=`, `wait=`) or a live NDJSON stream (`stream=1`) |
| `/trace` | live tracepoints: patch any game or mod method now (`method=Attack.DoMeleeAttack`) and record each call: time, ms, instance, arguments, result or exception; `id=N&last=20` reads them, `off=N` or `off=all` unpatches |
| `/perf` | samples `seconds=` (default 5, max 60): fps, frame ms avg/p50/p95/p99/max, collections, managed heap; per mod the main-thread ms and calls per frame of its Harmony patches and MonoBehaviour updates, with its costliest methods (`mod=`, `top=`, `baseline=1`) |
| `/perf/record` | `start=1`: what `/perf` times, every frame, to disk for minutes or hours without lagging the game (`mod=`, `seconds=`, `max_mb=`, `budget=`, `min_us=`, `name=`); `stop=1`; alone: the running or last recording. Read with `examples/perf/perfrec.py` |
| `/heap` | memory now (managed heap, collections, GC mode, Unity native); `seconds=` watches frames and puts each hitch beside the garbage collections, the log lines and the objects spawned around it; `objects=1` Unity objects by type, `statics=1` mods' static collections, both with `mark=`/`diff=` |
| `/load` | on a server: fake players (`players=N`, `mode=spread` or `crowd`, `x=`, `z=`, `radius=`, `speed=`, `deltas=1` to read HighSeat's smaller updates, `verify=1` to keep a copy of what they are sent), each a peer that counts and drops what it is sent and a Player body walking a loop; `remove=all`; `measure=10`: frame ms, ZDOMan.Update ms, bytes per fake player per second, HighSeat's SyncStats and DeltaStats; `verify=1` alone: each verifying fake holds what the server has it booked at; alone, the fakes |
| `/scenario` | a scripted test from a JSON file (`file=`) or POST body: setup, steps, cleanup; each step calls an endpoint, evals, waits, waits for an event or checks the log, with expectations; pass/fail per step |
| `/sync` | this game against every other DevBridge on the machine (a dedicated server, a host, clients): `peers=1` who runs what, a ZDO (`id=`, `nearest=`, `hover=1`), an `/eval` result (`expr=`), a plugin's config (`config=`); `"same"` and the differences |
| `/config` | a plugin's config entries in memory (`mod=` name or GUID, `section=`): value, default, type, description, Charter status; without `mod=` the plugins |
| `/tune` | change a value on a prefab and every live copy at once (`prefab=Troll&field=Character.m_runSpeed&value=9`, a creature's attack item, a player item); `list=1`, `revert=`, `code=1` |
| `/swap` | a real prefab and every copy of it here take a rebuilt bundle prefab's meshes, textures and clips (`clips=1`); `watch=1` swaps again on each rebuild; `revert=1`, `list=1` |
| `/reload` | hot-reload a mod's rebuilt DLL (`mod=`, `file=`): the old copy torn down, the new one loaded beside it; `list=1`, `watch=<mod>` |
| `/studio` | a page for your browser (or the `Open key`, F3 by default): pick a networked object near you, select its parts, move, rotate and scale them, attach effects and play them; find items, or the asset workshop's models and effects, and turn them in a viewer; this machine only. Its calls are endpoints too: `/studio/targets`, `/studio/tree?target=<zdo id>\|hover`, `/studio/set?target=&path=&position=x,y,z&rotation=&scale=`, `/studio/reset`, `/studio/play?target=&path=&state=`, `/studio/sources?filter=`, `/studio/attach?target=&path=&source=&position=`, `/studio/detach`, `/studio/items?filter=iron shield`, `/studio/workshop`, `/studio/workshop/open?bundle=&reload=1`, `/studio/view?prefab=&bundle=&look=&yaw=&pitch=&zoom=&size=&file=` |

Screen coordinates are always pixels of the game window from the top-left, the same as in a full-size screenshot. When
a screenshot is shrunk (`maxWidth`), scale by `screen / image` from its reply before clicking.

### A test loop

1. Build the mod; wait until the user says Valheim may run (the workspace `CLAUDE.md`, "Always"), then the `LocalTesting` profile.
2. `wait?for=menu&timeout=300`, then either the user loads a world or the agent clicks through the menu.
3. `wait?for=player&timeout=300`, then `status`.
4. Set up the scene with `console` (`devcommands`, `god`, `spawn`, `pos`) and `eval`.
5. Act with `key`, `mouse`, `click`; look with `screenshot`, `ui`, `nearby`, `zdo`; read errors with
   `log?level=warning&since=N`.

### Hit shapes

`/hitbox?on=1` shows how far attacks reach while a creature is fought. Each melee swing flashes its hit shape for
`seconds=` (default 1.5), worked out the way `Attack.DoMeleeAttack` casts it: red at the swing's height, orange on the
ground under it. An area attack (`Attack.DoAreaAttack`: stomps, breath, and the Asset Lab Hel's creatures' strikes at
the striking bone) flashes its sphere the same way, three red rings round the centre and an orange ring under it; its
record (`area`) gives the radius, the centre and `you_from_centre`. A body that crosses the edge is hit (the sweep is spheres of the attack's ray width out to its range,
so the edge is the reach). Every hit on the local player, whatever made it (swing, projectile, a mod's own area damage),
draws a yellow line from the attacker's centre to the player with the player's body outlined. The reply, and the log
(`/log?grep=hitbox`), list the recent swings and hits: the attack's item name, shape, range and ray width, the damage,
and the distance centre to centre and the gap body to body (`you_distance`/`you_gap` on a swing, `distance`/`gap` on a
hit). `players=1` adds the players' own swings; `clear=1` empties the list; `off=1` stops it.

The lines are drawn over everything (no depth test) and only on this machine, at most 600 at once (the oldest go first),
from line renderers kept and reused as `/overlay` does; a swing is drawn only where the game works it out, on the
attacker's owner (single player or the host). Hits on the player are seen wherever the player is.
Area and custom damage have no shape to draw; their hits still get the yellow line and the distances.

## Watching and measuring

### Slow motion and frame stepping

`/time?scale=0.25` runs this machine's game clock at a quarter speed, `pause=1` freezes it, `resume=1` runs on at the
scale, and `step=3` (or `step_seconds=0.1`) runs that many frames (that much game time) at the scale, freezes again and
then replies with what ran: frames, game seconds, physics steps. A frozen swing keeps its `/hitbox` lines, and the
camera runs on real time, so `/frame`, `/mouse` and `/screenshot` work on the frozen moment. `/time` alone reports the
scale, frame, game time and fixed time step.

While it holds the clock, DevBridge writes `Time.timeScale` every frame after the game writes its own (the game forces 1
with anyone connected and resets its scale when its menu closes); the game's own pause still wins while its menu is
open. In slow motion physics steps shrink with the scale (`Time.fixedDeltaTime`, never above the game's), so bodies move
every frame instead of in jumps. `reset=1`, or logging out, gives back the game's scale and step. Each change is a
`time` event.

The clock is this machine's alone. Single player, or a host with nobody connected: the whole world. With others
connected (a host or a client) they run on, so what this machine simulates slows or stops for them and the rest drifts;
the reply carries a `warning`, and a paused machine sends no world updates. A dedicated server needs `force=1`. Pausing
also holds respawns and teleports; sounds keep their normal speed.

### Motion on one image

`/burst` captures a run of frames and lays them out left to right, top to bottom on one contact sheet, so a single
image shows an attack, an animation or an effect playing. `frames=` (default 12, at most 64) are spread evenly over
`seconds=` (default 2) of real time, the first at 0 and the last at `seconds`, or taken every N rendered frames with
`every=N`; `delay=` waits before the first. Each frame is captured as `/screenshot` captures it, UI included, cropped
(`crop=x,y,w,h`, screen pixels from the top-left) and at once shrunk to a cell `cell=` pixels wide (default 480);
`cols=` sets the columns (default: the most nearly square sheet). Each cell is labelled with its number and its
seconds since the first frame. When game time ran apart from real time (slow motion through `/time`, a pause, a long
hitch) the labels give game time and end in GAME; the reply lists both for every frame, and `frame` counts rendered
frames. `keep=1` also writes each frame as `frame-NN.png` into a folder named after the sheet, beside it.
`video=<file.mp4|.gif>` (or `video=mp4` beside the sheet) turns the frames into a video with ffmpeg, found on the
PATH or given as `ffmpeg=`, at `fps=` (default: the rate they were taken at, so it plays at real speed); ffmpeg runs
in the background and any error it gives comes back in the reply. Each capture reads back the whole screen, so
`every=1` runs below the game's normal frame rate; the times in the reply are the measured ones. A burst is local to
this machine and is refused on a dedicated server.

### Debug overlay

`/overlay?show=ai,paths` (or `all`) draws what has no look of its own within `radius=` metres (30) of the player, or of
the free camera while it is on, redrawn every `every=` seconds (0.5). `show=` adds categories, `off=<names>` or `off=1`
removes them; `/overlay` alone lists what is on and what each found and drew. A category draws at most `max=` lines
(400, colliders nearest first) and says `capped` when it stops.

| Category | Lines |
| --- | --- |
| `colliders` | boxes, spheres, capsules, mesh colliders as bounds: creatures red, pieces amber, triggers green, the rest blue; `layer=piece,Default` filters |
| `ai` | view range as a wedge of the view angle (all round while alerted), hearing a faint ring; cyan calm, red alerted; magenta line to the target |
| `paths` | the AI's path (`BaseAI.m_path`) orange; the point asked for green if found, red if not |
| `wards` | radius green on, grey off |
| `portals` | trigger cyan, light-up range faint violet, violet line to the game's paired portal, ring at its exit |
| `terrain` | edited ground hatched orange (height), faint yellow (paint); terrain modifiers as level green, smooth blue, paint yellow rings |
| `spawners` | spawn point or radius red, trigger distance orange, nest near radius yellow, spawn group pink |
| `zones` | 64 m zones on the ground: white loaded, grey not, the player's cyan |

Lines show through everything, on this machine only; logging out turns the overlay off; a dedicated server refuses it.
Targets and paths exist only where the AI runs (the creature's owner). Wayfare ignores the game's pairing, so with it
the portal line is not where a portal sends anyone.

### Game events

`/events` reports what happens in the game as numbered events, so a test can wait for "the troll died" instead of
polling. Each event has `seq`, `kind`, `clock`, `time` (the game's `Time.time`) and `data`. A bare `/events` returns
only `next`: pass it back as `since=` after acting. `since=0` reads every event still kept (the last 4000), `since=-N`
the last N. `kinds=death,hit` keeps those kinds (`-hit` leaves one out), `grep=Troll` keeps events whose JSON contains
the text, `wait=30` waits up to 30 s for at least one, and `max=` (default 100) caps the reply, oldest first (`more`
says there are more). `stream=1` sends the same events as NDJSON, one line each as it happens, until the caller hangs up
or `seconds=` pass; after 15 quiet seconds it sends one space, which ends no line. Both are answered on the HTTP thread
and never hold up a frame. `kinds=list` describes every kind.

The game's own events (hits, deaths, spawns, the player, bosses, log and console lines) are recorded from the first
`/events` or `/scenario` call of the session, not from the game's start, so a game nobody tests pays nothing for them.
To see a world's spawns as it loads, call `/events` once before logging in (the main menu is fine). What the endpoints
publish (`trace`, `swap`, `reload`...) is recorded either way. Once recording, the game patches behind the events cost
little when they have nothing to record (a hit on a creature this machine does not own, an alert that is not a boss's):
they leave at once and allocate nothing, and a recorded event allocates only its own data.

| Kind | Data |
| --- | --- |
| `hit` | target, prefab, id, level, damage (after block, resistances, armour, difficulty), types, raw, health, max, how, attacker, distance |
| `death` | name, prefab, id, level, how, killer, position, boss |
| `spawn` | name, prefab, id, level, origin (`created` here, or `loaded` for an existing ZDO), owner, position |
| `player` | the local player: spawned, respawned, died, teleport, arrived (blocked), skill |
| `boss` | appeared, alerted, died |
| `log`, `console`, `hitbox` | BepInEx warnings and errors (20 a second at most); console and chat lines; `/hitbox` records |
| `time`, `trace`, `tune`, `swap`, `reload`, `perf`, `scenario` | published by those endpoints |

Hits, deaths and boss alerts are seen on the machine that owns the target: single player sees everything, a client its
own player and the creatures it owns, a dedicated server only what it has loaded. Spawns are seen wherever a character
loads. Fire, poison and spirit arrive as later `hit` ticks (`how=Burning`, `Poisoned`).

### Tracepoints

`/trace?method=Type.Method` puts a Harmony patch on a game or mod method while the game runs and records each call: game
time and frame, duration in ms (other mods' patches included), the instance (a creature by name and level, other objects
by name, type and prefab), each argument as `name=value`, and the result or the exception. `stack=1` adds five calling
methods. The type is found as `/eval` finds it. `Type.Method(int,string)` or `overload=N` picks an overload (an
ambiguous name replies with the list), `Type..ctor` a constructor, `Type.get_X` a property. `where=text` keeps calls
whose instance or arguments contain the text, `sample=N` every Nth. After `max=` kept calls (default 200) the tracepoint
switches itself off, so tracing an Update method is safe. `log=1` writes each call to the log (`[DevBridge] trace N
...`), `events=1` to the event log.

`/trace` lists the tracepoints with their counts and state. `/trace?id=N&last=20` returns the newest calls. `off=N` or
`off=all` unpatches; the calls stay readable until `clear=1`. Every patch is under the Harmony id `DevBridge.trace`, and
unpatching removes only those.

Refused: generic methods and methods of generic types, abstract and extern methods, and methods of the runtime, Harmony
and DevBridge. Not read: a struct's own instance, ref and pointer returns, and out arguments. Arguments are shown as
they were when the call started. A trace sees only this process, so the owner's logic is seen only where this machine
owns the object. Calls from places where the JIT inlined a tiny method are not seen.

### What each mod costs per frame

`/perf?seconds=5` (max 60) samples the running game for that many real seconds. The reply gives the frames (fps;
milliseconds average, p50, p95, p99 and max, from Unity's unscaled frame time), the garbage collections and the managed
heap at start and end. Allocation per frame appears only where something counts it (Unity's development-build recorder);
Valheim's Boehm Mono does not, and the reply says so.

First it times every prefix, postfix and finalizer another mod has on any method, and the `Update`, `LateUpdate`,
`FixedUpdate` and `OnGUI` of every MonoBehaviour in a plugin's assembly (merged libraries count as their mod), by
patching those methods themselves under the Harmony id `DevBridge.perf`. Per mod: main-thread milliseconds and calls
per frame (its own nested timed calls counted once), other threads' calls apart, and its `top=` (default 10) methods
with what they patch, microseconds per call and the slowest call. Transpilers cannot be timed (their code is inside the
patched method) and are listed per mod; MonoMod hooks (Jötunn's) are not seen.

Each timed call costs a little (`timing.extra_us_per_call`, measured every time): compare frames with `baseline=1`,
which times nothing, or time one mod with `mod=OpenKeep`. Probing stutters the game for a few seconds first; the probes
come off over the frames after the reply, as they went on (HarmonyX keeps its rebuilt copies of the timed methods until
a restart, with the same behaviour). One sample runs at a time; its summary is also a `perf` event. It measures this
process only: a client's own cost, or a host's or server's.

### Recording frame costs for a long run

`/perf/record?start=1` times the same methods as `/perf`, but keeps timing until `/perf/record?stop=1`, `seconds=`,
`max_mb=` (default 1024, max 16384) or the game quitting, and writes every frame to
`%LOCALAPPDATA%\DevBridge\perf\<yyyyMMdd-HHmmss>[-name]\`. It replies at once. The plan is made on a worker thread,
and the probes go on and come off at `budget=` ms per frame (default 2; `/perf` uses 100), so putting them on takes
10-30 s with every mod loaded instead of a few seconds of stutter. Each frame only copies the counters into memory; a
writer thread puts them on disk. `/perf/record` alone shows the state (`planning`, `probing`, `recording`, `removing
probes`, `done`), how many probes are on, frames, MB and the top mods. It never runs beside a `/perf` sample. Quitting
mid-recording closes the files; a crash leaves them readable up to the last second.

The folder holds `index.json` (record layouts, method and mod ids, probing and calibration, summary), `frames.bin`
(56 bytes a frame: time, main-thread ms step to step, Unity's frame ms, collections, managed heap, networked objects,
peers, the local player's position) and `entries.bin` (20 bytes per method or mod that ran in a frame: main-thread
ticks, calls and slowest call; other threads apart; each mod's outermost time). Size depends on how many timed methods
run each frame, roughly 0.3-1 MB/s with every mod; `min_us=` leaves calls under it out of the frames file.

```
python DevBridge/examples/perf/perfrec.py summary          # frames, percentiles, mods and methods by total
python DevBridge/examples/perf/perfrec.py hitches --over 40 # worst frames: timed share, costliest methods vs usual
python DevBridge/examples/perf/perfrec.py spikes            # methods by time above their usual cost inside hitches
python DevBridge/examples/perf/perfrec.py method 'Support'  # one method: per-frame avg/p99/max, slowest call
python DevBridge/examples/perf/perfrec.py timeline --bucket 10   # fps, hitches, objects, peers, top mods over time
```

`--rec` picks a recording by folder or part of its name (default the newest); `list`, `mod`, `frames` and `where` are
the rest. A hitch whose timed share is small was the game, Unity, rendering or the collector, not a mod.

### What memory holds and whether hitches are the collector

`/heap` alone reads the memory now: the managed heap in use, its size and free space, the collection count, the GC
mode and incremental time slice and Unity's native allocator. It costs nothing.

`/heap?seconds=30` (max 120) watches frames without patching anything: each garbage collection (when, the frame's time
and the next one's, the heap in use before and after), each frame over `hitch=` ms (default 40) and whether a
collection came within a frame of it, and a `verdict` such as "3 of 3 frames over 40 ms came within a frame of a
garbage collection". Each hitch lists the log lines written from the frame before it to the frame after (`log`)
and how many networked objects appeared or went in its frame (`objects_change`): a dungeon spawning or a zone loading
shows there. `heap.growth_mb_per_s` is the heap in use growing between collections, a lower bound on the
managed allocation rate (Valheim's Boehm Mono counts no allocations; space reused inside partly filled blocks after a
collection is not seen). A collection's pause grows with the heap it walks, so a big heap and a high growth rate
together are the stutter.

`/heap?objects=1` counts every loaded Unity object by type with its native size (`top=`, `sort=count`); `type=Texture2D`
lists that type's largest objects by name. `/heap?statics=1` sizes every plugin's static collections (anything with a
`Count`), per mod and per field, with `nested` = the items of the collections they hold one level down (`mod=`, `top=`),
and lists `broken_types`: classes whose static constructor threw, which fail on every use after. Reading a static runs
its class's static constructor if nothing has used the class yet, so take this census in the world. Both take
`mark=a` to keep the census and `diff=a` later to show what grew since: a leak shows as a row that only grows. Each
census walks everything once and is a hitch of its own (`census_ms`).

### Load testing with fake players

`/load` puts fake players on a server, to measure what 10, 25, 50 or 100 players cost it without gathering them
(`HighSeatPlus/PLAN.md`, designs 12 and 13). It runs on the server's own DevBridge: a dedicated server (a second
DevBridge on this machine answers on the next port) or the game hosting the world, single player included.
`players=N` adds fakes until there are N in all (at most 500; it never removes any), `remove=all` takes every one off,
`measure=SECONDS` samples, `verify=1` checks what verifying fakes hold (below), and `/load` alone (or `status=1`) lists
them: name, uid, mode, position, loop, bytes sent, whether it reads deltas (and its delta bytes) and verifies, body,
and whether the patches are on. One action per call; a bad argument changes nothing.

**A fake player** is a peer of the game's own (`ZNetPeer`) on a socket of DevBridge's (`ISocket`) that counts what the
server sends it and drops it (all bytes, and apart the world data, the `ZDOData` messages), always reports an empty
send queue (so the send loop offers it its whole 10 KB each time, as to a player on a fast line) and never sends
anything back. It joins as `ZNet.RPC_PeerInfo` joins a client that passed its checks: on ZNet's peer list, the
server's own simulation distance (through `RPC_RequestValidSimulationDistance`), uid, name, reference position, the
server's peer info sent to it, `ZDOMan.AddPeer` and `ZRoutedRpc.AddPeer` (which sends it the global keys and location
icons); once per batch the player, historical and admin lists go to everyone, as after any join. The checks
themselves are skipped (password, bans, permitted list, session ticket, the player cap), and so are the mods' hooks on
`OnNewConnection` and `RPC_PeerInfo` (Charter's join check, version checks): fakes join past the cap and count towards
the cap a real player meets, so join real players first. Every two seconds its reference position (shown on the map)
reaches the server's peer, as a client's `RPC_ServerSyncedPlayerData` would.

**Its body** is a ZDO of the game's `Player` prefab under the fake's uid, owned by the fake and never persistent (never
saved), the peer's `m_characterID`, so the fake counts in `GetNrOfPlayers`, the player list sent to every player and
`GetAllCharacterZDOS`. It is named (Fake 1, Fake 2...; the names count on through the session), dressed (hair, beard,
an armour set, a cape, a weapon and a shield on the back), given a walker's health, stamina and the other values a
player's own game keeps on its body (so an update is about the size of a real one) and moved twenty times a second, as
a client sends its character: position, rotation and velocity (what `ZSyncTransform` reads), with the walk animation's
speed and on-ground flag (`ZSyncAnimation`), so a real player beside a crowd sees Vikings jogging round. Each walks a loop at `speed=` m/s (default 4, a jog; 0 stands) on the ground (the
terrain where that machine has the zone loaded, else the world's generated height without players' digging, read again
point by point as zones load).

| `mode=` | Where |
| --- | --- |
| `spread` (default) | each on its own spot of land, on a loop of about `radius=` metres (default 20): first among the zones the world has generated whose neighbours are generated too, 320 m apart, then closer; then any land, round which the server generates the world as for any player who goes there (the save keeps it; `spots_outside_explored_land` and a `warning` say how many) |
| `crowd` | loops inside `radius=` metres round `x=`,`z=`, else the hosting player, else the first real player connected |

**Leaving** is the game's own `ZNet.Disconnect` for each fake: off the routed RPC and ZDOMan peers (whose pass over
every ZDO for a gone peer's non-persistent ones destroys the body, as for any disconnect: `leave_ms` says what the
batch cost), off the peer list, socket closed, the player list sent. They leave on `remove=all` and before the world
is saved at a logout or when the game or server closes (`ZNet.Shutdown`), and are forgotten if the world unloads
without either. A fake the game disconnects by itself is let go with a warning.

While there are fakes, and only then, five ZNet methods are patched under the Harmony id `com.DevBridge.load`:
`Shutdown` and `ShutdownWithoutSave` (the fakes leave first), `OnDestroy` (forgotten), `UpdatePlayerHistory` (the
fakes are taken out of the player list while the game copies it into the world's player history, saved in the `.fwl`,
and Steam's recent players, then put back where they were) and `InternalKick` (a fake is never kicked; a permitted list
would kick it every five seconds). A coroutine on DevBridge's own object sets each fake's ZRpc ping timer back every
frame (a fake never answers a ping, and ZRpc closes a connection whose pings have gone unanswered for 30 s), moves the
bodies, reports the positions and re-reads one ground height a frame; it ends with the last fake. One frame longer
than 30 s still times the fakes out.

**`measure=10`** (1 to 120 s, default 10) runs on any game in a world, the server or a player's game beside a crowd,
and replies with:

| Field | What |
| --- | --- |
| `frames` | count, fps, ms avg, p95 and max (Unity's unscaled frame time) |
| `zdoman_update` | the time `ZDOMan.Update` (the world sync) took: a stopwatch prefix first of all prefixes, postfix last of all postfixes, so HighSeat's own patches count, patched under `com.DevBridge.load.sync` only while measuring; total ms, ms per frame avg/p95/max, share of frame time |
| `bytes_per_player_per_s` | each fake's average per second over the sample (all bytes, world bytes, world messages), min/avg/max over the fakes; world bytes again apart for the fakes that read deltas (`world_bytes_delta_fakes`) and the others (`world_bytes_game_format_fakes`) |
| `players_sent_world_data_per_s` | how many fakes were sent any world data in a second, min/avg/max over the seconds |
| `per_second` | each second (at least one second of real time): bytes per second per fake (all and world data, min/avg/max), the count sent world data, and ZDOMan's own count of ZDOs sent to everyone in its last second |
| `highseat` | every public static field (and plain static property) of HighSeat's `HighSeat.SyncStats`, read once a second by name, numbers as last/min/avg/max, or `loaded: false` with the reason |
| `highseat_deltas` | the same for `HighSeat.DeltaStats`: players reading deltas, objects sent as deltas and whole to them and their bytes, bytes saved, diffs worked out and their ms, whole sends for want of a kept record, objects asked for whole, the history's objects and KB |

Also `role`, `players`, `peers`, `fake_players` and `zdos`. Each batch added, each removal and each measure is a
`load` event. HighSeat's `Big server sync` switch (section `2 - Big servers` of its .cfg) picks the send loop measured:
off, the game's own; on, HighSeat's; so one world can be measured both ways. A fake that has just joined is first sent
everything in its area, as a joining player is, so a measure right after a batch shows the join; the steady state
comes once the world bytes per fake fall to the trickle of what changes. The coroutine's own work (a few microseconds
a fake a frame) is in the frame time, and on a hosting game so is drawing every fake body near the host: a dedicated
server's figures are the server's alone.

**What fakes do not do.** They send nothing: the server's work receiving every player's updates (`RPC_ZDOData`) is not
in the figures, nor is a Steam socket's own work per send. What the game gives a fake to run (anything near it that no
other player near it holds: on a vanilla server its creatures and spawners too, on HighSeat only what HighSeat leaves to
players) stands still until a real player comes after the fake has gone. Creatures that a game near the fakes runs (the
host's, or the server's with HighSeat) fight them, and the fakes never take the damage. Random events never start at a
fake (it has no event keys); a drop made once per player (a boss's) counts the fakes. While a fake is in, the night
cannot be slept through (it is never in bed) and a dedicated server's clock runs. A fake's peer player id stays 0: the
game never reads it, and Lockstep keeps a saved roster of the peers that have one.

A first round, against the server's DevBridge (`S=http://127.0.0.1:7781` for a dedicated server beside the game, 7780
for a hosting game), with a baseline first and time between steps for each new area to be sent:

    curl -s "$S/load?measure=10"
    curl -s "$S/load?players=10&mode=spread"; curl -s "$S/wait?seconds=30"; curl -s "$S/load?measure=10"
    curl -s "$S/load?players=25&mode=spread"; curl -s "$S/wait?seconds=30"; curl -s "$S/load?measure=10"
    curl -s "$S/load?players=50&mode=spread"; curl -s "$S/wait?seconds=30"; curl -s "$S/load?measure=10"
    curl -s "$S/load?players=100&mode=spread"; curl -s "$S/wait?seconds=30"; curl -s "$S/load?measure=10"
    curl -s "$S/load?remove=all"
    curl -s "$S/load?players=10&mode=crowd"; curl -s "$S/wait?seconds=30"; curl -s "$S/load?measure=10"
    ...                                    # 25, 50, 100 the same way; x=&z= on a dedicated server nobody is on
    curl -s "$S/load?remove=all"

**Smaller world updates (`deltas=1`)** make the fakes added read HighSeat's delta format, as a player's game with
HighSeatPlus does: right after a fake joins, its hello (`HighSeatPlus_Deltas` with the protocol version) is handed to
the server's own `ZRpc` for its connection as if it had come over the network (`ZRpc.HandlePackage`), where HighSeat's
handler (registered on every peer by `ZDOMan.AddPeer`) takes it. From then on HighSeat sends it `HighSeat_ZDODeltas` in
place of `ZDOData`: each object whole, or as what changed since the record the fake is booked at. Both count as world
data; `delta_world_bytes` in the status is the delta part. Without HighSeat, or with its `Big server sync` off, the
hello changes nothing and the fake gets the game's format.

**Verifying (`verify=1`)** gives the fakes added their own copy of the world: every world package the server hands their
socket, in either format, is read on the spot (from a copy) by DevBridge's own reader, written from the game's
`ZDOMan.RPC_ZDOData` and the format, not from HighSeat's code: a whole record taken as the game takes it (a missing
object or newer data takes everything in it, a newer owner revision alone only the owner), a delta only when the copy
stands at exactly the revisions it starts from, else the object is asked for whole (`HighSeatPlus_FullCopy`, sent on the
fake's next tick, after the send that carried the delta is booked, as a real player's ask arrives later). Reading costs
the server's frame time, so measure without it. `/load?verify=1` alone then reports, for every verifying fake and every
object the server has it booked at (`ZDOPeer.m_zdos`, the revisions of the last record sent to it; the fake's own body
left out): the copy must stand at those revisions with the owner, position, flags, prefab, rotation, connection and every
list value of the server's record of them, byte for byte. The server's record is the object itself while it still stands
at those revisions (`against_object`), else HighSeat's history of sent records (`HighSeat.DeltaProbe`, by reflection:
`against_history`), else the object is `unverifiable` (it changed and the record is no longer kept). The reply:
`passed` (no `missing`, no `revision_mismatch`, no `value_mismatch`, no `unreadable_packages`), the counts, `ok`,
`awaiting_whole_copy` (asked for, not answered within two seconds), `extra_keys` (the copy has keys beyond the record:
the game's own updates never remove a key either, so only a sign that the server removed one), up to 12 `samples` of
problems (fake, id, prefab, what differs), and per fake what it received (packages in each format, whole and delta
records, deltas that did not fit, asks sent, objects held). With HighSeat's deltas working, `deltas_not_fitting` stays 0
for fakes: they write nothing of what they are sent.

    curl -s "$S/load?players=50&mode=crowd&radius=30&deltas=1&verify=1"; curl -s "$S/wait?seconds=30"
    curl -s "$S/load?verify=1"           # passed: true, and value_mismatch 0
    curl -s "$S/load?remove=all"
    curl -s "$S/load?players=50&mode=crowd&radius=30&deltas=1"; curl -s "$S/wait?seconds=30"
    curl -s "$S/load?measure=10"         # world_bytes_delta_fakes, highseat_deltas

## Testing

### Scenarios

`/scenario?file=<path.json>&timeout=120` runs a scripted test and replies `passed`, then for each step `ok`, `ms`, a
clipped `got` and, when it failed, the `reason`. The JSON can also be POSTed with `Content-Type: application/json`. A
file holds `name`, `setup`, `steps` and `cleanup` (lists of steps) and `continue_on_fail`; a bare list is just steps. A
step is one of:

```
{"do": "/console", "cmd": "spawn Greyling 1"}    any endpoint; its other keys are the arguments
{"eval": "Player.m_localPlayer.GetHealth()"}     the value after "Type = ", a bool as true or false
{"wait": 2}
{"wait_event": "death", "grep": "Greyling", "timeout": 30}
{"log_clean": "warning", "grep": "OpenKeep", "ignore": ["..."]}
```

Any step may add `name`; `json`, a JSON path into the reply (`state`, `[0].id`, `[?(@.prefab == 'Troll')]`); checks, all
of which must hold: `expect` (`ingame`, `>0`, `>=5`, `!=0`; a plain value means equal, numbers compare as numbers),
`expect_contains`, `expect_not_contains`, `expect_regex`, `expect_approx` with `tolerance` (default 0.01) and
`expect_count` (a list's items, the values picked, or text lines); `save`, which keeps the value for `${name}` in later
steps; `continue_on_fail` and `optional`. Text matches ignore case. Endpoint arguments whose names clash with step keys
(`/find`'s `name`) go in `"args": {...}`. A `timeout` in a `do` step goes to the endpoint.

A failed step skips the rest to cleanup, and cleanup runs every one of its steps; an optional step's failure is shown
but does not fail the run. `wait_event` looks from the start of the step before (`since`: `run`, `previous`, `now`);
`log_clean` from the start of the run. Each endpoint call runs on the main thread, as an HTTP call would, and one
scenario runs at a time. `timeout=` covers the whole run (default 300 s, max 595); a fifth of it, at most 15 s, is kept
for cleanup. Progress goes to the log as `[DevBridge] scenario <name>: ...`, and the end is a `scenario` event.
Examples are in `DevBridge/scenarios/`.

### Comparing instances

`/sync` puts one question to every DevBridge on this machine and compares the answers, to catch what works on a host
but not on a dedicated server. It finds the others on ports 7780-7789 (`ports=` narrows it) through `/status`, then
asks every instance, this one included, from threads of its own, so no game waits. `peers=1` lists each instance's
role, world, player and plugins, and the plugins whose versions differ or that some lack. `id=`, `nearest=` or
`hover=1` finds a ZDO here and compares its copies: owner, data and owner revisions, metres apart, and every stored
value (only here, only there, different). `expr=` compares an `/eval` result; an assignment runs on every instance.
`config=<plugin>` compares `/config` values. `"same"` is true only when every peer agrees; an unreachable peer is a
`problem` row, not an error.

On a bound player Charter writes the server's values into the config entries without saving the .cfg, so `/config`
there shows what the server pushed, and `charter.serverDiff` lists the player's own values beside them. Synced YAML
files are not config entries and do not show.

A dedicated server beside the game: install Steam's Valheim Dedicated Server tool, copy the `LocalTesting` profile's
`BepInEx` folder, `winhttp.dll` and `doorstop_config.ini` into its folder, and have the user start
`valheim_server.exe -nographics -batchmode -name DevTest -port 2456 -world DevTest -password devtest1 -public 0`.
Join it at `127.0.0.1:2456`; whichever starts second gets port 7781. (Untried on this machine.)

## A stage for new assets

The stage shows an asset from `ValheimAssets` in the running game, next to the game's comparable assets, lit and
shaded the way the game does it, with no mod code and no restart for each change. Everything on it is local to this
machine: nothing is networked, saved or seen by other players, and logging out removes it. It lives under one
`DevBridge_Stage` object in the world scene (`/ui?path=DevBridge_Stage&depth=3` shows it).

**Still copies.** `/place` and `/lineup` make a copy on an inactive bench, strip it there before anything in it wakes,
then wake it with `ZNetView.m_forceDisableInit` set, the way the game makes its own local copies (a network view that
wakes under it removes itself, so no ZDO is ever made; never "ghost init"). A still copy keeps what draws and sounds
(renderers, level of detail, animators, particles, lights, audio, `VisEquipment`, `LightLod`, `LightFlicker`, `ZSFX`)
and loses the rest: creature, AI, piece, item and network scripts, rigidbodies, joints and colliders (a bundle asset
keeps its colliders with `colliders=1`: "Solid copies" below). It does not move, think, fall, block, take hits or show
a health bar. Its animator plays the controller's default state (no root
motion, no animation events) until `/animate` says otherwise. A game creature is sized as the game sizes it (world
enemy size and world level), and with `gear=1` (the default) carries its default items and the first of its random
weapon, shield, armour and set.

**The row.** The first object stands `distance` metres (default 4) in front of the player, facing them (its +Z, the
workshop's front); later ones go beside it with `gap` (or `spacing`) metres between their drawn meshes: `/place` to the
right, `/lineup` alternating right and left so the new asset stays in the middle (`side=right|left|both`). Each stands
on the ground under it with its lowest drawn point on the ground (`sit=1`, the default; `sit=0` puts the pivot there),
raised by `height`, turned by `yaw`, sized by `scale`. `new=1` starts a new row where the player now looks; `at=x,y,z`
puts one object at an exact point outside the row. Clearing everything resets the row.

**Solid copies.** `/place?...&colliders=1` keeps the bundle prefab's own non-trigger colliders: the workshop's `col_*`
boxes and any box, sphere, capsule or mesh collider the prefab has (no mesh collider is made for it). They stay on the
layer each has in the prefab, or go on `static_solid` (the game's rocks and dungeon walls) where that is Default, so
the player walks on the copy, creatures and the game's pathfinding see it, and later copies in the row stand on it.
Everything else is as on any still copy: no rigidbody, network view or ZDO, nothing saved, this machine only.
`/placed` counts each object's `colliders` and names their layers. `/bundle?reload=` puts it back solid within the same
frame, so a player standing on it does not drop. It is not the default with `at=`, although location pieces are placed
with it: `at=` says where an object goes, not what it is, and a solid copy changes the world round it (it blocks the
player and creatures, traps or shoves a player it is placed on, and becomes the ground later copies stand on), so it
is asked for by name. An asset worn with `on=` cannot be solid.

**Dressing.** A workshop bundle keeps plain Standard placeholder materials; a mod dresses them in the game's own at
runtime (ValheimModLibs' `GameMaterials`). `dress=` does the same here, always starting from the materials the asset
had when placed:

| `dress=` | Material copied |
| --- | --- |
| `Creature` | the game's creature and item shader (`Custom/Creature`) as the Skeleton's body wears it; plain at gloss 0.1 |
| `Piece` | the game's building shader (`Custom/Piece`) as the wood chest wears it; plain at gloss 0.1 |
| `<game prefab>` | that prefab's body (its largest skinned mesh) or first renderer's material, or the renderer under `child=` |
| `none` | back to the bundle's placeholders |

The copy keeps the game material's shader, lighting, fog, rain and snow response and settings, and takes the
placeholder's baked albedo (`_MainTex`) and normal map (`_BumpMap`), as `GameMaterials.Dress` does. `plain=<gloss>`
then takes off the game maps laid out for the game model's UVs (metal mask, gloss, glow, style variants) and sets the
gloss, as `GameMaterials.Plain` does (plus the building shader's `_MetallicTex`); `plain=off` keeps them. `only=text`
dresses only the placeholder materials whose name contains the text, so one asset can wear several game materials
(one `/dress` per part). A bundle particle effect can be dressed from a game effect (`dress=vfx_...`): its texture
goes onto a copy of that effect's particle material.

Glow parts keep the bundle's own material, as the mods keep it (its Standard shader draws correctly in game): a
placeholder with emission on in a colour that is not black, and every material on a renderer under a child named
`glow*` (the workshop's GLOW parts, which may start dark for a mod to light). `glow=1` dresses them too. The reply and
`/placed` list them under `left as glow`. `dress=none` puts every material back to its placeholder.

**Wearing.** `/place?asset=<kit>&on=Skeleton` puts the asset on a still copy of a game creature, the way the mods
hang the workshop's kits: each top-level child named after a bone (`l_hand`, `RightHand`, `root`) hangs on that bone
at no offset. `bone=RightHand_Attach` hangs the whole asset on one bone at no offset, keeping its world scale, as the
game attaches a held item (so a weapon built in the game's attach frame sits in the fist). `gear=0` leaves the
creature's own weapons off. `/animate?swap=<game clip>:<bundle clip>` puts the workshop's clips in place of the
controller's, as the mods do with an `AnimatorOverrideController`; `/animate` alone lists the controller's clips,
parameters and what each layer plays, and `play=`, `trigger=`, `set=forward_speed:1.5`, `speed=` drive it.

**Effects and sounds.** `/effect?asset=<bundle prefab>` or `game=vfx_...` plays a particle effect at a placed object's
centre (`at=<id>`), a point, or the row, as the LocalEffects library plays them (no area damage, projectile, transform
sync or collider); `scale` resizes every particle system with the root; `life=` removes it after that many seconds.
`/sound?game=sfx_...` plays a game sound; `/sound?clip=<bundle AudioClip>&base=sfx_...` plays a workshop clip through
a copy of a game sound, so it gets that sound's mixer group, 3D rolloff, pitch and volume spread, delay and reverb (the
reply lists them). The camera hears it, the free camera included.

**Framing and light.** `/frame` points the game's own free-fly camera (the `freefly` console command's) at everything
placed (or `id=`, or `at=x,y,z&radius=`), from the side the row faces, turned `yaw` and tilted `pitch` degrees (default
12 down), at a distance that fits it in the view (or `distance=`), with the game's field of view (or `fov=`). It moves
the player 2 m behind the camera, out of the shot (`park=0` leaves them), and `hud=0` hides the HUD. `camera=player`
moves and turns the player instead and leaves the normal camera behind them (`zoom=`); it is approximate.
`/frame?off=1` returns to the normal camera and HUD. `/light?tod=0.5&env=Clear` fixes the time of day (0 midnight,
0.25 dawn, 0.5 noon, 0.75 dusk) and the weather environment at once, and `wind=<angle>,<0-1>` the wind; `list=1` lists
the environments, `reset=1` (or `off` for each) hands them back to the world. These are the fields the console's
`tod`, `env`, `resetenv` and `wind` commands set, set directly so no `devcommands` is needed; `skiptime` exists too but
moves the world's clock for everyone, so it is not used here.

### Looking at a new asset

```
B=http://127.0.0.1:7780
W=C:/Users/gglasgow/projects/ValheimAssets
S=<session scratchpad>
.\build.ps1 -Asset ecp_battleaxe_bone -Bundle ecp_preview          # in ValheimAssets: model, bake, bundle
curl -s "$B/wait?for=player&timeout=300"                           # the user has the LocalTesting profile in a world
curl -s "$B/bundle?load=$W/out/bundles/ecp_preview.windows"        # its assets by type: triangles, textures, clips
curl -s "$B/place?asset=ecp_battleaxe_bone&dress=Creature"         # 4 m ahead, facing the player, in the game's shader
curl -s "$B/lineup?prefabs=Battleaxe,BattleaxeCrystal,AxeBlackMetal,Skeleton&gap=0.4"   # the codex's references
curl -s "$B/light?tod=0.5&env=Clear"
curl -s "$B/frame?pitch=8&hud=0"
curl -s "$B/screenshot?out=$S/axe-1.png"                           # then Read the PNG
# change model.py, run build.ps1 again, then:
curl -s "$B/bundle?reload=ecp_preview"                             # the axe comes back in place, same id and dress
curl -s "$B/screenshot?out=$S/axe-2.png"
curl -s "$B/place?asset=ecp_battleaxe_bone&on=Skeleton&bone=RightHand_Attach&gear=0&dress=Creature"
curl -s "$B/frame?id=<its id>&yaw=30"                              # the Skeleton holding it
curl -s "$B/frame?off=1"; curl -s "$B/light?reset=1"; curl -s "$B/clear"
```

Effects and sounds the same way: `/effect?asset=<vfx prefab>&at=<id>` beside `/effect?game=vfx_ice_destroyed&at=<id>`,
`/sound?clip=<clip>&base=sfx_ice_destroyed` beside `/sound?game=sfx_ice_destroyed`. `/prefabs?kind=sfx&filter=troll`
finds game sounds and effects to compare with or play through.

### Limits of the stage

- **Local and temporary.** Nobody else sees the stage, nothing of it is saved, and it is not a test of the mod: the
  mod's own prefab registration, sync, AI and code still need the mod built and the game restarted.
- **One bundle name at a time.** Unity loads no two bundles of the same name. When a mod in the profile embeds the
  bundle (Elite Creatures Pack loads its bundles as the world loads), build the preview under another name
  (`build.ps1 -Bundle <name>_preview`) or disable that mod. A bundle only loads on the platform it was built for:
  `load=` takes the `.windows` build (a folder, or a path without the extension, finds it). Bundles are read into
  memory, so the file stays free for the next build to overwrite. If a rebuilt bundle fails to load, what was placed
  from it is gone: fix the build and `load=` again.
- **Reload puts assets back at the same pivot** with the same id, dresses and colliders, and clip swaps that used the
  bundle are applied again; a new version's size does not move it (place it again to re-sit it). Effects and sounds
  from the bundle are dropped, not replayed. The old copy goes and the new one comes within one frame, so a player
  standing on a solid copy stays up. Only when the new build does not load, or no longer has the asset, is the copy
  gone with its colliders: a player on it then falls (god mode keeps them alive).
- **What a dress reproduces:** the game material's shader and everything the shader does with light, fog, rain and
  snow, its settings (gloss, normal strength, culling, cutout), and the asset's own baked albedo and normal map.
  **What it does not:** any other map of the asset's own (a metal mask, a glow map, style variants: the dress uses the
  game's, or with `plain` none); anything the game's scripts set on a live object (creature level colours, a player's
  skin and hair, hit flashes, burning and wet looks, snow on pieces, wear and damage states); and any look a mod builds
  in its own code beyond Dress, Plain and keeping the glow parts (a glow lit or tinted at runtime, a tint, a scale),
  which only the mod shows. Particle
  effects keep their own colours, sizes and timings; a dress only moves the texture onto a game particle material.
- **Still copies are not live.** No IK, head look, footsteps, level stars or random looks; animation events do not
  fire, so effects and sounds tied to an attack's frames are not played (use `/effect` and `/sound` alongside). Gear is
  what the ObjectDB knows: creature-only attack items without a model are left out (the reply names them).
- **Fixed light is this machine's.** `tod` also changes this machine's own day and night checks, so where it owns the
  zones around (single player, a host) night creatures can spawn under a midnight `tod`.
- **The free camera takes the game's movement keys** (W, A, S, D, jump, crouch) and the mouse, and the player takes
  no input while it is on: keep the real mouse off the window, and `/frame?off=1` before driving the player again.

## Changing the running game

### The studio page

Press F3 in game (`Open key` under `[Studio]` in the .cfg) or open `http://127.0.0.1:7780/studio` in a browser. On the
left are the networked objects within the radius and the one under the crosshair; pick one and its transforms fill the
middle, each addressed by child indexes (`""` the object itself, `0/2` the first child's third child) with badges for
what it holds (mesh, particles, animator, sound, light, collider). The right side moves, rotates and scales the picked
part in steps or by typed values, shows its position in the object's own space (what a mod's code would place by),
copies either position as a C# `Vector3`, and plays it from the start (Space, or Play). At the bottom, search the
effects to attach: the effects of workshop bundles opened in the Workshop tab (or loaded with `/bundle`), mods' effect
templates (the inactive holders mods instantiate their effects from, such as `BundlePrefabs_bench/ecf_rune_vortex_1EFF00`)
and the game's `vfx_`/`fx_` prefabs; an attached copy is harmless and local, stays until removed and plays again on
Play. One from a workshop bundle is hung back on from the new build, in the same place, when that bundle reloads. Nothing is saved or sent: moved parts go back on Reset or when the
object reloads. Its calls are ordinary endpoints (`/studio/tree`, `/studio/set` and so on), usable from curl as well.

The Items tab finds the game's items (every item in the object database with an icon and a mesh, mods' too). Each word
of a search must appear in the item's name, its prefab, its group or the biome: `shield` lists every shield, `iron shield`
the iron ones, `swamp` everything of the Swamp's tier. Results come in groups (Shields, Swords, Helmets, Food...; a group
the search names first, then weapons, armour and the rest), each a row of boxes with a picture and the item's tier and
biome; the groups on the left jump to theirs. A box's picture turns when dragged; clicking it shows the item in the
viewer on the right, with its name, prefab, tier, biome, group and crafting station on top: drag to turn it, the wheel
zooms, double-click resets, and Front, Side, Back, Top and Spin set the view.

Under the viewer, **Spawn** gives the picked item to your player at the amount and level set beside it (Stack fills in a
full stack; Level shows for items with more than one): into the inventory first, made as the game makes new items (full
durability, this world's level), and what does not fit is dropped in front of you. The inventory is the player's own, so
it works on a dedicated server too. ☆ (beside Spawn, or on a box's picture) keeps the item in the **Favourites**; **Add
to group** puts it in a named group at that amount and level (choosing a group that has it changes them). The Saved list
on the left shows the favourites and the groups: click one to show its items as boxes, ▶ beside a group (or Spawn all
above it) spawns every item in it; a group's bar renames or deletes it, and an item picked from a group fills the amount
and level from it and can be taken out. `/studio/spawn?items=SwordIron:1:3,Wood:50` (or the list POSTed) spawns from
curl, `prefab[:amount[:level]]` entries; `/studio/items?prefabs=A,B` lists named items.

The Commands tab runs console commands as if typed in the F5 console: one per line, in order, a frame apart (Run, or
Ctrl+Enter), with what each printed under it in Output. Cheats need `devcommands` first, and `devcommands` turns them on
and off, so a group that starts with it switches them off again on a second run. ☆ Favourite keeps each line as a
favourite (▶ runs it, a click puts it in the editor); Save as group names the lines as a group (▶ runs them all, a click
opens the group in the editor, where it saves as you type). The right side lists the console's commands, the game's and
mods', with their descriptions and a cheat badge; a click adds one as a line. `/studio/console` (one command per line,
or POSTed) and `/studio/commands` are the tab's calls; `/console` also takes several lines now.

The favourites and groups of both tabs live in one file beside DevBridge's .cfg, `DevBridge.studio.json` in the
profile's `BepInEx/config` (`/studio/saved` reads it, `/studio/saved/save` replaces it), so they outlast the browser
and a restart, and an agent can read or edit them.

The Spawning tab puts anything networked in the world: every prefab the game and mods register (but players and the
game's `_` helpers), found by the name shown in game or by the prefab name, each word in either or in the group. Results
come in groups (Bosses, Creatures, Items, Pieces, Plants and pickables, Trees and rocks, Spawners, Effects, Other), the
search's own name first in each, as boxes with the shown name over the prefab; the viewer turns the picked one. Spawn puts
copies in front of you (2 to 20 m), facing you, as the game's `spawn` makes them (marked cheated, items at full
durability): what falls (creatures, items) a metre up, the rest on the ground or floor there. A creature takes a level
(1 to 10, stars + 1) and Tamed; an item an amount in stacks and an item level; anything else up to 50 copies. They are
networked objects you own, so everyone sees them. **Undo** removes the last spawn's copies still in the world, loaded or
not (the last 20 spawns are kept, until the game closes). `/studio/catalog?filter=` searches,
`/studio/spawn/world?prefab=Troll&amount=1&level=3&tamed=1&distance=3` spawns and `/studio/spawn/undo` takes back.

Above every tab, two switches and five buttons. **Time** (Off, Night, Morning, Day, Dusk) holds the time of day near midnight, just after
sunrise, noon or before sunset: the sky runs on at the game's pace for an in-game hour, then back for an hour, and again,
so it stays that time without jumps. **Weather** (Off, Clear, Rain, Storm, Fog, Snow, Blizzard, Ash, or any of the game's
weathers under More) holds one environment; a dungeon's or a boss's own still wins. Both are the game's own overrides
(what `tod` and `env` set), on this machine only: the world's clock runs on underneath, so plants, fermenters and the day
count are untouched (the readout shows the held clock beside the world's), while the sky and this machine's day and night
checks follow the switch (in single player or on a host, night spawns too). They carry over into the next world loaded
and end with the game; a `tod` or `env` from the console, `/light` or a film cue takes over and turns that switch off.
`/studio/sky?time=day&weather=Rain` sets them from curl (`off` for either), and `/studio/sky` alone reports them.

Between them, five buttons. **Screenshot** saves the game window, UI included, at full size as a PNG named by the time
taken (`2026-10-24 20-31-05.png`, `(2)` and on within one second) in the Screenshots folder (`Screenshots folder` under
`[Studio]` in the .cfg, empty for `<your Pictures folder>\DevBridge`); the frame is read at the end of a frame and the
PNG made on a worker thread, so the game does not hitch. **Free camera** lets the camera go from your character where it is and flies it like the game's
`fly` mode: it moves where it looks (forward while looking down goes down) at your fly speed, 5 m/s or 12 m/s with Run
(Shift) held, Jump (Space) up and Crouch (Ctrl) down, the mouse turning it, while your character stands still; press it
again to go back, and it lights up while on. The game's free-fly flag stays on (your character takes no input, other
mods see a free camera), but DevBridge places the camera after the game and every mod each frame, so neither the
game's own free-fly speed and smoothing nor a mod's camera changes (Broadside's steadied ship view) reach it. **Hitboxes** turns `/hitbox`'s view on and off: each melee
swing flashes its reach (red at its height, orange on the ground) and each hit on you draws a yellow line from the
attacker. **Colliders** turns `/overlay`'s collider shapes on and off: every collider within 30 m of you (or of the
free camera), creatures red, buildings orange, triggers green and the rest blue, redrawn twice a second. **No spawns**
stops the world's own spawning until pressed again: world spawns, spawner points, nests and raids (the Director's
`/cast?spawns=0`, the same switch, so a scene's `spawns` step lights or clears it); creatures already there stay. It works
where this game runs the spawning: all of it in single player or on a host, on a dedicated server only the areas this
game owns. It carries over into the next world loaded and ends with the game. `/studio/shot`, `/studio/camera?free=1|0`,
`/studio/hitboxes?on=1|0`, `/studio/colliders?on=1|0` and `/studio/spawns?on=1|0` are their calls.

The Screenshots tab shows the folder's PNG and JPG files as cards with a small picture (a 360 pixel JPG kept in the
folder's `.thumbs`, made when missing or older than the file), sorted newest or oldest first, by name or largest first
(remembered in the browser), with a name filter and the folder's total size. Clicking one shows it on the right at full
size with its pixels, size and time; the name box renames it (Enter; the extension is kept when left off; a name with
`\ / : * ? " < > |` or one taken already is refused). Delete, the Delete key or Delete ticked (tick several on their
cards) moves them to the Recycle Bin after asking; Show in folder and Open folder open Explorer. Calls: `/studio/shots`,
`/studio/shots/thumb?name=`, `/studio/shots/image?name=`, `/studio/shots/rename?name=&to=`, `/studio/shots/delete`
(`names=a.png,b.png`, or POST one a line) and `/studio/shots/open?name=`.

A shrunk capture (`/screenshot` wider than `maxWidth=`, `/burst` cells, the tab's small pictures) keeps the frame's own
brightness: until 2026-10-24 the shrink encoded the frame's colours a second time, so on a window wider than 1600 pixels
every `/screenshot` came out far too bright (a night frame four times over); they now match the game's own capture.

The pictures come from a booth of the studio's own: a still local copy of the prefab deep under the world, on a layer
the game does not use, drawn by its own camera under its own light (the game's sun, ambient, fog and wetness are swapped
out for that one render and put back before the game draws its frame), so nothing shows in the world and a picture
looks the same at noon or at night. Flat and long things are stood up to face the viewer (a shield's face, a sword
leaned across the picture as the game's icons show it); blockier ones stay as they lie, and creatures, pieces and
animated rigs stand as built, facing the viewer. Particles are shown at the moment in their first two seconds when the
most are alive. `/studio/view` draws any prefab, a piece or creature too, as a data URL or with `file=` a JPG for an
agent to read.

The tier is the biome an item is meant for, Meadows 1 to Ashlands 7, worked out from the game's data: raw materials by
where they are found (a fixed table), creature drops by where the creature spawns, and anything made by the highest tier
among its ingredients, its crafting station and a smelter's fuel. The ocean counts as Swamp tier. It is an estimate: an
item made only from things the studio cannot place (a mod's own materials) shows no tier.

The Workshop tab lists the bundles the asset workshop built for Windows (every `.windows` file under `ValheimAssets`:
the assets' `out` and `Exports/Bundles` folders and the root `out`, the newest build of each name; `Workshop folder`
under `[Studio]` in the .cfg, empty for `<user folder>\projects\ValheimAssets`), newest first, with a filter on name,
category and path. Clicking one loads it as `/bundle?load=` does (again when the file was rebuilt since) and shows its
models and effects as boxes in groups (Creatures, Rigged models, Models, Effects...) with their triangles; the viewer
turns them like items. **Reload** reads the file again after a rebuild: the pictures redraw, stage objects come back
(as `/bundle?reload=`) and attached effects are hung on again. Badges: `loaded`, `rebuilt` (the file is newer than what
is loaded: open or reload it) and `in a mod` (a mod embeds the bundle, so it is loaded under its name already and cannot
load twice: the tab shows the mod's copy, which only a rebuild of the mod changes, with Reload off; a `_preview` build
under another name shows the workshop's newest).

A bundle keeps plain Standard placeholder materials that a mod dresses in a game material when it loads
(`GameMaterials`: `Plain(Dress(game, placeholder), 0.1)`), so the viewer shows a model the same way, in the look its
kind gets: the building shader for a piece or a model under `Assets/Props`, nothing for an effect, the creature and item
shader for the rest. The picker beside Spin switches it (`look=creature`, `piece` or `workshop`, the placeholders as
built). Glow parts (materials named `*_glow`) and particles keep their own. A mod that dresses differently (a borrowed
game material, a tint) shows only in the mod. `/studio/workshop` lists the bundles, `/studio/workshop/open?bundle=`
opens one (`reload=1` reads it again), and `/studio/view?bundle=&prefab=&look=` draws a model. `#workshop/<bundle>`
after `/studio` opens the page on that bundle; `#items`, `#spawning`, `#workshop`, `#commands` and `#shots` pick a tab.

### Tuning values live

`/tune` changes a value on a prefab and on every loaded copy of it at once, so a fight can be adjusted without a
restart. `prefab=Troll&field=Character.m_runSpeed` names a component member (the field starts with the component); it is
written on the prefab and each live instance. `item=` names an item's shared data, the path read from there: a
creature's attack item with `prefab=` the creature, or a player item alone. It is written on the item prefab and every
loaded copy (creatures, players, containers, world drops), each distinct object once; a struct such as `m_damages` is
written back whole. `value=` takes a number, `true`, an enum name, text, `x,y,z` or `r,g,b,a`; `*1.2`, `/2` and `+0.5`
work from each copy's own value. Without `value=` the reply shows the prefab's value and each distinct live one;
`members=1` lists what is there. `list=1` shows the changes with their originals, `revert=all` or `revert=<n>` puts them
back (copies spawned since included), and `code=1` prints them as C# to paste into the mod, since a value a mod writes
at load returns on restart.

    curl -s "$B/tune?prefab=Troll&item=troll_punch&field=m_attack.m_attackRayWidth&value=*1.3"   # hit shape
    curl -s "$B/tune?prefab=Troll&item=troll_punch&field=m_aiAttackInterval&value=4"             # pause between punches
    curl -s "$B/tune?prefab=Troll&field=MonsterAI.m_minAttackInterval&value=2"                   # pause between any attacks
    curl -s "$B/tune?prefab=Troll&field=Character.m_runSpeed&value=*0.8"                         # speed
    curl -s "$B/tune?code=1"     # Troll / troll_punch: shared.m_attack.m_attackRayWidth = 0.39f; // was 0.3f

An item is one prefab however many creatures carry it: `prefab=Troll&item=troll_punch` changes every creature that
carries `troll_punch`. In Git Bash a value starting with `/` is turned into a path; write `value=%2F2` (or set
`MSYS_NO_PATHCONV=1`).

Changes are local to this machine. An attack is worked out on the attacker's owner, so a tuned creature fights
differently only where this machine owns it (single player, or the host for its creatures). A change reaches the next
swing (each attack starts from a copy). The game has no field for attack animation speed: the clips set the animator's
speed themselves through animation events.

### Swapping a real prefab's look

`/swap` puts a freshly built bundle prefab's look on a real prefab (a mod's creature, item or piece, or the game's)
while the game runs: on the prefab, so every new spawn, on its live copies in the world, the stage's still copies of it,
the build ghost and, for an item, the visuals characters, armour stands and item stands show. Each mesh renderer of the
prefab is paired with one of the bundle prefab's by path, then a path that ends the other, then renderer name, then mesh
name (`map=<bundle renderer>:<live renderer>` pairs by hand). A skinned mesh is rebound to the live skeleton by bone
names; one whose bones are missing fails and keeps its look. By default each material stays the live one (the mod's
dressed game shader) as a copy wearing the bundle's textures; `materials=replace` uses the bundle's placeholders,
`materials=keep` leaves them (for a mod that dresses by placeholder name, like the mimic). `clips=1` overrides the
animators' clips of the same names, keeping a fighting creature's state. The reply lists each renderer as swapped
(triangles before and after), kept or failed, the bundle's unused renderers as missing, and the copies reached.
`watch=1` reloads the bundle when its file is rebuilt and swaps again in the same frame, as `/bundle?reload=` does;
`revert=1` puts everything back, copies spawned since included. Copies made after the swap (networked copies loaded or
spawned, items worn or put on a stand) are caught as the game makes them and take it within a second, without the world
being walked again; `/swap?list=1` walks everything once and reaches anything left over. Only this machine sees it:
colliders, AI and networking are untouched, and swaps last until reverted or the game closes, across logouts (a mod's
prefab built anew for each world takes the swap again within a second). A mod that embeds the bundle holds its name,
so build the preview as `<name>_preview`.

    .\build.ps1 -Asset crypt_mimic -Bundle ecp_mimic_preview          # in ValheimAssets
    curl -s "$B/swap?prefab=ECP_CryptMimic&load=$W/out/bundles/ecp_mimic_preview.windows&asset=crypt_mimic&materials=keep&clips=1&watch=1"
    curl -s -G --data-urlencode "cmd=spawn ECP_CryptMimic 1" "$B/console"
    # change model.py, run build.ps1 again: a second or two after it writes the bundle the mimic wears the new build
    curl -s "$B/swap?list=1"; curl -s "$B/screenshot?out=$S/mimic-2.png"
    curl -s "$B/swap?prefab=ECP_CryptMimic&revert=1"

Not covered: ragdolls (their own prefabs: swap them separately), icons, colliders, the renderer objects' own transforms,
and copies a mod made of a swapped game prefab while the world loaded (prefabs of their own); mod code that sets
materials or controllers again at runtime wins over the swap.

### Reloading a mod without a restart

`/reload?mod=OpenKeep` swaps a mod's code in the running game. Mono cannot unload an assembly, so the old copy stays
loaded but is taken apart: the Harmony patches whose methods live in its assembly come off, its plugin is switched off
at once, its MonoBehaviours in the loaded scenes are destroyed (the plugin component last), its console commands, RPC
handlers and event handlers are removed, and the timers and asset bundles its static fields reach are stopped or
unloaded. The rebuilt DLL is renamed (`OpenKeep-reload-1`), written to `BepInEx/cache/DevBridgeReload` and loaded; the
new plugin starts as at game start, and its `Terminal.InitTerminal` patches run again so its commands come back. A DLL
that does not load changes nothing.

The loop: build the mod, then `/reload?mod=<Mod>`; or `watch=<Mod>` once, and every build reloads by itself.
`list=1` shows which mods run an older build than their DLL.

Patch logic, UI code, commands and settings apply at once. What a mod sets up as a world loads (prefabs on
`ZNetScene.Awake`, items on `ObjectDB.Awake`, RPCs on `ZNet.Awake` or `ZoneSystem.Start`) comes with the next world
load, so reload such mods at the main menu, then load the world; the reply's `takesEffect` says which applies. YAML
files load at the main menu: reloaded there, a mod reads them at once; reloaded in a world, after the next visit to
the menu.

Left behind, and listed in `leftBehind`: components on prefabs and on the inactive holders mods keep prefab copies
in, UI the old copy built without a component of its own, running threads, coroutines it started on game objects.
Each reload keeps one more copy in memory: restart now and then, and always before a final test. Only this machine
changes: it still talks to other players (RPC names stay the same), but a client's server-bound settings are its own
until it reconnects, and SyncedConfig looks for YAML files beside the cache copy, not the plugin DLL.

## Notes and limits

- A cheat command typed or sent while dev commands are off turns them on first, then runs (single player or the
  host only; `World/AutoDevCommands.cs`, 2026-10-24).

- The game keeps running and accepting injected input while it is in the background (the bridge turns on
  `runInBackground` and the Input System's ignore-focus mode). Keep the window visible, not minimized, or screenshots
  come out blank, and keep the real mouse cursor off the game window, since the OS still sends it mouse moves there.
- `/click` sends pointer events straight to UI elements; it cannot trigger anything that polls the mouse. Use `/mouse`
  for that (drags, camera, world interaction).
- Text typed into input fields is set with `/type`; key presses from `/key` do not type characters into them.
- Release anything held with `/key?up=all` when done.
- The bridge never launches or closes the game. Nobody runs it unless the user says so.
- Listening on 127.0.0.1 only, with no authentication: any local process can drive the game while it runs. Requests
  from a web browser (an `Origin`, `Referer` or `Sec-Fetch-Site` header) or naming another host than 127.0.0.1 or
  localhost are refused with 403, so a web page cannot reach `/eval` or `/reload`. The one page answered is DevBridge's
  own `/studio`: opened from the address bar only and never framed, its calls carry a token made fresh at each start
  that no other page can read, and they reach the `/studio/` endpoints only.
