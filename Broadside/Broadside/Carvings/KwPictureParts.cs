using System;

namespace Broadside
{
    /// <summary>
    /// A picture cut into parts for the network and put together again: parts of <see cref="Size"/> bytes sent in order, each
    /// with its number and how many there are. A part out of order, one that is not the size its place says, or a count past the
    /// largest picture's ends it (<see cref="Add"/> answers false); the whole is checked against its name and form
    /// (<see cref="Whole"/>). Plain data.
    /// </summary>
    public sealed class KwPictureParts
    {
        public const int Size = 16 * 1024, Most = (KwPictureFile.MostBytes + Size - 1) / Size;
        private readonly byte[] bytes = new byte[KwPictureFile.MostBytes];
        private int length, next, count;

        public KwPictureParts(string hash, float now) => (Hash, Heard) = (hash, now);

        public string Hash { get; }

        /// <summary>When a part last came.</summary>
        public float Heard { get; private set; }

        public bool Done => count > 0 && next == count;

        public bool Add(int part, int parts, byte[]? data, float now)
        {
            bool fits = data != null && parts >= 1 && parts <= Most && part == next && part < parts && (count == 0 || count == parts)
                && (part < parts - 1 ? data.Length == Size : data.Length >= 1 && data.Length <= Size) && length + data.Length <= bytes.Length;
            if (!fits)
                return false;
            Buffer.BlockCopy(data!, 0, bytes, length, data!.Length);
            (length, next, count, Heard) = (length + data.Length, next + 1, parts, now);
            return true;
        }

        /// <summary>The picture, once every part has come, when its bytes are the ones its name says and in the strict form; else null.</summary>
        public byte[]? Whole()
        {
            if (!Done)
                return null;
            byte[] file = new byte[length];
            Buffer.BlockCopy(bytes, 0, file, 0, length);
            return KwPictureFile.Hash(file) == Hash && KwPictureFile.Read(file) != null ? file : null;
        }

        public static int Count(byte[] file) => (file.Length + Size - 1) / Size;

        public static byte[] Part(byte[] file, int part)
        {
            byte[] data = new byte[Math.Min(Size, file.Length - part * Size)];
            Buffer.BlockCopy(file, part * Size, data, 0, data.Length);
            return data;
        }
    }

    /// <summary>How often a peer may call: so many at once, then so many a second. Plain data.</summary>
    public sealed class KwPictureMeter
    {
        private readonly float burst, rate;
        private float left, at;

        public KwPictureMeter(float burst, float rate, float now) => (this.burst, this.rate, left, at) = (burst, rate, burst, now);

        /// <summary>When it was last asked.</summary>
        public float Last => at;

        public bool Allows(float now)
        {
            left = Math.Min(burst, left + Math.Max(0f, now - at) * rate);
            at = now;
            if (left < 1f)
                return false;
            left -= 1f;
            return true;
        }
    }
}
