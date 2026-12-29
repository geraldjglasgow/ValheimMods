using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// Building a tree platform: aimed at a tree, its ghost goes round the trunk at the height aimed at; anywhere else it cannot be
    /// built. What the game had against the place before (a ward, a forbidden zone, a missing station) still counts.
    /// </summary>
    public static class TreeAim
    {
        // The trunk is measured again only when the crosshair has moved on it.
        private const float Moved = 0.03f;
        private static TreeBase tree;
        private static Vector3 aimed, middle;
        private static float radius;
        private static bool sound;

        public static void Aim(Player player, GameObject ghost, TreeDeck deck, Piece piece)
        {
            if (!ghost.activeSelf)
                return;
            if (!Tree(player, piece) || radius < deck.m_thinnest || radius > deck.m_thickest)
            {
                GroundsGhost.Judge(player, Player.PlacementStatus.Invalid);
                return;
            }
            ghost.transform.SetPositionAndRotation(middle, Quaternion.Euler(0f, player.m_placeRotationDegrees * player.m_placeRotation, 0f));
            deck.Fit(radius);
            Player.PlacementStatus status = player.m_placementStatus;
            // Those two were found where the ghost was before.
            if (status == Player.PlacementStatus.BlockedbyPlayer || status == Player.PlacementStatus.Invalid)
                status = Player.PlacementStatus.Valid;
            if (status == Player.PlacementStatus.Valid && player.CheckPlacementGhostVSPlayers())
                status = Player.PlacementStatus.BlockedbyPlayer;
            if (status == Player.PlacementStatus.Valid && !PrivateArea.CheckAccess(middle, 0f, false))
                status = Player.PlacementStatus.PrivateZone;
            GroundsGhost.Judge(player, status);
        }

        // The trunk under the crosshair, by the game's own ray and reach for building.
        private static bool Tree(Player player, Piece piece)
        {
            Transform eye = GameCamera.instance.transform;
            if (!Physics.Raycast(eye.position, eye.forward, out RaycastHit hit, 50f, player.m_placeRayMask)
                || Vector3.Distance(player.m_eye.position, hit.point) > player.m_maxPlaceDistance + piece.m_extraPlacementDistance)
                return false;
            TreeBase now = hit.collider.GetComponentInParent<TreeBase>();
            if (now == null)
                return false;
            if (now == tree && (hit.point - aimed).sqrMagnitude < Moved * Moved)
                return sound;
            (tree, aimed) = (now, hit.point);
            Vector3 way = new Vector3(eye.forward.x, 0f, eye.forward.z).normalized;
            return sound = way != Vector3.zero && Trunk.Behind(tree, hit.point, way, out middle, out radius);
        }
    }
}
