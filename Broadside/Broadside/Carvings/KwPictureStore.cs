using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Broadside
{
    /// <summary>
    /// Pictures kept in a folder, each <c>&lt;hash&gt;.png</c>, never by a name anyone sent (<see cref="KwPictureFile.IsHash"/>
    /// before every path): a player's cache of those he has seen (<c>BepInEx/cache/Broadside.Pictures/</c>), and a server's for
    /// its world (<c>BepInEx/config/Broadside.Pictures/&lt;world&gt;/</c>), which also lists who gave each
    /// (<see cref="Index"/>, "hash giver" a line) so a player's number of them can be limited. A file is read only up to the
    /// size a picture may have and checked again as if it had just come over the network; one that is not what its name says is
    /// left alone and counts as missing. Files only, no engine calls.
    /// </summary>
    public sealed class KwPictureStore
    {
        public const string Index = "givers.txt";
        private readonly string folder;
        private Dictionary<string, string>? givers;

        public KwPictureStore(string folder) => this.folder = folder;

        private string PathOf(string hash) => Path.Combine(folder, hash + ".png");

        public bool Has(string hash) => KwPictureFile.IsHash(hash) && File.Exists(PathOf(hash));

        /// <summary>A picture's checked bytes; null when it is not here or not what its name says.</summary>
        public byte[]? Load(string hash)
        {
            try
            {
                FileInfo? file = KwPictureFile.IsHash(hash) ? new FileInfo(PathOf(hash)) : null;
                if (file == null || !file.Exists || file.Length > KwPictureFile.MostBytes)
                    return null;
                byte[] bytes = File.ReadAllBytes(file.FullName);
                return KwPictureFile.Hash(bytes) == hash && KwPictureFile.Read(bytes) != null ? bytes : null;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Log.Warn($"Broadside: the picture {hash} could not be read: {e.Message}");
                return null;
            }
        }

        /// <summary>A checked picture kept under its own hash, with who gave it ("" to list nobody); false when it could not be written.</summary>
        public bool Keep(string hash, byte[] file, string giver)
        {
            if (!KwPictureFile.IsHash(hash))
                return false;
            try
            {
                Directory.CreateDirectory(folder);
                string temporary = PathOf(hash) + ".tmp";
                File.WriteAllBytes(temporary, file);
                if (File.Exists(PathOf(hash)))
                    File.Delete(PathOf(hash));
                File.Move(temporary, PathOf(hash));
                if (giver.Length > 0 && !Givers().ContainsKey(hash))
                {
                    Givers()[hash] = Plain(giver);
                    File.AppendAllText(Path.Combine(folder, Index), hash + " " + Plain(giver) + "\n");
                }
                return true;
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Log.Warn($"Broadside: the picture {hash} could not be kept: {e.Message}");
                return false;
            }
        }

        /// <summary>How many pictures this player gave that are still here, and how many there are in all.</summary>
        public (int Theirs, int All) Count(string giver)
        {
            string plain = Plain(giver);
            List<KeyValuePair<string, string>> here = Givers().Where(p => File.Exists(PathOf(p.Key))).ToList();
            return (here.Count(p => p.Value == plain), here.Count);
        }

        private Dictionary<string, string> Givers()
        {
            if (givers != null)
                return givers;
            givers = new Dictionary<string, string>();
            string index = Path.Combine(folder, Index);
            foreach (string line in File.Exists(index) ? File.ReadAllLines(index) : new string[0])
            {
                int space = line.IndexOf(' ');
                if (space == KwPictureFile.HashLength && KwPictureFile.IsHash(line.Substring(0, space)))
                    givers[line.Substring(0, space)] = line.Substring(space + 1);
            }
            return givers;
        }

        // A giver's name as one word of the list.
        private static string Plain(string giver) => new string(giver.Where(c => c > ' ' && c < 127).Take(80).ToArray());
    }
}
