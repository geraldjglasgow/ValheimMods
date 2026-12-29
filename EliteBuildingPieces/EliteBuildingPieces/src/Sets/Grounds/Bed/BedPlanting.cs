using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// Planting in a raised bed with the cultivator: aimed at a bed, a seed's ghost goes to the free place nearest the crosshair and
    /// is allowed there, where the game only knows tilled ground. Wards, forbidden places and the seed's biome are asked as the
    /// game does. For crops only: trees, bushes that need more room than a bed has, and vines stay as they were.
    /// </summary>
    public static class BedPlanting
    {
        private const float MostRoom = 1f;

        public static void Aim(Player player, GameObject ghost, Piece piece, bool flash)
        {
            if (!RaisedBed.Any || !piece.m_cultivatedGroundOnly || !ghost.TryGetComponent(out Plant plant) || plant.m_growRadius > MostRoom || plant.m_attachDistance > 0f)
                return;
            if (!player.PieceRayTest(out Vector3 point, out _, out _, out _, out _, false))
                return;
            RaisedBed bed = RaisedBed.Under(point);
            if (bed == null)
                return;
            bool free = bed.Free(point, out Vector3 place);
            ghost.SetActive(true);
            ghost.transform.SetPositionAndRotation(place, Quaternion.Euler(0f, player.m_placeRotationDegrees * player.m_placeRotation, 0f));
            GroundsGhost.Judge(player, Allowed(piece, place, free, flash));
        }

        private static Player.PlacementStatus Allowed(Piece piece, Vector3 place, bool free, bool flash)
        {
            if (Location.IsInsideNoBuildLocation(place))
                return Player.PlacementStatus.NoBuildZone;
            if (!PrivateArea.CheckAccess(place, 0f, flash))
                return Player.PlacementStatus.PrivateZone;
            if (piece.m_onlyInBiome != Heightmap.Biome.None && (Heightmap.FindBiome(place) & piece.m_onlyInBiome) == 0)
                return Player.PlacementStatus.WrongBiome;
            return free ? Player.PlacementStatus.Valid : Player.PlacementStatus.MoreSpace;
        }
    }
}
