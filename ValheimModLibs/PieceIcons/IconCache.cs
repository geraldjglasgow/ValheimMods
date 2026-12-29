using System;
using System.IO;
using UnityEngine;

namespace PieceIcons
{
    /// <summary>One icon to make: the prefab, whether it is seen from behind, and a stamp of how it looks (null: never kept).</summary>
    public readonly struct IconRequest
    {
        public IconRequest(GameObject prefab, bool behind, string? stamp = null) => (Prefab, Behind, Stamp) = (prefab, behind, stamp);

        public GameObject Prefab { get; }
        public bool Behind { get; }
        public string? Stamp { get; }
    }

    /// <summary>
    /// Rendered icons kept in a folder between launches, found by the prefab's name and the stamp of how it looks: hundreds
    /// of pieces would otherwise be rendered at every start. A piece that looks different has another stamp, is rendered
    /// again, and its old icon goes. A file that cannot be read or written is passed over and the icon rendered. Clients only.
    /// </summary>
    public sealed class IconCache
    {
        private const int Magic = 0x31434950; // "PIC1"
        private readonly string folder;
        private bool failed;

        public IconCache(string folder) => this.folder = folder;

        /// <summary>The kept icon, or null.</summary>
        public Sprite? Find(string name, string stamp)
        {
            try
            {
                string path = PathOf(name, stamp);
                return File.Exists(path) ? Decode(File.ReadAllBytes(path), name) : null;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                return null;
            }
        }

        /// <summary>Keeps an icon's pixels (bottom row first) and drops the piece's older ones.</summary>
        public void Keep(string name, string stamp, Color32[] pixels, int size, Action<string> warn)
        {
            if (failed)
                return;
            try
            {
                Directory.CreateDirectory(folder);
                foreach (string older in Directory.GetFiles(folder, name + "@*.icon"))
                    File.Delete(older);
                File.WriteAllBytes(PathOf(name, stamp), Encode(pixels, size));
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                failed = true;
                warn($"icons cannot be kept in {folder} ({e.Message}); they are rendered at every start");
            }
        }

        private string PathOf(string name, string stamp) => Path.Combine(folder, $"{name}@{stamp}.icon");

        private static byte[] Encode(Color32[] pixels, int size)
        {
            byte[] bytes = new byte[8 + pixels.Length * 4];
            BitConverter.GetBytes(Magic).CopyTo(bytes, 0);
            BitConverter.GetBytes(size).CopyTo(bytes, 4);
            for (int i = 0; i < pixels.Length; i++)
            {
                int at = 8 + i * 4;
                (bytes[at], bytes[at + 1], bytes[at + 2], bytes[at + 3]) = (pixels[i].r, pixels[i].g, pixels[i].b, pixels[i].a);
            }
            return bytes;
        }

        private static Sprite? Decode(byte[] bytes, string name)
        {
            int size = bytes.Length >= 8 && BitConverter.ToInt32(bytes, 0) == Magic ? BitConverter.ToInt32(bytes, 4) : 0;
            if (size <= 0 || size > 1024 || bytes.Length != 8 + size * size * 4)
                return null;
            Color32[] pixels = new Color32[size * size];
            for (int i = 0; i < pixels.Length; i++)
            {
                int at = 8 + i * 4;
                pixels[i] = new Color32(bytes[at], bytes[at + 1], bytes[at + 2], bytes[at + 3]);
            }
            return IconPicture.Make(pixels, size, name);
        }
    }
}