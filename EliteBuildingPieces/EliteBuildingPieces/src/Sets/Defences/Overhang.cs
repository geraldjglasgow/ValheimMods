using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// The overhanging battlement: a breast wall and merlons carried out over the wall's foot on stepped corbels, with holes
    /// between them to shoot straight down through. It goes where a battlement goes (the same frame: 2 m wide, the wall's top at
    /// y -1, outside at +z), but leaves that top free to walk on: the corbels lie flush with it. The game weighs it from a
    /// point over the wall (<see cref="CastleStone.Weight"/>), so the wall straight below holds it and nothing hangs sideways.
    /// </summary>
    public static class Overhang
    {
        /// <summary>Metres from the wall's face to the breast wall, and that wall's thickness.</summary>
        private const float Hole = 0.6f, Deep = 0.5f, Out = Hole + Deep;

        private const float Floor = -1f, Hem = 0.02f, CorbelWide = 0.42f;

        // The corbel's steps from the top down: how far each reaches out; every one is as high.
        private static readonly float[] reach = { Out + 0.05f, 0.76f, 0.4f };
        private const float Step = 0.35f;

        /// <summary>Half the thickness of the walls it stands on: the game's grausten walls are 0.38 m thick, all others 1 m.</summary>
        public static float Half(Mason m) => m.Tier == Tier.Grausten ? 0.19f : 0.5f;

        /// <summary>2 m wide, a merlon in its middle and half a gap at each end, as the battlements have.</summary>
        public static void Straight(Shape s, Mason m)
        {
            float face = Half(m), middle = face + Hole + Deep * 0.5f;
            Breast(s, m, Frame.At(0f, 0f, middle), 2f);
            Merlon(s, m, Frame.At(0f, 0f, middle), 1f);
            foreach (float x in new[] { 0.5f, -0.5f })
                Corbel(s, m, Frame.At(x, Floor, face), CorbelWide, 1f);
            foreach (float x in new[] { 1f, -1f })
            {
                foreach (float z in Edges(m))
                    s.Snap("bottom", x, Floor, z);
            }
        }

        private static float[] Edges(Mason m) => Half(m) < 0.3f ? new[] { 0f } : new[] { 0.5f, -0.5f };

        /// <summary>
        /// The outer corner, on the battlement corner's frame: 2 m by 2 m round its middle, the walls along its +z and +x
        /// sides, the turn at +x +z. Its last merlon wraps the turn.
        /// </summary>
        public static void Corner(Shape s, Mason m)
        {
            float face = 0.5f + Half(m), middle = face + Hole + Deep * 0.5f, end = face + Out;
            Breast(s, m, Frame.At((end - 1f) * 0.5f, 0f, middle), end + 1f);
            Breast(s, m, Frame.At(middle, 0f, (face + Hole - 1f) * 0.5f).TurnY(90f), face + Hole + 1f);
            float wide = face, at = wide * 0.5f - 0.5f;
            Merlon(s, m, Frame.At(at, 0f, middle), wide);
            Merlon(s, m, Frame.At(middle, 0f, at).TurnY(90f), wide);
            TurnMerlon(s, m, end);
            foreach (float along in new[] { -0.5f, 0.5f })
            {
                Corbel(s, m, Frame.At(along, Floor, face), CorbelWide, 1f);
                Corbel(s, m, Frame.At(face, Floor, along).TurnY(90f), CorbelWide, 1f);
            }
            Corbel(s, m, Frame.At(face, Floor, face).TurnY(45f), CorbelWide + 0.1f, 1.2f);
            foreach ((float x, float z) in Half(m) < 0.3f ? new[] { (-1f, 0.5f), (0.5f, -1f), (0.5f, 0.5f) } : new[] { (-1f, 1f), (-1f, 0f), (0f, -1f), (1f, -1f), (1f, 1f) })
                s.Snap("bottom", x, Floor, z);
        }

        // The breast wall, 1 m over the wall's top, let a little into the corbels it stands on.
        private static void Breast(Shape s, Mason m, Frame at, float length)
        {
            const float high = 1f + Hem;
            Frame middle = at.Move(0f, high * -0.5f, 0f);
            (length > 2.4f || !m.Sawn ? m.Long().Scale(length * 0.5f, high, Deep) : m.Sized(new Vector3(length, high, Deep))).Lay(s, middle);
            s.Collider(middle, new Vector3(length, high, Deep));
        }

        private static void Merlon(Shape s, Mason m, Frame at, float wide)
        {
            const float high = CastleWalls.Merlon;
            CastleStone.Course(m.Block(), wide - 0.03f, high + 0.06f, Deep - 0.04f).Lay(s, at.Move(0f, high * 0.5f, 0f));
            CastleStone.Coping(m, wide + 0.12f, Deep + 0.14f, 0.26f).Lay(s, at.Move(0f, high, 0f));
            s.Collider(at.Move(0f, 0.45f, 0f), new Vector3(wide, 0.9f, Deep));
        }

        // The merlon round the turn: a metre along each side, its two copings mitred on the diagonal.
        private static void TurnMerlon(Shape s, Mason m, float end)
        {
            const float high = CastleWalls.Merlon, arm = 1f;
            float middle = end - Deep * 0.5f, leg = end - arm * 0.5f;
            CastleStone.Course(m.Block(), arm - 0.03f, high + 0.06f, Deep - 0.04f).Lay(s, Frame.At(leg, high * 0.5f, middle));
            CastleStone.Course(m.Block(), arm - Deep, high + 0.06f, Deep - 0.04f).Lay(s, Frame.At(middle, high * 0.5f, end - Deep - (arm - Deep) * 0.5f).TurnY(90f));
            Vector3 inner = new Vector3(arm * 0.5f - Deep, 0f, Deep * -0.5f);
            CastleStone.Coping(m, arm + 0.12f, Deep + 0.14f, 0.26f).Cut(inner, new Vector3(1f, 0f, -1f), m.Face).Lay(s, Frame.At(leg, high, middle));
            inner = new Vector3(arm * 0.5f - Deep, 0f, Deep * 0.5f);
            CastleStone.Coping(m, arm + 0.12f, Deep + 0.14f, 0.26f).Cut(inner, new Vector3(1f, 0f, 1f), m.Face).Lay(s, Frame.At(middle, high, leg).TurnY(-90f));
            s.Collider(Frame.At(leg, 0.45f, middle), new Vector3(arm, 0.9f, Deep));
            s.Collider(Frame.At(middle, 0.45f, leg), new Vector3(Deep, 0.9f, arm));
        }

        // The lower steps, seen from far below only, are the game's own plain block; the top one is walked past.
        private static Hewn Block(Mason m, Vector3 size, bool plain) =>
            plain && !m.Sawn ? Hewn.From("stone_wall_1x1", "new/stone_low", Looks.Stone).Scale(size.x, size.y, size.z) : m.Sized(size);

        // Three steps out of the wall's face (z 0), the top one level with the floor (y 0), each with its lower front edge off.
        private static void Corbel(Shape s, Mason m, Frame at, float wide, float longer)
        {
            const float into = 0.25f, off = 0.16f;
            for (int i = 0; i < reach.Length; i++)
            {
                float out_ = reach[i] * longer, length = out_ + into;
                Frame middle = at.Move(0f, -Step * (i + 0.5f) - 0.004f, (out_ - into) * 0.5f);
                Vector3 size = new Vector3(wide - i * 0.03f, Step + 0.01f, length), edge = new Vector3(0f, Step * -0.5f, length * 0.5f - off);
                Block(m, size, i > 0).Cut(edge, new Vector3(0f, -1f, 0.9f), m.Face).Lay(s, middle);
                s.Collider(middle, size);
            }
        }
    }
}
