using System.Collections.Generic;

namespace Broadside
{
    /// <summary>The fit-out's words on screen: a saved ship's entry in the hammer, its launch, the helm's hover, the dock.</summary>
    public static class KwFitOutWords
    {
        public const string Key = "[<color=yellow><b>$KEY_AltPlace + $KEY_Use</b></color>] ";

        /// <summary>After a saved ship's cost in the hammer: its fit-out, and what that costs on top; "" for a ship without one.</summary>
        public static string Entry(KwBlueprint design) => design.FitOut.Count == 0 ? "" :
            $"\nIts fit-out ({Pieces(design.FitOut.Count)}: {Kinds(design.FitOut)}) is offered at the helm once it is launched, and costs {KwBpCost.Words(KwFitOutCost.Total(design.FitOut))} more.";

        /// <summary>Added to the launch message.</summary>
        public static string Launched(KwBlueprint design) => design.FitOut.Count == 0 ? "" :
            Localization.instance.Localize($"\nIts fit-out ({Pieces(design.FitOut.Count)}) is placed at the helm: {Key}");

        /// <summary>Added when a design with a fit-out is built onto the dock, which builds the ship alone.</summary>
        public static string OnDock(KwBlueprint design) => design.FitOut.Count == 0 ? "" :
            $"\nIts fit-out ({Pieces(design.FitOut.Count)}) is not built on the dock; saved again under this name the design keeps it";

        public static string Pieces(int count) => count == 1 ? "1 piece" : count + " pieces";

        /// <summary>A piece's name as the game shows it, its prefab's for one this game lacks.</summary>
        public static string Name(KwBpPiece piece, Piece? prefab) =>
            prefab != null && Localization.instance != null ? Localization.instance.Localize(prefab.m_name) : piece.Prefab;

        // "3 Bronze ship cannon, Hammock, 2 Small storage crate": the kinds, most first, five at most.
        private static string Kinds(List<KwBpPiece> pieces)
        {
            List<(string Item, int Amount)> kinds = new List<(string Item, int Amount)>();
            foreach (KwBpPiece piece in pieces)
                KwBpCost.Add(kinds, Name(piece, KwFitOutCost.Prefab(piece)), 1);
            kinds.Sort((a, b) => b.Amount.CompareTo(a.Amount));
            List<string> shown = kinds.GetRange(0, System.Math.Min(5, kinds.Count)).ConvertAll(k => k.Amount > 1 ? $"{k.Amount} {k.Item}" : k.Item);
            return string.Join(", ", shown) + (kinds.Count > 5 ? ", ..." : "");
        }
    }
}
