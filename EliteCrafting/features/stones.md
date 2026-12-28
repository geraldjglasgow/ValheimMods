# EliteCrafting - specification: Runes

One feature of the mod, specified on its own. The other feature files sit beside it; `../SPEC.md` is the whole-mod
behaviour document they are all drawn from.

This file covers the seven runes: how a rune is applied, every refusal, and what each rune does, step by step, with its
edge cases. Players see **rune**; the code keeps the internal word **stone** (`StoneDef`, `StoneVerb`, the `Stones/`
folder, this file's name, the localization keys `$ecf_stone_<id>`, the message ids `stone_disabled` and
`not_enough_stones`), as it keeps **affix** where players see **inscription**. **Rarity counts, promotion and the
inscription roll** are `rarity.md`; **tier ceilings** are `item-tier.md`; **where runes drop** is `drops.md`; **the
YAML fields** are `economy-yaml.md`.

Numbers are defaults and all of them are configurable in the `runes:` section of `EliteCrafting_economy*.yml`. The
YAML can tune or disable a rune; it cannot add one.

**Status: five runes since 2026-12-25** (user decision): Awakening, Recasting (Magic and Rare), Ascension, Tempering and the
Serpent (players: the Sealed Rune). The Tempering Rune took the Cleansing Rune's place and kept its id `cleansing`, prefab
and tablet, so held stacks carried over. Shaping and Consecrated were removed on 2026-10-07; where this file still names
them it is history. Counts are Magic 2, Rare 3. Rolls checked offline; Awakening, Recasting, Ascension and Tempering used in game
2026-12-25 (rune-table.md section 8), the Sealed Rune not.

---

# 1. Applying a rune

The mechanism - gesture, pipeline, refusal display, confirm gate, cost payment - is owned by `applying-stones.md`.
This section restates it from the runes' side; where the two differ, `applying-stones.md` is the mechanism and this
file is the per-rune content.

## The gesture

The player picks up a rune stack in the inventory and clicks it onto the target item (InventoryGui patch). One use
per click. Costs above 1 are taken from **the held stack only** - runes in other stacks are not pooled (judgement
call: the player sees exactly which stack pays). A rune dropped onto **another rune** is not a use at all: the game
merges or swaps them as usual (`applying-stones.md` section 1).

## The check order

Every check runs **before** anything changes. The first failing check refuses the rune with its message, and **a
refusal never consumes anything**.

1. Both the rune and the target are in the player's **own inventory** (not an open container, not the ground).
2. The target is a **magic base** (`item-data.md` section 2: max stack 1, resolves to a slot, not a rune).
3. The target's data format is not newer than this build's (`item-data.md` section 8).
4. The rune has a **live definition** in the economy YAML.
5. That definition is **enabled** and its verb is one this build performs.
6. The target is **not sealed**.
7. The target is **not equipped**, only when the synced "modify equipped items" setting is off (default on).
8. The target's rarity is **known** (an owner has not removed it from the YAML - `item-data.md` section 6).
9. The target's rarity is in the rune's **`applies_to`**.
10. The held stack holds at least the rune's **cost** for that rarity (the rarity *before* the rune acts).
11. The rune's own **precondition** (the item is full, for Shaping and Consecrated).
12. The **dry run**: the rune's action is carried out on a copy of the item's parsed record. If the result is
    invalid - the pool could not supply an inscription - the rune is refused with that reason. The dry-run record is
    exactly what commits; nothing is rolled twice.
13. The **confirm gate**, for runes with `confirm: true` (section 6). Last on purpose: the player is only ever asked
    to confirm a rune that would work.

## Commit

On success, in this order, all on the owning client in one frame:

1. The dry-run result is written to the item's custom data (one write; the parse cache entry is replaced).
2. The cost is removed from the held stack; the rest of the stack stays on the cursor.
3. If the item is equipped, the equipment rebuild runs (aggregated status effect and item-local caches).
4. A feedback message (section 3) and the vanilla item-move sound. Phase 3 adds a transient effect, sent only to the
   peers that can see the player (`applying-stones.md` section 6).

