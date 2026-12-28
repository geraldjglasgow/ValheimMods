using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using BepInEx;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Players' own pictures on sails and flags, seen by everyone (CARVINGS.md, "Own pictures"). A PNG in
    /// <c>BepInEx/config/Broadside.Sails/</c> picked in a window is drawn down to at most 128 pixels a side and written in the
    /// one form that travels (<see cref="KwPictureFile"/>); its id, "pic/" and its hash, is what a sail's or a flag's text
    /// saves, so the text says exactly which picture, whatever anyone's files are called. Every screen that draws such a text
    /// takes the picture from its own cache, else asks the server (<see cref="KwPictureNet"/>) and paints it in when it comes
    /// (<see cref="Wait"/>). The player who puts one on a sail, a flag or a launched ship gives it to the server
    /// (<see cref="Share(string)"/>). With the server's PlayerPictures off none is drawn, sent or kept. Older texts name a
    /// file ("img/raven.png") and are drawn from that file as before.
    /// </summary>
    public static class KwPictures
    {
        public const string Prefix = "pic/";
        private const long MostRead = 8L << 20;
        private static readonly Regex Ids = new Regex(Prefix + "([0-9a-f]{" + KwPictureFile.HashLength + "})(?![0-9a-f])");
        private static readonly Dictionary<string, KwEmblemArt> drawn = new Dictionary<string, KwEmblemArt>();
        private static readonly Dictionary<string, string> made = new Dictionary<string, string>();
        private static readonly Dictionary<string, List<Action>> waiting = new Dictionary<string, List<Action>>();
        private static readonly KwPictureStore cache = new KwPictureStore(Path.Combine(Paths.CachePath, "Broadside.Pictures"));

        /// <summary>The hash of a shared picture's id; null for any other emblem.</summary>
        public static string? HashOf(string id)
        {
            string hash = id.StartsWith(Prefix, StringComparison.Ordinal) ? id.Substring(Prefix.Length) : "";
            return KwPictureFile.IsHash(hash) ? hash : null;
        }

        /// <summary>The id of one of the player's own files, its travelling form made and cached; null when it is no PNG the game reads.</summary>
        public static string? IdOf(string path)
        {
            FileInfo file = new FileInfo(path);
            string key = path + "|" + (file.Exists ? file.Length + "@" + file.LastWriteTimeUtc.Ticks : "none");
            if (made.TryGetValue(key, out string known))
                return known.Length > 0 ? known : null;
            byte[]? travels = file.Exists && file.Length <= MostRead ? Travelling(File.ReadAllBytes(path), file.Name) : null;
            string id = "";
            if (travels != null && cache.Keep(KwPictureFile.Hash(travels), travels, ""))
                id = Prefix + KwPictureFile.Hash(travels);
            made[key] = id;
            return id.Length > 0 ? id : null;
        }

        // The player's own file (his, so the game's decoder reads it) drawn down and written in the form that travels.
        private static byte[]? Travelling(byte[] own, string name)
        {
            Texture2D? texture = KwSailPixels.Decode(own, name, false);
            if (texture == null)
                return null;
            float scale = Mathf.Min(1f, (float)KwPictureFile.Side / Mathf.Max(texture.width, texture.height));
            int width = Mathf.Max(1, Mathf.RoundToInt(texture.width * scale)), height = Mathf.Max(1, Mathf.RoundToInt(texture.height * scale));
            Color32[] pixels = KwSailPixels.Read(texture, width, height);
            UnityEngine.Object.Destroy(texture);
            byte[] rgba = new byte[pixels.Length * 4];
            for (int i = 0; i < pixels.Length; i++)
            {
                int to = ((height - 1 - i / width) * width + i % width) * 4;
                (rgba[to], rgba[to + 1], rgba[to + 2], rgba[to + 3]) = (pixels[i].r, pixels[i].g, pixels[i].b, pixels[i].a);
            }
            return KwPictureFile.Write(rgba, width, height);
        }

        /// <summary>A shared picture's bytes as this machine has them: its cache's, or the world's on the server; null for none.</summary>
        public static byte[]? Held(string hash) => cache.Load(hash) ?? KwPictureNet.Hosting?.Load(hash);

        /// <summary>What a sail painted with a picture depends on: whether it is here, still to come, or not shown on this server.</summary>
        public static string Stamp(string hash) => !KwSettings.PlayerPictures ? "off" : drawn.ContainsKey(hash) || cache.Has(hash) ? "here" : "none";

        /// <summary>A shared picture to draw; null while it is not here (it is then asked for) or not shown on this server.</summary>
        public static KwEmblemArt? Art(string hash)
        {
            if (!KwSettings.PlayerPictures)
                return null;
            if (drawn.TryGetValue(hash, out KwEmblemArt art))
                return art;
            if (Held(hash) is byte[] file)
                return drawn[hash] = Drawn(file)!;
            if (KwPictureNet.Hosting != null)
                KwPictureNet.Hosting.Who(0L, hash);
            else
                KwPictureNet.Playing?.Want(hash);
            return null;
        }

        // The file's pixels, bottom row first; null for a file not in the strict form (never one from Held, checked there).
        private static KwEmblemArt? Drawn(byte[] file)
        {
            if (!(KwPictureFile.Read(file) is (byte[] rgba, int width, int height)))
                return null;
            Color32[] pixels = new Color32[width * height];
            for (int i = 0; i < pixels.Length; i++)
            {
                int from = ((height - 1 - i / width) * width + i % width) * 4;
                pixels[i] = new Color32(rgba[from], rgba[from + 1], rgba[from + 2], rgba[from + 3]);
            }
            return new KwEmblemArt(pixels, width, height, (float)width / height);
        }

        /// <summary>Whether an emblem is a shared picture still to come.</summary>
        public static bool Awaited(string id) => HashOf(id) is string hash && KwSettings.PlayerPictures && !drawn.ContainsKey(hash);

        /// <summary>Runs once when a shared picture comes (a sail or a flag painted without it is painted again).</summary>
        public static void Wait(string id, Action paint)
        {
            if (!(HashOf(id) is string hash))
                return;
            if (!waiting.TryGetValue(hash, out List<Action> those))
                waiting[hash] = those = new List<Action>();
            those.Add(paint);
        }

        /// <summary>A checked picture came from the server: kept, and what waits for it painted.</summary>
        public static void Came(string hash, byte[] file)
        {
            cache.Keep(hash, file, "");
            if (!KwShipBody.Drawn || !(Drawn(file) is KwEmblemArt art))
                return;
            drawn[hash] = art;
            if (!waiting.TryGetValue(hash, out List<Action> those))
                return;
            waiting.Remove(hash);
            foreach (Action paint in those)
                KwShipBody.Step("Broadside picture painted", paint);
        }

        /// <summary>The server asks everybody for a picture: offered when this machine has it.</summary>
        public static void Asked(string hash)
        {
            if (KwPictureFile.IsHash(hash) && cache.Has(hash))
                KwPictureNet.Playing?.Offer(hash, true);
        }

        /// <summary>Every shared picture a text of this player's names, given to the server when this machine has it.</summary>
        public static void Share(string? text)
        {
            if (string.IsNullOrEmpty(text) || !KwSettings.PlayerPictures)
                return;
            foreach (Match found in Ids.Matches(text))
            {
                string hash = found.Groups[1].Value;
                if (KwPictureNet.Hosting != null && cache.Load(hash) is byte[] file)
                    KwPictureNet.Hosting.Keep(hash, file);
                else if (cache.Has(hash))
                    KwPictureNet.Playing?.Offer(hash, false);
            }
        }

        /// <summary>The pictures of a design about to be launched, its fit-out's too.</summary>
        public static void Share(KwBlueprint design)
        {
            foreach (List<KwBpPiece> pieces in new[] { design.Pieces, design.FitOut })
            {
                foreach (KwBpPiece piece in pieces)
                    piece.Data.ForEach(value => Share(value.Value as string));
            }
        }
    }
}
