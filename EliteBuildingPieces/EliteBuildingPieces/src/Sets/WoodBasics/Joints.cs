using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// The joiner's timbers: finewood's square ended beam, whose edges are taken off between the ends only, and the bent
    /// brace of an arch, mitred from short lengths.
    /// </summary>
    public static class Joints
    {
        private const float Block = 0.24f, Deep = 0.075f;

        /// <summary>
        /// A beam from a to b whose ends stay square blocks, the edges between them broadly chamfered. Where the ends are sawn
        /// (<paramref name="saws"/>, planes of the piece) it runs past a and b by <paramref name="past"/> for the saw to cut.
        /// </summary>
        public static void Stopped(Shape s, Timber t, Vector3 a, Vector3 b, float wide, float deep, float past, params Saw[] saws)
        {
            Frame at = Frame.Between(a, b, new Vector3(0f, 0f, 1f));
            // A slanting saw takes as much from one side of the block as it leaves past the other.
            float length = Vector3.Distance(a, b), inner = Block + past, block = inner + past;
            foreach (float way in new[] { 1f, -1f })
            {
                Frame end = at.Move(0f, way * (length * 0.5f + past - block * 0.5f), 0f);
                Joinery.Squared(s, Frame.Identity, end, new Vector3(wide, block, deep), t.Frame, 1, 0.02f, saws);
            }
            const float hair = 0.012f;
            Vector3 size = new Vector3(wide - hair, length - inner * 2f + 0.02f, deep - hair);
            s.Add(Edged(size, Deep), at, t.Frame);
        }

        /// <summary>A timber along y with its four long edges taken off.</summary>
        public static Solid Edged(Vector3 size, float chamfer)
        {
            Solid timber = Solid.Box(size);
            foreach (float x in new[] { 1f, -1f })
            {
                foreach (float z in new[] { 1f, -1f })
                    timber.Cut(new Vector3(x * (size.x * 0.5f - chamfer), 0f, z * size.z * 0.5f), new Vector3(x, 0f, z));
            }
            return timber;
        }

        /// <summary>A brace along a line of points, its lengths cut to each other's angle.</summary>
        public static void Bent(Shape s, Vector3[] line, float wide, float deep, Swatch swatch, float chamfer)
        {
            for (int i = 0; i + 1 < line.Length; i++)
            {
                Vector3 a = line[i], b = line[i + 1], way = (b - a).normalized;
                Frame at = Frame.Between(a, b, new Vector3(0f, 0f, 1f));
                Solid length = Edged(new Vector3(wide, Vector3.Distance(a, b) + wide, deep), chamfer);
                Vector3 low = i == 0 ? way : (b - line[i - 1]).normalized, high = i + 2 == line.Length ? way : (line[i + 2] - a).normalized;
                length.Cut(Joinery.Into(at, a - at.Origin), Joinery.Into(at, low * -1f));
                length.Cut(Joinery.Into(at, b - at.Origin), Joinery.Into(at, high));
                s.Add(length, at, swatch);
            }
        }

        /// <summary>Points on a quarter of a circle that rises from its left to its top.</summary>
        public static Vector3[] Quarter(float middleX, float middleY, float radius, int parts)
        {
            Vector3[] line = new Vector3[parts + 1];
            for (int i = 0; i <= parts; i++)
            {
                float a = Mathf.PI * 0.5f * i / parts;
                line[i] = new Vector3(middleX - Mathf.Cos(a) * radius, middleY + Mathf.Sin(a) * radius, 0f);
            }
            return line;
        }
    }
}