**Transactional by design.** Because every rune acts on a copy and commits only on success, there is no state in
which a rune was consumed and the item half-changed, and every "cannot" is discovered before the player pays.

**What "success" means**, for every rune: the dry run produced a valid new item state. The Serpent Rune's
`seal_only` outcome changes nothing but the seal; that is still a success and still costs the rune. Refusals are only
for outcomes known *before* rolling.

---

# 2. Refusals

Every refusal: rune kept, item unchanged, message shown in the center of the screen. English text is the default for
the localization key; `$1`, `$2`, `$3` are the game's own placeholders, filled by the code (`applying-stones.md`
section 2).

| Message id | English text | Raised by |
| --- | --- | --- |
| `$ecf_msg_not_own_inventory` | Runes work only on items in your own inventory. | all |
| `$ecf_msg_stone_out_of_reach` | Take the rune from your inventory or the chest you have open. | all |
| `$ecf_msg_not_magic_base` | This item cannot hold inscriptions. | all (includes stackable items) |
| `$ecf_msg_newer_format` | *(owned by `item-data.md`)* | all |
| `$ecf_msg_unknown_rarity` | *(owned by `item-data.md`)* | all |
| `$ecf_msg_stone_disabled` | The $1 is disabled on this server. | all |
| `$ecf_msg_sealed` | This item is sealed. No rune can change it. | all |
| `$ecf_msg_equipped` | Unequip this item first. | all, only when modifying equipped items is off |
| `$ecf_msg_wrong_rarity` | The $1 does not work on $2 items. | all |
| `$ecf_msg_not_enough_stones` | You need $1 $2 for this. | all with cost above 1 |
| `$ecf_msg_affixes_full` | This item cannot hold another inscription. | Shaping, Consecrated |
| `$ecf_msg_no_eligible_affix` | No inscription can roll on this item. | Awakening, Shaping, Recasting, Ascension, Consecrated (dry run) |
| `$ecf_msg_temper_nothing` | Every inscription on $1 is already the best it can hold. | Tempering |
| `$ecf_msg_temper_best` | $1 is already the best this item can hold. | Tempering |
| `$ecf_msg_temper_at_table` | Pick the inscription to temper at the Rune Table. | Tempering |
| `$ecf_msg_confirm_required` | Hold Shift to use the $1. | Serpent (hold-Shift mode) |

