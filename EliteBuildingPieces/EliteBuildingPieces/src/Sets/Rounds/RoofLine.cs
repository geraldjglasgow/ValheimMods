using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>
    /// A round roof's outline from its eave up to its point: metres from the tower's middle (x) and over the wall's top (y).
    /// Turned round the tower's middle it is the roof; tiles, planks and logs are laid out flat along it and put in their
    /// place by <see cref="At"/>.
    /// </summary>
    public sealed class RoofLine
    {
        private readonly Vector2[] points, outward;
        private readonly float[] runs;

        public RoofLine(params Vector2[] points)
        {
            this.points = points;
            int last = points.Length - 1;
            (runs, outward) = (new float[points.Length], new Vector2[points.Length]);
            for (int i = 1; i <= last; i++)
                runs[i] = runs[i - 1] + Vector2.Distance(points[i - 1], points[i]);
            for (int i = 0; i <= last; i++)
                outward[i] = (Away(Mathf.Max(0, i - 1)) + Away(Mathf.Min(last - 1, i))).normalized;
        }

        /// <summary>The pointed roof: 5 m up from a kick at the eave that throws the rain off the wall.</summary>
        public static readonly RoofLine Cone = new RoofLine(new Vector2(4.42f, 0.08f), new Vector2(3.7f, 0.6f), new Vector2(0f, 5f));

        /// <summary>The dome: a little higher than half a ball, on a cornice.</summary>
        public static readonly RoofLine Dome = Ball(4.16f, 4.1f, 0.24f, 7);

        private static RoofLine Ball(float wide, float high, float foot, int steps)
        {
            List<Vector2> points = new List<Vector2>();
            for (int i = 0; i <= steps; i++)
            {
                float a = 90f * i / steps * Mathf.Deg2Rad;
                points.Add(new Vector2(i == steps ? 0f : wide * Mathf.Cos(a), foot + high * Mathf.Sin(a)));
            }
            return new RoofLine(points.ToArray());
        }

        /// <summary>How far it is up the roof from the eave to the point, and where on the way it bends.</summary>
        public float Length => runs[runs.Length - 1];
        public IReadOnlyList<float> Bends => runs;

        /// <summary>The point's height over the wall.</summary>
        public float Top => points[points.Length - 1].y;

        // Which way a stretch of the line faces.
        private Vector2 Away(int stretch)
        {
            Vector2 way = points[stretch + 1] - points[stretch];
            return new Vector2(way.y, -way.x).normalized;
        }

        /// <summary>The roof's distance from the tower's middle this far up it.</summary>
        public float Radius(float along) => Place(along, out _).x;

        private Vector2 Place(float along, out Vector2 away)
        {
            int i = 0;
            while (i + 2 < runs.Length && along > runs[i + 1])
                i++;
            float share = (along - runs[i]) / (runs[i + 1] - runs[i]);
            away = Vector2.Lerp(outward[i], outward[i + 1], share).normalized;
            return Vector2.LerpUnclamped(points[i], points[i + 1], share);
        }

        /// <summary>A point of the roof round the tower's middle: degrees round, metres up from the eave, metres out of its face.</summary>
        public Vector3 At(float degrees, float along, float out_)
        {
            Vector2 p = Place(along, out Vector2 away) + away * out_;
            return TowerRing.At(degrees, p.x, p.y);
        }
    }
}
