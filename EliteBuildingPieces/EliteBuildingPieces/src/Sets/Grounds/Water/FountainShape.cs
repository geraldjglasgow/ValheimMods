using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// The fountain in any stone: an eight-sided basin with a coping one can sit on, a pillar in its middle and a bowl on that,
    /// water in both. The bowl runs over at four lips (<see cref="Lips"/>), where <see cref="FountainFlow"/> lets the water
    /// fall, and it rises a little at the top (<see cref="Spout"/>). Its origin is on the ground in the middle.
    /// </summary>
    public static class FountainShape
    {
        /// <summary>Half the basin across its flats, the water's height in it, and in the bowl.</summary>
        public const float Reach = 1.75f, Low = 0.4f, High = 1.42f;

        /// <summary>How far out the bowl's lips are, and the top the water rises from.</summary>
        public const float LipOut = 0.8f, Spout = 1.72f;
        public const int Lips = 4;

        private const float Wall = 0.3f, WallHigh = 0.46f, Coping = 0.12f;

        public static void Build(Shape s, Mason m)
        {
            Basin(s, m, m.Sawn ? WallHigh : WallHigh + Coping, Wall, Reach, -0.12f);
            if (m.Sawn)
                Basin(s, m, WallHigh + Coping, Wall + 0.09f, Reach + 0.05f, WallHigh - 0.01f);
            Pool.Lay(s, Pool.Node, Reach - Wall + 0.16f, Low, 0.14f);
            Pillar(s, m);
            Bowl(s, m);
            for (int i = 0; i < 8; i++)
                s.Collider(Frame.Identity.TurnY(45f * i).Move(0f, (WallHigh + Coping) * 0.5f, Reach - Wall * 0.5f), new Vector3(Reach * 0.83f, WallHigh + Coping, Wall));
            s.Collider(Frame.At(0f, 0.13f, 0f), new Vector3(2.5f, 0.26f, 2.5f));
            s.Collider(Frame.At(0f, 0.75f, 0f), new Vector3(0.5f, 1.2f, 0.5f));
            s.Collider(Frame.At(0f, 1.36f, 0f), new Vector3(1.25f, 0.26f, 1.25f));
            foreach (float x in new[] { -2f, 2f })
            {
                s.Snap("bottom", x, 0f, 2f);
                s.Snap("bottom", x, 0f, -2f);
            }
            s.Snap("center", 0f, 0f, 0f);
        }

        // Eight straight stones, their ends cut to meet the next one's.
        private static void Basin(Shape s, Mason m, float top, float thick, float reach, float bottom)
        {
            float half = reach * Mathf.Tan(22.5f * Mathf.Deg2Rad), high = top - bottom;
            for (int i = 0; i < 8; i++)
            {
                Vector3 size = new Vector3(half * 2f + 0.1f, high, thick), at = new Vector3(0f, bottom + high * 0.5f, reach - thick * 0.5f);
                if (m.Sawn)
                    s.Add(Mitred(Solid.Box(size).Bevel(size, 0.03f), at), Frame.Identity.TurnY(45f * i).Move(at.x, at.y, at.z), m.Face, 0);
                else
                    Rough(m, size, at).Lay(s, Frame.Identity.TurnY(45f * i));
            }
        }

        private static Solid Mitred(Solid stone, Vector3 at) => stone.Cut(at * -1f, Mitre(1f)).Cut(at * -1f, Mitre(-1f));

        private static Hewn Rough(Mason m, Vector3 size, Vector3 at) =>
            m.Sized(size).Move(at.x, at.y, at.z).Cut(Vector3.zero, Mitre(1f), m.Face).Cut(Vector3.zero, Mitre(-1f), m.Face);

        // The way across the joint between two sides, seen from the basin's middle.
        private static Vector3 Mitre(float side) => new Vector3(side * Mathf.Cos(22.5f * Mathf.Deg2Rad), 0f, -Mathf.Sin(22.5f * Mathf.Deg2Rad));

        private static void Pillar(Shape s, Mason m)
        {
            m.Sized(new Vector3(0.72f, 0.42f, 0.72f)).Lay(s, Frame.At(0f, 0.37f, 0f));
            m.Sized(new Vector3(0.44f, 0.72f, 0.44f)).Lay(s, Frame.At(0f, 0.9f, 0f).TurnY(m.Sawn ? 45f : 8f));
            Trim(s, m, Frame.At(0f, 1.17f, 0f), new Vector3(0.62f, 0.14f, 0.62f), 0.04f);
            Trim(s, m, Frame.At(0f, 1.46f, 0f), new Vector3(0.24f, 0.44f, 0.24f), 0.025f);
            Trim(s, m, Frame.At(0f, Spout - 0.05f, 0f).TurnY(45f), new Vector3(0.32f, 0.1f, 0.32f), 0.03f);
        }

        // Small cut stones are smooth in plain stone too: the rough block would cost more than it shows.
        private static void Trim(Shape s, Mason m, Frame at, Vector3 size, float bevel) => s.Box(at, size, m.Face, 1, bevel);

        private static void Bowl(Shape s, Mason m)
        {
            s.Lathe(Frame.Identity, new[] { new Vector2(0.2f, 1.2f), new Vector2(0.5f, 1.235f), new Vector2(0.6f, 1.3f) }, m.Face, 12);
            StoneRing.Course(s, m, new Vector2(0.52f, 0.7f), 1.24f, 0.24f, 6, 0f, 0.12f);
            Pool.Lay(s, Pool.Node + "_top", 0.66f, High, 0.08f);
            for (int i = 0; i < Lips; i++)
                Trim(s, m, Frame.Identity.TurnY(45f + 360f / Lips * i).Move(0f, High - 0.015f, LipOut - 0.07f), new Vector3(0.22f, 0.08f, 0.2f), 0.015f);
        }
    }
}
