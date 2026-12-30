using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// The wood railing (<see cref="Railings"/>) going up a stair: beside a straight one, on either side, since it looks the
    /// same from both, or round the outer edge of a spiral one. Its rails and filling lie along the stair, its posts stand
    /// half a metre in from the ends like the level railing's, reaching down past the treads.
    /// </summary>
    public static class StairRails
    {
        // How far below what one walks on a post reaches, and how deep the rail is to walk into.
        private const float Down = 0.14f, Deep = 0.18f;

        /// <summary>How far from the newel a spiral stair's rail runs: just inside the round tower's wall.</summary>
        public const float Radius = 2.89f;

        private static readonly RailRun round = RailRun.Round(Radius);

        /// <summary>Beside a straight stair, rising toward +x, the pivot half way along at the height of its foot.</summary>
        public static void Straight(Shape s, Timber t)
        {
            Rail(s, t, RailRun.Stair);
            RailRun.Stair.Ends(s, Railings.Top);
        }

        /// <summary>Round a spiral stair that turns clockwise going up, on the same pivot and snap points as its section.</summary>
        public static void Spiral(Shape s, Timber t)
        {
            Rail(s, t, round);
            SpiralSnaps(s);
        }

        /// <summary>The snap points of the spiral stair's section, so the rail goes on exactly where its stair is.</summary>
        public static void SpiralSnaps(Shape s)
        {
            s.Snap("bottom", 0f, 0f, 0f);
            s.Snap("top", 0f, 1f, 0f);
            Vector3 start = TowerRing.At(0f, TowerRing.Inner, 0f), end = TowerRing.At(TowerRing.Section, TowerRing.Inner, 1f);
            s.Snap("edge", start.x, start.y, start.z);
            s.Snap("edge", end.x, end.y, end.z);
        }

        private static void Rail(Shape s, Timber t, RailRun run)
        {
            run.Lay(s, flat => Railings.Bars(flat, t));
            foreach (float along in new[] { -Railings.At, Railings.At })
                Post(s, t, run.Upright(along, -Down));
            run.Walls(s, Railings.Top, Railings.Hand, Deep);
        }

        private static void Post(Shape s, Timber t, Frame foot)
        {
            float high = Railings.Top + 0.1f + Down;
            if (t.Round)
                Railings.LogPost(s, foot.Origin, high - 0.04f);
            else
                Railings.Newel(s, t, foot, Railings.Stout(t), high, 0.58f - 0.02f + Down);
        }
    }
}
