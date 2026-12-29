using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// A wood tier's look: the timber of its frames and the boards between them, each a stretch of the game's own texture
    /// for that wood, and whether its frame is round logs instead of squared timber. The shapes are written once against
    /// this, so a finewood stair and an ashwood stair are the same work in another wood.
    /// </summary>
    public sealed class Timber
    {
        private static readonly Rect Whole = Rect.MinMaxRect(0f, 0f, 1f, 1f);
        private static readonly Look bench = Look.Of("piece_bench01", "Bench_Mat", "Bench_Worn_Mat"), oak = Look.Of("piece_table_oak", "Table_oak_mat", "Table_oak_worn_mat");
        private static readonly Look dvergr = Look.Of("piece_dvergr_stake_wall", "DvergrTownPieces_Mat", "DvergrTownPiecesWorn_Mat"), hexagonal = Look.Of("piece_hexagonal_door", "Hexagonal_mat", "HexagonalBroken_mat");
        private static readonly Look ash = Look.Of("ashwood_wall_2x2", "AshWood_mat", "BlackWood_Worn_mat");

        // The pale wood inside a log and the square of its sawn end, from the same picture as its bark.
        private static readonly Swatch logEnd = new Swatch(Looks.Log, Rect.MinMaxRect(0.622f, 0.845f, 0.722f, 0.945f), true, 0.1f, 0.1f);
        private static readonly Swatch logHeart = new Swatch(Looks.Log, Rect.MinMaxRect(0.795f, 0.53f, 0.985f, 0.975f), true, 2f, 0.55f, false, logEnd);

        private static readonly Dictionary<Tier, Timber> all = new Dictionary<Tier, Timber>
        {
            [Tier.Wood] = new Timber(Swatches.Plank, Swatches.Plank),
            [Tier.Finewood] = new Timber(new Swatch(oak, Rect.MinMaxRect(0.55f, 0.2f, 0.98f, 0.98f), true, 2.2f, 1.1f), new Swatch(bench, Rect.MinMaxRect(0.27f, 0.02f, 0.72f, 0.98f), true, 2.2f, 1.05f)),
            [Tier.CoreWood] = new Timber(Swatches.Bark, logHeart, true),
            [Tier.Darkwood] = new Timber(Swatches.DarkTimber, Swatches.TimberBoard),
            [Tier.Yggdrasil] = new Timber(new Swatch(hexagonal, Rect.MinMaxRect(0.01f, 0.01f, 0.99f, 0.28f), false, 2.4f, 0.65f), new Swatch(dvergr, Rect.MinMaxRect(0.01f, 0.01f, 0.46f, 0.99f), true, 2.4f, 1.1f)),
            [Tier.Ashwood] = new Timber(new Swatch(ash, Rect.MinMaxRect(0.45f, 0.02f, 0.98f, 0.98f), true, 2.4f, 1.3f), new Swatch(ash, Rect.MinMaxRect(0.02f, 0.02f, 0.4f, 0.98f), true, 2.4f, 0.95f)),
            [Tier.Timberwood] = new Timber(Swatches.DarkTimber, Swatches.TimberBoard),
        };

        static Timber()
        {
            foreach (KeyValuePair<Tier, Timber> one in all)
                one.Value.Tier = one.Key;
        }

        private Timber(Swatch frame, Swatch board, bool round = false)
        {
            (Frame, Board, Round) = (frame, board, round);
        }

        public Swatch Frame { get; }
        public Swatch Board { get; }

        /// <summary>Its posts and beams are whole logs.</summary>
        public bool Round { get; }

        public static Timber Of(Tier tier) => all[tier];

        /// <summary>The tier it is, for its metal and its name.</summary>
        public Tier Tier { get; private set; }

        /// <summary>The look of its hinges, bands and nails.</summary>
        public Swatch Iron => Tier.Metal.Swatch;

        /// <summary>
        /// A post or a beam from a to b: squared and chamfered, or a log as thick (its ends sawn). Width across, depth toward
        /// side (z, or up for one that runs along z).
        /// </summary>
        public void Post(Shape s, Vector3 a, Vector3 b, float width, float depth, float bevel = 0.025f)
        {
            if (Round)
                s.Log(a, b, Mathf.Max(width, depth) * 0.5f, Mathf.Max(width, depth) * 0.5f, Frame, 8);
            else
                s.Beam(a, b, width, depth, Frame, bevel);
        }
    }
}