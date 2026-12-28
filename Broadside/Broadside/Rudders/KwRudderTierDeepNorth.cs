using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The Deep North rudder, of timberwood and bloodgold, the finest: a tall, deep blade of four broad timberwood boards
    /// with a swept after edge, bound in bloodgold round its edge and foot, a bloodgold band across every board's joint and a
    /// line of studs down the middle; four slim bloodgold gudgeons, each knuckle beaded above and below; a square timberwood
    /// head under a stepped bloodgold cap, and a long timberwood tiller ringed three times and ended in a bloodgold knob, or
    /// a yoke with bloodgold rods to the deck tiller. The timberwood and the bloodgold are the items' own.
    /// </summary>
    public static class KwRudderTierDeepNorth
    {
        private const int Boards = 4;
        private static readonly float[] Gudgeons = { 0.08f, 0.28f, 0.48f, 0.68f };

        public static KwRudderTier Tier { get; } = new KwRudderTier("deepnorth", "Rudder, Deep North", "timberwood and bloodgold", new[]
        {
            new Vector2(0.05f, 0.7f), new Vector2(0.2f, 1.1f), new Vector2(0.9f, 1.2f), new Vector2(1.8f, 1.02f), new Vector2(2.4f, 0.6f), new Vector2(2.75f, 0.14f),
        })
        {
            Made = "A tall, swept timberwood blade bound in bloodgold along its edge and across every joint.",
            Recipe = new[] { ("Frostwood", 12), ("Gold", 5) },
            Steering = 1.36f,
            StockRadius = 0.075f,
            BladeHalf = 0.05f,
            Wood = KwLook.Timberwood,
            Fitting = KwLook.Bloodgold,
            Rod = KwLook.Bloodgold,
            Fixed = Straps,
            Blade = Blade,
        };

        // Four slim bloodgold straps, each knuckle with a bead ring over and under it.
        private static void Straps(KwRudderKit k)
        {
            MeshBuilder gold = k.Fixed(KwLook.Bloodgold);
            float h = 0.06f * k.T, t = 0.015f;
            foreach (float share in Gudgeons)
            {
                float z = share * k.Top;
                KwRudderShapes.Gudgeon(gold, k, z, h, t, 12);
                foreach (float at in new[] { z, z + h })
                    KwRound.Ring(gold, k.Pivot + new Vector3(0f, 0f, at), KwRudderShapes.Up, k.Stock + t, 0.009f * k.T, 12, 5);
            }
        }

        private static void Blade(KwRudderKit k)
        {
            MeshBuilder wood = k.Blade(KwLook.Timberwood), gold = k.Blade(KwLook.Bloodgold);
            KwRudderShapes.Stock(wood, k, 0.2f * k.S, 10);
            KwRudderShapes.Collar(gold, k, k.StockFoot, k.Foot - k.StockFoot + 0.08f * k.B, 0.012f);
            float step = (k.Tip - k.Foot) / Boards;
            for (int i = 0; i < Boards; i++)
            {
                KwRudderShapes.Board(wood, k, k.Foot + i * step, k.Foot + (i + 1) * step, k.Fore, k.Half);
                if (i > 0)
                    Joint(gold, k, k.Foot + i * step);
            }
            Binding(gold, k);
            Head(wood, gold, k);
        }

        // A bloodgold band over a joint on both faces, from the stock to near the after edge, studded along it.
        private static void Joint(MeshBuilder gold, KwRudderKit k, float z)
        {
            float tall = 0.05f * k.BT, t = 0.009f, end = -0.86f * k.AftAt(z);
            KwRudderShapes.Plates(gold, k.Fore, end, z - tall / 2f, z + tall / 2f, k.Half, t);
            for (int i = 0; i < 4; i++)
                KwRudderShapes.Studs(gold, Mathf.Lerp(-0.14f * k.B, end + 0.06f * k.B, i / 3f), z, k.Half + t, 0.013f * k.BT);
        }

        // Bloodgold along the after edge and under the foot, a little proud of the faces.
        private static void Binding(MeshBuilder gold, KwRudderKit k)
        {
            float half = k.Half + 0.007f, width = 0.055f * k.B;
            KwRudderShapes.EdgeStrip(gold, k, k.Foot, k.Tip, -0.009f, width, half);
            KwRudderShapes.FootBinding(gold, k, 0.018f * k.BT, 0.04f * k.BT, half);
        }

        // A square timberwood head under a stepped bloodgold cap; a long tiller with three rings and a knob, or the yoke.
        private static void Head(MeshBuilder wood, MeshBuilder gold, KwRudderKit k)
        {
            float t = k.T, z = k.HeadBase, head = 0.095f * t, cap = head + 0.01f, tall = 0.17f * t;
            Solid.Box(wood, new Vector3(-head, -head, z), new Vector3(head, head, z + tall));
            Solid.Box(gold, new Vector3(-cap, -cap, z + tall - 0.05f * t), new Vector3(cap, cap, z + tall + 0.012f * t));
            Solid.Box(gold, new Vector3(-0.6f * cap, -0.6f * cap, z + tall + 0.012f * t), new Vector3(0.6f * cap, 0.6f * cap, z + tall + 0.03f * t));
            if (KwRudderLinkShapes.Yoked(wood, gold, k, 0.04f * t, 10))
                return;
            Vector3 from = new Vector3(head, 0f, z + 0.08f * t), to = k.TillerTo(new Vector3(1.2f * k.S, 0f, z + 0.13f * t));
            KwRound.Taper(wood, from, to, 0.044f * t, 0.03f * t, 10);
            Vector3 along = (to - from).normalized;
            float length = (to - from).magnitude;
            foreach (float share in new[] { 0.15f, 0.5f, 0.85f })
                KwRound.Ring(gold, from + along * share * length, along, Mathf.Lerp(0.044f, 0.03f, share) * t, 0.008f * t, 10, 4);
            Solid.Log(gold, to - along * 0.01f, to + along * 0.045f * t, 0.038f * t, 10);
            KwRudderLinkShapes.Grip(wood, gold, k, to);
        }
    }
}
