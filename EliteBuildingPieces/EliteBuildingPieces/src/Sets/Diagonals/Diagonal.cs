using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Diagonals
{
    /// <summary>
    /// The line from corner to corner of a 2 m tile, which every piece of this set runs along: its length, the snap points at
    /// its ends, and the eight sided corner post.
    /// </summary>
    public static class Diagonal
    {
        /// <summary>Half the diagonal of a 2 m tile.</summary>
        public const float Half = 1.4142136f;

        /// <summary>
        /// An upright eight sided post of this apothem round a place, its sides square to the wall it stands in and at 45
        /// degrees to it. A wall that ends square leaves a wedge open on the outside of a 135 degree corner; the sides of
        /// a post as thick as the walls lie in the faces of both, so it fills the wedge and shows as the corner's post.
        /// </summary>
        public static void Post(Shape s, Frame at, float apothem, float high, Swatch swatch, float chamfer = 0.012f)
        {
            Solid post = Solid.Box(new Vector3(apothem * 2f, high, apothem * 2f));
            for (int i = 0; i < 4; i++)
                post.Cut(Turned(i * 90f + 45f, apothem), Turned(i * 90f + 45f, 1f));
            // The head's and the foot's edges are taken off, a little, all round.
            foreach (float way in chamfer > 0f ? new[] { -1f, 1f } : new float[0])
            {
                for (int i = 0; i < 8; i++)
                {
                    Vector3 side = Turned(i * 45f, 1f);
                    post.Cut(side * (apothem - chamfer) + new Vector3(0f, way * high * 0.5f, 0f), side + new Vector3(0f, way, 0f));
                }
            }
            s.Add(post, at, swatch);
        }

        private static Vector3 Turned(float degrees, float length)
        {
            float a = degrees * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(a) * length, 0f, Mathf.Sin(a) * length);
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
    }
}
