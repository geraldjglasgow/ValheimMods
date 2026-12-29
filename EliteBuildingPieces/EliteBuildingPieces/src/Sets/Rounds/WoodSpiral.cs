using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>
    /// The spiral stair in wood, on the stone one's plan (<see cref="CastleStair"/>): an eighth of a turn that climbs 1 m in
    /// five treads, 3 m wide. Each tread stands on a bearer that closes the step below it, all let into an eight-sided newel
    /// that runs on straight through a stack, and a string follows their outer ends. In Yggdrasil wood it is the dvergr's:
    /// carved boards throughout, tied by their metal band (<see cref="SpiralBand"/>).
    /// </summary>
    public static class WoodSpiral
    {
        private const float Newel = 0.46f, Thick = 0.1f, Rim = TowerRing.Inner - 0.015f, In = 0.1f;

        /// <summary>Clockwise going up, as the released stone stair.</summary>
        public static void Section(Shape s, Timber t)
        {
            RingWork ring = new RingWork(s, Frame.Identity);
            for (int i = 0; i < CastleStair.Steps; i++)
                Step(ring, t, i);
            if (t.Tier != Tier.Yggdrasil)
                ring.Rail(Under(t), CastleStair.Steps, (0f, TowerRing.Section), (Rim - 0.2f, Rim - 0.04f), (-0.13f, -0.01f), 0.02f, 1f);
            Post(s, t);
            CastleStair.Walk(s, Newel, true);
        }

        // What carries the treads: the frame's timber, or the boards' where the frame is logs or a carved band.
        private static Swatch Under(Timber t) => t.Round || t.Tier == Tier.Yggdrasil ? t.Board : t.Frame;

        // A tread, its nose a little over the bearer and its back under the next one's; the last stops where a floor may lie.
        private static void Step(RingWork ring, Timber t, int i)
        {
            float low = CastleStair.Rise * i, from = CastleStair.Turn * i, to = from + CastleStair.Turn;
            bool last = i + 1 == CastleStair.Steps;
            float top = low + CastleStair.Rise - ring.Shape.Vary(0f, 0.008f);
            ring.Block(t.Board, 2, (from - 0.9f, last ? to - 0.2f : to + 2.3f), (In, Rim), (top - Thick, top), 0.02f);
            ring.Block(Under(t), 2, (from + 0.1f, from + 2.2f), (In, Rim - 0.05f), (low - 0.02f, top - Thick + 0.01f), 0.012f);
            if (t.Tier == Tier.Yggdrasil)
                SpiralBand.Over(ring, i, top, Thick);
        }

        // Eight sides, so that the next section, an eighth further round, carries them on.
        private static void Post(Shape s, Timber t)
        {
            if (t.Round)
            {
                s.Log(Vector3.zero, new Vector3(0f, 1f, 0f), Newel * 0.5f + 0.02f, Newel * 0.5f + 0.02f, t.Frame, 8);
                return;
            }
            Swatch wood = Under(t);
            Octagon(s, wood, Newel, 0f, 1f);
            // Not in one plane with a stone floor laid round the newel's top.
            Octagon(s, wood, Newel - 0.05f, 0.95f, 1.012f);
            if (t.Tier == Tier.Finewood || t.Tier == Tier.Ashwood)
                Octagon(s, wood, Newel + 0.09f, 0.42f, 0.58f);
            if (t.Tier == Tier.Timberwood)
                Octagon(s, wood, Newel + 0.07f, 0.8f, 0.98f);
            if (t.Tier == Tier.Yggdrasil)
                Collar(s);
        }

        // The band's metal round the newel, a lip along either edge.
        private static void Collar(Shape s)
        {
            Octagon(s, SpiralBand.Metal, Newel + 0.05f, 0.42f, 0.6f);
            Octagon(s, SpiralBand.Metal, Newel + 0.09f, 0.4f, 0.445f);
            Octagon(s, SpiralBand.Metal, Newel + 0.09f, 0.575f, 0.62f);
        }

        private static void Octagon(Shape s, Swatch swatch, float wide, float low, float high)
        {
            float half = wide * 0.5f;
            s.Add(Bent.Timber(new Vector3(-half, low, -half), new Vector3(half, high, half), 1, wide * 0.2929f), Frame.Identity, swatch);
        }
    }
}
