using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.LogHouse
{
    /// <summary>
    /// Where a log ends along its length, and how far that moves for each metre up the log: 0 is a square cut, anything
    /// else a slant (a gable's logs under the roof).
    /// </summary>
    public readonly struct Cut
    {
        public Cut(float at, float perUp = 0f)
        {
            (At, PerUp) = (at, perUp);
        }

        public float At { get; }
        public float PerUp { get; }

        public float Along(float up) => At + up * PerUp;

        public static implicit operator Cut(float at) => new Cut(at);
    }

    /// <summary>
    /// Whole core wood logs with the eight-sided oval section of the game's log beams, so a course runs on into a log beam
    /// or the next piece without a step. Generated rather than borrowed because the game's mesh cannot be cut on the slant
    /// or shortened without squeezing its bark. Laid along the frame's x.
    /// </summary>
    public static class Logs
    {
        /// <summary>How high one course of a log wall is: a log beam's height between its snap points.</summary>
        public const float Course = 0.5f;

        // Once round the log from its underside, where the bark's seam is out of sight: through the wall (x) and up (y).
        private static readonly Vector2[] Oval =
        {
            new Vector2(0f, -0.259f), new Vector2(0.163f, -0.188f), new Vector2(0.275f, 0f), new Vector2(0.163f, 0.188f),
            new Vector2(0f, 0.259f), new Vector2(-0.163f, 0.188f), new Vector2(-0.275f, 0f), new Vector2(-0.163f, -0.188f),
        };

        private const float Wide = 0.55f, High = 0.518f;

        /// <summary>
        /// One log, thick times as thick as a log beam. Its middle bulges a little (its ends never do: they have to meet
        /// the next piece's).
        /// </summary>
        public static void Lay(Shape s, Frame at, Cut from, Cut to, float thick = 1f, float bulge = 0.03f)
        {
            Bark(s, at, from, to, thick, bulge);
            End(s, at, from, -1f, thick);
            End(s, at, to, 1f, thick);
        }

        /// <summary>A log from a to b.</summary>
        public static void Between(Shape s, Vector3 a, Vector3 b, float thick)
        {
            Vector3 x = (b - a).normalized;
            Vector3 z = Vector3.Cross(x, Mathf.Abs(x.y) < 0.9f ? new Vector3(0f, 1f, 0f) : new Vector3(0f, 0f, 1f)).normalized;
            Lay(s, new Frame(a, x, Vector3.Cross(z, x), z), 0f, Vector3.Distance(a, b), thick);
        }

        private static void Bark(Shape s, Frame at, Cut from, Cut to, float thick, float bulge)
        {
            MeshPart part = s.Part(Looks.Log);
            float low = Mathf.Min(from.Along(-High * 0.5f * thick), from.Along(High * 0.5f * thick));
            float high = Mathf.Max(to.Along(-High * 0.5f * thick), to.Along(High * 0.5f * thick));
            Vector2 size = new Vector2(high - low, 100f), place = new Vector2(Swatches.Bark.Place(size.x, 0f, s.Random).x, 0f);
            float swell = 1f + s.Vary(-bulge, bulge), lean = s.Vary(-bulge, bulge) * 0.4f;
            int first = part.Points.Count, turn = s.Random.Next(2) * Oval.Length / 2;
            bool back = s.Random.Next(2) == 0;
            for (int ring = 0; ring < 3; ring++)
            {
                for (int i = 0; i <= Oval.Length; i++)
                {
                    Vector2 way = Oval[(i + turn) % Oval.Length], p = way * thick * (ring == 1 ? swell : 1f);
                    float x = Mathf.Lerp(from.Along(way.y * thick), to.Along(way.y * thick), ring * 0.5f);
                    Vector2 uv = Swatches.Bark.At(back ? high - x : x - low, i * 100f / Oval.Length, size, place);
                    part.Vertex(at.Point(new Vector3(x, p.y, p.x + (ring == 1 ? lean : 0f))), at.Way(new Vector3(0f, way.y, way.x)), uv);
                }
            }
            Skin(part, first, 3, Oval.Length + 1);
        }

        /// <summary>Joins rows of corners, each row laid after the one before.</summary>
        internal static void Skin(MeshPart part, int first, int rows, int perRow)
        {
            for (int row = 0; row + 1 < rows; row++)
            {
                for (int i = 0; i + 1 < perRow; i++)
                {
                    int a = first + row * perRow + i, c = a + perRow;
                    part.Triangle(a, a + 1, c + 1);
                    part.Triangle(a, c + 1, c);
                }
            }
        }

        // A square end is dressed like the game's: its rim taken off, its heart standing out. A slanted one is sawn flat.
        private static void End(Shape s, Frame at, Cut cut, float way, float thick)
        {
            MeshPart part = s.Part(Looks.Log);
            Vector3 facing = at.Way(new Vector3(way, -way * cut.PerUp, 0f).normalized);
            if (cut.PerUp != 0f)
            {
                part.Polygon(Array.ConvertAll(Oval, p => At(at, cut, p * thick, 0f)), Array.ConvertAll(Oval, p => Rings(p)), facing);
                return;
            }
            int first = part.Points.Count, n = Oval.Length;
            foreach (float share in new[] { 1f, 0.85f })
            {
                foreach (Vector2 p in Oval)
                    part.Vertex(At(at, cut, p * thick * share, way * (1f - share) * 0.16f * thick), facing + at.Way(new Vector3(0f, p.y, p.x)) * 2f, Rings(p * share));
            }
            int heart = part.Vertex(At(at, cut, Vector2.zero, way * 0.09f * thick), facing, Rings(Vector2.zero));
            for (int i = 0; i < n; i++)
            {
                int next = (i + 1) % n;
                part.Triangle(first + i, first + next, first + n + next);
                part.Triangle(first + i, first + n + next, first + n + i);
                part.Triangle(first + n + i, first + n + next, heart);
            }
        }

        private static Vector3 At(Frame at, Cut cut, Vector2 p, float out_) => at.Point(new Vector3(cut.Along(p.y) + out_, p.y, p.x));

        // The sawn end's rings: a point of the section in the picture of a log's end.
        private static Vector2 Rings(Vector2 p) =>
            Swatches.LogEnd.At(p.x / Wide + 0.5f, p.y / High + 0.5f, Vector2.one, Vector2.zero);
    }
}
