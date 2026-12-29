using System;
using System.Collections.Generic;
using EliteBuildingPieces.Sets.Furnishing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>What a flame looks like.</summary>
    public enum Flame
    {
        Warm,
        Blue,
        Green,
    }

    /// <summary>
    /// The fuels a metalwork fire takes and the flame each gives, as in the game's own torches: resin and coal burn warm,
    /// greydwarf eyes blue, guck green. A fuel's number is its place in this list: it is saved in the fires' ZDOs, so new
    /// ones only ever go at the end.
    /// </summary>
    public static class Fuels
    {
        public const string Resin = "Resin", Coal = "Coal";
        private const string Eye = "GreydwarfEye", Guck = "Guck";

        private static readonly (string Item, Flame Flame)[] all = { (Resin, Flame.Warm), (Eye, Flame.Blue), (Guck, Flame.Green), (Coal, Flame.Warm) };

        public static Flame FlameOf(int kind) => all[kind].Flame;

        /// <summary>
        /// Makes a copied fire take them: the usual one first, which is what it burns until something else is put in. Once,
        /// on the prefab. A fuel the game no longer has is left out.
        /// </summary>
        public static void Fit(GameObject piece, string usual)
        {
            List<int> kinds = new List<int>();
            foreach (string name in new[] { usual, Resin, Eye, Guck })
            {
                int kind = Array.FindIndex(all, one => one.Item == name);
                if (!kinds.Contains(kind) && ScenePrefabs.Find(name) != null)
                    kinds.Add(kind);
            }
            if (kinds.Count == 0)
                return;
            FlameFuel fuel = piece.AddComponent<FlameFuel>();
            fuel.m_kinds = kinds.ToArray();
            fuel.m_items = Array.ConvertAll(fuel.m_kinds, kind => ScenePrefabs.Find(all[kind].Item).GetComponent<ItemDrop>());
            piece.GetComponent<Fireplace>().m_fuelItem = fuel.m_items[0];
        }
    }
}