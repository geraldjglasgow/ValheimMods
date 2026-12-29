using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hearthside
{
    /// <summary>
    /// Lays a game mesh corner by corner, each moved as asked (a stone block narrowed into a hood), keeping the game's own
    /// facing; a move that mirrors the mesh has to say so.
    /// </summary>
    public static class RockMesh
    {
        /// <summary>Where each corner goes, and which way its normal points there.</summary>
        public static void Lay(Shape s, string prefab, string child, Func<Vector3, Vector3> place, Func<Vector3, Vector3, Vector3> turn, bool mirrored = false)
        {
            foreach (GameMesh mesh in GameMeshes.Find(prefab, child))
            {
                MeshPart part = s.Part(mesh.Look);
                int first = part.Points.Count;
                for (int i = 0; i < mesh.Points.Length; i++)
                    part.Vertex(place(mesh.Points[i]), turn(mesh.Points[i], mesh.Normals[i]), mesh.Uvs[i]);
                for (int i = 0; i + 2 < mesh.Triangles.Length; i += 3)
                    part.Kept(first + mesh.Triangles[i], first + mesh.Triangles[i + 1], first + mesh.Triangles[i + 2], mirrored);
            }
        }
    }
}
