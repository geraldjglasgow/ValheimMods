using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.WoodBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StoneBasics
{
    /// <summary>
    /// The balustrade (<see cref="StoneFences"/>) going up a stair: beside a straight one, on either side, or round the outer
    /// edge of a spiral one. Its foot and rail follow the stair; the balusters stand upright between sloping plinths; half a
    /// pier at each end makes a whole one with the level balustrade's.
    /// </summary>
    public static class StoneStairRails
    {
        private const float Deep = 0.36f;

        /// <summary>Further in than the wooden one's: it is twice as thick.</summary>
        public const float Radius = 2.84f;

        private static readonly RailRun round = RailRun.Round(Radius);

        public static void Straight(Shape s, Mason m)
        {
            Rail(s, m, RailRun.Stair);
            RailRun.Stair.Ends(s, StoneFences.High);
        }

        public static void Spiral(Shape s, Mason m)
        {
            Rail(s, m, round);
            StairRails.SpiralSnaps(s);
        }

        private static void Rail(Shape s, Mason m, RailRun run)
        {
            run.Lay(s, flat =>
            {
                StoneFences.Blocks(flat, m);
                foreach (float x in StoneFences.Places())
                    Plinths(flat, m, x);
            });
            foreach (float x in StoneFences.Places())
                StoneFences.Baluster(s, m, run.Upright(x, 0f));
            run.Walls(s, StoneFences.High, StoneFences.RailHigh, Deep);
        }

        // What closes the wedge under and over an upright baluster's flat ends.
        private static void Plinths(Shape s, Mason m, float x)
        {
            const float half = 0.128f;
            foreach (float y in new[] { StoneFences.FootHigh, StoneFences.High - StoneFences.RailHigh })
            {
                float low = y > 0.5f ? y - 0.065f : y - 0.03f;
                Ashlar.Block(s, m, Frame.Identity, new Vector3(x - half, low, -half), new Vector3(x + half, low + 0.095f, half));
            }
        }
    }
}
