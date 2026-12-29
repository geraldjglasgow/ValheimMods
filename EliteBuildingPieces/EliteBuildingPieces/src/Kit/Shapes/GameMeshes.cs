using System;
using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>One material's share of a game mesh, copied out: its corners and the look it wears in the game.</summary>
    public sealed class GameMesh
    {
        public GameMesh(Look look, Vector3[] points, Vector3[] normals, Vector2[] uvs, int[] triangles)
        {
            (Look, Points, Normals, Uvs, Triangles) = (look, points, normals, uvs, triangles);
        }

        public Look Look { get; }
        public Vector3[] Points { get; }
        public Vector3[] Normals { get; }
        public Vector2[] Uvs { get; }
        public int[] Triangles { get; }
    }

    /// <summary>
    /// The game's own meshes for <see cref="Shape.Borrow"/>, read once each from the loaded prefabs while the pieces are
    /// made. The offline preview puts its own reader in <see cref="Read"/>. A mesh that is missing or not readable gives
    /// none, logged once.
    /// </summary>
    public static class GameMeshes
    {
        private static readonly Dictionary<string, IReadOnlyList<GameMesh>> read = new Dictionary<string, IReadOnlyList<GameMesh>>();

        /// <summary>Reads a prefab's child's mesh, one for each of its materials.</summary>
        public static Func<string, string, IReadOnlyList<GameMesh>> Read { get; set; } = (_, _) => Array.Empty<GameMesh>();

        public static IReadOnlyList<GameMesh> Find(string prefab, string child)
        {
            string key = prefab + "/" + child;
            if (!read.TryGetValue(key, out IReadOnlyList<GameMesh> meshes))
                read[key] = meshes = Read(prefab, child) ?? Array.Empty<GameMesh>();
            return meshes;
        }

        /// <summary>Forgets what was read, once the pieces are made.</summary>
        public static void Clear() => read.Clear();

        /// <summary>The game's reader: the child of a prefab in the scene's list, its mesh and materials.</summary>
        public static IReadOnlyList<GameMesh> FromScene(List<GameObject> prefabs, string prefab, string child)
        {
            GameObject source = prefabs.Find(p => p != null && p.name == prefab);
            Transform part = source == null ? null : string.IsNullOrEmpty(child) ? source.transform : source.transform.Find(child);
            Mesh mesh = part != null && part.TryGetComponent(out MeshFilter filter) ? filter.sharedMesh : null;
            if (mesh == null || !mesh.isReadable)
            {
                Plugin.Log.LogWarning($"EliteBuildingPieces: the game's {prefab}/{child} {(mesh == null ? "was not found" : "cannot be read")}: pieces are made without it");
                return Array.Empty<GameMesh>();
            }
            Material[] materials = part.GetComponent<MeshRenderer>().sharedMaterials;
            List<GameMesh> made = new List<GameMesh>();
            for (int i = 0; i < mesh.subMeshCount; i++)
            {
                Material material = materials[Mathf.Min(i, materials.Length - 1)];
                made.Add(new GameMesh(Look.Of(prefab, material.name), mesh.vertices, mesh.normals, mesh.uv, mesh.GetTriangles(i)));
            }
            return made;
        }
    }
}
