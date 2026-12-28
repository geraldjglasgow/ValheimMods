using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The flags' fixed parts, plain geometry in kit axes (x the way the piece faces, y across, z up) from the piece's origin.
    /// A staff: a tapered pole raked out the way it faces, stepped in a chock bolted to the deck, a turned truck on its head, an
    /// iron band and heel strap, a cleat and the halyard up to the truck, toggled to the cloth's head and foot. A banner's: a bar
    /// across on two brackets out of the wall, knobs on its ends, the cloth's head laced to it.
    /// </summary>
    public static class KwFlagShapes
    {
        /// <summary>How far under the staff's top the cloth's head is, and how far out of the wall a banner's bar.</summary>
        public const float Head = 0.09f, Out = 0.09f;

        private const float Foot = 0.034f, Tip = KwFlagCloth.StaffRadius - 0.003f, Bar = 0.02f;

        public static void Wood(MeshBuilder b, KwFlagKind kind)
        {
            if (!kind.Flies)
            {
                BarAcross(b, kind);
                return;
            }
            Vector3 top = Up(kind, kind.Staff);
            KwRound.Taper(b, Up(kind, -0.02f), top, Foot, Tip, 10);
            KwRound.Taper(b, top, Up(kind, kind.Staff + 0.018f), 0.036f, 0.04f, 10);
            KwRound.Taper(b, Up(kind, kind.Staff + 0.018f), Up(kind, kind.Staff + 0.05f), 0.04f, 0.014f, 10);
            // the chock: a sill on the deck and two cheeks holding the staff's heel
            Solid.Box(b, new Vector3(-0.11f, -0.085f, 0f), new Vector3(0.14f, 0.085f, 0.045f));
            foreach (float side in new[] { -1f, 1f })
                Solid.Sloped(b, -0.07f, 0.11f, side * 0.053f - 0.015f, side * 0.053f + 0.015f, x => 0.045f, 0f, 0.13f);
            Solid.Log(b, Up(kind, 0.62f) + new Vector3(-0.045f, -0.06f, 0f), Up(kind, 0.62f) + new Vector3(-0.045f, 0.06f, 0f), 0.011f, 6);
        }

        private static void BarAcross(MeshBuilder b, KwFlagKind kind)
        {
            float half = kind.Wide / 2f + 0.07f;
            Solid.Log(b, new Vector3(Out, -half, 0f), new Vector3(Out, half, 0f), Bar, 8);
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 end = new Vector3(Out, side * half, 0f), way = new Vector3(0f, side, 0f);
                KwRound.Taper(b, end, end + way * 0.022f, 0.033f, 0.036f, 8);
                KwRound.Taper(b, end + way * 0.022f, end + way * 0.055f, 0.036f, 0.01f, 8);
                float at = side * (kind.Wide / 2f + 0.035f);
                Solid.Box(b, new Vector3(0f, at - 0.022f, -0.09f), new Vector3(0.022f, at + 0.022f, 0.06f));
            }
        }

        public static void Irons(MeshBuilder b, KwFlagKind kind)
        {
            if (kind.Flies)
            {
                Vector3 way = (Up(kind, 1f) - Up(kind, 0f)).normalized;
                KwRound.Ring(b, Up(kind, 0.15f), way, Foot + 0.002f, 0.008f, 12, 5);
                KwRound.Ring(b, Up(kind, 0.62f), way, Foot - 0.002f, 0.007f, 12, 5);
                Solid.Log(b, new Vector3(0.02f, -0.08f, 0.1f), new Vector3(0.02f, 0.08f, 0.1f), 0.011f, 6);
                return;
            }
            foreach (float side in new[] { -1f, 1f })
            {
                float y = side * (kind.Wide / 2f + 0.035f);
                Solid.Log(b, new Vector3(0.015f, y, 0.03f), new Vector3(Out, y, 0.012f), 0.009f, 6);
                Solid.Log(b, new Vector3(0.015f, y, -0.07f), new Vector3(Out - 0.005f, y, -0.012f), 0.008f, 6);
                KwRound.Ring(b, new Vector3(Out, y, 0f), new Vector3(0f, 1f, 0f), Bar + 0.003f, 0.007f, 10, 5);
            }
        }

        public static void Ropes(MeshBuilder b, KwFlagKind kind)
        {
            if (kind.Flies)
            {
                Vector3 back = new Vector3(-0.036f, 0f, 0f), cleat = Up(kind, 0.62f) + new Vector3(-0.05f, 0f, 0f), truck = Up(kind, kind.Staff - 0.01f) + back;
                foreach (float side in new[] { -0.012f, 0.012f })
                    KwRound.Taper(b, cleat + new Vector3(0f, side, 0f), truck + new Vector3(0f, side, 0f), 0.005f, 0.005f, 5);
                KwRound.Ring(b, cleat, new Vector3(1f, 0f, 0f), 0.03f, 0.007f, 10, 5);
                Vector3 way = (Up(kind, 1f) - Up(kind, 0f)).normalized;
                foreach (float up in new[] { kind.Staff - Head - 0.015f, kind.Staff - Head - kind.High / 2f, kind.Staff - Head - kind.High + 0.015f })
                    KwRound.Ring(b, Up(kind, up), way, KwFlagCloth.StaffRadius + 0.004f, 0.006f, 10, 5);
                return;
            }
            for (int i = 0; i <= 8; i++)
                KwRound.Ring(b, new Vector3(Out, (i / 8f - 0.5f) * (kind.Wide - 0.03f), -0.004f), new Vector3(0f, 1f, 0f), Bar + 0.007f, 0.006f, 10, 5);
        }

        // A point so far up the staff's middle, leaning out by its rake.
        private static Vector3 Up(KwFlagKind kind, float up)
        {
            float a = kind.Rake * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(a) * up, 0f, Mathf.Cos(a) * up + 0.03f);
        }
    }
}
