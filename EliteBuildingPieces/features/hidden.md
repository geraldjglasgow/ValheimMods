# 9. Hidden Doors (Hidden)

Doors nobody can tell from a bookcase or a stone wall. Not yet run in the game.

| Piece | Prefab | Copies | Cost | Station |
| --- | --- | --- | --- | --- |
| Bookcase, 2 x 2 m | `EBP_Bookcase` | `woodwall` | 12 fine wood, 6 leather scraps, 2 resin | Workbench |
| Bookcase door | `EBP_HiddenBookcase` | `wood_door` | the same and 8 iron nails | Workbench |
| Hidden stone door, 2 x 2 x 1 m | `EBP_HiddenStoneDoor` | `stone_wall_2x1` | 8 stone, 4 iron | Stonecutter |

## How it works

- **The door** is the game's Door: state in the ZDO, its RPC to the owner, wards, sounds. No keys or RPCs of our own. The
  stone wall has no Door, so it gets one, with the wood gate's animator (its states time the use) and the grinding of the
  dvergr's secret door, lent when the scene wakes (`LentParts`).
- **The leaf** (`SecretLeaf`) carries the whole look, new and worn, and follows `Door.SetState` on every peer, the
  dedicated server included; a door that loads open is open at once. The bookcase swings 100 degrees away from the user in
  1.6 s, round the edge on the side it opens to. The stone sinks 1.2 m back, then slides 2 m aside (towards -x), 2.6 s.
- **The same look:** the bookcase door lays the plain bookcase's own shape with its seed, book for book; the stone door is
  two of the game's 2x1 meshes with their snap points.
- **A body only while it moves or stands open.** The hammer's aim ignores colliders with a Rigidbody, so a closed door with
  one could not be built on, and would tell. This is why the leaf is made in Dress and not as a shape's Node, which the
  kit gives a body for good. Four 2 cm colliders round the opening never move and hold up what stands on the piece.
- **Who knows** (`SecretAccess`). Under an enabled ward: those it permits see the text and can use it; for anyone else the
  hover text is empty and the use key does nothing (no gesture, no flash of the ward). Without a ward: only the builder
  sees the text, anyone may open it.
- **Other tells removed:** a hotbar item used on it gets a wall's answer; the built piece is named as what it looks
  like, which repairing with a hammer would say.
- **Patches**, all returning at once for other doors: `Door.SetState` (postfix), `GetHoverText`, `GetHoverName`, `Interact`,
  `UseItem` (prefixes), and `ZNetScene.Awake` (postfix).

## Decisions

- What hangs on a door (a torch, a sign) falls off when it opens, as nothing holds it there any more.
- Copied with the hammer (Shift and remove) by whoever is not to know, it is a plain bookcase or stone wall
  (`SecretCopyPatch`).
- What still tells, to someone holding a hammer: the stone door lights up as one 2 x 2 m block, not two of 2 x 1 m. From
  afar the game's walls change to a flat mesh and the door does not.

## To try in the game

1. The stone door in a wall of 2x1 stones, new and damaged, by day and by torchlight; does its shade flicker as it moves?
2. Open from both sides; walk through; close it on a player and on a boar; items on the floor.
3. Stones built above it stay up with the door open for a minute.
4. Unwarded: builder sees the text, a second player does not, but opens it. Warded: a stranger sees and does nothing.
5. Hotbar items, repairing and building against the closed door as a stranger.
6. A late joiner finds an open door open, with its colliders behind the wall. Dedicated server: creatures walk through.
7. The bookcase and its door side by side: no difference.