using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>A rope ferry's post (<see cref="LinePost"/>): links to one across the water, and calls the raft.</summary>
    public sealed class FerryPost : LinePost
    {
        protected override string Word => "ebp_grounds_ferrypost";

        protected override string Alone => Lang.Format("ebp_grounds_ferrypost_alone", FerryPlan.Shortest, FerryPlan.Longest);

        protected override LinePlan PlanTo(LinePost other)
        {
            float run = Utils.DistanceXZ(transform.position, other.transform.position);
            return run >= FerryPlan.Shortest && run <= FerryPlan.Noticed ? new FerryPlan(this, other) : null;
        }

        /// <summary>What the copy of the game's pole gets: the ferry's use key, its place in the ground, no harm from wet.</summary>
        public static void Dress(GameObject post)
        {
            post.AddComponent<FerryPost>();
            Piece piece = post.GetComponent<Piece>();
            (piece.m_clipEverything, piece.m_extraPlacementDistance) = (true, 2);
            WearNTear wear = post.GetComponent<WearNTear>();
            (wear.m_noRoofWear, wear.m_autoCreateFragments) = (false, true);
        }
    }
}
