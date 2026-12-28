using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A player's side of own pictures, on a machine that is not the server: it asks the server for each picture its screen
    /// wants (<see cref="Want"/>: one again after <see cref="Again"/> seconds, <see cref="Tries"/> times at most), takes only
    /// parts of those it asked for and only from the server, and offers the ones this player uses (<see cref="Offer"/>), whose
    /// parts go up a few a second once the server wants them.
    /// </summary>
    public sealed class KwPictureClient
    {
        private const float Again = 30f, Beat = 0.1f;
        private const int Tries = 6, MostWanted = 200;
        private readonly Dictionary<string, (float At, int Tries)> wanted = new Dictionary<string, (float At, int Tries)>();
        private readonly Dictionary<string, KwPictureParts> coming = new Dictionary<string, KwPictureParts>();
        private readonly Queue<(string Hash, byte[] File, int Part)> going = new Queue<(string Hash, byte[] File, int Part)>();
        private readonly Queue<string> offers = new Queue<string>();
        private readonly HashSet<string> offered = new HashSet<string>();
        private float next, look;

        /// <summary>A picture this screen has not: asked of the server.</summary>
        public void Want(string hash)
        {
            if (wanted.Count < MostWanted && !wanted.ContainsKey(hash))
                wanted[hash] = (-Again, 0);
        }

        /// <summary>A picture this player uses, or everybody was asked for, offered to the server (again: even if it was before).</summary>
        public void Offer(string hash, bool again)
        {
            if ((offered.Add(hash) || again) && !offers.Contains(hash) && offers.Count < MostWanted)
                offers.Enqueue(hash);
        }

        /// <summary>The server wants a picture this player offered.</summary>
        public void Wanted(string hash, byte[]? file)
        {
            if (file == null || !offered.Contains(hash))
                return;
            for (int part = 0; part < KwPictureParts.Count(file) && going.Count < MostWanted; part++)
                going.Enqueue((hash, file, part));
        }

        /// <summary>A part of a picture asked for: the whole one, checked, with the last; else null.</summary>
        public byte[]? Part(string hash, int part, int parts, byte[]? data)
        {
            if (!wanted.ContainsKey(hash))
                return null;
            if (part == 0 || !coming.TryGetValue(hash, out KwPictureParts picture))
                coming[hash] = picture = new KwPictureParts(hash, Time.time);
            if (!picture.Add(part, parts, data, Time.time))
            {
                coming.Remove(hash);
                return null;
            }
            if (!picture.Done)
                return null;
            coming.Remove(hash);
            byte[]? file = picture.Whole();
            if (file != null)
                wanted.Remove(hash);
            return file;
        }

        /// <summary>Every frame: an offer or a part sent when its time comes; once a second the pictures still wanted asked for again.</summary>
        public void Tick()
        {
            if (Time.time >= next && (going.Count > 0 || offers.Count > 0))
            {
                next = Time.time + Beat;
                if (going.Count > 0)
                {
                    (string hash, byte[] file, int part) = going.Dequeue();
                    KwPictureNet.SendPart(KwPictureNet.Server, hash, file, part);
                }
                else
                    KwPictureNet.Send(KwPictureNet.Server, KwPictureNet.OfferCall, offers.Dequeue());
            }
            if (Time.time < look)
                return;
            look = Time.time + 1f;
            Ask();
        }

        // At most four asked for a second; one asked for often enough given up (it is asked for again next session).
        private void Ask()
        {
            int sent = 0;
            foreach (string hash in new List<string>(wanted.Keys))
            {
                (float at, int tries) = wanted[hash];
                if (tries >= Tries || Time.time - at < Again || sent++ >= 4)
                    continue;
                wanted[hash] = (Time.time, tries + 1);
                KwPictureNet.Send(KwPictureNet.Server, KwPictureNet.AskCall, hash);
            }
        }
    }
}
