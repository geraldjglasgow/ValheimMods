using UnityEngine;

namespace EliteBuildingPieces.Sets.Hearthside
{
    /// <summary>
    /// The fireplace's draught: the smoke goes up the flue and leaves at the top of whatever chimney stands on it. A puff
    /// of the game's smoke is a ball 0.84 m across that is stopped by any piece, so it would never pass a flue; instead
    /// the game's own smoke spawner is set at a free vent of the last section, and everything after that is the game's:
    /// the puffs rise and gather under a roof, and the fire goes out when they gather round the spawner. With every
    /// vent walled in, the smoke comes back out into the room. Smoke is each player's own (never networked) and the pieces
    /// are everyone's, so every peer finds the same way out by itself.
    /// </summary>
    public sealed class Draught : MonoBehaviour
    {
        // As long as the game takes to let a puff out of the spawner's way: another vent then does not mean more smoke.
        private const float Interval = 1.5f;
        private const float Air = 0.25f;
        private const int Highest = 64;
        private static int solid;

        /// <summary>In front of the firebox: where the smoke goes when the flue is shut.</summary>
        public Vector3 m_room;

        private FlueSection flue;
        private Transform spawner;
        private int turn;

        private void Awake()
        {
            ZNetView view = GetComponent<ZNetView>();
            SmokeSpawner smoke = GetComponentInChildren<SmokeSpawner>(true);
            flue = GetComponent<FlueSection>();
            if (view == null || !view.IsValid() || smoke == null || flue == null)
                return;
            if (solid == 0)
                solid = LayerMask.GetMask("Default", "static_solid", "Default_small", "piece", "terrain");
            spawner = smoke.transform;
            InvokeRepeating(nameof(Draw), Random.Range(0f, Interval), Interval);
        }

        private void Draw() => spawner.position = Exit(Last());

        private FlueSection Last()
        {
            FlueSection last = flue;
            for (int i = 0; i < Highest; i++)
            {
                FlueSection next = last.Above();
                if (next == null)
                    break;
                last = next;
            }
            return last;
        }

        // The next free vent in turn, so a cap smokes on all its open sides.
        private Vector3 Exit(FlueSection last)
        {
            int count = last.m_vents.Length;
            for (int i = 1; i <= count; i++)
            {
                int vent = (turn + i) % count;
                Vector3 point = last.transform.TransformPoint(last.m_vents[vent]);
                // Nothing where the puff starts, nor between there and the open top (a floor lying on it).
                Vector3 mouth = last.m_top < 0f ? point : last.transform.TransformPoint(0f, last.m_top + 0.06f, 0f);
                if (Physics.CheckSphere(point, Air, solid, QueryTriggerInteraction.Ignore)
                    || Physics.CheckCapsule(mouth, point, 0.05f, solid, QueryTriggerInteraction.Ignore))
                    continue;
                turn = vent;
                return point;
            }
            return transform.TransformPoint(m_room);
        }
    }
}