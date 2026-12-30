using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.ShipRoofs
{
    /// <summary>
    /// The timbers a hull is built on: the keel along its top, ribs and stringers inside it, the gunwale that lies on the walls,
    /// the thwart that ties them, the stem at the ship's end. Each follows the hull's lines (<see cref="HullForm"/>).
    /// </summary>
    public sealed class HullFrame
    {
        /// <summary>How wide the keel is, and the underside of a thwart over the walls' tops.</summary>
        public const float KeelWide = 0.26f, Free = 0.32f;

        // The keel's depth and how much of it stands over the strakes; the ribs' width, depth and how far they are let into the planks.
        private const float KeelDeep = 0.34f, KeelOver = 0.06f, RibWide = 0.17f, RibDeep = 0.18f, Let = 0.02f;
        private const float Edge = 0.025f, Pace = 0.34f;

        private static readonly Vector3 right = new Vector3(1f, 0f, 0f), up = new Vector3(0f, 1f, 0f), ahead = new Vector3(0f, 0f, 1f);

        private readonly Hull hull;

        public HullFrame(Hull hull)
        {
            this.hull = hull;
        }

        private Shape S => hull.Shape;
        private Swatch Beam => hull.Wood.Beam;

        // Places along a stretch, close enough for its bend.
        private static IEnumerable<float> Paces(float from, float to)
        {
            int steps = to <= 0f ? 1 : Mathf.Max(1, Mathf.CeilToInt((to - from) / Pace));
            return Enumerable.Range(0, steps + 1).Select(i => Mathf.Lerp(from, to, (float)i / steps));
        }

        /// <summary>The keel on the ridge, and the keelson under it inside.</summary>
        public void Keel(float from, float to)
        {
            const int top = HullForm.Strakes;
            List<Station> keel = new List<Station>(), inner = new List<Station>();
            foreach (float past in Paces(from, to))
            {
                Vector3 at = HullForm.At(top, past), way = HullForm.Along(top, past), over = Vector3.Cross(new Vector3(0f, way.y, way.z), right).normalized;
                Vector3 middle = new Vector3(0f, at.y, at.z - hull.Start);
                keel.Add(new Station(middle + over * KeelOver, right, over, KeelWide, KeelDeep));
                // Short of the stem, through which it would show.
                if (past < HullForm.End(0) + Pace)
                    inner.Add(new Station(middle - over * 0.36f, right, over, 0.3f, 0.17f));
            }
            BentTimber.Lay(S, Beam, keel, 0.035f);
            BentTimber.Lay(S, Beam, inner, Edge);
        }

        /// <summary>A rib across the whole hull at this place, from gunwale to gunwale under the keel.</summary>
        public void Rib(float past)
        {
            List<Vector3> half = Enumerable.Range(0, HullForm.Strakes + 1).Select(line => Level(line, past)).ToList();
            half[0] = Vector3.Lerp(half[0], half[1], 0.15f);
            List<Vector3> path = half.Select(p => hull.Place(p, -1f)).Concat(Enumerable.Reverse(half).Select(p => hull.Place(p, 1f))).ToList();
            List<Station> rib = new List<Station>();
            for (int i = 0; i < path.Count; i++)
            {
                Vector3 before = path[Mathf.Max(i - 1, 0)], after = path[Mathf.Min(i + 1, path.Count - 1)];
                Vector3 outward = Vector3.Cross((after - before).normalized, ahead).normalized;
                outward = Vector3.Dot(outward, path[i] - new Vector3(0f, 0.6f, path[i].z)) < 0f ? outward * -1f : outward;
                rib.Add(new Station(path[i] - outward * (RibDeep * 0.5f - Let), ahead, outward, RibWide, RibDeep));
            }
            BentTimber.Lay(S, Beam, rib, Edge);
        }

        // A line of the hull in this upright plane.
        private static Vector3 Level(int line, float past)
        {
            Vector3 at = HullForm.At(line, past);
            return new Vector3(at.x, at.y, past);
        }

        /// <summary>
        /// The gunwale on either side: a timber on the wall that fills the way from its top to the lowest strake, and a rail along
        /// that strake's foot outside.
        /// </summary>
        public void Gunwale(float from, float to)
        {
            foreach (float side in new[] { 1f, -1f })
            {
                List<Station> sill = new List<Station>(), rail = new List<Station>();
                foreach (float past in Paces(from, to))
                {
                    Vector3 at = HullForm.At(0, past), way = HullForm.Along(0, past), over = HullForm.Up(0, past), out_ = Vector3.Cross(up, way).normalized;
                    at.y = Mathf.Max(0f, at.y - 0.02f);
                    sill.Add(new Station(hull.Place(at - out_ * 0.12f + up * 0.09f, side), Mirror(out_, side), up, 0.36f, 0.18f));
                    rail.Add(new Station(hull.Place(at + out_ * (Hull.Lap(0, past) + HullForm.Thick + 0.03f) + over * 0.1f, side), Mirror(out_, side), Mirror(over, side), 0.1f, 0.17f));
                }
                if (to >= HullForm.End(0))
                    Into(rail);
                BentTimber.Lay(S, Beam, sill, Edge);
                BentTimber.Lay(S, Beam, rail, Edge);
            }
        }

        // Goes on straight for a bit, so its end lies in the stem.
        private static void Into(List<Station> line)
        {
            Station last = line[line.Count - 1], before = line[line.Count - 2];
            line.Add(new Station(last.Middle + (last.Middle - before.Middle).normalized * 0.1f, last.Across, last.Through, last.Wide, last.Deep));
        }

        private static Vector3 Mirror(Vector3 way, float side) => new Vector3(way.x * side, way.y, way.z);

        /// <summary>A stringer over the ribs on either side, along this line of the hull.</summary>
        public void Stringer(int line, float from, float to)
        {
            foreach (float side in new[] { 1f, -1f })
            {
                List<Station> run = new List<Station>();
                foreach (float past in Paces(from, to))
                {
                    Vector3 out_ = HullForm.Out(line, past), over = Vector3.Cross(HullForm.Along(line, past), out_);
                    Vector3 at = HullForm.At(line, past) - out_ * (RibDeep + 0.02f);
                    run.Add(new Station(hull.Place(at, side), Mirror(over, side), Mirror(out_, side), 0.2f, 0.1f));
                }
                BentTimber.Lay(S, Beam, run, Edge);
            }
        }

        /// <summary>A thwart from gunwale to gunwale, on a block on either, with a knee up either side.</summary>
        public void Thwart(float past)
        {
            const float wide = 0.3f, high = 0.2f, reach = 3.165f;
            float z = past - hull.Start;
            // Its ends stay square: they lie in the planks, where taken off edges would show.
            BentTimber.Lay(S, Beam, new[] { reach, -reach }.Select(x => new Station(new Vector3(x, Free + high * 0.5f, z), ahead, up, wide, high)).ToList(), Edge);
            foreach (float side in new[] { 1f, -1f })
            {
                S.Box(Frame.At(2.99f * side, 0.25f, z), new Vector3(0.24f, 0.19f, 0.22f), Beam, 1, 0.015f);
                Vector2[] knee = { new Vector2(1.95f, 0.54f), new Vector2(2.58f, 0.64f), new Vector2(2.88f, 0.96f), new Vector2(2.7f, 1.46f) };
                List<Station> line = new List<Station>();
                for (int i = 0; i < knee.Length; i++)
                {
                    Vector2 way = (knee[Mathf.Min(i + 1, knee.Length - 1)] - knee[Mathf.Max(i - 1, 0)]).normalized;
                    float deep = i == 1 || i == 2 ? 0.2f : 0.08f;
                    line.Add(new Station(new Vector3(knee[i].x * side, knee[i].y, z), ahead, new Vector3(way.y * side, -way.x, 0f), 0.15f, deep));
                }
                BentTimber.Lay(S, Beam, line, Edge);
            }
        }

        /// <summary>
        /// The stem: from under the gunwales' ends up along the strakes' ends and on into an upright neck, on which a head sits.
        /// The keel runs into its back.
        /// </summary>
        public void Stem()
        {
            const float deep = 0.36f, wide = 0.28f, let = 0.13f;
            List<Vector3> path = new List<Vector3>();
            Vector3 foot = HullForm.At(0, 99f), next = HullForm.At(1, 99f);
            path.Add(foot + (foot - next) * 0.35f);
            path.AddRange(Enumerable.Range(0, HullForm.Strakes + 1).Select(line => HullForm.At(line, 99f)));
            path.Add(Neck + new Vector3(0f, -0.42f, -deep * 0.5f + let - 0.015f));
            path.Add(Neck + new Vector3(0f, 0f, -deep * 0.5f + let));
            List<Station> stem = new List<Station>();
            for (int i = 0; i < path.Count; i++)
            {
                Vector3 way = (path[Mathf.Min(i + 1, path.Count - 1)] - path[Mathf.Max(i - 1, 0)]).normalized, front = Vector3.Cross(right, way).normalized;
                front = front.z < 0f ? front * -1f : front;
                Vector3 at = new Vector3(0f, path[i].y, path[i].z - hull.Start);
                stem.Add(new Station(at + front * (deep * 0.5f - let), right, front, wide, deep));
            }
            BentTimber.Lay(S, Beam, stem, 0.04f);
        }

        /// <summary>The top of the stem's neck, past the gable: the middle of a head's block.</summary>
        public static readonly Vector3 Neck = new Vector3(0f, 4.62f, 4.5f);
    }
}