The confirm dialog (dialog mode) uses `$ecf_ui_confirm_title` ("Use the $1?") and `$ecf_ui_confirm_body` ("$2
cannot be undone."); they are labels, not refusals.

---

# 3. Feedback messages

Shown on success. Owned here so every rune has one; styling is the display file's.

| Message id | English text | Rune |
| --- | --- | --- |
| `$ecf_msg_promoted` | $1 rises to $2. | Awakening, Ascension |
| `$ecf_msg_affix_added` | $1 gains $2. | Shaping, Consecrated |
| `$ecf_msg_rerolled` | $1 is recast with new inscriptions. | Recasting |
| `$ecf_msg_tempered` | Tempered: $1 (the new roll) | Tempering |
| `$ecf_msg_temper_held` | No better: $1 (the roll not kept) | Tempering |
| `$ecf_msg_corrupt_seal` | The Serpent seals $1. Nothing else changes. | Serpent, `seal_only` |
| `$ecf_msg_corrupt_add` | The Serpent seals $1 and grants $2. | Serpent, `add_inscription` |
| `$ecf_msg_corrupt_chaos` | The Serpent seals $1 and twists every inscription. | Serpent, `chaotic_reroll` |

---

# 4. Rules every rune shares

These hold for every rune unless its own section says otherwise; the per-rune tables below repeat only what differs
or needs stating.

- **Sealed** items refuse every rune (`$ecf_msg_sealed`). Sealed is permanent: no rune lifts it
  (`../DECISIONS.md` STN-1).
- **Equipped** items may be modified by default (synced setting, default on). When on, the equipment rebuild runs on
  commit. When off, `$ecf_msg_equipped`.
- **Stacks**: no magic base is stackable, so a rune can never meet a stack of magic items. A rune dropped on any
  stackable item (arrows, food, materials) is `$ecf_msg_not_magic_base`; dropped on another rune, the game merges or
  swaps them as usual (`applying-stones.md`).
- **Dormant (orphaned) inscriptions** - inscriptions whose id is no longer defined, or is disabled (user decision:
  kept, shown greyed, inert):
  - they **count** toward the rarity's minimum and maximum (they occupy space until removed), so they can make an
    item full for Shaping and Consecrated;
  - promotion, Shaping and Consecrated keep them;
  - Recasting and the Serpent's `chaotic_reroll` remove them - that is how a player clears them; Tempering skips them.
- The item's **vanilla upgrade level**, durability, crafter name and variant are untouched by every rune.
- **Tier ceiling and window** apply to every roll except the Serpent's `chaotic_reroll` (`item-tier.md` section 6).
- **Only promotion changes the rarity** (Awakening, Ascension, inheriting at the Rune Table); nothing lowers it.
- **Cost** defaults to 1 for every rune at every rarity; 0 makes a rune free.
- **Tier floor** (`tier_floor`) defaults to none for every rune. Set, it is the weakest inscription tier the rune's
  added inscriptions may roll.

---

# 5. The catalog

| id | Display name | Prefab | Verb | applies_to | Cost | Confirm | Does |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `awakening` | Awakening Rune | `ECF_Awakening` | promote | normal | 1 | no | Normal -> Magic, two inscriptions |
| `recasting` | Recasting Rune | `ECF_Recasting` | reroll | magic, rare | 1 | no | every inscription replaced by a new one, the rarity stays |
| `ascension` | Ascension Rune | `ECF_Ascension` | promote | magic | 1 | no | Magic -> Rare, inscriptions kept, a third added |
| `cleansing` | Tempering Rune | `ECF_Cleansing` | temper | magic, rare | 1 | no | one inscription rolls its tier and value again, the better roll stays |
| `serpent` | Sealed Rune | `ECF_Serpent` | corrupt | magic, rare | 1 | **yes** | one of three outcomes, then sealed for good |

**Only these five ids exist** (and the chisel and gems, sockets.md). The list is fixed in code (`StoneCatalog`); a `runes:`
entry with any other id is an error, and an entry may name no prefab but its own. Display-name localization:
`$ecf_stone_<id>`, description `$ecf_stone_<id>_desc`.

**The path of an item:** Awakening makes it Magic (2), Recasting rerolls it as often as the player likes, Ascension makes it
Rare (3), Recasting still works, Tempering raises the inscriptions worth keeping, the Sealed Rune ends it. At the Rune Table
an essence steers the first three (rune-table.md section 4).

---

# 6. The confirm gate

The Serpent Rune (`confirm: true`) and inheriting at the Rune Table cannot be undone.

- **Hold-Shift (default):** clicking without Shift held refuses with `$ecf_msg_confirm_required`; clicking with Shift
  applies.
- **Dialog:** clicking opens a yes/no dialog naming the rune and item; yes applies (all checks re-run at that
  moment - the item may have changed), no or closing does nothing.
- **Off:** applies immediately.

The mode is a **client preference** in the `.cfg` (`Confirm destructive runes`), unsynced: it protects the player
from their own mouse, not the server from the player. Which runes are gated is **synced**, in the rune entry's
`confirm` field.

---

# 7. Awakening and Ascension (verb `promote`)

Each moves an item exactly **one rarity up** from the rarity in its `applies_to`: Awakening Normal -> Magic,
Ascension Magic -> Rare.

## Behaviour

1. Checks (section 1).
2. Promote per `rarity.md` section 3: rarity + 1; keep every inscription; add `max(new.min - count,
   rolling.promote_adds_at_least)` inscriptions, capped at the new maximum.
3. Success: the rarity changed and the inscriptions were added.

| From | Rune | To | Added |
| --- | --- | --- | --- |
| Normal (0) | Awakening | Magic | 1 |
| Magic (1) | Ascension | Rare | 2 (to Rare's minimum of 3) |
| Magic (2) | Ascension | Rare | 1 |

## Edge cases

| Situation | Result | Message |
| --- | --- | --- |
| Wrong rarity (Ascension on a Normal item, Awakening on a Magic item) | refused | `wrong_rarity` |
| Pool cannot supply the inscriptions promotion needs | refused | `no_eligible_affix` |
| Sealed | refused | `sealed` |
| Dormant inscriptions present | kept, count toward the new count | - |
| Equipped | allowed (setting on); rebuild on commit | - |
| Item already at the new rarity's maximum (an owner changed the counts) | rarity changes, nothing added | `promoted` |
| An owner put the top rarity in a promote rune's `applies_to` | refused: there is no rarity above it | `wrong_rarity` |
| Upgrade level | untouched | - |

---

# 8. Recasting Rune (verb `reroll`)

Rolls the item completely fresh at its own rarity (user decision 2026-10-05; Rare since 2026-12-25): every inscription,
dormant ones included, goes, and as many as the rarity holds are drawn. An essence guarantees one of them. No confirm gate:
it is the rune a player spends again and again (an owner can set `confirm: true`).

| Situation | Result | Message |
| --- | --- | --- |
| The pool cannot supply the rarity's minimum | refused, nothing changes | `no_eligible_affix` |
| Normal | not in `applies_to` | `wrong_rarity` |
| Sealed | refused | `sealed` |
| Equipped | allowed; rebuild | - |

---

# 9. Tempering Rune (verb `temper`)

One inscription the player picks rolls its tier and value again, by the ordinary odds of the item's level and class
(weaker tiers more often), and **the better of the old and the new roll stays** (user decision 2026-12-25: it never makes a
line worse, so the Sealed Rune stays the one gamble). The rune is used either way. On Deep North gear a line starting at
its weakest reaches T3 after about 6 runes and T1 after about 36.

- **Which inscriptions** (`TemperOps.CanImprove`): active, with a value (not an on/off one), below the best this item can
  roll of it. One its class no longer rolls tempers as an `allowed` one (its top tiers closed).
- **The pick**: at the Rune Table, a pill (`StoneJob.Line`). Clicked onto an item, the rune takes the only candidate, or asks
  about each in turn with the game's yes/no popup, the one tempered last on that item first (`LineChooser`).
- Only one inscription can change; its id, the others, the rarity, sockets and gems never do.

| Situation | Result | Message |
| --- | --- | --- |
| Better roll | the inscription takes it | `tempered` |
| Same or weaker roll | nothing changes, the rune is used | `temper_held` |
| Nothing on the item can improve | refused | `temper_nothing` |
| The picked one cannot improve | refused | `temper_best` |
| Several candidates and no popup available | refused | `temper_at_table` |
| Sealed, Normal | refused | `sealed`, `wrong_rarity` |

---

# 10. Serpent Rune (verb `corrupt`), confirm gate

Corrupts an item: one random outcome from a weighted table, then the item is **sealed** for good - no rune works on
it again. The rarity never changes.

## Outcome table (defaults)

| Outcome id | Weight | What happens | If it cannot be carried out |
| --- | --- | --- | --- |
| `seal_only` | 35 | Nothing but the seal | - |
| `add_inscription` | 35 | Add one inscription (normal roll, ceiling and window); may exceed the rarity's maximum by `overflow` (default 1): a 3rd on a full Magic item, a 7th on a full Rare | falls back to `seal_only` |
| `chaotic_reroll` | 30 | Remove **every** inscription (dormant ones included); draw the count in the rarity's range; roll each with **any tier the inscription defines, uniformly**, ignoring ceiling, window and floor (`item-tier.md` section 6) | if the pool cannot reach the count, fill what it can; if it can fill none, `seal_only` |

Weights are relative; any outcome can be given weight 0. A table whose every weight is 0 disables the rune with a
load warning (`economy-yaml.md` section 9).

## Behaviour

1. Checks, including the confirm gate.
2. Draw the outcome by weight. Carry it out on the copy; fall back as the table says.
3. Set sealed (`ecf_sealed = serpent`). Commit.
4. Success: always, once the checks pass - `seal_only` is a success.

The outcome is drawn in the dry run, and that dry run is what commits. In Dialog mode the Yes re-runs the checks and
so draws afresh; the player never saw the first draw.

## Edge cases

| Situation | Result | Message |
| --- | --- | --- |
| Normal | not in `applies_to` (nothing to corrupt) | `wrong_rarity` |
| Already sealed | refused | `sealed` |
| Rare with 6 + `add_inscription` | a 7th inscription | `corrupt_add` |
| Magic with 2 + `add_inscription` | a 3rd inscription; still Magic | `corrupt_add` |
| `add_inscription` with no candidate left | sealed, nothing else changes | `corrupt_seal` |
| An owner put `normal` in `applies_to` + `add_inscription` | sealed, nothing else changes (a Normal item holds no inscriptions) | `corrupt_seal` |
| Dormant inscriptions | removed by `chaotic_reroll`; untouched otherwise | - |
| Equipped | allowed; rebuild | - |
| No Shift held | refused | `confirm_required` |

---

# 11. The rune items themselves

- Stackable (default 50), light (default 0.2), tradeable, teleportable, no trade value, drop as world items. `stack`
  and `item_weight` in each rune entry (`economy-yaml.md` section 4).
- **Prefabs come from code, not from the YAML** (`configuration.md` section 5, `prefabs.md`): all seven are registered
  on every peer, identically, whatever the YAML says. A rune the YAML disables must still exist as a prefab, or the
  game would delete stacks of it from chests and inventories on load.
- `enabled: false` (or no live definition at all) means: never drops, cannot be applied (`stone_disabled`), still
  exists as an item that can be stored and traded (`../DECISIONS.md` RC-3).
- Visuals (base mesh per group, tint) are `prefabs.md`'s.

---

# 12. Multiplayer

- Runes apply **only in the player's own inventory**, on the client that owns it. No container is ever edited
  remotely, so there are no ownership races.
- The rules (applies_to, costs, outcome tables, confirm list, enabled) are server-synced and lockable. The dice roll
  on the client under the server's odds.
- The changed item travels in the game's own item serialization: inventory saves, containers, the ground,
  tombstones. No netcode for the result.
- Refusals are decided identically for host-less clients on a dedicated server, because every check reads either the
  item or the synced rules.
- The only RPC is the Phase 3 transient feedback effect, scoped to peers who can see the player.

---

# Build checklist

- [ ] Click-to-apply in the inventory; cost from the held stack
- [ ] Check order 1-12; every refusal keeps the rune
- [ ] Dry run on a copy, single commit, cost after commit
- [ ] Every refusal and feedback message id localized
- [ ] Awakening and Ascension: one rarity up, the counts of section 7
- [ ] Shaping and Consecrated: one more inscription, refused when full
- [ ] Recasting: every inscription replaced, Magic stays Magic and Rare stays Rare; refused on Normal
- [ ] Tempering: one picked line, never worse, the rune used either way
- [ ] Serpent: three outcomes and their fallbacks, seal, rarity unchanged
- [ ] Confirm gate: hold-Shift / dialog / off, client preference
- [ ] Prefabs registered for disabled runes

## Work log

| Date | What changed | Commit |
| --- | --- | --- |
| 2026-09-23 | Specified in Phase 0 (the earlier stone catalog). | pending |
| 2026-10-02 | Rewritten for the six runes and three rarities (user decision); built. Not tested in game. | pending |
| 2026-10-04 | The Recasting Rune, verb `reroll` (user decision); built. Not tested in game. | pending |
| 2026-10-04 | Recasting never removes an inscription: it rerolls one to all of them in place (user decision); built. Not tested in game. | pending |
| 2026-12-25 | Tempering replaces Cleansing (verb `temper` for `strip`), Recasting on Rare, essence for every rolling rune (user decision); rolls checked offline. | pending |

---

# Decisions

Judgement calls are in `../DECISIONS.md` (sealed refuses every rune: STN-1; the confirm mode: APP-4; disabled runes
keep their prefab: RC-3) and the 2026-10-02 entry of `../PLAN.md`'s Decisions log.
