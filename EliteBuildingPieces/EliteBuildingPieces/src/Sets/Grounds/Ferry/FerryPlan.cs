using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// A rope ferry as it would run between two posts. From each post toward the other it looks for the place where the raft's
    /// edge meets the water: there it lands (<see cref="Low"/>, <see cref="High"/>, metres from the first post to the raft's
    /// middle). Between the landings the water has to carry it and nothing may stand in its way.
    /// </summary>
    public sealed class FerryPlan : LinePlan
    {
        public const float Shortest = 10f, Longest = 80f, Noticed = 110f;

        // Water under the raft's edge where it lands and under all of it on the way, how far a post may stand from that, and over it.
        private const float Landing = 0.12f, Draught = 0.4f, Shore = 7f, Highest = 4f, Step = 0.5f, Least = 3f;
        private const float Sag = 0.03f, OverWater = 0.12f;
        private static readonly Collider[] found = new Collider[32];
        private static int solid;

        private readonly float water;

        public FerryPlan(LinePost from, LinePost to) : base(from, to)
        {
            water = ZoneSystem.instance.m_waterLevel;
            Why = Refused();
        }

        public float Low { get; private set; }
        public float High { get; private set; }

        public override string Prefab => LinePrefabs.Raft;

        public override (string Item, int Amount)[] Cost => CostOf(Run);

        /// <summary>The raft, and rope for so many metres of water.</summary>
        public static (string Item, int Amount)[] CostOf(float run) =>
            new[] { ("Wood", 20), ("Resin", 6), ("LeatherScraps", Mathf.CeilToInt(run * 0.3f)) };

        public override Vector3 Rope(float along) => Hang(From + Vector3.up * FerryPostShape.Tie, To + Vector3.up * FerryPostShape.Tie, along, water);

        /// <summary>A length of the ferry's rope between two points: it hangs through, but not into the water.</summary>
        public static Vector3 Hang(Vector3 a, Vector3 b, float along, float water)
        {
            Vector3 p = Vector3.Lerp(a, b, along);
            float sunk = p.y - 4f * Sag * Vector3.Distance(a, b) * along * (1f - along);
            p.y = Mathf.Max(sunk, Mathf.Min(p.y, water + OverWater));
            return p;
        }

        public override void Save(ZDO zdo) => FerryCourse.Begin(zdo, Low, High);

        private string Refused()
        {
            if (HungLine.From(To) != null)
                return Lang.Get("ebp_grounds_ferrypost_taken");
            if (Run > Longest)
                return Far(Run, Longest);
            if (Mathf.Max(From.y, To.y) - water > Highest || !Shored(From, Way, out float low) || !Shored(To, Way * -1f, out float high))
                return Lang.Get("ebp_grounds_ferrypost_dry");
            (Low, High) = (low, Run - high);
            if (High - Low < Least)
                return Lang.Get("ebp_grounds_ferrypost_narrow");
            if (!Deep())
                return Lang.Get("ebp_grounds_ferrypost_shallow");
            return Blocked() ? Lang.Get("ebp_grounds_ferrypost_blocked") : null;
        }

        // Where the raft lands before a post: metres from the post to its middle.
        private bool Shored(Vector3 post, Vector3 way, out float middle)
        {
            Vector3 aside = Vector3.Cross(Vector3.up, Way) * -RaftShape.RopeSide;
            for (float s = Step; s <= Shore; s += Step)
            {
                if (!Heightmap.GetHeight(post + aside + way * s, out float ground) || ground > water - Landing)
                    continue;
                middle = s + RaftShape.HalfLong;
                return true;
            }
            middle = 0f;
            return false;
        }

        // Water enough under the raft's middle and both its sides all the way.
        private bool Deep()
        {
            Vector3 right = Vector3.Cross(Vector3.up, Way);
            for (float s = Low; s <= High; s += 1f)
            {
                foreach (float side in new[] { 0f, -RaftShape.RopeSide, -2f * RaftShape.RopeSide })
                {
                    if (!Heightmap.GetHeight(From + Way * s + right * side, out float ground) || ground > water - Draught)
                        return false;
                }
            }
            return true;
        }

        // A rock, a tree or a building where the raft goes; the posts themselves do not count.
        private bool Blocked()
        {
            if (solid == 0)
                solid = LayerMask.GetMask("Default", "static_solid", "Default_small", "piece");
            Vector3 middle = From + Way * ((Low + High) * 0.5f) - Vector3.Cross(Vector3.up, Way) * RaftShape.RopeSide;
            middle.y = water + 0.75f;
            Vector3 half = new Vector3(RaftShape.HalfWide, 0.9f, (High - Low) * 0.5f + RaftShape.HalfLong);
            int count = Physics.OverlapBoxNonAlloc(middle, half, found, Turn, solid, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (found[i].GetComponentInParent<LinePost>() == null)
                    return true;
            }
            return false;
        }
    }
}
