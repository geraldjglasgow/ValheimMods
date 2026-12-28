using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A sea chest part's faces gathered in kit axes and made one Unity mesh: as <see cref="MeshBuilder"/>, but each flat face
    /// drawn on its outward side only and with no point in its middle (two triangles a quad), so a chest costs a quarter of
    /// what the same solids would there. A face is convex, its corners anticlockwise seen from outside.
    /// </summary>
    public sealed class KwChestMesh
    {
        /// <summary>The points (Unity axes), their UVs and the triangles so far.</summary>
        public readonly List<Vector3> Points = new List<Vector3>();
        public readonly List<Vector2> Uvs = new List<Vector2>();
        public readonly List<int> Triangles = new List<int>();

        public void Face(List<Vector3> kit, List<Vector2> uv)
        {
            int start = Points.Count;
            for (int i = 0; i < kit.Count; i++)
            {
                Points.Add(KwMesh.ToUnity(kit[i]));
                Uvs.Add(uv[i]);
            }
            // kit axes to Unity's is a mirror, which with Unity's clockwise fronts turns the winding round
            for (int i = 1; i + 1 < kit.Count; i++)
                Triangles.AddRange(new[] { start, start + i + 1, start + i });
        }

        public Mesh ToMesh(string name)
        {
            Mesh mesh = new Mesh { name = name };
            mesh.SetVertices(Points);
            mesh.SetUVs(0, Uvs);
            mesh.SetColors(Points.ConvertAll(_ => Color.white));
            mesh.SetTriangles(Triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
