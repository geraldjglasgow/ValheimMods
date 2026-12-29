using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The heavy timber round the round door and the trapdoor: a tier's frame timber, but squared core wood is pale (bark is
    /// for whole logs), and Timberwood has the red carved wood of its own gate, or nobody could tell it from darkwood.
    /// </summary>
    public static class Heavy
    {
        private static readonly Swatch red = new Swatch(Look.Of("stave_gate", "TimberGate_mat", "TimberGate_worn_mat"), Rect.MinMaxRect(0.745f, 0.03f, 0.985f, 0.93f), true, 3.4f, 0.8f);

        public static Swatch Of(Timber t) => t.Round ? t.Board : t.Tier == Tier.Timberwood ? red : t.Frame;

        /// <summary>A timber from a to b as thick as this each way: squared, or a log.</summary>
        public static void Timber(Shape s, Timber t, Vector3 a, Vector3 b, float thick, float bevel = 0.014f)
        {
            if (t.Round)
                s.Log(a, b, thick * 0.5f, thick * 0.5f, t.Frame, 8);
            else
                s.Beam(a, b, thick, thick, Of(t), bevel);
        }
    }
}
