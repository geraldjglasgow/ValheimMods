using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hidden
{
    /// <summary>
    /// The moving half of a hidden door: follows the state of the game's Door on the same piece (0 closed, 1 open towards +z,
    /// -1 towards -z, always away from the user) and carries the whole look and its collider with it, by a swing round
    /// one edge or by sinking back and sliding aside behind the wall. The game's Door does everything else. Runs on every
    /// peer, the dedicated server included, so creatures and players meet the same stone; switched off while it rests.
    /// While it is closed it has no body and is a wall like any other, to build on and to lean things against (the
    /// hammer looks through anything with a body, which would tell); while it moves or stands open it has one, as the
    /// game's door leaves do.
    /// </summary>
    public sealed class SecretLeaf : MonoBehaviour
    {
        private const float OpenAngle = 100f;
        private const float SinkShare = 0.35f;
        private static readonly Dictionary<Door, SecretLeaf> all = new Dictionary<Door, SecretLeaf>();

        public Transform m_leaf;

        /// <summary>Sinks back and slides aside; else it swings round its right edge.</summary>
        public bool m_slides;
        public float m_seconds = 1f;

        /// <summary>The leaf's two faces (z): it swings round the edge on the side it opens to, clear of the wall beside it.</summary>
        public float m_front, m_rear;

        /// <summary>How far a sliding leaf sinks back, and how far it slides.</summary>
        public float m_deep, m_wide;

        /// <summary>The name of what it looks like: what the piece itself is called once it is built (repairing it says it).</summary>
        public string m_disguise = "";

        private Door door;
        private Rigidbody body;
        private float at, target;
        private bool shown;

        private void Awake()
        {
            enabled = false;
            door = GetComponent<Door>();
            ZNetView view = GetComponent<ZNetView>();
            if (door == null || view == null || !view.IsValid())
                return;
            all[door] = this;
            GetComponent<Piece>().m_name = m_disguise;
        }

        private void OnDestroy()
        {
            if (!ReferenceEquals(door, null))
                all.Remove(door);
        }

        /// <summary>The hidden leaf of a built door, or false for any other door.</summary>
        public static bool Of(Door door, out SecretLeaf leaf) => all.TryGetValue(door, out leaf);

        public void Follow(int state)
        {
            target = Mathf.Clamp(state, -1, 1);
            if (!shown)
            {
                shown = true;
                Place(at = target);
            }
            enabled = at != target;
        }

        private void Update()
        {
            at = Mathf.MoveTowards(at, target, Time.deltaTime / m_seconds);
            Place(at);
            if (at == target)
                enabled = false;
        }

        private void Place(float open)
        {
            Loosen(open != 0f);
            if (m_slides)
                Slide(open);
            else
                Swing(open);
        }

        private void Slide(float open)
        {
            float way = Mathf.Abs(open);
            float back = Mathf.SmoothStep(0f, m_deep, way / SinkShare), aside = Mathf.SmoothStep(0f, m_wide, (way - SinkShare) / (1f - SinkShare));
            m_leaf.localPosition = new Vector3(-aside, 0f, Mathf.Sign(open) * back);
        }

        private void Swing(float open)
        {
            Quaternion turn = Quaternion.Euler(0f, OpenAngle * Mathf.SmoothStep(0f, 1f, Mathf.Abs(open)) * Mathf.Sign(open), 0f);
            Vector3 hinge = new Vector3(1f, 0f, open < 0f ? m_front : m_rear);
            m_leaf.localRotation = turn;
            m_leaf.localPosition = hinge - turn * hinge;
        }

        // A body still on its way out (closed and opened within a frame) refuses a second one: the next step tries again.
        private void Loosen(bool loose)
        {
            if (loose && body == null)
            {
                body = m_leaf.gameObject.AddComponent<Rigidbody>();
                if (body != null)
                    body.isKinematic = true;
            }
            else if (!loose && body != null)
            {
                Destroy(body);
                body = null;
            }
        }
    }
}