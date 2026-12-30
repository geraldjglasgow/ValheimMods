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

        /// <summary>
        /// How much further out the right end's post stands than the left one's: of two pieces in line the one's right post
        /// stands in the same place as the other's left one, and no two of their faces may lie in one plane.
        /// </summary>
        private const float Uneven = 0.005f;

        /// <summary>
        /// A post of this apothem at either end of the piece. A wall that ends square leaves a wedge open on the outside of a
        /// 135 degree corner; the sides of an eight sided post as thick as the walls lie in the faces of both, so it fills
        /// the wedge and shows as the corner's post, inside and out.
        /// </summary>
        public static void Posts(Shape s, float bottom, float top, float apothem, Swatch swatch, float edge = 0.014f)
        {
            foreach (float way in new[] { -1f, 1f })
                Post(s, Frame.At(way * Half, (bottom + top) * 0.5f, 0f), apothem + (way > 0f ? Uneven : 0f), top - bottom, swatch, edge);
        }

        /// <summary>The same as a collar on the front only, where battens and rails of two walls meet round the post.</summary>
        public static void Collars(Shape s, float bottom, float top, float apothem, Swatch swatch, float edge = 0.014f)
        {
            foreach (float way in new[] { -1f, 1f })
                Post(s, Frame.At(way * Half, (bottom + top) * 0.5f, 0f), apothem + (way > 0f ? Uneven : 0f), top - bottom, swatch, edge, (new Vector3(0f, 0f, -0.09f), new Vector3(0f, 0f, 1f)));
        }

        /// <summary>
        /// An upright eight sided block of this apothem, its middle at the frame, its sides square to the piece and at 45 degrees
        /// to it, the edges of its head and foot taken off.
        /// </summary>
        public static void Post(Shape s, Frame at, float apothem, float high, Swatch swatch, float edge, params (Vector3 At, Vector3 Off)[] cuts)
        {
            Solid post = Solid.Box(new Vector3(apothem * 2f, high, apothem * 2f));
            for (int i = 0; i < 8; i++)
            {
                Vector3 side = Turned(i * 45f);
                post.Cut(side * apothem, side);
                foreach (float way in new[] { -1f, 1f })
                    post.Cut(side * (apothem - edge) + new Vector3(0f, way * high * 0.5f, 0f), side + new Vector3(0f, way, 0f));
            }
            foreach ((Vector3 plane, Vector3 off) in cuts)
                post.Cut(plane, off);
            s.Add(post, at, swatch);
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
