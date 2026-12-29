using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crossings;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// The zip line's post: two logs 1.5 m apart leaning together under a cross log, and in the middle of that the iron the rope
    /// is tied to (<see cref="Tie"/>), high enough for a rider to hang under it between the logs. The same from both sides.
    /// Its origin is on the ground midway between the logs, which go on 0.9 m into it. The hook a rider hangs from is here
    /// too (<see cref="Hook"/>).
    /// </summary>
    public static class ZipPostShape
    {
        /// <summary>How high the rope is tied, and how far under the rope a rider's feet hang.</summary>
        public const float Tie = 2.62f, Hang = 2.2f;

        private const float Side = 0.86f, Lean = 0.13f, Under = -0.9f, Top = 2.98f, Thick = 0.155f;

        public static void Build(Shape s)
        {
            foreach (float x in new[] { -1f, 1f })
            {
                Vector3 foot = new Vector3(x * (Side + Lean * 0.3f), Under, 0f), head = new Vector3(x * (Side - Lean), Top, 0f);
                BridgePostShape.Timber(s, foot, head, Thick);
                s.Collider(Frame.Between(foot, head, new Vector3(0f, 0f, 1f)), new Vector3(Thick * 1.9f, Vector3.Distance(foot, head), Thick * 1.9f), true);
                Vector3 low = new Vector3(x * (Side - 0.05f), 1.9f, 0f), high = new Vector3(x * 0.3f, Top - 0.12f, 0f);
                BridgePostShape.Timber(s, low, high, 0.075f);
                Ropes.Wind(s, Frame.At(x * (Side - Lean * 0.87f), Top - 0.3f, 0f), Thick + 0.024f, 0.032f, 3);
            }
            BridgePostShape.Timber(s, new Vector3(-1.16f, Top - 0.06f, 0f), new Vector3(1.16f, Top - 0.03f, 0f), 0.13f);
            BridgePostShape.Timber(s, new Vector3(-1.15f, -0.03f, 0f), new Vector3(1.15f, -0.03f, 0f), 0.12f);
            Eye(s);
            s.Collider(Frame.At(0f, Top - 0.045f, 0f), new Vector3(2.3f, 0.24f, 0.24f), true);
            s.Collider(Frame.At(0f, -0.03f, 0f), new Vector3(2.3f, 0.24f, 0.22f), true);
            s.Snap("bottom", 1f, 0f, 0f);
            s.Snap("bottom", -1f, 0f, 0f);
            s.Snap("center", 0f, 0f, 0f);
        }

        // A strap over the cross log and the ring under it the rope is spliced to.
        private static void Eye(Shape s)
        {
            Vector3[] strap = new Vector3[8], ring = new Vector3[10];
            for (int i = 0; i < strap.Length; i++)
            {
                float a = Mathf.PI * (1.25f - 1.5f * i / (strap.Length - 1));
                strap[i] = new Vector3(0f, Top - 0.045f + Mathf.Sin(a) * 0.145f, Mathf.Cos(a) * 0.145f);
            }
            for (int i = 0; i + 1 < strap.Length; i++)
                s.Beam(strap[i], strap[i + 1], 0.09f, 0.022f, Swatches.Iron, 0f, new Vector3(0f, strap[i].y + strap[i + 1].y - 2f * (Top - 0.045f), strap[i].z + strap[i + 1].z));
            for (int i = 0; i < ring.Length; i++)
            {
                float a = i * 2f * Mathf.PI / ring.Length;
                ring[i] = new Vector3(Mathf.Cos(a) * 0.105f, Tie + 0.06f + Mathf.Sin(a) * 0.125f, 0f);
            }
            s.Sweep(ring, _ => 0.026f, Swatches.Iron, 6, true);
        }

        /// <summary>The hook on the rope: a grooved wheel in an iron fork and a wooden grip under it. Its origin is on the rope.</summary>
        public static void Hook(Shape s)
        {
            Frame axle = new Frame(Vector3.zero, new Vector3(0f, 1f, 0f), new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, -1f)).Move(0.085f, 0f, 0f);
            s.Lathe(axle, new[] { new Vector2(0.02f, -0.045f), new Vector2(0.105f, -0.045f), new Vector2(0.07f, 0f), new Vector2(0.105f, 0.045f), new Vector2(0.02f, 0.045f) }, Swatches.Iron, 10);
            foreach (float x in new[] { -0.07f, 0.07f })
                s.Beam(new Vector3(x, 0.16f, 0f), new Vector3(x, -0.24f, 0f), 0.022f, 0.06f, Swatches.Iron, 0.005f);
            s.Beam(new Vector3(-0.09f, -0.24f, 0f), new Vector3(0.09f, -0.24f, 0f), 0.05f, 0.06f, Swatches.Iron, 0.008f);
            Ropes.Lay(s, new[] { new Vector3(0f, -0.24f, 0f), new Vector3(0f, -0.4f, 0f), new Vector3(0f, -0.56f, 0f) }, 0.026f, 5);
            s.Log(new Vector3(-0.27f, -0.58f, 0f), new Vector3(0.27f, -0.58f, 0f), 0.034f, 0.034f, Swatches.Bark, 7);
            Ropes.Wind(s, Frame.At(0f, -0.58f, 0f).TurnZ(90f), 0.045f, 0.02f, 3);
        }
    }
}
