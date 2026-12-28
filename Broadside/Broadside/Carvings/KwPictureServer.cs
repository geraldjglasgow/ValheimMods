using System.Collections.Generic;
using System.IO;
using BepInEx;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The server's side of own pictures: it keeps this world's (<see cref="KwPictureStore"/>) and hands them out. A player
    /// offers one by its hash; when it is new, the setting lets him (<see cref="KwSettings.PlayerPictures"/>, his number of
    /// them, the world's) and he has no other on its way, it is asked for and taken in parts, put together and checked before
    /// anything is written. A player asks for one by its hash and is sent its parts, one every <see cref="Beat"/> seconds over
    /// all players; one it has not is asked of everybody once a minute (<see cref="KwPictureNet.WhoCall"/>). Each peer's calls
    /// are metered, those past it dropped unread, and so is anything for a hash that is none.
    /// </summary>
    public sealed class KwPictureServer
    {
        private const float Beat = 0.08f, Patience = 20f, Again = 60f, Quiet = 900f;
        private const int MostWorld = 2000, MostEach = 24, MostQueued = 256, MostPeers = 256;

        private readonly KwPictureStore store;
        private readonly Dictionary<long, KwPictureParts> coming = new Dictionary<long, KwPictureParts>();
        private readonly Dictionary<long, KwPictureMeter> meters = new Dictionary<long, KwPictureMeter>();
        private readonly Dictionary<string, float> asked = new Dictionary<string, float>();
        private readonly List<Sending> going = new List<Sending>();

        // When a player was last told his picture is not taken, and who asked for one the server did not have yet.
        private readonly Dictionary<long, float> told = new Dictionary<long, float>();
        private readonly Dictionary<string, HashSet<long>> waiting = new Dictionary<string, HashSet<long>>();
        private float next;

        private sealed class Sending
        {
            public long To;
            public string Hash = "";
            public byte[] File = new byte[0];
            public int Next;
        }

        public KwPictureServer(string world) =>
            store = new KwPictureStore(Path.Combine(Paths.ConfigPath, "Broadside.Pictures", KwBpLibrary.SafeName(world)));

        /// <summary>A picture of this world's, for the server's own player; null when it has none of that name.</summary>
        public byte[]? Load(string hash) => store.Load(hash);

        /// <summary>The server's own player's picture kept.</summary>
        public void Keep(string hash, byte[] file)
        {
            if (Room("host", hash) == null)
                store.Keep(hash, file, "host");
        }

        // Whether a peer may call now; the meters of peers long silent let go when there are many.
        private bool Metered(long peer)
        {
            float now = Time.time;
            if (!meters.TryGetValue(peer, out KwPictureMeter meter))
            {
                if (meters.Count >= MostPeers)
                {
                    foreach (long old in new List<long>(meters.Keys))
                    {
                        if (now - meters[old].Last > Again)
                            meters.Remove(old);
                    }
                }
                meters[peer] = meter = new KwPictureMeter(60f, 6f, now);
            }
            return meter.Allows(now);
        }

        /// <summary>A player offers a picture: asked for when it may be kept, else he is told why not.</summary>
        public void Offered(long sender, string hash)
        {
            if (!Metered(sender) || !KwPictureFile.IsHash(hash) || store.Has(hash))
                return;
            string? why = Room(Giver(sender), hash);
            if (why != null)
            {
                if (told.TryGetValue(sender, out float at) && Time.time - at < Quiet)
                    return;
                told[sender] = Time.time;
                KwPictureNet.Send(sender, KwPictureNet.RefusedCall, why);
                return;
            }
            if (coming.TryGetValue(sender, out KwPictureParts busy) && Time.time - busy.Heard < Patience)
                return;
            coming[sender] = new KwPictureParts(hash, Time.time);
            KwPictureNet.Send(sender, KwPictureNet.WantCall, hash);
        }

        // Why a player's picture is not taken; null when it is.
        private string? Room(string giver, string hash)
        {
            if (!KwSettings.PlayerPictures)
                return "This server does not show players' own pictures";
            (int theirs, int all) = store.Has(hash) ? (0, 0) : store.Count(giver);
            return theirs >= KwSettings.PicturesPerPlayer ? $"This server keeps at most {KwSettings.PicturesPerPlayer} pictures of each player: others will not see this one"
                : all >= MostWorld ? "This server has no room for more pictures: others will not see this one" : null;
        }

        /// <summary>A part of the picture asked of this player; anything else is dropped, and a bad part ends it.</summary>
        public void Part(long sender, string hash, int part, int parts, byte[]? data)
        {
            if (!coming.TryGetValue(sender, out KwPictureParts picture) || picture.Hash != hash)
                return;
            if (!picture.Add(part, parts, data, Time.time))
            {
                coming.Remove(sender);
                return;
            }
            if (!picture.Done)
                return;
            coming.Remove(sender);
            byte[]? file = picture.Whole();
            string giver = Giver(sender);
            if (file == null || Room(giver, hash) != null || !store.Keep(hash, file, giver))
                return;
            // the host's own screen may be waiting for it too
            if (KwShipBody.Drawn)
                KwPictures.Came(hash, file);
            foreach (long peer in waiting.TryGetValue(hash, out HashSet<long> those) ? those : new HashSet<long>())
                Queue(peer, hash);
            waiting.Remove(hash);
        }

        /// <summary>A player asks for a picture: sent, or asked of everybody.</summary>
        public void Asked(long sender, string hash)
        {
            if (!Metered(sender) || !KwPictureFile.IsHash(hash) || !KwSettings.PlayerPictures)
                return;
            if (store.Has(hash))
                Queue(sender, hash);
            else
                Who(sender, hash);
        }

        /// <summary>A picture nobody here has asked of every player, at most once a minute; the asker (0: this machine's own player) noted.</summary>
        public void Who(long asker, string hash)
        {
            if (asker != 0L && (waiting.Count < MostWorld || waiting.ContainsKey(hash)))
            {
                if (!waiting.TryGetValue(hash, out HashSet<long> those))
                    waiting[hash] = those = new HashSet<long>();
                if (those.Count < MostPeers)
                    those.Add(asker);
            }
            if (asked.TryGetValue(hash, out float at) && Time.time - at < Again)
                return;
            if (asked.Count >= MostWorld)
                asked.Clear();
            asked[hash] = Time.time;
            KwPictureNet.Send(ZRoutedRpc.Everybody, KwPictureNet.WhoCall, hash);
        }

        private void Queue(long to, string hash)
        {
            if (going.Count >= MostQueued || going.FindAll(s => s.To == to).Count >= MostEach || going.Exists(s => s.To == to && s.Hash == hash))
                return;
            if (store.Load(hash) is byte[] file)
                going.Add(new Sending { To = to, Hash = hash, File = file });
        }

        /// <summary>Every frame: a part of the first picture waiting sent when its time comes, that picture then the last in the line.</summary>
        public void Tick()
        {
            if (going.Count == 0 || Time.time < next)
                return;
            next = Time.time + Beat;
            Sending first = going[0];
            going.RemoveAt(0);
            if (ZNet.instance == null || ZNet.instance.GetPeer(first.To) == null)
                return;
            KwPictureNet.SendPart(first.To, first.Hash, first.File, first.Next++);
            if (first.Next < KwPictureParts.Count(first.File))
                going.Add(first);
        }

        // Who a peer is, over sessions: his connection's own name, his Steam or platform id.
        private static string Giver(long sender)
        {
            ZNetPeer? peer = ZNet.instance != null ? ZNet.instance.GetPeer(sender) : null;
            string name = peer != null && peer.m_socket != null ? peer.m_socket.GetHostName() : "";
            return string.IsNullOrEmpty(name) ? "unknown" : name;
        }
    }
}
