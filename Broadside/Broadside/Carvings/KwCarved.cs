using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEngine;

namespace Broadside
{
    /// <summary>One carving as baked: its corners, their normals and places in the wood, its triangles, and the height a head's neck ends at (0 for a board).</summary>
    public sealed class KwCarving
    {
        public KwCarving(float start, Vector3[] vertices, Vector3[] normals, Vector2[] uv, int[] triangles) =>
            (Start, Vertices, Normals, Uv, Triangles) = (start, vertices, normals, uv, triangles);

        public float Start { get; }
        public Vector3[] Vertices { get; }
        public Vector3[] Normals { get; }
        public Vector2[] Uv { get; }
        public int[] Triangles { get; }

        /// <summary>The same carving seen in a mirror (its x turned round), the other hand of a pair.</summary>
        public KwCarving Mirrored()
        {
            Vector3 flip = new Vector3(-1f, 1f, 1f);
            int[] turned = (int[])Triangles.Clone();
            for (int i = 0; i + 2 < turned.Length; i += 3)
                (turned[i + 1], turned[i + 2]) = (turned[i + 2], turned[i + 1]);
            return new KwCarving(Start, Array.ConvertAll(Vertices, v => Vector3.Scale(v, flip)), Array.ConvertAll(Normals, n => Vector3.Scale(n, flip)), Uv, turned);
        }
    }

    /// <summary>
    /// The carvings the mod's own carver made (<c>Broadside/tools/carver</c>, CARVINGS.md), embedded as
    /// <c>Broadside.carvings.&lt;name&gt;.bin</c>: seven heads for the Post cap tool beside the bundle's five
    /// (<see cref="Head"/>, fitted to their posts as those are, <see cref="KwCapWarp"/>) and the stern boards
    /// (<see cref="KwCarvings"/>). Unity axes, metres: x across, y up, z the way a head looks or out of the ship. They wear a
    /// keel texture's carving swatch (<see cref="KwKeelUv.Carving"/>) as the code's caps do, so a carving is of its keel's
    /// wood in every tier. Read once each, only where there is a screen (a dedicated server draws a head as the code's
    /// scroll, <see cref="KwCaps.Draw"/>, and hangs a board as its box); one that does not read is logged once and stands so too.
    /// </summary>
    public static class KwCarved
    {
        private const string Folder = "Broadside.carvings.", Magic = "BSC1";
        private const float Metres = 1f / 20000f, Wood = 1f / 8192f;
        private static readonly Dictionary<string, KwCarving?> read = new Dictionary<string, KwCarving?>();
        private static readonly Dictionary<string, KwCapHead> heads = new Dictionary<string, KwCapHead>();

        /// <summary>A post cap style's carved head from the carver; null for any other style, or without a screen.</summary>
        public static KwCapHead? Head(string style)
        {
            if (!KwShipBody.Drawn || KwCaps.Find(style)?.Carved != true)
                return null;
            if (!heads.TryGetValue(style, out KwCapHead head) && Of(style) is KwCarving c)
                heads[style] = head = new KwCapHead(c.Vertices, c.Normals, new Vector4[0], c.Uv, c.Triangles, c.Start);
            return head;
        }

        /// <summary>A carving by its name; null when the mod has none of that name that reads.</summary>
        public static KwCarving? Of(string name)
        {
            if (read.TryGetValue(name, out KwCarving? known))
                return known;
            try
            {
                using Stream? file = typeof(KwCarved).Assembly.GetManifestResourceStream(Folder + name + ".bin");
                using GZipStream unpacked = new GZipStream(file ?? throw new IOException("it is not embedded"), CompressionMode.Decompress);
                using BinaryReader from = new BinaryReader(unpacked);
                return read[name] = Read(from);
            }
            catch (Exception e) when (e is IOException || e is InvalidDataException)
            {
                Log.Warn($"Broadside: the carving {name} did not load: {e.Message}");
                return read[name] = null;
            }
        }

        /// <summary>A carving from its file's bytes (unpacked), as the carver writes it.</summary>
        public static KwCarving Read(BinaryReader from)
        {
            if (new string(from.ReadChars(Magic.Length)) != Magic)
                throw new InvalidDataException("it is not a carving");
            float start = from.ReadSingle();
            int count = from.ReadUInt16(), faces = from.ReadUInt16();
            Vector3[] vertices = new Vector3[count], normals = new Vector3[count];
            Vector2[] uv = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                vertices[i] = new Vector3(from.ReadInt16(), from.ReadInt16(), from.ReadInt16()) * Metres;
                normals[i] = Unit(new Vector3(from.ReadSByte(), from.ReadSByte(), from.ReadSByte()));
                uv[i] = KwKeelUv.Carving(new Vector2(from.ReadInt16(), from.ReadInt16()) * Wood);
            }
            int[] triangles = new int[3 * faces];
            for (int i = 0; i < triangles.Length; i++)
                triangles[i] = Math.Min((int)from.ReadUInt16(), count - 1);
            return new KwCarving(start, vertices, normals, uv, triangles);
        }

        private static Vector3 Unit(Vector3 v) => v / Mathf.Max(Mathf.Sqrt(v.x * v.x + v.y * v.y + v.z * v.z), 1e-6f);

        /// <summary>A carving as a mesh, its caller's to keep.</summary>
        public static Mesh Mesh(KwCarving carving, string name)
        {
            Mesh mesh = new Mesh { name = name };
            mesh.SetVertices(carving.Vertices);
            mesh.SetNormals(carving.Normals);
            mesh.SetUVs(0, carving.Uv);
            mesh.SetColors(new List<Color>(new Color[carving.Vertices.Length]).ConvertAll(_ => Color.white));
            mesh.SetTriangles(carving.Triangles, 0);
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
