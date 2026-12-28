using HarmonyLib;
using Hotkeys;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The wood the local player builds decorations, hammocks and net winches in (<see cref="KwDockWoods"/>). With one in hand that comes in the woods,
    /// Alt + wheel steps through those he has come across, round them (<see cref="KwToolWheel"/>: while Alt is held the game
    /// neither turns the piece nor zooms; the plain wheel turns it as always); the ghost wears it at once, the build panel and
    /// the menu show what each decoration costs in it, and a line says so. The choice holds for every decoration he builds
    /// next, and is kept with his character (<see cref="Saved"/>). A wood he has not met is passed over, and one kept from
    /// before that he does not know counts as plain wood: the game takes a piece out of the hammer when it costs an item its
    /// player has never held. Local to this player; what he places carries its wood in its own ZDO (<see cref="KwDockWood"/>).
    /// </summary>
    public static class KwDockWoodHand
    {
        private const string Saved = "broadside_dock_wood";
        private static KwPierKind chosen = KwPierKinds.Wood;
        private static KwPierKind? priced;
        private static Player? whose;
        private static GameObject? dressed;
        private static KwPierKind? worn;
        private static int read = -1;
        private static bool owns;

        /// <summary>The wood in hand now: the one chosen, or plain wood while he does not know it.</summary>
        public static KwPierKind Kind => whose != null && KwPierCost.Known(whose, chosen) ? chosen : KwPierKinds.Wood;

        /// <summary>The hammer's pieces were made up anew: their costs are set again when next in hand.</summary>
        public static void Forget() => priced = null;

        /// <summary>Whether a piece in hand steps through the woods (its messages go on the tools' hint line, <see cref="KwToolHint"/>).</summary>
        public static bool Steps(Piece? piece) => piece != null && KwDockWoods.Has(KwDockWoods.Def(piece.name));

        /// <summary>The piece of these he is placing by a click right now (<see cref="KwDockWoodClick"/>); null at any other time.</summary>
        public static Piece? Placing { get; set; }

        /// <summary>Each frame the player builds, after the game has set his ghost: the wheel read, the ghost and the costs in his wood.</summary>
        public static void Hover(Player player, GameObject? ghost, Piece? piece)
        {
            if (player != Player.m_localPlayer)
                return;
            if (player != whose)
                Meet(player);
            bool steps = Steps(piece);
            bool turns = steps && KwToolWheel.Alt && player.TakeInput() && !Hud.IsPieceSelectionVisible() && !Typing.Active;
            if (turns || owns)
                KwToolWheel.Own(owns = turns);
            // the game sets the ghost again as it places one: a notch is read once a frame
            if (turns && read != Time.frameCount)
                Step(player, piece!, KwToolWheel.Notches());
            read = Time.frameCount;
            KwPierKind kind = Kind;
            if (kind != priced)
                Price(kind);
            if (steps && ghost != null && (ghost != dressed || kind != worn))
                KwDockWoodLook.Ghost(ghost, piece!.gameObject, kind);
            (dressed, worn) = (ghost, kind);
        }

        // Another character in hand: his own choice, from his save.
        private static void Meet(Player player)
        {
            (whose, priced, dressed) = (player, null, null);
            chosen = player.m_customData.TryGetValue(Saved, out string id) ? KwPierKinds.Of(id) : KwPierKinds.Wood;
        }

        private static void Step(Player player, Piece piece, int notches)
        {
            if (notches == 0)
                return;
            KwPierKind next = Next(player, Kind, notches);
            KwDockDef def = KwDockWoods.Def(piece.name)!;
            if (next == Kind)
            {
                player.Message(MessageHud.MessageType.Center, "You have not come across another wood to build it in yet");
                return;
            }
            chosen = next;
            player.m_customData[Saved] = next.Id;
            player.Message(MessageHud.MessageType.Center, $"{def.Label} in {next.Words}: {KwBpCost.Words(KwDockWoods.Cost(def, next))}");
        }

        /// <summary>The next wood he knows from one, that way round them; the same when he knows no other.</summary>
        public static KwPierKind Next(Player player, KwPierKind from, int notches)
        {
            int way = notches > 0 ? 1 : -1;
            for (KwPierKind kind = KwPierKinds.Step(from, way); kind != from; kind = KwPierKinds.Step(kind, way))
            {
                if (KwPierCost.Known(player, kind))
                    return kind;
            }
            return from;
        }

        // Every decoration's cost and words in the hammer in a wood.
        private static void Price(KwPierKind kind)
        {
            priced = kind;
            foreach (GameObject prefab in KwDockWoods.Prefabs())
            {
                KwDockDef? def = KwDockWoods.Def(prefab.name);
                if (!KwDockWoods.Has(def))
                    continue;
                Piece piece = prefab.GetComponent<Piece>();
                (piece.m_resources, piece.m_description) = (KwDockWoods.Requirements(def!, kind), KwDockWoods.Description(def!, kind));
            }
        }
    }
}
