using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood;
using UnityEngine;

namespace EliteBuildingPieces.Sets.ShipRoofs
{
    /// <summary>What holds the strakes together where one laps the next.</summary>
    public enum Fastening
    {
        /// <summary>Withies and pegs that do not show.</summary>
        None,

        /// <summary>A row of rivets of the wood's metal along each lap.</summary>
        Rivets,

        /// <summary>The dvergr's bands across the hull, a plate on every strake.</summary>
        Bands,
    }

    /// <summary>
    /// What a hull is built of in each wood: its strakes, the timbers seen against them (ribs, keel, stem, gunwale), whether the
    /// strakes are split logs, and how they are fastened. Darkwood is tarred with light timbers, the others the other way round.
    /// </summary>
    public sealed class HullWood
    {
        // The log's bark without the pale rims its picture has at both ends: a strake of the bow is as long as the whole of it.
        private static readonly Swatch bark = new Swatch(Looks.Log, Rect.MinMaxRect(0.012f, 0.05f, 0.565f, 0.87f), true, 2f, 1.7f);

        public HullWood(Timber timber)
        {
            Timber = timber;
            bool dark = timber.Tier == Tier.Darkwood;
            Strake = dark ? timber.Frame : timber.Board;
            Outside = timber.Round ? bark : Strake;
            Beam = dark ? timber.Board : Plain.Under(timber);
            if (timber.Tier == Tier.Timberwood || timber.Tier == Tier.Yggdrasil)
                Beam = Plain.Relief(timber);
            Split = timber.Round;
            Fastening = timber.Tier == Tier.Yggdrasil ? Fastening.Bands : timber.Tier == Tier.Finewood || timber.Tier == Tier.Ashwood || timber.Tier == Tier.Timberwood ? Fastening.Rivets : Fastening.None;
        }

        public Timber Timber { get; }

        /// <summary>The strakes, and their outer face (bark on split logs).</summary>
        public Swatch Strake { get; }
        public Swatch Outside { get; }

        /// <summary>Ribs, beams, keel, stem and gunwale.</summary>
        public Swatch Beam { get; }

        /// <summary>The strakes are logs split down the middle, their bark outside.</summary>
        public bool Split { get; }

        public Fastening Fastening { get; }

        /// <summary>The rivets' metal: the wood's own, but dark iron where that is bloodgold, which would shine like lamps.</summary>
        public Swatch Nail => Timber.Tier == Tier.Timberwood ? Metal.Iron.Swatch : Timber.Iron;
    }
}
