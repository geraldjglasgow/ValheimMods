using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The captain's wheel's ironwork by its tier (<see cref="KwFittedKit"/>), in kit axes, over <see cref="KwWheelShapes"/>'s
    /// own timber. The stand (the piece's frame): bands round both frames and a bearing plate on each from the Black Forest
    /// on, irons on the foot plate's corners from the Swamp, a band round the cap from the Mountains, bolted from the Plains,
    /// inlaid lines down the frames from the Mistlands, a finial on the cap from the Ashlands. The wheel (its own frame,
    /// turning): plates and rings on the hub, a band on both faces of the rim and a ferrule at the foot of every handle;
    /// caps on the handles from the Swamp, a bolt where each spoke meets the rim from the Mountains, the king spoke (up when
    /// the rudder is amidships) ringed from the Plains, a boss on the hub from the Mistlands, a line round the rim's edge
    /// from the Ashlands. The handles stay as thick where the helmsman's hands hold them (<see cref="KwWheelGrip"/>).
    /// </summary>
    public static class KwWheelIrons
    {
        private const int Spokes = 8;
        private static readonly float[] Sides = { -1f, 1f };
        private static readonly float[] Frames = { -0.24f, 0.14f };
        private static readonly Vector3 Up = new Vector3(0f, 0f, 1f);

        public static void Stand(KwFittedKit k)
        {
            const float half = KwWheelShapes.FrameHalf + 0.006f;
            foreach (float x in Frames)
            {
                foreach (float z in new[] { 0.11f, 1.18f })
                    k.Plate(new Vector3(x - 0.006f, -half, z), new Vector3(x + 0.106f, half, z + 0.05f));
                Bearing(k, x < 0f ? x : x + 0.1f, Mathf.Sign(x));
            }
            if (k.Rank >= 2)
                Foot(k);
            if (k.Rank >= 3)
                Cap(k);
            if (k.Rank >= 5)
                Lines(k);
        }

        // A plate round the axle on a frame's outer face, four bolts in it.
        private static void Bearing(KwFittedKit k, float x, float way)
        {
            Vector3 at = new Vector3(x, 0f, KwWheel.AxleZ), face = new Vector3(way, 0f, 0f);
            // the axle's own bearing stands 2 cm out of the frame: the plate is a collar round its foot
            k.Rod(at, at + face * 0.012f, 0.1f, 12);
            for (int i = 0; i < 4; i++)
                k.Stud(at + face * 0.012f + KwFittedKit.Round(Mathf.PI / 4f + i * Mathf.PI / 2f, 0.082f, 0f), face, 0.01f);
        }

        // An L of plate on each corner of the foot plate.
        private static void Foot(KwFittedKit k)
        {
            const float z = 0.06f, thick = 0.007f;
            foreach (float s in Sides)
            {
                foreach (float x in new[] { -0.32f, 0.3f })
                {
                    float way = -Mathf.Sign(x), y = s * 0.28f;
                    k.Plate(new Vector3(x, y, 0.012f), new Vector3(x + way * 0.075f, y - s * 0.05f, z + thick));
                    k.Plate(new Vector3(x - way * 0.005f, y + s * 0.005f, 0.012f), new Vector3(x + way * 0.04f, y - s * 0.12f, z + thick * 0.7f));
                    k.Stud(new Vector3(x + way * 0.022f, y - s * 0.025f, z + thick), Up);
                }
            }
        }

        // A band round the cap over the frames, its bolts, and a finial on it.
        private static void Cap(KwFittedKit k)
        {
            const float x = 0.286f, y = KwWheelShapes.FrameHalf + 0.036f, z0 = KwWheelShapes.CapZ + 0.014f, z1 = KwWheelShapes.CapZ + 0.046f;
            k.Plate(new Vector3(-x, -y, z0), new Vector3(x, y, z1));
            foreach (float s in Sides)
            {
                if (k.Rank < 4)
                    break;
                k.Studs(new Vector3(-0.22f, s * y, (z0 + z1) / 2f), new Vector3(0.22f, s * y, (z0 + z1) / 2f), new Vector3(0f, s, 0f), 5, 0.009f);
                k.Studs(new Vector3(s * x, -0.18f, (z0 + z1) / 2f), new Vector3(s * x, 0.18f, (z0 + z1) / 2f), new Vector3(s, 0f, 0f), 4, 0.009f);
            }
            if (k.Rank < 6)
                return;
            Vector3 top = new Vector3(0f, 0f, KwWheelShapes.CapZ + 0.06f);
            k.Rod(top, top + Up * 0.014f, 0.055f, 12);
            KwFittedKit.Rod(k.Metal, top + Up * 0.014f, top + Up * 0.04f, 0.03f, 0.02f, 10);
            KwFittedKit.Rod(k.Accent, top + Up * 0.04f, top + Up * 0.065f, 0.026f, 0.036f, 10);
            KwFittedKit.Rod(k.Accent, top + Up * 0.065f, top + Up * 0.105f, 0.036f, 0.01f, 10);
        }

        // Two inlaid lines down the outer face of each frame, from under its upper band to over its lower one.
        private static void Lines(KwFittedKit k)
        {
            foreach (float x in Frames)
            {
                float face = x < 0f ? x : x + 0.1f, way = Mathf.Sign(x);
                foreach (float s in Sides)
                    k.Inlay(new Vector3(face, s * 0.15f, 0.2f), new Vector3(face + way * 0.004f, s * 0.168f, 1.14f));
            }
        }

        public static void Wheel(KwFittedKit k)
        {
            foreach (float s in Sides)
            {
                Vector3 face = new Vector3(s, 0f, 0f);
                k.Rod(face * 0.066f, face * 0.079f, 0.078f, 12);
                KwFittedKit.Ring(k.Metal, face * 0.052f, face, 0.1f, 0.009f, 12, 4);
                KwFittedKit.Hoop(k.Metal, KwWheelShapes.Rim - 0.046f, KwWheelShapes.Rim - 0.014f, s * 0.03f, s * 0.034f);
            }
            for (int i = 0; i < Spokes; i++)
                Spoke(k, i, i * Mathf.PI / 4f + Mathf.PI / 2f);
            if (k.Rank >= 5)
                k.Boss(new Vector3(-0.079f, 0f, 0f), new Vector3(-1f, 0f, 0f), 0.05f);
            if (k.Rank >= 6)
                KwFittedKit.Hoop(k.Accent, KwWheelShapes.Rim - 0.002f, KwWheelShapes.Rim + 0.004f, -0.009f, 0.009f);
        }

        // One spoke's: the ferrule at its handle's foot, the handle's cap, the bolt through the rim, the king spoke's rings.
        private static void Spoke(KwFittedKit k, int i, float a)
        {
            Ferrule(k, a, KwWheelShapes.Rim + 0.004f, KwWheelShapes.Rim + 0.03f, 0.036f);
            if (k.Rank >= 2)
                Ferrule(k, a, KwWheelShapes.Handle - 0.022f, KwWheelShapes.Handle + 0.006f, 0.035f);
            foreach (float s in Sides)
            {
                if (k.Rank >= 3)
                    k.Stud(KwFittedKit.Round(a, KwWheelShapes.Rim - 0.03f, s * 0.034f), new Vector3(s, 0f, 0f), 0.014f);
            }
            if (k.Rank >= 4)
                Ferrule(k, a, 0.13f, 0.15f, 0.028f);
            if (k.Rank < 4 || i != 0)
                return;
            Ferrule(k, a, KwWheelShapes.Rim + 0.038f, KwWheelShapes.Rim + 0.048f, 0.036f);
            Ferrule(k, a, KwWheelShapes.Rim + 0.056f, KwWheelShapes.Rim + 0.064f, 0.036f);
        }

        // A sleeve round a spoke between two places out along it.
        private static void Ferrule(KwFittedKit k, float a, float from, float to, float radius) =>
            k.Rod(KwFittedKit.Round(a, from, 0f), KwFittedKit.Round(a, to, 0f), radius, 8);
    }
}
