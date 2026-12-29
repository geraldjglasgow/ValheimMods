using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// A number for how a piece looks, from its corners, their place in the textures and its materials: the kept icon of a
    /// piece whose shape an update changed is drawn again, all others are not.
    /// </summary>
    public static class PieceStamp
    {
        /// <summary>Raise it when the icons' light or view changes.</summary>
        private const int Look = 1;

        public static string Of(Shape shape, bool behind)
        {
            ulong hash = 14695981039346656037UL;
            Add(ref hash, Look * 2 + (behind ? 1 : 0));
            Add(ref hash, shape);
            return hash.ToString("x16");
        }

        private static void Add(ref ulong hash, Shape shape)
        {
            Add(ref hash, shape.Pivot.Origin);
            Add(ref hash, shape.Pivot.X);
            foreach (MeshPart part in shape.Parts)
            {
                foreach (char c in part.Look.Material)
                    Add(ref hash, c);
                foreach (Vector3 point in part.Points)
                    Add(ref hash, point);
                foreach (Vector2 uv in part.Uvs)
                    Add(ref hash, uv);
            }
            foreach (Shape node in shape.Nodes)
                Add(ref hash, node);
        }

        // To the millimetre: the last digits of the same sum differ from one machine to another.
        private static void Add(ref ulong hash, Vector3 v)
        {
            Add(ref hash, Mathf.RoundToInt(v.x * 1000f));
            Add(ref hash, Mathf.RoundToInt(v.y * 1000f));
            Add(ref hash, Mathf.RoundToInt(v.z * 1000f));
        }

        private static void Add(ref ulong hash, int value) => hash = unchecked((hash ^ (uint)value) * 1099511628211UL);
    }
}