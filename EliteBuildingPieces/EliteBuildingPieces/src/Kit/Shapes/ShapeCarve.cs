using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// A shape's carved work: a game mesh cut in another material (<see cref="Carve"/>), as a trophy's head in stone.
    /// </summary>
    public sealed partial class Shape
    {
        /// <summary>
        /// The game's own mesh as <see cref="Borrow"/> lays it, but in the swatch: its own texture coordinates belong to its
        /// own picture, so each triangle takes the swatch from the side it faces most (left, up or front), in metres as
        /// laid. For heads, antlers and anything else that should look cut from the swatch's stuff.
        /// </summary>
        public bool Carve(string prefab, string child, Frame at, Vector3 scale, Swatch swatch)
        {
            IReadOnlyList<GameMesh> meshes = GameMeshes.Find(prefab, child);
            foreach (GameMesh mesh in meshes)
                CarveOne(mesh, at, scale, swatch);
            return meshes.Count > 0;
        }

        private void CarveOne(GameMesh mesh, Frame at, Vector3 scale, Swatch swatch)
        {
            Vector3[] points = System.Array.ConvertAll(mesh.Points, p => Vector3.Scale(p, scale));
            Vector3[] normals = System.Array.ConvertAll(mesh.Normals, n => Unscale(n, scale).normalized);
            Vector3 min = points.Length > 0 ? points[0] : Vector3.zero, max = min;
            foreach (Vector3 p in points)
                (min, max) = (Vector3.Min(min, p), Vector3.Max(max, p));
            MeshPart part = Part(swatch.Look);
            Dictionary<int, int> laid = new Dictionary<int, int>();
            int[] corner = new int[3];
            for (int i = 0; i + 2 < mesh.Triangles.Length; i += 3)
            {
                int axis = Facing(normals[mesh.Triangles[i]] + normals[mesh.Triangles[i + 1]] + normals[mesh.Triangles[i + 2]]);
                for (int k = 0; k < 3; k++)
                {
                    int v = mesh.Triangles[i + k];
                    if (!laid.TryGetValue(v * 3 + axis, out corner[k]))
                        laid[v * 3 + axis] = corner[k] = part.Vertex(at.Point(points[v]), at.Way(normals[v]), CarveUv(points[v] - min, max - min, axis, swatch));
                }
                part.Kept(corner[0], corner[1], corner[2], Mirrors(scale));
            }
        }

        private static int Facing(Vector3 normal)
        {
            Vector3 a = new Vector3(Mathf.Abs(normal.x), Mathf.Abs(normal.y), Mathf.Abs(normal.z));
            return a.x >= a.y && a.x >= a.z ? 0 : a.y >= a.z ? 1 : 2;
        }

        private static Vector2 CarveUv(Vector3 p, Vector3 size, int axis, Swatch swatch)
        {
            int along = axis == 1 ? 2 : 1, across = 3 - axis - along;
            return swatch.At(p[along], p[across], new Vector2(size[along], size[across]), Vector2.zero);
        }
    }
}
