using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace Broadside
{
    /// <summary>
    /// A player's picture as it travels (CARVINGS.md, "Own pictures"): a PNG of one strict form, at most <see cref="Side"/> by
    /// <see cref="Side"/> pixels and <see cref="MostBytes"/> long, 8 bits of red, green, blue and alpha, unfiltered rows, only
    /// its IHDR, IDAT and IEND, named by its own content (<see cref="Hash"/>). The mod writes that form itself
    /// (<see cref="Write"/>) and reads nothing else (<see cref="Read"/>): every length is checked against what is there before
    /// it is used, the sizes before anything is unpacked, and no more is unpacked than the picture's own pixels, so bytes from
    /// another player never reach the game's own decoder. Plain data, no engine calls.
    /// </summary>
    public static class KwPictureFile
    {
        public const int Side = 128, MostBytes = 72 * 1024, HashLength = 40;
        private const int Header = 13, Frame = 12;
        private static readonly byte[] Signature = { 137, 80, 78, 71, 13, 10, 26, 10 };
        private static readonly uint[] Crcs = MakeCrcs();

        /// <summary>A picture's name: the first 40 digits of its bytes' SHA-256.</summary>
        public static string Hash(byte[] file)
        {
            using SHA256 sha = SHA256.Create();
            StringBuilder name = new StringBuilder(64);
            foreach (byte b in sha.ComputeHash(file))
                name.Append(b.ToString("x2"));
            return name.ToString(0, HashLength);
        }

        /// <summary>Whether a text is a picture's name, and so safe as a file's: exactly 40 lower case hexadecimal digits.</summary>
        public static bool IsHash(string? text)
        {
            if (text == null || text.Length != HashLength)
                return false;
            foreach (char c in text)
            {
                if ((c < '0' || c > '9') && (c < 'a' || c > 'f'))
                    return false;
            }
            return true;
        }

        /// <summary>Pixels (red, green, blue, alpha, the top row first) as the file.</summary>
        public static byte[] Write(byte[] rgba, int width, int height)
        {
            if (width < 1 || height < 1 || width > Side || height > Side || rgba.Length != width * height * 4)
                throw new ArgumentException("not a picture of at most 128 by 128 pixels");
            using MemoryStream file = new MemoryStream();
            file.Write(Signature, 0, Signature.Length);
            byte[] header = new byte[Header];
            Big(header, 0, (uint)width);
            Big(header, 4, (uint)height);
            (header[8], header[9]) = (8, 6);
            Chunk(file, "IHDR", header);
            Chunk(file, "IDAT", Packed(Rows(rgba, width, height)));
            Chunk(file, "IEND", new byte[0]);
            return file.ToArray();
        }

        // Each row with its filter's byte (none) before it.
        private static byte[] Rows(byte[] rgba, int width, int height)
        {
            int row = width * 4;
            byte[] rows = new byte[(row + 1) * height];
            for (int y = 0; y < height; y++)
                Buffer.BlockCopy(rgba, y * row, rows, y * (row + 1) + 1, row);
            return rows;
        }

        // Bytes deflated in a zlib wrapper, as a PNG's data is.
        private static byte[] Packed(byte[] rows)
        {
            using MemoryStream packed = new MemoryStream();
            packed.WriteByte(0x78);
            packed.WriteByte(0x9C);
            using (DeflateStream deflate = new DeflateStream(packed, CompressionLevel.Optimal, true))
                deflate.Write(rows, 0, rows.Length);
            byte[] sum = new byte[4];
            Big(sum, 0, Adler(rows));
            packed.Write(sum, 0, 4);
            return packed.ToArray();
        }

        private static void Chunk(Stream file, string kind, byte[] data)
        {
            byte[] chunk = new byte[Frame + data.Length];
            Big(chunk, 0, (uint)data.Length);
            Encoding.ASCII.GetBytes(kind, 0, 4, chunk, 4);
            Buffer.BlockCopy(data, 0, chunk, 8, data.Length);
            Big(chunk, 8 + data.Length, Crc(chunk, 4, data.Length + 4));
            file.Write(chunk, 0, chunk.Length);
        }

        /// <summary>The file's pixels (as <see cref="Write"/> takes them) and size; null for anything but the strict form.</summary>
        public static (byte[] Rgba, int Width, int Height)? Read(byte[]? file)
        {
            if (file == null || file.Length > MostBytes || file.Length < Signature.Length + 3 * Frame + Header)
                return null;
            for (int i = 0; i < Signature.Length; i++)
            {
                if (file[i] != Signature[i])
                    return null;
            }
            int at = Signature.Length;
            (int From, int Length)? header = Chunk(file, ref at, "IHDR"), data = header != null ? Chunk(file, ref at, "IDAT") : null;
            (int From, int Length)? end = data != null ? Chunk(file, ref at, "IEND") : null;
            if (end == null || end.Value.Length != 0 || at != file.Length || header!.Value.Length != Header)
                return null;
            int from = header.Value.From;
            uint width = Big(file, from), height = Big(file, from + 4);
            bool form = file[from + 8] == 8 && file[from + 9] == 6 && file[from + 10] == 0 && file[from + 11] == 0 && file[from + 12] == 0;
            if (!form || width < 1 || height < 1 || width > Side || height > Side)
                return null;
            byte[]? rows = Unpacked(file, data!.Value.From, data.Value.Length, ((int)width * 4 + 1) * (int)height);
            return rows != null ? Pixels(rows, (int)width, (int)height) : null;
        }

        // The chunk of this kind that must stand at a place: its data's place and length, the place moved past it; null for any other.
        private static (int From, int Length)? Chunk(byte[] file, ref int at, string kind)
        {
            if (file.Length - at < Frame)
                return null;
            uint length = Big(file, at);
            if (length > file.Length - at - Frame || Encoding.ASCII.GetString(file, at + 4, 4) != kind || Crc(file, at + 4, (int)length + 4) != Big(file, at + 8 + (int)length))
                return null;
            (int, int) found = (at + 8, (int)length);
            at += Frame + (int)length;
            return found;
        }

        // Exactly so many bytes unpacked, no more and no fewer, their sum as written; null otherwise.
        private static byte[]? Unpacked(byte[] file, int from, int length, int size)
        {
            if (length < 6 || file[from] != 0x78 || (file[from] * 256 + file[from + 1]) % 31 != 0 || (file[from + 1] & 0x20) != 0)
                return null;
            byte[] rows = new byte[size];
            try
            {
                using MemoryStream packed = new MemoryStream(file, from + 2, length - 6, false);
                using DeflateStream inflate = new DeflateStream(packed, CompressionMode.Decompress);
                int done = 0;
                for (int read = 1; done < size && read > 0; done += read)
                    read = inflate.Read(rows, done, size - done);
                return done == size && inflate.ReadByte() < 0 && Adler(rows) == Big(file, from + length - 4) ? rows : null;
            }
            catch (InvalidDataException)
            {
                return null;
            }
        }

        private static (byte[] Rgba, int Width, int Height)? Pixels(byte[] rows, int width, int height)
        {
            int row = width * 4;
            byte[] rgba = new byte[row * height];
            for (int y = 0; y < height; y++)
            {
                if (rows[y * (row + 1)] != 0)
                    return null;
                Buffer.BlockCopy(rows, y * (row + 1) + 1, rgba, y * row, row);
            }
            return (rgba, width, height);
        }

        private static void Big(byte[] into, int at, uint value) =>
            (into[at], into[at + 1], into[at + 2], into[at + 3]) = ((byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value);

        private static uint Big(byte[] from, int at) => (uint)from[at] << 24 | (uint)from[at + 1] << 16 | (uint)from[at + 2] << 8 | from[at + 3];

        private static uint Adler(byte[] data)
        {
            uint a = 1, b = 0;
            foreach (byte value in data)
            {
                a = (a + value) % 65521;
                b = (b + a) % 65521;
            }
            return b << 16 | a;
        }

        private static uint Crc(byte[] data, int from, int length)
        {
            uint crc = uint.MaxValue;
            for (int i = from; i < from + length; i++)
                crc = Crcs[(crc ^ data[i]) & 0xFF] ^ crc >> 8;
            return ~crc;
        }

        private static uint[] MakeCrcs()
        {
            uint[] table = new uint[256];
            for (uint n = 0; n < 256; n++)
            {
                uint c = n;
                for (int k = 0; k < 8; k++)
                    c = (c & 1) != 0 ? 0xEDB88320u ^ c >> 1 : c >> 1;
                table[n] = c;
            }
            return table;
        }
    }
}
