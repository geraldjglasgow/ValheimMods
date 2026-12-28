using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Bootstrap;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Who a sea chest is locked to as a player locks it, on his own game: the chest's builder (himself, or for an admin the
    /// one who built it), the players aboard the chest's ship at that moment (on land, those within <see cref="Near"/> of it)
    /// and his party as it is then, when the Party mod is installed. The Party mod is found by its GUID and its public API
    /// (<c>Party.Api.PartyApi.GetMembers</c>) by reflection, once; without it, or once a call has thrown, there is no party.
    /// </summary>
    public static class KwCrewGather
    {
        public const float Near = 6f;

        private const string PartyGuid = "com.Party", PartyType = "Party.Api.PartyApi";
        private static bool bound;
        private static MethodInfo? members;

        public static KwCrewList For(Component chest, long builder, Player player)
        {
            KwCrewList crew = new KwCrewList();
            Player? his = builder != 0L ? Player.GetPlayer(builder) : null;
            if (builder != 0L && builder != player.GetPlayerID())
                crew.Add(builder, his != null ? his.GetPlayerName() : "its builder");
            crew.Add(player.GetPlayerID(), player.GetPlayerName());
            foreach (Player one in Here(chest))
                crew.Add(one.GetPlayerID(), one.GetPlayerName());
            Party(crew, player.GetPlayerID());
            return crew;
        }

        // The players the game counts aboard the chest's ship; on land, those near it.
        private static List<Player> Here(Component chest)
        {
            KwShipRiders? on = chest.TryGetComponent(out KwShipRider rider) ? rider.On : null;
            Ship? ship = on != null ? on.GetComponent<Ship>() : null;
            if (ship != null)
            {
                KwShipAboard.Prune(ship);
                return ship.m_players;
            }
            List<Player> near = new List<Player>();
            Player.GetPlayersInRange(chest.transform.position, Near, near);
            return near;
        }

        private static void Party(KwCrewList crew, long player)
        {
            if (!Bind())
                return;
            try
            {
                foreach (object member in (IEnumerable)members!.Invoke(null, new object[] { player }))
                {
                    Type kind = member.GetType();
                    if (kind.GetProperty("Id")?.GetValue(member) is long id)
                        crew.Add(id, kind.GetProperty("Name")?.GetValue(member) as string ?? "");
                }
            }
            catch (Exception e)
            {
                members = null;
                Log.Warn($"Broadside: the Party mod's members could not be read; sea chests lock without the party: {e.Message}");
            }
        }

        private static bool Bind()
        {
            if (!bound)
            {
                bound = true;
                if (Chainloader.PluginInfos.TryGetValue(PartyGuid, out BepInEx.PluginInfo party) && party.Instance != null)
                    members = party.Instance.GetType().Assembly.GetType(PartyType)?.GetMethod("GetMembers", new[] { typeof(long) });
            }
            return members != null;
        }
    }
}
