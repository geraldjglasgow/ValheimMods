using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What a fit-out's pieces cost: each piece's own recipe as the game has it now, never one written in the file (a dock
    /// lantern's from its post, <see cref="KwDockLanternSpec"/>, as it costs by its length; a dockside decoration's in its wood, <see cref="KwDockWoods"/>), so what is paid is what breaking
    /// the piece gives back. Checked and taken the game's way (<see cref="KwGamePay"/>); free with the no-cost cheat or in a
    /// world without build costs.
    /// </summary>
    public static class KwFitOutCost
    {
        private static readonly int LanternHash = KwDockLanternSpec.Key.GetStableHashCode(), WoodHash = KwDockWood.Key.GetStableHashCode();

        public static bool Free(Player player) => KwDecorCost.Free(player);

        /// <summary>A piece's prefab, or null when this game has none of that name.</summary>
        public static Piece? Prefab(KwBpPiece piece)
        {
            GameObject? prefab = ZNetScene.instance != null ? ZNetScene.instance.GetPrefab(piece.Prefab) : null;
            return prefab != null ? prefab.GetComponent<Piece>() : null;
        }

        /// <summary>One piece's requirements.</summary>
        public static Piece.Requirement[] Of(KwBpPiece piece, Piece prefab)
        {
            if (piece.Prefab == KwDockLanternPiece.Prefab)
            {
                KwDockLanternSpec spec = KwDockLanternSpec.TryParse(KwBpData.Text(piece.Data, LanternHash), out KwDockLanternSpec read)
                    ? read : new KwDockLanternSpec(KwDockLanternSpec.MinLength, KwPierKinds.Wood, 0, true);
                return spec.Requirements(true);
            }
            KwDockDef? decoration = KwDockWoods.Def(piece.Prefab);
            if (KwDockWoods.Has(decoration))
                return KwDockWoods.Requirements(decoration!, KwPierKinds.Of(KwBpData.Text(piece.Data, WoodHash)));
            return prefab.m_resources;
        }

        /// <summary>The whole cost of some pieces, item by item; a piece this game lacks costs nothing (it is left out).</summary>
        public static List<(string Item, int Amount)> Total(IEnumerable<KwBpPiece> pieces)
        {
            List<(string Item, int Amount)> total = new List<(string Item, int Amount)>();
            foreach (KwBpPiece piece in pieces)
            {
                Piece? prefab = Prefab(piece);
                if (prefab == null)
                    continue;
                foreach (Piece.Requirement need in Of(piece, prefab))
                {
                    if (need.m_resItem != null && need.m_amount > 0)
                        KwBpCost.Add(total, need.m_resItem.gameObject.name, need.m_amount);
                }
            }
            return total;
        }

        /// <summary>Whether the player has one piece's cost, as the game counts it.</summary>
        public static bool Has(Player player, Piece.Requirement[] cost)
        {
            if (Free(player))
                return true;
            foreach (Piece.Requirement need in cost)
            {
                if (need.m_resItem != null && need.m_amount > 0 && !KwGamePay.Has(player, need))
                    return false;
            }
            return true;
        }

        public static void Take(Player player, Piece.Requirement[] cost)
        {
            if (!Free(player))
                KwGamePay.Take(player, cost);
        }
    }
}
