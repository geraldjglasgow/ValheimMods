using System.Collections.Generic;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// One of the game's own materials, named by the piece that wears it: the material on a new piece, and the one on a
    /// worn piece (null: the same). Nothing of the game's is shipped: <see cref="LookMaterials"/> takes the material
    /// from the game's prefab when the pieces are made. Two looks of the same material name are the same look.
    /// </summary>
    public sealed class Look
    {
        private static readonly Dictionary<string, Look> all = new Dictionary<string, Look>();

        private Look(string prefab, string material, string worn, string wornPrefab)
        {
            (Prefab, Material, Worn, WornPrefab) = (prefab, material, worn, wornPrefab ?? prefab);
        }

        public string Prefab { get; }
        public string Material { get; }
        public string Worn { get; }
        public string WornPrefab { get; }

        /// <summary>The look of a material on a game prefab; the first one made for a material name is kept.</summary>
        public static Look Of(string prefab, string material, string worn = null, string wornPrefab = null)
        {
            if (!all.TryGetValue(material, out Look look))
                all[material] = look = new Look(prefab, material, worn, wornPrefab);
            return look;
        }
    }

    /// <summary>
    /// The game's building materials, measured from its own pieces (their textures' layout is in <see cref="Swatches"/>).
    /// Listed before any piece is shaped, so a borrowed game mesh finds its worn look here too.
    /// </summary>
    public static class Looks
    {
        /// <summary>Darkwood and the Deep North's Timberwood: the game draws both with this one material.</summary>
        public static readonly Look DarkWood = Look.Of("darkwood_beam", "DarkWood_mat", "DarkWood_worn_mat");

        /// <summary>Plain wood planks (walls, floors, stairs).</summary>
        public static readonly Look Planks = Look.Of("woodwall", "woodwall", "woodwall_worn");

        /// <summary>Core wood logs.</summary>
        public static readonly Look Log = Look.Of("wood_wall_log", "logwall", "logwall_worn");

        /// <summary>The stakewall's thinner logs.</summary>
        public static readonly Look Stake = Look.Of("stake_wall", "stake", "stake_old");

        public static readonly Look Stone = Look.Of("stone_wall_2x1", "stone_mat", "stone_mat_worn");
        public static readonly Look StoneStair = Look.Of("stone_stair", "stone_stairs", "stone_stairs_worn");
        public static readonly Look StoneFloor = Look.Of("stone_floor_2x2", "stonefloor_2x2", "stonefloor_2x2_worn");

        /// <summary>Dark forged iron (the cage walls, the iron gate's frame).</summary>
        public static readonly Look Iron = Look.Of("iron_wall_2x2", "metalwall", "metalwall_worn");

        /// <summary>The crystal wall's see-through crystal.</summary>
        public static readonly Look Crystal = Look.Of("crystal_wall_1x1", "crystal_window");
    }
}
