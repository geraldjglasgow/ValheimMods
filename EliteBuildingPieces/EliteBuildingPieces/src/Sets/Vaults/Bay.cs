using EliteBuildingPieces.Kit;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// One stretch of half round vault to be laid: where its middle is, the arch across it with its joints, and how far it reaches
    /// to either side of that arch's plane. A half vault has only the arch's first half, from its foot to its crown.
    /// </summary>
    public sealed class Bay
    {
        /// <summary>How many stones an arch has, one of them on its crown.</summary>
        private const int Stones = 9;

        private Bay(Frame at, float end, bool half)
        {
            (At, End, Arch, Half) = (at, end, Line.Arch(at), half);
            Joints = half ? Arch.Half(Stones) : Arch.Even(Stones);
        }

        public Frame At { get; }
        public float End { get; }
        public Line Arch { get; }
        public float[] Joints { get; }
        public bool Half { get; }

        /// <summary>How long the arch is.</summary>
        public float Length => Joints[Joints.Length - 1];

        public static Bay Whole(Frame at, float end) => new Bay(at, end, false);

        public static Bay Leaning(Frame at, float end) => new Bay(at, end, true);
    }
}
