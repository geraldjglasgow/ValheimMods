using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Garden
{
    /// <summary>
    /// Lays leaves the way the game's plants wear them: flat pictures, seen from both sides, many over each other. Each is a
    /// little cupped and shaded as part of the body it grows on, not as a flat card, so a wall of them looks soft and full.
    /// </summary>
    internal static class Leafage
    {
        // How much a card's edge is shaded as turned away from its middle, and every leaf as turned up to the sky.
        private const float Round = 0.55f, Sky = 0.3f;

        // How high the corners of an eight-sided card lie, in order round it (and, two further on, how far across).
        private static readonly float[] eight = { -1f, -0.42f, 0.42f, 1f, 1f, 0.42f, -0.42f, -1f };

        /// <summary>How the clumps of a row lie: how far apart, how big, how much they lean, how deep some sink in.</summary>
        public readonly struct Growth
        {
            public Growth(float step, float size, float lean, float sink)
            {
                (Step, Size, Lean, Sink) = (step, size, lean, sink);
            }

            public float Step { get; }
            public float Size { get; }
            public float Lean { get; }
            public float Sink { get; }
        }

        /// <summary>A row of clumps along a line on a plant's skin: the line gives a place and the way out of the plant, 0 to 1 along it.</summary>
        public static void Row(Shape s, Sprig sprig, Growth growth, float length, Func<float, (Vector3 At, Vector3 Out)> skin)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(length / growth.Step));
            for (int i = 0; i < count; i++)
            {
                (Vector3 at, Vector3 way) = skin((i + 0.5f + s.Vary(-0.3f, 0.3f)) / count);
                Frame frame = Facing(at - way * s.Vary(0f, growth.Sink), way).TurnZ(s.Vary(0f, 360f));
                frame = frame.TurnX(s.Vary(-growth.Lean, growth.Lean)).TurnY(s.Vary(-growth.Lean, growth.Lean));
                Card(s, sprig, frame, growth.Size * s.Vary(0.88f, 1.12f), 0.06f);
            }
        }

        /// <summary>One picture, its middle at the frame and raised by the cup, facing the frame's z, its top along y.</summary>
        public static void Card(Shape s, Sprig sprig, Frame at, float scale, float cup)
        {
            MeshPart part = s.Part(sprig.Look);
            Vector2 half = sprig.Size * (scale * 0.5f);
            Vector3 up = new Vector3(0f, Sky, 0f);
            int middle = part.Vertex(at.Point(new Vector3(0f, 0f, cup * scale)), at.Z + up, sprig.At(0.5f, 0.5f));
            int rim = sprig.Rounded ? 8 : 4;
            for (int i = 0; i < rim; i++)
            {
                (float x, float y) = sprig.Rounded ? (eight[(i + 2) % 8], eight[i]) : (i == 1 || i == 2 ? 1f : -1f, i >= 2 ? 1f : -1f);
                Vector3 shaded = at.Z + (at.X * x + at.Y * y) * Round + up;
                part.Vertex(at.Point(new Vector3(x * half.x, y * half.y, 0f)), shaded, sprig.At(x * 0.5f + 0.5f, y * 0.5f + 0.5f));
            }
            for (int i = 0; i < rim; i++)
                part.Triangle(middle, middle + 1 + i, middle + 1 + (i + 1) % rim);
        }

        /// <summary>One flat picture of a size of its own, its length along the frame's x, facing z.</summary>
        public static void Strip(Shape s, Sprig sprig, Frame at, Vector2 size)
        {
            MeshPart part = s.Part(sprig.Look);
            Vector3[] corners = new Vector3[4];
            Vector2[] map = new Vector2[4];
            for (int i = 0; i < 4; i++)
            {
                float x = i == 1 || i == 2 ? 1f : 0f, y = i >= 2 ? 1f : 0f;
                corners[i] = at.Point(new Vector3((x - 0.5f) * size.x, (y - 0.5f) * size.y, 0f));
                map[i] = sprig.At(x, y);
            }
            part.Polygon(corners, map, at.Z);
        }

        /// <summary>A frame looking a way: z along it, y as near up as it goes (toward +z where it looks up or down).</summary>
        public static Frame Facing(Vector3 at, Vector3 way)
        {
            Vector3 z = way.normalized, up = Mathf.Abs(z.y) < 0.95f ? new Vector3(0f, 1f, 0f) : new Vector3(0f, 0f, 1f);
            Vector3 x = Vector3.Cross(up, z).normalized;
            return new Frame(at, x, Vector3.Cross(z, x), z);
        }
    }
}
