using EliteBuildingPieces.CoreWood;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.LogHouse
{
    /// <summary>
    /// A shuttered window 2 m wide and 1 m high on the half wall's frame: two courses of the log wall broken by a hewn
    /// frame, and two board shutters hinged at its posts. The game's wood shutter is a Door on its root animator, so it
    /// does the work and the shutters follow it (<see cref="GateSwing"/>), away from whoever opens them.
    /// </summary>
    public static class LogWindow
    {
        private const float Open = 0.48f, Post = 0.18f, Sill = 0.13f, Deep = 0.5f, Low = -0.5f + Sill, High = 0.5f - Sill;

        public static void Window(Shape s)
        {
            foreach (float side in new[] { -1f, 1f })
                Side(s, side);
            foreach (float y in new[] { -0.5f + Sill * 0.5f, 0.5f - Sill * 0.5f })
            {
                s.Beam(new Vector3(-Open - 0.02f, y, 0f), new Vector3(Open + 0.02f, y, 0f), Sill, Deep - 0.04f, SplitLogs.Hewn, 0.02f);
                s.Collider(Frame.At(0f, y, 0f), new Vector3(Open * 2f, Sill, Deep), true);
            }
            Shutter(s.Node("door_left", Frame.At(0.05f - Open, 0f, 0f)), 1f);
            Shutter(s.Node("door_right", Frame.At(Open - 0.05f, 0f, 0f)), -1f);
        }

        // The wall's two courses beside the opening, and the post they end in.
        private static void Side(Shape s, float side)
        {
            const float inner = Open + Post * 0.5f, sunk = inner + 0.03f;
            foreach (float y in new[] { -0.25f, 0.25f })
                Logs.Lay(s, Frame.At(0f, y, 0f), side < 0f ? -1f : sunk, side < 0f ? -sunk : 1f, 1f, 0f);
            s.Beam(new Vector3(side * inner, -0.5f, 0f), new Vector3(side * inner, 0.5f, 0f), Post, Deep + 0.1f, SplitLogs.Hewn, 0.03f);
            s.Collider(Frame.At(side * (1f + Open) * 0.5f, 0f, 0f), new Vector3(1f - Open, 1f, Deep), true);
            s.Snap("top", side, 0.5f, 0f);
            s.Snap("bottom", side, -0.5f, 0f);
        }

        // In the hinge's frame, reaching toward the middle: two boards held by two battens, a peg to pull it by. The boards
        // stand a little into the sill and past the hinge, so no light shows round them.
        private static void Shutter(Shape s, float toward)
        {
            const float heel = 0.045f, wide = Open - 0.05f + heel, thick = 0.07f, high = High - Low + 0.01f;
            for (int i = 0; i < 2; i++)
            {
                float x = toward * (wide * (i + 0.5f) * 0.5f - heel);
                s.Box(Frame.At(x, 0f, s.Vary(-0.005f, 0.005f)), new Vector3(wide * 0.5f, high, thick), SplitLogs.Hewn, 1, 0.012f);
            }
            foreach (float y in new[] { -0.22f, 0.22f })
                s.Box(Frame.At(toward * (wide * 0.5f - heel), y, 0f), new Vector3(wide * 0.88f, 0.11f, thick + 0.07f), SplitLogs.Dark, 0, 0.015f);
            s.Box(Frame.At(toward * (wide - heel - 0.07f), 0f, 0f), new Vector3(0.045f, 0.12f, thick + 0.09f), SplitLogs.Dark, 1, 0.01f);
            s.Collider(Frame.At(toward * (wide * 0.5f - heel), 0f, 0f), new Vector3(wide, high, thick));
        }

        /// <summary>
        /// The shutters follow the door, on bodies of their own like the game's: nothing built rests on them. The weight is
        /// in the middle (the game's shutter hangs from its edge).
        /// </summary>
        public static void Swing(GameObject window)
        {
            window.AddComponent<GateSwing>();
            window.GetComponent<WearNTear>().m_comOffset = Vector3.zero;
            foreach (string leaf in new[] { "door_left", "door_right" })
            {
                Rigidbody body = window.transform.Find(leaf).gameObject.AddComponent<Rigidbody>();
                (body.isKinematic, body.useGravity) = (true, false);
            }
        }
    }
}
