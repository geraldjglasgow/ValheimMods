using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Darkwood
{
    /// <summary>
    /// The darkwood stairs: four thick brown treads on two tarred stringers, 1 m up over 2 m toward -z like the wood
    /// stairs. Walked on as the game's are: not on the treads, which would trip a player at every step, but on a ramp
    /// through them, in the wood stairs' own collider boxes.
    /// </summary>
    public static class DarkwoodStair
    {
        private const float Tread = 0.5f, Thick = 0.11f, Rise = 0.26f, First = 0.25f, Stringer = 0.16f;

        public static void Stair(Shape s, Timber t)
        {
            for (int i = 0; i < 4; i++)
                Step(s, t, First + Rise * i, 1f - Tread * (i + 0.5f));
            foreach (float x in new[] { -0.78f, 0.78f })
                Side(s, t, x);
            Ramp(s, t);
            foreach (float x in new[] { -1f, 1f })
                s.Snap("top", x, 1f, -1f);
            foreach (float x in new[] { -1f, 1f })
                s.Snap("bottom", x, 0f, 1f);
        }

        // A tread, its nose a little over the one below, and the blocks that carry it on the stringers.
        private static void Step(Shape s, Timber t, float top, float z)
        {
            const float nose = 0.03f;
            float back = z - Tread * 0.5f, front = Mathf.Min(1f, z + Tread * 0.5f + nose);
            Vector3 size = new Vector3(2f, Thick, front - back);
            s.Box(Frame.At(0f, top - Thick * 0.5f, (front + back) * 0.5f), size, t.Board, 0, 0.02f);
            foreach (float x in new[] { -0.78f, 0.78f })
            {
                Vector3 block = new Vector3(Stringer - 0.02f, 0.24f, Tread - 0.05f);
                Solid wedge = Solid.Box(block).Cut(new Vector3(0f, -0.12f, 0.2f), new Vector3(0f, -1f, -0.55f));
                s.Add(wedge, Frame.At(x, top - Thick + 0.01f - 0.12f, z), t.Frame, 2);
            }
        }

        // A stringer down the slope, sawn upright at both ends and level at the foot.
        private static void Side(Shape s, Timber t, float x)
        {
            Frame at = Frame.At(x, 0.36f, 0f).TurnX(27.5f);
            Vector3 size = new Vector3(Stringer, 0.26f, 2.7f);
            Solid beam = Solid.Box(size).Bevel(size, 0.025f);
            Saw(beam, at, new Vector3(0f, 0f, 0.985f), new Vector3(0f, 0f, 1f));
            Saw(beam, at, new Vector3(0f, 0f, -0.985f), new Vector3(0f, 0f, -1f));
            Saw(beam, at, new Vector3(0f, -0.1f, 0f), new Vector3(0f, -1f, 0f));
            s.Add(beam, at, t.Frame, 2);
        }

        private static void Saw(Solid timber, Frame at, Vector3 point, Vector3 off) =>
            timber.Cut(Joinery.Into(at, point - at.Origin), Joinery.Into(at, off));

        /// <summary>The four boxes of the game's wood stairs: the ramp and the slab under it, the top edge, the foot.</summary>
        public static void Ramp(Shape s, Timber t)
        {
            const float slope = 26.5f;
            s.Collider(Frame.At(0f, 0.5f, 0f).TurnX(slope).Move(0f, 0.038f, 0.008f), new Vector3(2f, 0.0842f, 2.149f), true);
            s.Collider(Frame.At(0f, 0.384f, -0.08f).TurnX(slope).Move(0f, 0.0104f, 0.0632f), new Vector3(2f, 0.2075f, 1.1527f), true);
            s.Collider(Frame.At(0f, 0.9514f, -0.975f), new Vector3(2f, 0.191f, 0.098f), true);
            s.Collider(Frame.At(0f, 0.0114f, 0.876f), new Vector3(2f, 0.169f, 0.25f), true);
        }
    }
}
