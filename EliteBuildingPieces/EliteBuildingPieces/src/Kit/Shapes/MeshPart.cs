using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// Everything of one look in a shape, gathered into one mesh, so a piece draws once for each of its materials:
    /// corners, normals, texture coordinates and triangles (Unity's winding: clockwise seen from outside).
    /// </summary>
    public sealed class MeshPart
    {
        private readonly List<Vector3> points = new List<Vector3>();
        private readonly List<Vector3> normals = new List<Vector3>();
        private readonly List<Vector2> uvs = new List<Vector2>();
        private readonly List<int> triangles = new List<int>();

        public MeshPart(Look look)
        {
            Look = look;
        }

        public Look Look { get; }
        public IReadOnlyList<Vector3> Points => points;
        public IReadOnlyList<Vector3> Normals => normals;
        public IReadOnlyList<Vector2> Uvs => uvs;
        public IReadOnlyList<int> Triangles => triangles;

        /// <summary>Adds a corner; its number, for <see cref="Triangle"/>.</summary>
        public int Vertex(Vector3 point, Vector3 normal, Vector2 uv)
        {
            points.Add(point);
            normals.Add(normal.normalized);
            uvs.Add(uv);
            return points.Count - 1;
        }

        /// <summary>A triangle of three corners, turned to face the way their normals point.</summary>
        public void Triangle(int a, int b, int c)
        {
            Vector3 face = Vector3.Cross(points[b] - points[a], points[c] - points[a]);
            if (face.sqrMagnitude < 1e-14f)
                return;
            bool turned = Vector3.Dot(face, normals[a] + normals[b] + normals[c]) < 0f;
            triangles.Add(a);
            triangles.Add(turned ? c : b);
            triangles.Add(turned ? b : c);
        }

        /// <summary>
        /// A triangle of a game mesh, its winding kept (turned round when the mesh is laid mirrored): where the game's soft
        /// normals lean away from a face, <see cref="Triangle"/> would turn it and leave a hole.
        /// </summary>
        public void Kept(int a, int b, int c, bool mirrored)
        {
            triangles.Add(a);
            triangles.Add(mirrored ? c : b);
            triangles.Add(mirrored ? b : c);
        }

        /// <summary>A flat face with its corners in order round it (either way), its normal and each corner's texture place.</summary>
        public void Polygon(IReadOnlyList<Vector3> corners, IReadOnlyList<Vector2> map, Vector3 normal)
        {
            int first = points.Count;
            for (int i = 0; i < corners.Count; i++)
                Vertex(corners[i], normal, map[i]);
            for (int i = 1; i + 1 < corners.Count; i++)
                Triangle(first, first + i, first + i + 1);
        }

        /// <summary>The gathered mesh, every corner white (the game's piece shader reads the colour), with tangents for its normal maps.</summary>
        public Mesh ToMesh(string name)
        {
            Mesh mesh = new Mesh { name = name };
            if (points.Count > 65000)
                mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            Color[] white = new Color[points.Count];
            for (int i = 0; i < white.Length; i++)
                white[i] = Color.white;
            mesh.SetColors(white);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
