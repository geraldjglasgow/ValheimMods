using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// Linking a lever, on the game of the player who does it: use the lever, then within a minute use the door it should open
    /// (or a portcullis' winch). That use links the door instead of opening it (<see cref="LeverDoorUse"/>). Only a door
    /// a player built, that this player may use, within reach of the lever.
    /// </summary>
    public static class LeverLink
    {
        /// <summary>Metres from the lever to its door.</summary>
        public const float Reach = 20f;

        private const float Patience = 60f;
        private static SecretLever waiting;
        private static float until;

        /// <summary>This lever waits for its door.</summary>
        public static bool Waits(SecretLever lever) => waiting != null && waiting == lever && Time.time < until;

        public static void Begin(SecretLever lever, Humanoid user)
        {
            (waiting, until) = (lever, Time.time + Patience);
            user.Message(MessageHud.MessageType.Center, Lang.Format("ebp_defences_lever_now", Reach));
        }

        public static void Stop() => waiting = null;

        /// <summary>The player used a door: true when that chose it for the waiting lever, and the door must not open.</summary>
        public static bool Take(Door door, Humanoid user)
        {
            if (!Waits(waiting) || user != Player.m_localPlayer)
                return false;
            Piece piece = door.GetComponentInParent<Piece>();
            // Not theirs to link: the door gives its own answer, which for a hidden one is none.
            if (piece == null || !piece.IsPlacedByPlayer() || !PrivateArea.CheckAccess(door.transform.position, 0f, false))
                return false;
            if (Vector3.Distance(door.transform.position, waiting.transform.position) > Reach)
            {
                user.Message(MessageHud.MessageType.Center, Lang.Format("ebp_defences_lever_far", Reach));
                return true;
            }
            waiting.Link(door);
            user.Message(MessageHud.MessageType.Center, Localization.instance.Localize(Lang.Format("ebp_defences_lever_linked", door.m_name)));
            Stop();
            return true;
        }
    }

    /// <summary>
    /// Who a lever shows itself to, by the hidden doors' rule: under a ward whoever it lets in, without one only its builder; but
    /// where there is no ward it works for anyone who tries it.
    /// </summary>
    public static class LeverAccess
    {
        public static bool Opens(SecretLever lever) => PrivateArea.CheckAccess(lever.transform.position, 0f, false);

        public static bool Knows(SecretLever lever)
        {
            Vector3 place = lever.transform.position;
            return Opens(lever) && (lever.Piece.IsCreator() || PrivateArea.m_allAreas.Exists(ward => ward.IsEnabled() && ward.IsInside(place, 0f)));
        }
    }
}
