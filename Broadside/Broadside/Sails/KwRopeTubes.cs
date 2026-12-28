using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Ropes as thin tubes in one mesh (<see cref="KwRopeMesh"/>): <see cref="Sides"/> sides round each rope's run (the
    /// ratlines, many short thin turns, <see cref="Few"/>), the
    /// rope's texture once a metre along it as the game's own line ropes tile theirs and once round it, normals out from
    /// its middle and white vertex colours as the cloth's and the pieces' shaders read them. Plain lists. Pure.
    /// </summary>
    public static class KwRopeTubes
    {
        public const int Sides = 5, Few = 3;

        /// <summary>A rope through its points, that thick across, added to a mesh's first submesh.</summary>
        public static void Add(KwHoleMesh mesh, IReadOnlyList<Vector3> points, float width, int sides = Sides)
        {
            if (mesh.Subs.Count == 0)
                mesh.Subs.Add(new List<int>());
            int first = mesh.Count, rings = 0;
            float run = 0f;
            Vector3 across = Vector3.zero, last = Vector3.zero;
            for (int i = 0; i < points.Count; i++)
            {
                if (rings > 0 && (points[i] - last).sqrMagnitude < 1e-8f)
                    continue;
                Vector3 way = Way(points, i);
                run += rings > 0 ? (points[i] - last).magnitude : 0f;
                (across, last) = (Square(across, way), points[i]);
                Ring(mesh, points[i], way, across, width / 2f, run, sides);
                rings++;
            }
            for (int r = 0; r + 1 < rings; r++)
                Wall(mesh.Subs[0], first + r * (sides + 1), sides);
        }

        // The rope's way at a point: halfway between the runs either side of it.
        private static Vector3 Way(IReadOnlyList<Vector3> points, int i)
        {
            Vector3 to = (points[Mathf.Min(i + 1, points.Count - 1)] - points[i]).normalized, from = (points[i] - points[Mathf.Max(i - 1, 0)]).normalized;
            Vector3 way = to + from;
            return way.sqrMagnitude > 1e-6f ? way.normalized : to.sqrMagnitude > 0f ? to : Vector3.up;
        }

        // The way across kept from ring to ring, so the tube does not twist, made square to the rope's way there.
        private static Vector3 Square(Vector3 across, Vector3 way)
        {
            across -= way * Vector3.Dot(across, way);
            if (across.sqrMagnitude < 1e-6f)
                across = Vector3.Cross(way, Mathf.Abs(way.y) < 0.9f ? Vector3.up : Vector3.right);
            return across.normalized;
        }

        // One ring of points round the rope, the first again at the end for the texture's seam.
        private static void Ring(KwHoleMesh mesh, Vector3 at, Vector3 way, Vector3 across, float radius, float run, int sides)
        {
            Vector3 up = Vector3.Cross(way, across);
            for (int s = 0; s <= sides; s++)
            {
                float turn = 2f * Mathf.PI * s / sides;
                Vector3 n = across * Mathf.Cos(turn) + up * Mathf.Sin(turn);
                mesh.Points.Add(at + n * radius);
                mesh.Normals.Add(n);
                mesh.Tangents.Add(new Vector4(way.x, way.y, way.z, 1f));
                mesh.Uvs.Add(new Vector2(run, (float)s / sides));
                mesh.Colours.Add(Color.white);
            }
        }

        // The faces between a ring and the next, seen from outside.
        private static void Wall(List<int> triangles, int ring, int sides)
        {
            for (int s = 0; s < sides; s++)
            {
                int a = ring + s, b = a + 1, c = a + sides + 1, d = c + 1;
                triangles.Add(a);
                triangles.Add(b);
                triangles.Add(c);
                triangles.Add(b);
                triangles.Add(d);
                triangles.Add(c);
            }
        }
    }
}
