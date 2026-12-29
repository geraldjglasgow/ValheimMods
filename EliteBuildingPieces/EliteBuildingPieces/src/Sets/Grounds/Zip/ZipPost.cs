using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>A zip line's post (<see cref="LinePost"/>): links to a lower or a higher one, and starts the ride from the upper.</summary>
    public sealed class ZipPost : LinePost
    {
        protected override string Word => "ebp_grounds_zippost";

        protected override string Alone => HungLine.Reaches(transform.position) ? Lang.Get("ebp_grounds_zippost_end") : Lang.Format("ebp_grounds_zippost_alone", ZipPlan.Shortest, ZipPlan.Longest);

        // Always hung from the upper post to the lower, whichever is used. One that another line leaves already is no start.
        protected override LinePlan PlanTo(LinePost other)
        {
            float run = Utils.DistanceXZ(transform.position, other.transform.position);
            if (run < ZipPlan.Shortest || run > ZipPlan.Noticed)
                return null;
            bool down = other.transform.position.y <= transform.position.y;
            return down ? new ZipPlan(this, other) : HungLine.From(other.transform.position) == null ? new ZipPlan(other, this) : null;
        }

        /// <summary>What the copy of the game's pole gets: the line's use key, its place in the ground, no harm from rain.</summary>
        public static void Dress(GameObject post)
        {
            post.AddComponent<ZipPost>();
            post.GetComponent<Piece>().m_clipEverything = true;
            WearNTear wear = post.GetComponent<WearNTear>();
            (wear.m_noRoofWear, wear.m_autoCreateFragments) = (false, true);
        }
    }
}
