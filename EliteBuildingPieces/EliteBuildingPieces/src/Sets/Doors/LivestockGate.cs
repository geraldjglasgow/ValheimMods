using EliteBuildingPieces.Sets.Crossings;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// A gate that players walk through and nothing else does, with no key and no state. The barrier between its posts is a
    /// still collider on the pieces' layer, the same on every peer: creatures, carts and ridden animals run into it, and
    /// their paths are planned round it as round a fence. Players and creatures share one layer, so no layer could tell
    /// them apart; instead each player's game leaves its own player out of the barrier's collisions. That is enough on a
    /// dedicated server too: a character is moved only by the peer that owns it, a player by their own game, an animal by
    /// whoever has it, whose barrier is whole; on all other peers characters pass through every piece anyway. A ward that
    /// would keep a player from a door keeps them out here. The leaves swing before whoever walks through and fall shut
    /// behind them, worked out by each game from where the players are: nothing is saved or sent.
    /// </summary>
    public sealed class LivestockGate : MonoBehaviour
    {
        private const string Barrier = "barrier";
        private const float LookEvery = 0.2f, Near = 6f, Push = 0.95f, OpenAngle = 85f, Speed = 330f;

        private Collider barrier;
        private Transform left, right;
        private float angle, way;
        private bool close;

        /// <summary>On the prefab, once, on every peer: the collider between the posts gets its name.</summary>
        public static void Dress(GameObject piece)
        {
            foreach (BoxCollider box in piece.GetComponentsInChildren<BoxCollider>(true))
            {
                if (box.size.x > 1f)
                    box.name = Barrier;
            }
            piece.AddComponent<LivestockGate>();
        }

        private void Awake()
        {
            enabled = false;
            Transform between = transform.Find(Barrier);
            // Not the ghost in a builder's hands, nor a dedicated server: it moves no player and draws nothing.
            if (between == null || RopeBridge.Headless || !TryGetComponent(out ZNetView view) || view.GetZDO() == null)
                return;
            barrier = between.GetComponent<Collider>();
            left = transform.Find("left_side/" + LivestockShape.Left);
            right = transform.Find(LivestockShape.Right);
            InvokeRepeating(nameof(Look), Random.Range(0f, LookEvery), LookEvery);
        }

        // Asked again and again: the game's memory of an ignored pair ends whenever either collider was switched off.
        private void Look()
        {
            Player own = Player.m_localPlayer;
            if (own != null && Close(own))
                Physics.IgnoreCollision(own.GetCollider(), barrier, PrivateArea.CheckAccess(transform.position, 0f, false));
            close = false;
            foreach (Player player in Player.GetAllPlayers())
                close |= Close(player);
            enabled = close || angle != 0f;
        }

        private bool Close(Player player) => (player.transform.position - transform.position).sqrMagnitude < Near * Near;

        private void Update()
        {
            float pushed = close ? Pushed() : 0f;
            if (angle == 0f && pushed != 0f)
                way = pushed;
            angle = Mathf.MoveTowards(angle, pushed != 0f ? OpenAngle : 0f, (pushed != 0f ? Speed : Speed * 0.4f) * Time.deltaTime);
            Turn(angle * way);
            enabled = close || angle != 0f;
        }

        // The way (along z) that somebody pushes the leaves; 0 when nobody stands between them. A rider's mount does not pass.
        private float Pushed()
        {
            foreach (Player player in Player.GetAllPlayers())
            {
                Vector3 at = transform.InverseTransformPoint(player.transform.position);
                if (Mathf.Abs(at.z) < Push && Mathf.Abs(at.x) < LivestockShape.Inside && at.y > -2f && at.y < 0.4f && !player.IsAttached())
                    return at.z > 0f ? -1f : 1f;
            }
            return 0f;
        }

        // As the doors' leaves: positive opens toward +z.
        private void Turn(float degrees)
        {
            if (right != null)
                right.localRotation = Quaternion.Euler(0f, degrees, 0f);
            if (left != null)
                left.localRotation = Quaternion.Euler(0f, -degrees, 0f);
        }
    }
}
