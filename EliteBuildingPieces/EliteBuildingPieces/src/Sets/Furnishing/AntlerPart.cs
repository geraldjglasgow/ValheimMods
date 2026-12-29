using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>
    /// One antler of the game's deer trophy without the head: that mesh draws the antlers in a material of their own, and
    /// its right one lies on the +x side. Without the trophy the chandelier goes on without them.
    /// </summary>
    public static class AntlerPart
    {
        private const string Trophy = "TrophyDeer", Model = "attach/model", Material = "Antlers";
        private static readonly Vector3 root = new Vector3(0.6f, 3.6f, -0.3f);

        /// <summary>The right antler, its root at the frame's middle, rising along y and leaning toward x.</summary>
        public static void One(Shape s, Frame at, float scale)
        {
            foreach (GameMesh mesh in GameMeshes.Find(Trophy, Model))
            {
                if (mesh.Look.Material == Material)
                    Lay(s, mesh, at, scale);
            }
        }

        // The mesh holds the head's corners too: only those its triangles use are laid.
        private static void Lay(Shape s, GameMesh mesh, Frame at, float scale)
        {
            MeshPart part = s.Part(mesh.Look);
            Dictionary<int, int> laid = new Dictionary<int, int>();
            int Corner(int v)
            {
                if (!laid.TryGetValue(v, out int corner))
                    laid[v] = corner = part.Vertex(at.Point((mesh.Points[v] - root) * scale), at.Way(mesh.Normals[v]), mesh.Uvs[v]);
                return corner;
            }
            for (int i = 0; i + 2 < mesh.Triangles.Length; i += 3)
            {
                if (mesh.Points[mesh.Triangles[i]].x > 0f)
                    part.Triangle(Corner(mesh.Triangles[i]), Corner(mesh.Triangles[i + 1]), Corner(mesh.Triangles[i + 2]));
            }
        }
    }
}
