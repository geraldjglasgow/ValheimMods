using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Monuments
{
    /// <summary>
    /// The carved serpent that frames a runestone's words: a raised band along a path on the stone's face, a head at its
    /// start, narrowing to a tail, with runes in red pigment along its back. The face's frame: x across, y up it, out of
    /// the stone toward -z.
    /// </summary>
    public sealed class Serpent
    {
        // Straight strokes in a cell of width 1 and height 1: from x, y to x, y.
        private static readonly Dictionary<char, float[]> Runes = new Dictionary<char, float[]>
        {
            ['a'] = new[] { 0.3f, 0f, 0.3f, 1f, 0.3f, 1f, 0.8f, 0.72f, 0.3f, 0.68f, 0.8f, 0.4f },
            ['i'] = new[] { 0.5f, 0f, 0.5f, 1f },
            ['n'] = new[] { 0.5f, 0f, 0.5f, 1f, 0.15f, 0.68f, 0.85f, 0.38f },
            ['r'] = new[] { 0.2f, 0f, 0.2f, 1f, 0.2f, 1f, 0.75f, 0.75f, 0.75f, 0.75f, 0.2f, 0.5f, 0.2f, 0.5f, 0.85f, 0f },
            ['s'] = new[] { 0.75f, 1f, 0.25f, 0.66f, 0.25f, 0.66f, 0.75f, 0.36f, 0.75f, 0.36f, 0.25f, 0f },
            ['t'] = new[] { 0.5f, 0f, 0.5f, 1f, 0.1f, 0.66f, 0.5f, 1f, 0.5f, 1f, 0.9f, 0.66f },
            ['u'] = new[] { 0.2f, 0f, 0.2f, 1f, 0.2f, 1f, 0.8f, 0.7f, 0.8f, 0.7f, 0.8f, 0f },
            ['b'] = new[] { 0.2f, 0f, 0.2f, 1f, 0.2f, 1f, 0.75f, 0.75f, 0.75f, 0.75f, 0.2f, 0.5f, 0.2f, 0.5f, 0.75f, 0.25f, 0.75f, 0.25f, 0.2f, 0f },
            ['k'] = new[] { 0.2f, 0f, 0.2f, 1f, 0.2f, 0.45f, 0.8f, 0.9f },
        };

        private readonly Shape shape;
        private readonly Frame face;
        private readonly List<Vector2> path = new List<Vector2>();
        private readonly List<float> run = new List<float>();
        private readonly float half, relief;

        /// <summary>A band through these points (rounded between them), this wide and standing this far out of the face.</summary>
        public Serpent(Shape shape, Frame face, Vector2[] points, float width, float relief)
        {
            (this.shape, this.face, half, this.relief) = (shape, face, width * 0.5f, relief);
            foreach (Vector3 p in Sculpt.Through(Array.ConvertAll(points, p => new Vector3(p.x, p.y, 0f)), 5))
                path.Add(new Vector2(p.x, p.y));
            run.Add(0f);
            for (int i = 1; i < path.Count; i++)
                run.Add(run[i - 1] + Vector2.Distance(path[i - 1], path[i]));
        }

        private float Length => run[run.Count - 1];


        // The band keeps its width but for the last part, the tail.
        private float Half(float at) => half * Mathf.Clamp01(0.12f + (Length - at) / (half * 9f));

        /// <summary>The raised band: its back and its two slanting sides.</summary>
        public void Carve(Swatch swatch)
        {
            const float slant = 0.35f;
            Strip(swatch, h => h, 0.01f, h => h * (1f - slant), -relief, n => new Vector3(n.x, n.y, -0.8f));
            Strip(swatch, h => h * (1f - slant), -relief, h => h * (slant - 1f), -relief, _ => new Vector3(0f, 0f, -1f));
            Strip(swatch, h => h * (slant - 1f), -relief, h => -h, 0.01f, n => new Vector3(-n.x, -n.y, -0.8f));
            Head(swatch);
        }

        // One long side of the band: from one offset across it and height to another.
        private void Strip(Swatch swatch, Func<float, float> from, float fromZ, Func<float, float> to, float toZ, Func<Vector2, Vector3> normal)
        {
            MeshPart part = shape.Part(swatch.Look);
            int first = part.Points.Count;
            for (int i = 0; i < path.Count; i++)
            {
                Vector2 left = Left(i), a = path[i] + left * from(Half(run[i])), b = path[i] + left * to(Half(run[i]));
                Vector3 way = face.Way(normal(left));
                part.Vertex(face.Point(new Vector3(a.x, a.y, fromZ)), way, Map(swatch, a));
                part.Vertex(face.Point(new Vector3(b.x, b.y, toZ)), way, Map(swatch, b));
            }
            for (int i = first; i + 3 < part.Points.Count; i += 2)
            {
                part.Triangle(i, i + 1, i + 3);
                part.Triangle(i, i + 3, i + 2);
            }
        }

        // The rock's own picture straight through the band, as in stone cut from the face.
        private static Vector2 Map(Swatch swatch, Vector2 p) => swatch.At(p.y, p.x + 0.8f, new Vector2(3f, 1.6f), Vector2.zero);

        private Vector2 Left(int i)
        {
            Vector2 way = (path[Math.Min(i + 1, path.Count - 1)] - path[Math.Max(i - 1, 0)]).normalized;
            return new Vector2(-way.y, way.x);
        }

        // A blunt wedge at the start of the band, looking back along it, with a red eye.
        private void Head(Swatch swatch)
        {
            Vector2 left = Left(0), way = new Vector2(-left.y, left.x);
            Frame at = new Frame(face.Point(new Vector3(path[0].x, path[0].y, 0f)), face.Way(new Vector3(way.x, way.y, 0f)),
                face.Way(new Vector3(left.x, left.y, 0f)), face.Z);
            Vector3 size = new Vector3(half * 4.6f, half * 3.4f, relief * 2f + 0.02f);
            Solid head = Solid.Box(new Vector3(-half * 1.2f, -size.y * 0.5f, -relief * 1.5f), new Vector3(half * 3.4f, size.y * 0.5f, 0.01f));
            foreach (float side in new[] { -1f, 1f })
            {
                head.Cut(new Vector3(half * 1.2f, side * size.y * 0.5f, 0f), new Vector3(0.55f, side, 0f));
                head.Cut(new Vector3(-half * 0.2f, side * size.y * 0.5f, 0f), new Vector3(-0.6f, side, 0f));
                head.Cut(new Vector3(0f, side * (size.y * 0.5f - half * 0.3f), -relief * 1.5f), new Vector3(0f, side, -0.9f));
            }
            head.Cut(new Vector3(half * 3f, 0f, -relief * 1.5f), new Vector3(1f, 0f, -0.9f));
            shape.Add(head, at, swatch, 0);
            Stroke(at, new Vector2(half * 0.9f, half * 0.55f), new Vector2(half * 1.6f, half * 0.35f), half * 0.4f, relief * 1.5f + 0.003f);
        }

        /// <summary>These words in runes along the band, over and over, their feet toward the words they frame.</summary>
        public void Write(string words)
        {
            float tall = half * 1.02f, wide = tall * 0.72f, end = Length - half * 10f;
            int letter = 0;
            for (float at = half * 2.6f; at < end; at += wide * 1.25f, letter++)
            {
                if (!Runes.TryGetValue(words[letter % words.Length], out float[] strokes))
                    continue;
                (Vector2 middle, Vector2 left) = At(at);
                Frame cell = new Frame(face.Point(new Vector3(middle.x, middle.y, 0f)), face.Way(new Vector3(left.y, -left.x, 0f)),
                    face.Way(new Vector3(left.x, left.y, 0f)), face.Z);
                for (int i = 0; i + 3 < strokes.Length; i += 4)
                {
                    Stroke(cell, new Vector2((strokes[i] - 0.5f) * wide, (strokes[i + 1] - 0.5f) * tall),
                        new Vector2((strokes[i + 2] - 0.5f) * wide, (strokes[i + 3] - 0.5f) * tall), half * 0.17f, relief + 0.003f);
                }
            }
        }

        private (Vector2 Point, Vector2 Left) At(float along)
        {
            int i = run.FindIndex(r => r > along);
            float t = (along - run[i - 1]) / (run[i] - run[i - 1]);
            return (Vector2.Lerp(path[i - 1], path[i], t), Vector2.Lerp(Left(i - 1), Left(i), t).normalized);
        }

        // A flat stroke of pigment just above the band.
        private void Stroke(Frame at, Vector2 a, Vector2 b, float wide, float height)
        {
            Vector2 way = (b - a).normalized * (wide * 0.5f), side = new Vector2(-way.y, way.x);
            Vector2[] corners = { a - way - side, b + way - side, b + way + side, a - way + side };
            Vector2 size = new Vector2(Vector2.Distance(a, b) + wide, wide), place = Rock.Pigment.Place(size.x, size.y, shape.Random);
            Vector2[] map = { default, new Vector2(size.x, 0f), size, new Vector2(0f, size.y) };
            shape.Part(Rock.Pigment.Look).Polygon(Array.ConvertAll(corners, c => at.Point(new Vector3(c.x, c.y, -height))),
                Array.ConvertAll(map, m => Rock.Pigment.At(m.x, m.y, size, place)), at.Way(new Vector3(0f, 0f, -1f)));
        }
    }
}
