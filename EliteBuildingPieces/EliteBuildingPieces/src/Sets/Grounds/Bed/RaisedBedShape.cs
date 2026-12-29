using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// The raised bed in any wood: a frame 2 m square of two boards a side (core wood: logs) between corner posts, filled with
    /// soil that lies in four low hills, one for each crop (<see cref="Slots"/>). Its origin is on the floor in the middle.
    /// </summary>
    public static class RaisedBedShape
    {
        /// <summary>The height a crop stands at on its hill.</summary>
        public const float Soil = 0.44f;

        private const float Half = 1f, Side = 0.44f, Board = 0.225f, Thick = 0.1f, Post = 0.17f;
        private const int Cells = 9;
        private static readonly Swatch Earth = new Swatch(Look.Tinted("ebp_soil", Look.Of("mudpile2", "mudpile"), new Color(0.36f, 0.27f, 0.19f), 0f, 0.08f), Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 1.2f, 1.2f, true);

        /// <summary>Where the four crops stand.</summary>
        public static readonly Vector3[] Slots =
        {
            new Vector3(-Side, Soil, -Side), new Vector3(Side, Soil, -Side), new Vector3(-Side, Soil, Side), new Vector3(Side, Soil, Side),
        };

        public static void Build(Shape s, Timber t)
        {
            for (int i = 0; i < 4; i++)
                Wall(s, t, Frame.Identity.TurnY(90f * i));
            Hills(s);
            for (int i = 0; i < 4; i++)
                s.Collider(Frame.Identity.TurnY(90f * i).Move(0f, 0.24f, Half - Thick * 0.5f), new Vector3(Half * 2f, 0.48f, Thick));
            s.Collider(Frame.At(0f, (Soil - 0.02f) * 0.5f, 0f), new Vector3(1.82f, Soil - 0.02f, 1.82f));
            foreach (float x in new[] { -Half, Half })
            {
                s.Snap("bottom", x, 0f, Half);
                s.Snap("bottom", x, 0f, -Half);
            }
            s.Snap("center", 0f, 0f, 0f);
        }

        // One side, seen from outside along its frame's z, and the post at its right end.
        private static void Wall(Shape s, Timber t, Frame at)
        {
            if (t.Tier == Tier.Timberwood)
            {
                Staved(s, at);
                return;
            }
            float z = Half - Thick * 0.5f - (t.Round ? 0.068f : 0.012f), end = Half - Post * 0.5f;
            for (int row = 0; row < 2; row++)
            {
                float y = 0.018f + Board * (row + 0.5f), out_ = (row == 0 ? 0.008f : -0.004f) + s.Vary(-0.003f, 0.003f);
                Vector3 a = at.Point(new Vector3(-end, y, z + out_)), b = at.Point(new Vector3(end, y, z + out_));
                if (t.Round)
                    s.Log(a, b, Board * 0.52f, Board * 0.5f, t.Frame, 9);
                else
                    s.Box(at.Move(0f, y, z + out_), new Vector3(end * 2f, Board + 0.03f, Thick), t.Board, 0, 0.014f);
            }
            Vector3 foot = at.Point(new Vector3(end, 0f, end)), head = at.Point(new Vector3(end, 0.53f + s.Vary(-0.012f, 0.012f), end));
            t.Post(s, foot, head, Post, Post, 0.024f);
        }

        // Timberwood as the game builds with it: upright staves behind a rail, and its own hewn post.
        private static void Staved(Shape s, Frame at)
        {
            const int count = 5;
            const float end = Half - 0.2f, wide = end * 2f / count, z = Half - 0.115f;
            for (int i = 0; i < count; i++)
            {
                float high = 0.47f + s.Vary(-0.012f, 0.012f);
                s.Box(at.Move(-end + wide * (i + 0.5f), high * 0.5f, z + s.Vary(-0.006f, 0.006f)), new Vector3(wide + 0.004f, high, 0.11f), Swatches.TimberBoard, 1, 0.016f);
            }
            s.Box(at.Move(0f, 0.27f, z + 0.062f), new Vector3(end * 2f, 0.12f, 0.07f), Swatches.TimberBoard, 0, 0.022f);
            // The game's Timberwood pole, 0.705 m thick and 2.03 m high.
            s.Borrow("stave_pole_2m", "New/default", at.Move(Half - 0.12f, 0f, Half - 0.12f), new Vector3(0.25f / 0.705f, 0.56f / 2.03f, 0.25f / 0.705f));
        }

        // Soil as a net of flat faces, highest at the four crops and a little uneven everywhere.
        private static void Hills(Shape s)
        {
            const float half = Half - Thick;
            Vector3[,] net = new Vector3[Cells + 1, Cells + 1];
            for (int i = 0; i <= Cells; i++)
            {
                for (int k = 0; k <= Cells; k++)
                {
                    float x = (2f * i / Cells - 1f) * half, z = (2f * k / Cells - 1f) * half;
                    bool rim = i == 0 || k == 0 || i == Cells || k == Cells;
                    net[i, k] = new Vector3(x, Height(x, z) + (rim ? 0f : s.Vary(-0.012f, 0.012f)), z);
                }
            }
            MeshPart part = s.Part(Earth.Look);
            for (int i = 0; i < Cells; i++)
            {
                for (int k = 0; k < Cells; k++)
                {
                    Face(part, net[i, k], net[i, k + 1], net[i + 1, k + 1]);
                    Face(part, net[i, k], net[i + 1, k + 1], net[i + 1, k]);
                }
            }
        }

        private static float Height(float x, float z)
        {
            float dx = Mathf.Abs(x) - Side, dz = Mathf.Abs(z) - Side;
            return Mathf.Lerp(Soil - 0.075f, Soil + 0.01f, Mathf.Clamp01(1f - (dx * dx + dz * dz) / 0.14f));
        }

        private static void Face(MeshPart part, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
            if (normal.y < 0f)
                normal *= -1f;
            List<Vector3> corners = new List<Vector3> { a, b, c };
            part.Polygon(corners, corners.ConvertAll(p => Earth.At(p.x + 1f, p.z + 1f, Vector2.one, Vector2.zero)), normal);
        }
    }
}
