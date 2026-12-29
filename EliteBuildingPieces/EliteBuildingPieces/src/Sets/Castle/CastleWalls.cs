using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Castle
{
    /// <summary>
    /// The straight wall tops and the arrow slit, 1 m thick on the stone walls' snap points. A battlement is a breast wall
    /// 1 m high with one merlon in its middle and half a gap at each end, so any number side by side keep one rhythm of a
    /// metre of stone, a metre of air; the corner carries the same half gaps round the turn.
    /// </summary>
    public static class CastleWalls
    {
        /// <summary>A merlon's height under its coping, the coping's height and how far it stands out.</summary>
        public const float Merlon = 0.72f, CapHigh = 0.32f, CapOver = 0.14f;

        /// <summary>2 m wide, 2 m high, its middle at the origin.</summary>
        public static void Battlement(Shape s, Mason m)
        {
            m.Long().Lay(s, Frame.At(0f, -0.5f, 0f));
            CastleStone.Course(m.Block(), 0.97f, Merlon + 0.06f, 0.95f).Lay(s, Frame.At(0f, Merlon * 0.5f, 0f));
            CastleStone.Coping(m, 1f + CapOver, 1f + CapOver, CapHigh).Lay(s, Frame.At(0f, Merlon, 0f));
            s.Collider(Frame.At(0f, -0.5f, 0f), new Vector3(2f, 1f, 1f));
            s.Collider(Frame.At(0f, 0.48f, 0f), new Vector3(1f, 0.96f, 1f));
            foreach (float x in new[] { 1f, -1f })
            {
                CastleStone.Snaps(s, "bottom", x, -1f);
                CastleStone.Snaps(s, "mid", x, 0f);
            }
        }

        /// <summary>
        /// The corner: 2 m by 2 m round its middle, the wall along its +z and +x sides, the turn at +x +z. Its merlon wraps
        /// the turn, 1.5 m a side outside.
        /// </summary>
        public static void Corner(Shape s, Mason m)
        {
            m.Long().Lay(s, Frame.At(0f, -0.5f, 0.5f));
            m.Block().Lay(s, Frame.At(0.5f, -0.5f, -0.5f).TurnY(90f));
            CastleStone.Course(m.Long(), 0.735f, Merlon + 0.06f, 0.95f).Lay(s, Frame.At(0.25f, Merlon * 0.5f, 0.5f));
            CastleStone.Course(m.Block(), 0.7f, Merlon + 0.06f, 0.95f).Lay(s, Frame.At(0.5f, Merlon * 0.5f, -0.14f).TurnY(90f));
            CornerCap(s, m, Frame.At(0.25f, Merlon, 0.5f), new Vector3(-0.25f, 0f, -0.5f), new Vector3(1f, 0f, -1f));
            CornerCap(s, m, Frame.At(0.5f, Merlon, 0.25f).TurnY(-90f), new Vector3(-0.25f, 0f, 0.5f), new Vector3(1f, 0f, 1f));
            s.Collider(Frame.At(0f, -0.5f, 0.5f), new Vector3(2f, 1f, 1f));
            s.Collider(Frame.At(0.5f, -0.5f, -0.5f), new Vector3(1f, 1f, 1f));
            s.Collider(Frame.At(0.25f, 0.48f, 0.5f), new Vector3(1.5f, 0.96f, 1f));
            s.Collider(Frame.At(0.5f, 0.48f, -0.25f), new Vector3(1f, 0.96f, 0.5f));
            foreach ((float x, float z) in new[] { (-1f, 1f), (-1f, 0f), (0f, -1f), (1f, -1f), (1f, 1f) })
            {
                s.Snap("bottom", x, -1f, z);
                s.Snap("mid", x, 0f, z);
            }
        }

        // One leg's coping, mitred on the line from the inner corner to the outer one.
        private static void CornerCap(Shape s, Mason m, Frame at, Vector3 innerCorner, Vector3 away) =>
            CastleStone.Coping(m, 1.5f + CapOver, 1f + CapOver, CapHigh, 0.25f).Cut(innerCorner, away, m.Face).Lay(s, at);

        private const float SlitLow = -0.5f, SlitHigh = 0.72f, SlitOut = 0.12f, SlitIn = 0.46f;

        /// <summary>
        /// The arrow slit, 2 m by 2 m, its middle at the origin: a hand wide outside (+z) and splayed to 0.9 m inside, so an
        /// archer can stand close and swing the aim.
        /// </summary>
        public static void ArrowSlit(Shape s, Mason m)
        {
            m.Long().Between(1, 0f, 2f, m.Face).Lay(s, Frame.At(0f, SlitLow - 0.5f, 0f));
            m.Long().Between(1, SlitHigh - 0.5f, 2f, m.Face).Lay(s, Frame.At(0f, 0.5f, 0f));
            s.Collider(Frame.At(0f, (SlitLow - 1f) * 0.5f, 0f), new Vector3(2f, 1f + SlitLow, 1f));
            s.Collider(Frame.At(0f, (SlitHigh + 1f) * 0.5f, 0f), new Vector3(2f, 1f - SlitHigh, 1f));
            Jamb(s, m, 1f);
            Jamb(s, m, -1f);
            foreach (float x in new[] { 1f, -1f })
            {
                CastleStone.Snaps(s, "top", x, 1f);
                CastleStone.Snaps(s, "bottom", x, -1f);
            }
        }

        // One side of the slit: a block whose inner end is sheared to the splay.
        private static void Jamb(Shape s, Mason m, float side)
        {
            const float middle = (SlitLow + SlitHigh) * 0.5f, high = SlitHigh - SlitLow;
            CastleStone.Course(m.Block(), 1f, high + 0.06f, 1f)
                .Map(p => new Vector3(side * Mathf.LerpUnclamped(1f, Mathf.Lerp(SlitIn, SlitOut, p.z + 0.5f), 0.5f - p.x), p.y, p.z))
                .Lay(s, Frame.At(0f, middle, 0f));
            s.Collider(Frame.At(side * (1f + SlitIn) * 0.5f, middle, 0f), new Vector3(1f - SlitIn, high, 1f));
            float turn = Mathf.Atan2(SlitIn - SlitOut, 1f) * Mathf.Rad2Deg;
            Frame splay = Frame.At(side * (SlitIn + SlitOut) * 0.5f, middle, 0f).TurnY(-side * turn).Move(side * 0.15f, 0f, 0f);
            s.Collider(splay, new Vector3(0.3f, high, 1f));
        }
    }
}