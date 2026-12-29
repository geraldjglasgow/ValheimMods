using System.Collections.Generic;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// A zip line as it would hang from a post down to a lower one, and why it cannot: too far, too flat to slide or too steep,
    /// a post turned away from it, or something in the way of the rope or of the rider under it.
    /// </summary>
    public sealed class ZipPlan : LinePlan
    {
        public const float Shortest = 8f, Longest = 100f, Noticed = 130f;
        private const float Flattest = 4f, Steepest = 40f, MostTurned = 50f, Sag = 0.02f, ClearEnds = 1.6f;
        private static int solid;

        public ZipPlan(LinePost from, LinePost to) : base(from, to)
        {
            Why = Refused();
        }

        public override string Prefab => LinePrefabs.Zip;

        public override (string Item, int Amount)[] Cost => CostOf(Length);

        public static (string Item, int Amount)[] CostOf(float length) => new[] { ("LeatherScraps", Mathf.CeilToInt(length * 0.35f)) };

        public override Vector3 Rope(float along) => Hang(From, To, along);

        /// <summary>
        /// A point of the rope between two posts' feet, 0 at the upper and 1 at the lower. It sags, but never so far that it
        /// climbs again before the lower post.
        /// </summary>
        public static Vector3 Hang(Vector3 from, Vector3 to, float along)
        {
            Vector3 p = Vector3.Lerp(from, to, along);
            float sag = Mathf.Min(Sag * Vector3.Distance(from, to), (from.y - to.y) * 0.18f);
            p.y += ZipPostShape.Tie - 4f * sag * along * (1f - along);
            return p;
        }

        private string Refused()
        {
            if (Run > Longest)
                return Far(Run, Longest);
            float steep = Mathf.Atan2(From.y - To.y, Run) * Mathf.Rad2Deg;
            if (steep < Flattest)
                return Lang.Format("ebp_grounds_zippost_flat", Flattest);
            if (steep > Steepest)
                return Lang.Format("ebp_grounds_zippost_steep", Mathf.CeilToInt(steep), Steepest);
            if (Turned(Start) || Turned(End))
                return Lang.Get("ebp_grounds_zippost_turned");
            return Blocked() ? Lang.Get("ebp_grounds_zippost_blocked") : null;
        }

        // Its two sides are the same.
        private bool Turned(LinePost post) => Mathf.Abs(Vector3.Dot(post.transform.forward, Way)) < Mathf.Cos(MostTurned * Mathf.Deg2Rad);

        // Ground, rock, tree or building where the rope, the rider's middle or his feet go.
        private bool Blocked()
        {
            const int steps = 20;
            float edge = ClearEnds / Run;
            foreach (float under in new[] { 0f, 1.2f, ZipPostShape.Hang })
            {
                Vector3 last = Rope(edge) + Vector3.down * under;
                for (int i = 1; i <= steps; i++)
                {
                    Vector3 next = Rope(Mathf.Lerp(edge, 1f - edge, (float)i / steps)) + Vector3.down * under;
                    if (Physics.Linecast(last, next, Solid, QueryTriggerInteraction.Ignore))
                        return true;
                    last = next;
                }
            }
            return false;
        }

        /// <summary>What a rider would run into.</summary>
        public static int Solid => solid != 0 ? solid : solid = LayerMask.GetMask("Default", "static_solid", "Default_small", "piece", "terrain", "vehicle");

        /// <summary>The rope as a path of points, close enough together to look curved.</summary>
        public static List<Vector3> Path(Vector3 from, Vector3 to)
        {
            int steps = Mathf.Clamp(Mathf.CeilToInt(Vector3.Distance(from, to) / 3f), 6, 30);
            List<Vector3> path = new List<Vector3>(steps + 1);
            for (int i = 0; i <= steps; i++)
                path.Add(Hang(from, to, (float)i / steps));
            return path;
        }
    }
}
