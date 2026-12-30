using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>A flat face that closes a cut: the top of a column, the end of a course.</summary>
    public static class Flat
    {
        /// <summary>A cut in one plane with other stones lies this far behind them, so that nothing flickers.</summary>
        public const float Behind = 0.004f;

        /// <summary>Over an outline that can be seen whole from its middle, facing so, and so far inside it.</summary>
        public static void Lay(Shape s, Mason m, IEnumerable<Vector3> outline, Vector3 facing, float in_ = 0f)
        {
            Vector3 n = facing.normalized, u = Vector3.Cross(Mathf.Abs(n.y) < 0.9f ? new Vector3(0f, 1f, 0f) : new Vector3(0f, 0f, 1f), n).normalized, v = Vector3.Cross(n, u);
            List<Vector3> rim = outline.Select(p => p - n * in_).ToList();
            Vector3 middle = Vector3.zero;
            foreach (Vector3 p in rim)
                middle += p / rim.Count;
            List<Vector3> corners = rim.Prepend(middle).Append(rim[0]).ToList();
            Vector2 low = new Vector2(corners.Min(p => Vector3.Dot(p, u)), corners.Min(p => Vector3.Dot(p, v)));
            s.Part(m.Face.Look).Polygon(corners, corners.ConvertAll(p => m.Face.At(Vector3.Dot(p, v) - low.y, Vector3.Dot(p, u) - low.x, Vector2.one, Vector2.zero)), n);
        }
    }
}