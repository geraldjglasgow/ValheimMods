using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Castle
{
    /// <summary>
    /// The portcullis' shape: a stone gate 4 m wide, 4 m high and 1 m thick round an opening 3 m by 3 m (a cart is 1.9 m
    /// wide), and its iron grate in three bands. The lintel is only 1 m high, so the grate cannot vanish into it whole:
    /// each band rises until it stands inside the lintel and waits there while the ones below come up behind it, and all
    /// that shows of a raised grate is its points. <see cref="Portcullis"/> moves the bands.
    /// </summary>
    public static class CastleGate
    {
        /// <summary>How far the grate is hauled up.</summary>
        public const float Lift = 2.7f;

        /// <summary>The grate's bands from the ground up: their nodes' names, where they start, how high they are and how far each may rise.</summary>
        public static readonly (string Name, float Bottom, float High, float Rise)[] Bands =
        {
            ("grate_low", -2f, 1.1f, Lift), ("grate_mid", -0.9f, 0.95f, 1.93f), ("grate_high", 0.05f, 0.97f, 0.96f),
        };

        private const float Half = 2f, Open = 1.5f, Bar = 0.12f;
        private const int Bars = 8;

        public static void Portcullis(Shape s)
        {
            foreach (float side in new[] { 1f, -1f })
            {
                for (int i = 0; i < 3; i++)
                    Jamb(s, side, -1.5f + i);
                Corbel(s, side);
                Hewn.Long().Lay(s, Frame.At(side, 1.5f, 0f).TurnY(side > 0f ? 0f : 180f));
                s.Collider(Frame.At(side * (Half + Open) * 0.5f, -0.5f, 0f), new Vector3(Half - Open, 3f, 1f));
                foreach (float y in new[] { 2f, 0f, -2f })
                    CastleStone.Snaps(s, y > 0f ? "top" : y < 0f ? "bottom" : "mid", side * Half, y);
            }
            Hewn.Block().Map(p => new Vector3(p.x * (0.66f + p.y * 0.26f), p.y * 1.08f + 1.52f, p.z * 1.12f)).Lay(s);
            s.Collider(Frame.At(0f, 1.5f, 0f), new Vector3(4f, 1f, 1f));
            for (int i = 0; i < Bands.Length; i++)
                Band(s, i);
        }

        // Half a block, its rough side to the opening and its cut side where the wall goes on.
        private static void Jamb(Shape s, float side, float y) =>
            Hewn.Block().Between(0, -2f, 0f, CastleStone.Face).Lay(s, Frame.At(side * Half, y, 0f).TurnY(side > 0f ? 0f : 180f));

        // The stone that carries the lintel's end.
        private static void Corbel(Shape s, float side)
        {
            Hewn.Block().Map(p => new Vector3(side * (Open + 0.06f - (0.5f - p.x) * Mathf.LerpUnclamped(0.12f, 0.5f, p.y + 0.5f)), 0.78f + p.y * 0.5f, p.z * 0.9f)).Lay(s);
            s.Collider(Frame.At(side * 1.35f, 0.8f, 0f), new Vector3(0.3f, 0.4f, 0.9f));
        }

        private static void Band(Shape gate, int index)
        {
            (string name, float bottom, float high, float _) = Bands[index];
            Shape s = gate.Node(name, Frame.At(0f, bottom, 0f));
            for (int i = 0; i < Bars; i++)
                Upright(s, X(i), high, index == 0);
            for (float y = Mathf.Ceil((bottom - 0.35f) / 0.5f) * 0.5f + 0.35f; y < bottom + high - 0.05f; y += 0.5f)
                Strap(s, y - bottom);
            s.Collider(Frame.At(0f, high * 0.5f, 0f), new Vector3(Open * 2f, high, 0.14f));
        }

        private static float X(int bar) => -Open + bar * Open * 2f / (Bars - 1);

        // An upright; the lowest band's end in points.
        private static void Upright(Shape s, float x, float high, bool pointed)
        {
            Solid bar = Solid.Box(new Vector3(Bar, high, Bar));
            foreach (Vector3 way in pointed ? new[] { new Vector3(1f, 0f, 0f), new Vector3(-1f, 0f, 0f), new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, -1f) } : new Vector3[0])
                bar.Cut(new Vector3(way.x * 0.008f, high * -0.5f, way.z * 0.008f), new Vector3(way.x, -0.2f, way.z));
            s.Add(bar, Frame.At(x, high * 0.5f, s.Vary(-0.004f, 0.004f)), Swatches.Iron);
        }

        // A flat strap across the uprights, riveted to each.
        private static void Strap(Shape s, float y)
        {
            float z = Bar * -0.5f - 0.02f;
            s.Box(Frame.At(0f, y, z), new Vector3(Open * 2f + 0.1f, 0.13f, 0.06f), Swatches.Iron, 0);
            for (int i = 1; i < Bars - 1; i++)
                s.Box(Frame.At(X(i), y, z - 0.035f), new Vector3(0.055f, 0.055f, 0.03f), Swatches.Iron, 1);
        }
    }
}
