using System;
using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The calls own pictures travel by, routed between a player's game and the server only (never player to player): he offers
    /// one (<see cref="OfferCall"/>), the server wants it (<see cref="WantCall"/>) or refuses it in words
    /// (<see cref="RefusedCall"/>); he asks for one (<see cref="AskCall"/>); a picture goes either way in parts
    /// (<see cref="PartCall"/>); the server asks every player for one it lacks (<see cref="WhoCall"/>). Made anew with each
    /// network on every machine, a dedicated server too. A call that throws is reported once by the guard and changes nothing;
    /// a player's game takes the server's calls from the server alone.
    /// </summary>
    public sealed class KwPictureNet : MonoBehaviour
    {
        public const string OfferCall = "BS_PicOffer", WantCall = "BS_PicWant", RefusedCall = "BS_PicRefused", AskCall = "BS_PicAsk", PartCall = "BS_PicPart", WhoCall = "BS_PicWho";
        private static KwPictureNet? instance;
        private KwPictureServer? server;
        private KwPictureClient? client;

        /// <summary>The server's side, on the machine that is the server; else null.</summary>
        public static KwPictureServer? Hosting => instance != null ? instance.server : null;

        /// <summary>The player's side, on a machine that is not; else null.</summary>
        public static KwPictureClient? Playing => instance != null ? instance.client : null;

        public static long Server => ZRoutedRpc.instance != null ? ZRoutedRpc.instance.GetServerPeerID() : 0L;

        public static void Send(long to, string call, string text) => ZRoutedRpc.instance?.InvokeRoutedRPC(to, call, text);

        public static void SendPart(long to, string hash, byte[] file, int part)
        {
            ZPackage package = new ZPackage();
            package.Write(hash);
            package.Write(part);
            package.Write(KwPictureParts.Count(file));
            package.Write(KwPictureParts.Part(file, part));
            ZRoutedRpc.instance?.InvokeRoutedRPC(to, PartCall, package);
        }

        /// <summary>With each new network: the calls, and this machine's side of them once the world is known.</summary>
        public static void Install(ZNet net)
        {
            instance = net.gameObject.AddComponent<KwPictureNet>();
            ZRoutedRpc rpc = ZRoutedRpc.instance;
            rpc.Register<string>(OfferCall, (sender, hash) => Do(() => Hosting?.Offered(sender, hash)));
            rpc.Register<string>(AskCall, (sender, hash) => Do(() => Hosting?.Asked(sender, hash)));
            rpc.Register<string>(WantCall, (sender, hash) => FromServer(sender, () => Playing?.Wanted(hash, KwPictures.Held(hash))));
            rpc.Register<string>(WhoCall, (sender, hash) => FromServer(sender, () => KwPictures.Asked(hash)));
            rpc.Register<string>(RefusedCall, (sender, why) => FromServer(sender, () => Player.m_localPlayer?.Message(MessageHud.MessageType.Center, Short(why))));
            rpc.Register<ZPackage>(PartCall, (sender, package) => Do(() => Part(sender, package)));
        }

        private static void Do(Action work) => Guard.Run("Broadside pictures", work);

        private static void FromServer(long sender, Action work)
        {
            if (sender == Server)
                Do(work);
        }

        private static string Short(string why) => why.Length > 160 ? why.Substring(0, 160) : why;

        // A part from a player, on the server; or from the server, on a player's game. One larger than a part may be is not read.
        private static void Part(long sender, ZPackage package)
        {
            if (package.Size() > KwPictureParts.Size + 256)
                return;
            if (!Unpacked(package, out string hash, out int part, out int parts, out byte[] data))
                return;
            if (Hosting != null)
                Hosting.Part(sender, hash, part, parts, data);
            else if (sender == Server && Playing?.Part(hash, part, parts, data) is byte[] file)
                KwPictures.Came(hash, file);
        }

        // A part's fields; false (and nothing said: a peer may send anything) for one that does not read.
        private static bool Unpacked(ZPackage package, out string hash, out int part, out int parts, out byte[] data)
        {
            (hash, part, parts, data) = ("", 0, 0, new byte[0]);
            try
            {
                (hash, part, parts, data) = (package.ReadString(), package.ReadInt(), package.ReadInt(), package.ReadByteArray());
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void Update()
        {
            if (server == null && client == null)
                Begin();
            server?.Tick();
            client?.Tick();
        }

        // Which side this machine is on, once the world's name is known.
        private void Begin()
        {
            ZNet net = ZNet.instance;
            if (net == null)
                return;
            if (!net.IsServer())
                client = new KwPictureClient();
            else if (!string.IsNullOrEmpty(net.GetWorldName()))
                server = new KwPictureServer(net.GetWorldName());
        }

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }
    }

    /// <summary>ZNet.Awake postfix: the pictures' calls on each new network, on every machine.</summary>
    [HarmonyPatch(typeof(ZNet), "Awake")]
    public static class KwPictureWake
    {
        [HarmonyPostfix]
        private static void Postfix(ZNet __instance)
        {
            try
            {
                KwPictureNet.Install(__instance);
            }
            catch (Exception e)
            {
                // Never out of ZNet.Awake: a throw there stops the network from starting.
                Log.Error($"Broadside pictures could not start: {e}");
            }
        }
    }
}
