using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The ladder under a trapdoor: the use key takes a player up through the open hatch or down beside the ladder, at once,
    /// as the game's ship ladders do. While the hatch is shut the key opens it, by the game's Door and its ward check, so
    /// nobody climbs through a shut hatch. Only the user's own character moves, which that player owns; nothing is saved
    /// or sent. The ladder hangs 2 m down and can be reached from a floor 4 m under the hatch.
    /// </summary>
    public sealed class HatchLadder : MonoBehaviour, Hoverable, Interactable
    {
        private const float Reach = 2.4f;

        // In the piece's frame: on the floor in front of the hole, as near it as one can stand (there may be a wall behind), and
        // under the hole.
        private static readonly Vector3 above = new Vector3(0f, 0.12f, -0.5f), below = new Vector3(0f, Trapdoor.LadderFoot, 0.3f);
        private static int solid;

        private Door door;

        private void Awake() => door = GetComponentInParent<Door>();

        private Transform Piece => door.transform;

        private bool Open => door.m_nview != null && door.m_nview.IsValid() && door.m_nview.GetZDO().GetInt(ZDOVars.s_state) != 0;

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (door == null || hold || user == null || !Within(user.transform.position))
                return false;
            if (!Open)
                return door.Interact(user, false, alt);
            bool down = Piece.InverseTransformPoint(user.transform.position).y > -0.4f;
            Move(user, down ? Landing() : Piece.TransformPoint(above));
            return false;
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;

        // Straight down through the hole to the first thing to stand on, no further than the ladder goes.
        private Vector3 Landing()
        {
            if (solid == 0)
                solid = LayerMask.GetMask("Default", "static_solid", "Default_small", "piece", "terrain", "vehicle");
            Vector3 from = Piece.TransformPoint(new Vector3(below.x, -0.15f, below.z)), to = Piece.TransformPoint(below);
            if (Physics.Raycast(from, Vector3.down, out RaycastHit hit, from.y - to.y, solid, QueryTriggerInteraction.Ignore))
                to.y = hit.point.y + 0.05f;
            return to;
        }

        private static void Move(Humanoid user, Vector3 to)
        {
            user.transform.position = to;
            user.m_body.linearVelocity = Vector3.zero;
            Physics.SyncTransforms();
        }

        // From the user's feet to the nearest point of the ladder.
        private bool Within(Vector3 feet)
        {
            Vector3 local = transform.InverseTransformPoint(feet);
            local.y -= Mathf.Clamp(local.y, Trapdoor.LadderFoot, 0f);
            return local.sqrMagnitude < Reach * Reach;
        }

        public string GetHoverText()
        {
            if (door == null)
                return "";
            if (!Open)
                return door.GetHoverText();
            if (Player.m_localPlayer == null || !Within(Player.m_localPlayer.transform.position))
                return Localization.instance.Localize("<color=#888888>$piece_toofar</color>");
            return Localization.instance.Localize(GetHoverName() + "\n[<color=yellow><b>$KEY_Use</b></color>] ") + Lang.Get("ebp_doors_climb");
        }

        public string GetHoverName() => Lang.Get("ebp_doors_ladder");

        public float GetHoverOffset() => 0f;
    }
}
