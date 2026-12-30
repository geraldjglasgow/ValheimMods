using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.TurfHouses
{
    /// <summary>
    /// One side of a turf wall: x along it, y up from the piece's foot, z out of the wall's nominal face. It is laid in courses
    /// half a metre high, each a row of leaning sods (the next course leans the other way: the Icelandic klambra) under a
    /// strip of flat turf whose grass hangs over. What is laid is cut off by the side's planes: its ends, a gable's slope, a
    /// window.
    /// </summary>
    public sealed class SodFace
    {
        /// <summary>A course's height, and how much of it the leaning sods take.</summary>
        public const float Course = 0.5f, Sods = 0.4f;

        /// <summary>How far out of the nominal face the turf strips stand, and how deep the grooves between two sods go.</summary>
        public const float StripOut = 0.088f, Groove = -0.014f;

        /// <summary>How far the sods hang down over the ledge below them, or into what the piece stands on.</summary>
        public const float Hang = 0.03f;

        /// <summary>Where a strip sinks into the wall, behind its nominal face, and how far it falls to its front edge.</summary>
        public const float Root = -0.03f, Fall = 0.024f;

        // Tuck: how far the sods reach up behind the fringe above them, however short that is.
        private const float EarthEdge = 0.03f, Tuck = 0.048f;

        private readonly Shape s;
        private readonly Frame at;
        private readonly Saw[] cuts;

        public SodFace(Shape s, Frame at, params Saw[] cuts)
        {
            (this.s, this.at, this.cuts) = (s, at, cuts);
        }

        /// <summary>It is the wall's front (-z): x runs the other way.</summary>
        public bool Turned => at.X.x < 0f;

        /// <summary>The same side, cut off by more planes.</summary>
        public SodFace Within(params Saw[] more)
        {
            Saw[] all = new Saw[cuts.Length + more.Length];
            cuts.CopyTo(all, 0);
            more.CopyTo(all, cuts.Length);
            return new SodFace(s, at, all);
        }

        /// <summary>Lays a course's sods: each one's cut face, its grassy upper edge and its lower one, down into the groove.</summary>
        public void Lay(IEnumerable<Sod> row, int course)
        {
            foreach (Sod sod in row)
            {
                Vector3 At(bool right, float inset, bool top, bool groove = false) => new Vector3(sod.Edge(right, top) + (right ? -inset : inset),
                    course * Course + (top ? Sods + Tuck : -Hang), groove ? Groove : sod.Out(right, top));
                float left = sod.LeansRight ? sod.Grass : EarthEdge, right = sod.LeansRight ? EarthEdge : sod.Grass;
                Side(Turf.Earth, At(false, left, false), At(true, right, false), At(true, right, true), At(false, left, true));
                Side(sod.LeansRight ? Turf.Grass : Turf.Earth, At(false, 0f, false, true), At(false, left, false), At(false, left, true), At(false, 0f, true, true));
                Side(sod.LeansRight ? Turf.Earth : Turf.Grass, At(true, right, false), At(true, 0f, false, true), At(true, 0f, true, true), At(true, right, true));
            }
        }

        /// <summary>
        /// A strip of flat turf whose upper edge runs from a to b, sinking into the wall behind it: its ledge, the grass that
        /// hangs over in a ragged fringe, and the earth below that. Its ends stand upright whatever way it runs, the same on
        /// every piece, and are closed where asked.
        /// </summary>
        public void Strip(Vector2 a, Vector2 b, bool closeLeft, bool closeRight, float outward = StripOut)
        {
            int parts = Mathf.Max(1, Mathf.RoundToInt((b.x - a.x) / 0.5f));
            Vector3[] last = Section(a, a, b, outward, 0.055f);
            if (closeLeft)
                Flat(Turf.Grass, new Vector3(-1f, 0f, 0f), last);
            for (int i = 1; i <= parts; i++)
            {
                bool end = i == parts;
                Vector2 on = Vector2.Lerp(a, b, end ? 1f : (i + s.Vary(-0.28f, 0.28f)) / parts);
                Vector3[] next = Section(on, a, b, outward + (end ? 0f : s.Vary(0f, 0.03f)), end ? 0.055f : s.Vary(0.025f, 0.1f));
                Side(Turf.Grass, last[1], next[1], next[0], last[0]);
                Side(Turf.Grass, last[2], next[2], next[1], last[1]);
                Side(Turf.Earth, last[3], next[3], next[2], last[2]);
                last = next;
            }
            if (closeRight)
                Flat(Turf.Grass, new Vector3(1f, 0f, 0f), last);
        }

        // Across the strip at a point of its upper edge: behind above, the front edge, the fringe's end, behind below.
        private static Vector3[] Section(Vector2 on, Vector2 a, Vector2 b, float front, float fringe)
        {
            float steep = 1f / (b - a).normalized.x;
            return new[]
            {
                new Vector3(on.x, on.y, Root), new Vector3(on.x, on.y - Fall * steep, front - 0.01f),
                new Vector3(on.x, on.y - (Fall + fringe) * steep, front), new Vector3(on.x, on.y - (Course - Sods + 0.02f) * steep, Root),
            };
        }

        /// <summary>A flat face, its corners from the lower left round over the lower right.</summary>
        public void Side(Swatch look, params Vector3[] corners) => Flat(look, Vector3.Cross(corners[1] - corners[0], corners[3] - corners[0]), corners);

        /// <summary>A flat face with its corners in order round it, cut by the side's planes.</summary>
        public void Flat(Swatch look, Vector3 normal, params Vector3[] corners)
        {
            List<Vector3> kept = new List<Vector3>(corners);
            foreach (Saw cut in cuts)
                kept = Clip(kept, cut);
            if (kept.Count < 3)
                return;
            Vector3 n = normal.normalized;
            // Its picture from the side it faces most, so none is squeezed to a line.
            bool level = Mathf.Abs(n.y) >= Mathf.Max(Mathf.Abs(n.x), Mathf.Abs(n.z)), across = !level && Mathf.Abs(n.x) > Mathf.Abs(n.z);
            List<Vector2> map = kept.ConvertAll(p => look.At(level ? p.z : p.y, across ? p.z : p.x, Vector2.one, Vector2.zero));
            s.Part(look.Look).Polygon(kept.ConvertAll(at.Point), map, at.Way(n));
        }

        private static List<Vector3> Clip(List<Vector3> corners, Saw cut)
        {
            const float tiny = 1e-5f;
            List<Vector3> kept = new List<Vector3>();
            for (int i = 0; i < corners.Count; i++)
            {
                Vector3 a = corners[i], b = corners[(i + 1) % corners.Count];
                float da = Vector3.Dot(a - cut.At, cut.Off), db = Vector3.Dot(b - cut.At, cut.Off);
                if (da <= tiny)
                    kept.Add(a);
                if ((da > tiny && db < -tiny) || (da < -tiny && db > tiny))
                    kept.Add(a + (b - a) * (da / (da - db)));
            }
            return kept;
        }
    }
}
