using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Runes
{
    /// <summary>One side of a hole: from a point to a point, and the way into the hole.</summary>
    public readonly struct Rim
    {
        public Rim(Vector2 a, Vector2 b, Vector2 into)
        {
            (A, B, Into) = (a, b, into);
        }

        public Vector2 A { get; }
        public Vector2 B { get; }
        public Vector2 Into { get; }
    }

    /// <summary>
    /// Strokes cut out of a flat rectangle: what is left of it as convex faces, and the sides of the holes. With a wall under
    /// every side it is a board with the strokes cut right through.
    /// </summary>
    public sealed class Stencil
    {
        private Stencil(IReadOnlyList<Vector2[]> faces, IReadOnlyList<Rim> rims)
        {
            (Faces, Rims) = (faces, rims);
        }

        /// <summary>Convex, their corners in order round them; together the rectangle without the strokes.</summary>
        public IReadOnlyList<Vector2[]> Faces { get; }

        /// <summary>The outline of the holes, no part of it inside another stroke or outside the rectangle.</summary>
        public IReadOnlyList<Rim> Rims { get; }

        /// <summary>Cuts strokes of this width, their ends square, out of the rectangle between two corners.</summary>
        public static Stencil Cut(Vector2 min, Vector2 max, IReadOnlyList<Stroke> strokes, float wide)
        {
            Vector2[] whole = { min, new Vector2(max.x, min.y), max, new Vector2(min.x, max.y) };
            return new Stencil(new[] { whole }, new Rim[0]);
        }
    }
}