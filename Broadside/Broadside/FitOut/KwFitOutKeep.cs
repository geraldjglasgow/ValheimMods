using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The dock builds a design without its fit-out, so the ship on it saved again over its own file would lose it. Saved over a
    /// design that has one, it keeps it when the hull is still the same (length, beam and top deck within
    /// <see cref="Same"/>), moved with the hull if it stands elsewhere on the dock; on a hull that has changed it would stand in
    /// the wrong places, so it is left out and the player told.
    /// </summary>
    public static class KwFitOutKeep
    {
        private const float Same = 0.1f;

        /// <summary>The old file's fit-out given to the ship about to be written over it; what to tell the player, "" with none.</summary>
        public static string Carry(KwBlueprint fresh, string name)
        {
            KwBlueprint? old = KwBpLibrary.Load(name);
            if (old == null || old.FitOut.Count == 0)
                return "";
            KwBpHull was = KwBpHull.Measure(old), now = KwBpHull.Measure(fresh);
            if (!Alike(was.Length, now.Length) || !Alike(was.Beam, now.Beam) || !Alike(was.DeckTop, now.DeckTop))
                return $"\nIts old fit-out ({KwFitOutWords.Pieces(old.FitOut.Count)}) no longer fits this hull and is left out";
            fresh.FitOut.AddRange(KwFitOutStore.Moved(old.FitOut, now.Origin - was.Origin));
            return $"\nIt keeps its fit-out ({KwFitOutWords.Pieces(old.FitOut.Count)})";
        }

        private static bool Alike(float a, float b) => Mathf.Abs(a - b) < Same;
    }
}
