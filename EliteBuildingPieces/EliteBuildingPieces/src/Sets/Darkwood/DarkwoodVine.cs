using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Darkwood
{
    /// <summary>
    /// The carving that ties the set to the game's darkwood: the two twisted strands on its beams and poles, crossing at
    /// both ends and every metre or so between, so that they run on from piece to piece. Only on the gables' rafters and
    /// the door's posts; everything built by the hundred stays plain.
    /// </summary>
    public static class DarkwoodVine
    {
        private const float Wide = 0.075f, Proud = 0.034f, Sunk = 0.015f, Over = 0.007f;
        private const int Steps = 4;

        /// <summary>
        /// Both strands from a to b on a timber's side that faces this way, crossing at the ends and
        /// <paramref name="twists"/> - 1 times between, swinging this far off the line. Their ends are cut the way the
        /// timber's are (<paramref name="end"/>, a way in its side).
        /// </summary>
        public static void Carve(Shape s, Timber t, Vector3 a, Vector3 b, Vector3 face, Vector3 end, int twists, float swing)
        {
            Vector3 across = Vector3.Cross(face, (b - a).normalized), cut = end / Vector3.Dot(end, across);
            foreach (float way in new[] { 1f, -1f })
            {
                Vector3[] line = new Vector3[twists * Steps + 1], sides = new Vector3[line.Length];
                for (int i = 0; i < line.Length; i++)
                {
                    float turn = Mathf.PI * i / Steps;
                    // Whichever strand is on top changes at each crossing, or their faces would lie in one plane there.
                    line[i] = Vector3.Lerp(a, b, (float)i / (line.Length - 1)) + across * (Mathf.Sin(turn) * swing * way) + face * (Mathf.Cos(turn) * Over * way);
                }
                for (int i = 0; i < line.Length; i++)
                    sides[i] = i == 0 || i == line.Length - 1 ? cut : Vector3.Cross(face, (line[i + 1] - line[i - 1]).normalized);
                Strand(s, t, line, sides, face);
            }
        }

        private static void Strand(Shape s, Timber t, Vector3[] line, Vector3[] sides, Vector3 face)
        {
            Swatch swatch = t.Board;
            MeshPart part = s.Part(swatch.Look);
            int last = line.Length - 1, first = part.Points.Count;
            Vector2 size = new Vector2(Vector3.Distance(line[0], line[last]), Wide), place = swatch.Place(size.x, size.y, s.Random);
            for (int i = 0; i <= last; i++)
                Ring(part, line[i], sides[i], face, k => swatch.At(size.x * i / last, Wide * k / 3f, size, place));
            for (int i = 0; i < last; i++)
            {
                for (int k = first + i * 6; k < first + i * 6 + 6; k += 2)
                {
                    part.Triangle(k, k + 1, k + 7);
                    part.Triangle(k, k + 7, k + 6);
                }
            }
            Vector2[] map = { swatch.At(0f, 0f, size, place), swatch.At(0f, 0.02f, size, place), swatch.At(0f, 0.05f, size, place), swatch.At(0f, Wide, size, place) };
            Vector3 way = (line[last] - line[0]).normalized;
            part.Polygon(Section(line[0], sides[0], face), map, way * -1f);
            part.Polygon(Section(line[last], sides[last], face), map, way);
        }

        // The strand's three sides where it passes this point: a slope, the flat top, a slope.
        private static void Ring(MeshPart part, Vector3 at, Vector3 across, Vector3 face, System.Func<int, Vector2> map)
        {
            Vector3[] edge = Section(at, across, face), normals = { face - across, face, face + across };
            for (int side = 0; side < 3; side++)
            {
                part.Vertex(edge[side], normals[side], map(side));
                part.Vertex(edge[side + 1], normals[side], map(side + 1));
            }
        }

        private static Vector3[] Section(Vector3 at, Vector3 across, Vector3 face) => new[]
        {
            at - across * (Wide * 0.5f) - face * Sunk,
            at - across * (Wide * 0.28f) + face * Proud,
            at + across * (Wide * 0.28f) + face * Proud,
            at + across * (Wide * 0.5f) - face * Sunk,
        };
    }
}
