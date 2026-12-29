using UnityEngine;

namespace EliteBuildingPieces.Sets.Hidden
{
    /// <summary>
    /// Who a hidden door shows itself to. Under an enabled ward: whoever the ward lets in, and nobody else can use it or
    /// learn of it. Without a ward: only its builder is told, but it opens to anyone who tries. The game's own check
    /// (<see cref="PrivateArea.CheckAccess"/>) says yes both to the permitted and where there is no ward, so the wards
    /// are asked here, by the same rule: any one that covers the place and lets the player in is enough.
    /// </summary>
    public static class SecretAccess
    {
        /// <summary>The local player is told it is a door.</summary>
        public static bool Knows(Door door)
        {
            if (Warded(door.transform.position, out bool permitted))
                return permitted;
            Piece piece = door.GetComponentInParent<Piece>();
            return piece != null && piece.IsCreator();
        }

        /// <summary>The use key works for the local player.</summary>
        public static bool Opens(Door door) => !Warded(door.transform.position, out bool permitted) || permitted;

        private static bool Warded(Vector3 place, out bool permitted)
        {
            permitted = false;
            bool warded = false;
            foreach (PrivateArea ward in PrivateArea.m_allAreas)
            {
                if (!ward.IsEnabled() || !ward.IsInside(place, 0f))
                    continue;
                warded = true;
                if (ward.HaveLocalAccess())
                    return permitted = true;
            }
            return warded;
        }
    }
}