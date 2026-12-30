using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood.Heads;
using UnityEngine;
using Hewn = EliteBuildingPieces.Sets.CarvedWood.Heads.Hewn;

namespace EliteBuildingPieces.Sets.ShipRoofs
{
    /// <summary>
    /// A plain end for a stem: the timber drawn out thin and rolled up into a curl, on the block the beast heads stand on, so
    /// one can take the other's place.
    /// </summary>
    public static class StemCurl
    {
        // The roll's middle over the block (z, y), how wide it begins and ends, and how far round it goes.
        private const float Ahead = 0.33f, High = 0.86f, Wide = 0.37f, Narrow = 0.09f, Turns = 520f;
        private const int Steps = 18;

        public static void Carve(Shape s, Timber t)
        {
            BeastParts parts = new BeastParts(s, t);
            parts.Socket();
            Hewn body = parts.Hew(parts.Body);
            Rib foot = new Rib(0f, 0.1f, 90f, 0.17f, 0.18f, 0.18f, 0.88f), neck = new Rib(-0.03f, 0.5f, 90f, 0.15f, 0.15f, 0.15f, 0.86f);
            body.Body(new[] { foot, neck }.Concat(Enumerable.Range(0, Steps + 1).Select(Roll)).ToArray());
            body.Lay();
            foreach (float side in new[] { 1f, -1f })
                parts.Eye(new Vector3(side * 0.05f, High, Ahead), new Vector3(side, 0f, 0f), new Vector3(0f, 1f, 0f), 0.05f);
            parts.Solid(0f, 0.45f, 0f, 0.32f, 0.5f, 0.34f);
            parts.Solid(Ahead, High, 0f, 0.26f, 0.9f, 0.88f);
        }

        // Up from the neck, over forward and round, thinner and thinner.
        private static Rib Roll(int step)
        {
            float share = (float)step / Steps, round = share * Turns, a = round * Mathf.Deg2Rad;
            float reach = Mathf.Lerp(Wide, Narrow, Mathf.Pow(share, 0.8f)), half = Mathf.Lerp(0.14f, 0.035f, Mathf.Pow(share, 0.7f));
            return new Rib(Ahead - Mathf.Cos(a) * reach, High + Mathf.Sin(a) * reach, 90f - round, Mathf.Lerp(0.145f, 0.1f, share), half, half, 0.84f);
        }
    }
}
