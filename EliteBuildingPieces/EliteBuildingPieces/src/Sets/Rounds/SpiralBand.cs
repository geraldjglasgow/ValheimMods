using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>
    /// The dvergr's metal on the Yggdrasil spiral stair, after their own (<c>piece_dvergr_spiralstair</c>, and in its metal): a
    /// lipped band that steps up over the treads near their outer ends and ties them, where the other woods have a string.
    /// </summary>
    public static class SpiralBand
    {
        /// <summary>The band's dark coppery metal, on the Yggdrasil walls, battlements and roofs too.</summary>
        public static readonly Swatch Metal = new Swatch(Look.Of("piece_dvergr_spiralstair", "dvergr_metal_furnmiture", "dvergr_metal_furnmiture_worn"),
            Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 0.8f, 0.8f, true);

        private const float From = 2.5f, To = 2.8f, Edge = 0.055f, Plate = 0.02f, Lip = 0.042f;

        /// <summary>Round one tread, given its top and how thick it is: up its front from the tread below, over it, and under it.</summary>
        public static void Over(RingWork ring, int step, float top, float thick)
        {
            float low = CastleStair.Rise * step, front = CastleStair.Turn * step - 1.2f, back = CastleStair.Turn * (step + 1);
            float end = step + 1 < CastleStair.Steps ? back + 0.3f : back - 0.15f;
            Bent(ring, (From + Edge * 0.5f, To - Edge * 0.5f), low, front, end, top + Plate);
            // The lips stand out in front of the plate as they do over it.
            foreach ((float, float) lip in new[] { (From, From + Edge), (To - Edge, To) })
                Bent(ring, lip, low, front - 0.35f, end, top + Lip);
            ring.Block(Metal, 0, (back - CastleStair.Turn + 1.8f, end), (From, To), (top - thick - Plate, top - thick + 0.01f), 0f);
        }

        // Up the front and back over the top.
        private static void Bent(RingWork ring, (float, float) deep, float low, float front, float end, float top)
        {
            const float sunk = 1.6f;
            ring.Block(Metal, 0, (front, front + sunk), deep, (low - 0.005f, top), 0f);
            ring.Block(Metal, 0, (front + sunk, end), deep, (top - 0.06f, top), 0f);
        }
    }
}