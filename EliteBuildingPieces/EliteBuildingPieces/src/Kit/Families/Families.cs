using System;
using System.Collections.Generic;
using System.Linq;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// One hammer entry for each shape: the pieces that are one shape in several materials (<see cref="PieceDef.Family"/>) are
    /// shown as a single entry, in the material the player builds with now, and a key changes that material for every shape
    /// of the same stuff at once (all wood, all stone, all metal). Only the menu's view is narrowed: every material the
    /// player has found stays in the hammer's own table, so copying a placed piece, favourites, recent pieces and the menu's
    /// material tabs work on each as on any piece. This player's choice only, nothing is sent or saved.
    /// </summary>
    public static class Families
    {
        private static readonly Dictionary<Piece, PieceDef> byPiece = new Dictionary<Piece, PieceDef>();
        private static readonly Dictionary<string, List<PieceDef>> members = new Dictionary<string, List<PieceDef>>();
        private static readonly int[] picked = new int[Enum.GetValues(typeof(Stuff)).Length];

        /// <summary>Takes in the pieces once they are made.</summary>
        public static void Learn()
        {
            byPiece.Clear();
            members.Clear();
            foreach (PieceDef def in PieceSets.All.SelectMany(set => set.Pieces).Where(d => d.Family != null && d.Built != null))
            {
                byPiece[def.Built.GetComponent<Piece>()] = def;
                if (!members.TryGetValue(Key(def), out List<PieceDef> family))
                    members[Key(def)] = family = new List<PieceDef>();
                family.Add(def);
            }
            foreach (List<PieceDef> family in members.Values)
            {
                family.Sort((a, b) => a.Rank.CompareTo(b.Rank));
                SameTabs(family);
            }
        }

        // The pieces of one shape may copy game pieces filed under different uses: the entry is found under all of them,
        // whichever material it shows.
        private static void SameTabs(List<PieceDef> family)
        {
            Piece.UsageTagFlags uses = 0;
            foreach (PieceDef def in family)
                uses |= def.Built.GetComponent<Piece>().m_usage;
            foreach (PieceDef def in family)
                def.Built.GetComponent<Piece>().m_usage = uses;
        }

        public static PieceDef Of(Piece piece) => piece != null && byPiece.TryGetValue(piece, out PieceDef def) ? def : null;

        /// <summary>The shape comes in more than one material.</summary>
        public static bool Switches(PieceDef def) => def.Family != null && members.TryGetValue(Key(def), out List<PieceDef> family) && family.Count > 1;

        private static string Key(PieceDef def) => def.Family + "/" + def.Stuff;

        /// <summary>The player builds with this material now: every shape of its stuff is shown in it.</summary>
        public static void Pick(Piece piece)
        {
            PieceDef def = Of(piece);
            if (def != null)
                picked[(int)def.Stuff] = def.Rank;
        }

        /// <summary>Leaves one entry of each shape in a list of the menu, where the first of its pieces stood.</summary>
        public static void Narrow(IList<Piece> list)
        {
            HashSet<string> seen = new HashSet<string>();
            List<Piece> kept = new List<Piece>(list.Count), all = new List<Piece>(list);
            foreach (Piece piece in all)
            {
                PieceDef def = Of(piece);
                if (def == null)
                    kept.Add(piece);
                else if (seen.Add(Key(def)))
                    kept.Add(Shown(all.Select(Of).Where(d => d != null && Key(d) == Key(def))));
            }
            list.Clear();
            kept.ForEach(list.Add);
        }

        /// <summary>The entry a shape shows among the pieces the player can build now.</summary>
        public static Piece Shown(Piece piece, PieceTable table) => Shown(Found(Of(piece), table));

        // In the material built with now; the best below it when the shape has not got it, else the first above.
        private static Piece Shown(IEnumerable<PieceDef> found)
        {
            PieceDef best = null;
            foreach (PieceDef def in found.OrderBy(d => d.Rank))
            {
                if (best == null || def.Rank <= picked[(int)def.Stuff])
                    best = def;
            }
            return best?.Built.GetComponent<Piece>();
        }

        /// <summary>The same shape in the next material the player has found (or the one before); null when there is no other.</summary>
        public static Piece Next(Piece piece, int way, PieceTable table)
        {
            List<PieceDef> found = Found(Of(piece), table).ToList();
            int at = found.FindIndex(d => d.Built == piece.gameObject);
            return found.Count < 2 || at < 0 ? null : found[(at + way + found.Count) % found.Count].Built.GetComponent<Piece>();
        }

        /// <summary>The pieces of one shape the player has found, from the first material to the last.</summary>
        public static IEnumerable<PieceDef> Found(PieceDef def, PieceTable table) =>
            def == null || table == null ? Enumerable.Empty<PieceDef>() : members[Key(def)].Where(d => table.m_availablePieces.Contains(d.Built.GetComponent<Piece>()));
    }
}