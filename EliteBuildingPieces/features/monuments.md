# Monuments (section 11)

Runestones that carry the player's words, a statue of each boss, and the plinth they stand on. Code in
`src/Sets/Monuments`, words in `translations/English.monuments.yml`. Nobody has run it in the game yet.

| Piece | Prefab | Copies | Cost (all at the stonecutter) |
| --- | --- | --- | --- |
| Carved runestone, 2.7 m, 200 letters | `EBP_Runestone` | `sign` | 15 Stone, 2 Coal |
| Waystone, 1.2 m, 60 letters | `EBP_Waystone` | `sign` | 5 Stone, 1 Coal |
| Stone plinth, 0.8 m | `EBP_Plinth` | `stone_pillar` | 8 Stone |
| Eikthyr | `EBP_StatueEikthyr` | `stone_pillar` | TrophyEikthyr, 25 Stone, HardAntler |
| The Elder | `EBP_StatueElder` | `stone_pillar` | TrophyTheElder, 25 Stone, 5 ElderBark |
| Bonemass | `EBP_StatueBonemass` | `stone_pillar` | TrophyBonemass, 25 Stone, 10 BoneFragments |
| Moder | `EBP_StatueModer` | `stone_pillar` | TrophyDragonQueen, 25 Stone, 5 Crystal |
| Yagluth | `EBP_StatueYagluth` | `stone_pillar` | TrophyGoblinKing, 25 Stone, 2 BlackMetal |
| The Queen | `EBP_StatueQueen` | `stone_pillar` | TrophySeekerQueen, 25 BlackMarble |
| Fader | `EBP_StatueFader` | `stone_pillar` | TrophyFader, 25 Grausten |
| The Frozen King | `EBP_StatueFrozenKing` | `stone_pillar` | FrozenKingDrop, 25 Stone, 2 Chain |

All in the Furniture tab after the sign. A statue shows once its materials are known, so after its boss. Statues give
1 comfort in the Decor group (one of the group counts). Pivots are on the ground, fronts face -z.

## How it works

- **Words**: the game's `Sign`, unchanged: text and author in its own ZDO keys, its word filter, its ward check, its text
  window. `Runestones.Write` (Dress) moves the kept `Canvas` onto the face, reddens the text, gives it room (it sizes
  itself, and is cut off below the room) and raises the letter limit. No ZDO key or RPC of our own.
- **Stone, not wood**: after `ZNetScene.Awake`, on every peer, `StoneWords.Harden` gives both runestones the stone wall's
  effects, damage rules and fire rules.
- **Hover text**: a postfix on `Sign.GetHoverText` breaks a runestone's words into lines. Other signs are left alone.
- **`Likeness`** carves a game mesh part by part (a crown in iron, only the eyes and teeth of Bonemass' bones).
  **`Sculpt`** holds what is made by hand: hewn blocks, lumps, horns, plates. **`Serpent`** is the runestone's band.

## Decisions

- The bodies of the stones and the pillars behind the heads are the game's boss stones without their chains, in the plain
  part of Eikthyr's boss stone texture. Runestones are not registered prefabs.
- The runes on the band read "raisti stain tina" (raised this stone), as on real runestones.
- Eikthyr's trophy mesh cannot be read: he is the deer trophy's head with his own hard antlers.
- Every seeker mesh is unreadable, and the Frozen King has no trophy and only skinned meshes: both are built by hand
  (`CarvedQueen`, `CarvedKing`). `FrozenKingDrop` stands in for the trophy.
- The kit lays a tiling swatch 100 m wide round `Sweep` and `Lathe`, which turns marble and iron to noise. `Rock` has
  strips of them for round work (`BlackMarbleRound`, `JotunRound`, `IronRound`).
- The boss stone material has no worn version, so grey monuments look the same when damaged.

## To try in the game

- [ ] The icons show fronts; each statue appears after its trophy is picked up, and not before.
- [ ] Runestone: write 200 letters, then a few; the text stays inside the serpent, readable at 5 m, not glowing at night.
- [ ] Write with a backslash and n for a line break, open it again and save: the lines stay.
- [ ] A second player sees the same words, also after walking away and back; no writing inside a foreign ward.
- [ ] Hit a runestone: it sounds and breaks like stone, does not burn, and gives its cost back when taken down.
- [ ] Red (runes, eyes) uses the jute carpet's rug shader: no flicker against the stone, right in rain and snow.
- [ ] Moder's and the Frozen King's crystal looks right against the stone behind it.
- [ ] An item stand snaps to the plinth's top; statues on a slope show no gap under the foot.
- [ ] A dedicated server starts with no errors from this mod in its log.
