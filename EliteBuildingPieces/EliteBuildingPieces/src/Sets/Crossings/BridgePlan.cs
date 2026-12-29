using System.Collections.Generic;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// A bridge as it would hang between two posts, and why it cannot (<see cref="Why"/>): too far, too steep to walk, the
    /// posts turned away from each other, a bridge already on that side of one, or something in the way. Worked out on the
    /// looking player's game only.
    /// </summary>
    public sealed class BridgePlan
    {
        public const float Shortest = 3f, Longest = 30f, Steepest = 30f, MostTurned = 35f;

        // Posts farther than this are not meant for each other: they are not even mentioned.
        private const float Noticed = 60f;
        private const float ClearHeight = 0.6f, ClearEnds = 1f;
        private static int solid;

        private BridgePlan(Vector3 from, Vector3 to, BridgePost start, BridgePost end)
        {
            Vector3 way = new Vector3(to.x - from.x, 0f, to.z - from.z);
            (Middle, Turn) = ((from + to) * 0.5f, Quaternion.LookRotation(way));
            float yaw = Turn.eulerAngles.y;
            Spec = new BridgeSpec(way.magnitude, to.y - from.y, Off(yaw, start), Off(yaw, end), Seed(Middle));
            (From, To) = (from, to);
            Why = Refused(way);
        }

        public BridgeSpec Spec { get; }

        /// <summary>Where the bridge's own frame stands: midway between the posts, facing from the first to the second.</summary>
        public Vector3 Middle { get; }
        public Quaternion Turn { get; }
        public Vector3 From { get; }
        public Vector3 To { get; }

        /// <summary>Why it cannot hang, in the player's words; null when it can.</summary>
        public string Why { get; }

        /// <summary>The bridges that could hang from a post: those that can first, the nearest and best facing of each before the others.</summary>
        public static List<BridgePlan> For(BridgePost post)
        {
            List<BridgePlan> plans = new List<BridgePlan>();
            Vector3 from = post.transform.position;
            foreach (BridgePost other in BridgePost.Loaded)
            {
                Vector3 to = other.transform.position;
                float run = Utils.DistanceXZ(from, to);
                if (other != post && run >= Shortest && run <= Noticed)
                    plans.Add(new BridgePlan(from, to, post, other));
            }
            plans.Sort((a, b) => a.Rank.CompareTo(b.Rank));
            return plans;
        }

        private float Rank => Spec.Length * (1f + (Mathf.Abs(Spec.TurnA) + Mathf.Abs(Spec.TurnB)) / 45f) + (Why != null ? 1000f : 0f);

        /// <summary>A point of the bridge in the world (see <see cref="BridgeSpec.At"/>).</summary>
        public Vector3 World(Vector3 local) => Middle + Turn * local;

        // How far a post is turned from square to the bridge; its two sides are the same.
        private static float Off(float yaw, BridgePost post)
        {
            float off = Mathf.DeltaAngle(yaw, post.transform.eulerAngles.y);
            return off > 90f ? off - 180f : off < -90f ? off + 180f : off;
        }

        private static int Seed(Vector3 at) => (Mathf.RoundToInt(at.x * 10f) * 73856093 ^ Mathf.RoundToInt(at.z * 10f) * 19349663) & 0xFFFFFF;

        private string Refused(Vector3 way)
        {
            if (RopeBridge.Leaves(From, way) || RopeBridge.Leaves(To, way * -1f))
                return Lang.Get("ebp_crossings_taken");
            if (Spec.Length > Longest)
                return Lang.Format("ebp_crossings_far", Mathf.CeilToInt(Spec.Length), Longest);
            if (Mathf.Abs(Spec.TurnA) > MostTurned || Mathf.Abs(Spec.TurnB) > MostTurned)
                return Lang.Get("ebp_crossings_turned");
            if (Spec.Steep > Steepest)
                return Lang.Format("ebp_crossings_steep", Mathf.CeilToInt(Spec.Steep), Steepest);
            return Blocked() ? Lang.Get("ebp_crossings_blocked") : null;
        }

        // Ground, rock or a building where a walker's knees would be, between the posts.
        private bool Blocked()
        {
            if (solid == 0)
                solid = LayerMask.GetMask("Default", "static_solid", "Default_small", "piece", "terrain");
            const int steps = 12;
            float edge = ClearEnds / Spec.Run;
            Vector3 last = World(Spec.At(edge, 0f, BridgeShape.Deck + ClearHeight));
            for (int i = 1; i <= steps; i++)
            {
                Vector3 next = World(Spec.At(Mathf.Lerp(edge, 1f - edge, (float)i / steps), 0f, BridgeShape.Deck + ClearHeight));
                if (Physics.Linecast(last, next, solid, QueryTriggerInteraction.Ignore))
                    return true;
                last = next;
            }
            return false;
        }
    }
}
