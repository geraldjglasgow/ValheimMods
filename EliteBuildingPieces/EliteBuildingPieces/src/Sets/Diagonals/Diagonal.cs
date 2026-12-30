using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Diagonals
{
    /// <summary>
    /// The line from corner to corner of a 2 m tile, which every piece of this set runs along: its length, the snap points at
    /// its ends, the eight sided corner post, and timbers sawn on any plane.
    /// </summary>
    public static class Diagonal
    {
        /// <summary>Half the diagonal of a 2 m tile.</summary>
        public const float Half = 1.4142136f;

        // Two pieces in line, or round a corner, both have a post on the line between them. No two faces of theirs may lie in one
        // plane, or they flicker, also when one piece is turned round: the right post stands further out than the left one,
        // both a hair beside the line, and their heads fall outward, each its own way, which sheds the rain too.
        private const float Uneven = 0.008f, Fall = 0.012f;
        private static readonly Vector3 beside = new Vector3(0.001f, 0f, 0.0025f);

        /// <summary>
        /// A post of this apothem at either end of the piece. A wall that ends square leaves a wedge open on the outside of a
        /// 135 degree corner; the sides of an eight sided post as thick as the walls lie in the faces of both, so it fills
        /// the wedge and shows as the corner's post, inside and out.
        /// </summary>
        public static void Posts(Shape s, float bottom, float top, float apothem, Swatch swatch, float edge = 0.014f) =>
            Ends(bottom, top, (at, way, high) => s.Add(Post(apothem + (way > 0f ? Uneven : 0f), high, edge, way * Fall), at, swatch));

        /// <summary>The same as a collar on the front only, where battens and rails of two walls meet round the post.</summary>
        public static void Collars(Shape s, float bottom, float top, float apothem, Swatch swatch, float edge = 0.014f) =>
            Ends(bottom, top, (at, way, high) =>
                s.Add(Post(apothem + (way > 0f ? Uneven : 0f), high, edge, way * Fall).Cut(new Vector3(0f, 0f, -0.09f), new Vector3(0f, 0f, 1f)), at, swatch));

        /// <summary>
        /// The same as whole upright logs, for walls and beams of logs: thick enough to take in the ends of the lying ones, a
        /// beam's thicker still than those of the walls under and over it.
        /// </summary>
        public static void Logs(Shape s, Timber t, float bottom, float top, float more = 0f) =>
            Ends(bottom, top, (at, way, high) =>
            {
                float radius = (way < 0f ? 0.305f : 0.313f) + more, heart = way < 0f ? 0.016f : 0.028f;
                Vector3 foot = at.Move(0f, high * -0.5f, 0f).Origin, head = at.Move(0f, high * 0.5f, 0f).Origin;
                s.Sweep(new[] { foot, head }, _ => radius, t.Frame, LogSides);
                Sawn(s, at.Move(0f, high * 0.5f, 0f), radius, heart, t.Frame.End);
                Sawn(s, at.Move(0f, high * -0.5f, 0f).TurnX(180f), radius, heart, t.Frame.End);
            });

        private const int LogSides = 9;

        // The sawn end of an upright log that faces up the frame's y: its heart stands out a little.
        private static void Sawn(Shape s, Frame at, float radius, float heart, Swatch rings)
        {
            Vector3 Rim(int i) => Turned(i * 360f / LogSides) * radius;
            Vector2 Ring(Vector3 p) => rings.At(p.x / radius * 0.5f + 0.5f, p.z / radius * 0.5f + 0.5f, Vector2.one, Vector2.zero);
            Vector3 middle = new Vector3(0f, heart, 0f);
            for (int i = 0; i < LogSides; i++)
            {
                Vector3[] face = { Rim(i), Rim(i + 1), middle };
                Vector3 normal = Vector3.Cross(face[1] - face[0], middle - face[0]);
                s.Part(rings.Look).Polygon(Array.ConvertAll(face, at.Point), Array.ConvertAll(face, Ring), at.Way(normal.y < 0f ? normal * -1f : normal).normalized);
            }
        }

        // The middle of the post at the left end (-1) and at the right one, and its height.
        private static void Ends(float bottom, float top, Action<Frame, float, float> lay)
        {
            foreach (float way in new[] { -1f, 1f })
                lay(Frame.At(new Vector3(way * Half, (bottom + top) * 0.5f, 0f) + beside), way, top - bottom);
        }

        // An upright eight sided block round the origin, its sides square to the piece and at 45 degrees to it, the edges of its
        // head and foot taken off. Both fall this much a metre along x, side by side, so posts stand on each other.
        private static Solid Post(float apothem, float high, float edge, float fall)
        {
            Solid post = Solid.Box(new Vector3(apothem * 2f, high + 0.04f, apothem * 2f));
            for (int i = 0; i < 4; i++)
                post.Cut(Turned(i * 90f + 45f) * apothem, Turned(i * 90f + 45f));
            foreach (float way in new[] { -1f, 1f })
            {
                Vector3 up = new Vector3(fall, 1f, 0f) * way, end = new Vector3(0f, way * high * 0.5f, 0f);
                post.Cut(end, up);
                for (int i = 0; i < 8 && edge > 0f; i++)
                {
                    Vector3 side = Turned(i * 45f), at = side * (apothem - edge);
                    post.Cut(at + end + new Vector3(0f, -fall * at.x, 0f), side + up);
                }
            }
            return post;
        }

        private static Vector3 Turned(float degrees)
        {
            float a = degrees * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
        }

        /// <summary>A timber with its edges taken off, sawn on planes given in the piece; what goes lies the way each points to.</summary>
        public static Solid Sawn(Frame at, Vector3 size, float bevel, params (Vector3 At, Vector3 Off)[] cuts)
        {
            Solid timber = Solid.Box(size);
            if (bevel > 0f)
                timber.Bevel(size, bevel);
            foreach ((Vector3 plane, Vector3 off) in cuts)
                timber.Cut(Joinery.Into(at, plane - at.Origin), Joinery.Into(at, off));
            return timber;
        }

        /// <summary>A wall's snap points: at its ends, below and above.</summary>
        public static void Corners(Shape s, float bottom, float top)
        {
            foreach (float x in new[] { Half, -Half })
            {
                s.Snap("top", x, top, 0f);
                s.Snap("bottom", x, bottom, 0f);
            }
        }

        /// <summary>Weighs a piece from this far across and through it instead of from its pivot, at the height the kit chose.</summary>
        public static Action<GameObject> Weigh(float x, float z) => piece =>
        {
            WearNTear wear = piece.GetComponent<WearNTear>();
            wear.m_comOffset = new Vector3(x, wear.m_comOffset.y, z);
        };
    }
}
