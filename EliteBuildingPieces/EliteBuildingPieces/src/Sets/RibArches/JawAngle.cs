using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// The angle of the jaw: a broad swelling plate of bone from each shoulder into the upper corner of the gateway's 4 m
    /// square, so a wall built round it has no holes there. Thick where it grows out of the jaw and at its rim, thinner
    /// between, and both sides alike.
    /// </summary>
    public static class JawAngle
    {
        // How far under the square's top it ends, so no face of it lies in a wall's; how far past its sides it reaches, into
        // the lumps of the game's stone; how low its rim starts above the pivot.
        private const float Inside = 0.006f, Past = 0.07f, Rim = -1.25f;

        // Where on the jaw's line (from its foot, 0, to the other, 1) the plate begins and ends.
        private const float From = 0.11f, To = 0.465f;

        private const int Along = 6, Across = 3;

        // Half the thickness from the jaw's middle (hidden in the bone) out to the rim.
        private static readonly float[] Thick = { 0.2f, 0.13f, 0.1f, 0.15f };

        public static void Build(Shape s, float side)
        {
            Vector3[,] half = Grid(side);
            MeshPart part = s.Part(BoneLooks.Bone.Look);
            foreach (float face in new[] { -1f, 1f })
                Sheet(part, Along, Across, (u, v) => new Vector3(half[u, v].x, half[u, v].y, half[u, v].z * face), Vector3.forward * face);
            Close(part, Along, u => half[u, Across], new Vector3(side, 1f, 0f));
            Close(part, Across, v => half[0, v], Vector3.down);
            Close(part, Across, v => half[Along, v], Vector3.up);
            s.Collider(Frame.At(side * 1.72f, JawGate.TopY - 0.42f, 0f), new Vector3(0.56f, 0.84f, 0.24f));
        }

        // From the jaw (v 0) to the rim on the square (v Across); z carries the half thickness.
        private static Vector3[,] Grid(float side)
        {
            Vector3[,] grid = new Vector3[Along + 1, Across + 1];
            for (int u = 0; u <= Along; u++)
            {
                Vector3 jaw = JawGate.At(Mathf.Lerp(From, To, (float)u / Along));
                Vector2 from = new Vector2(side < 0f ? jaw.x : -jaw.x, jaw.y), to = OnRim((float)u / Along, side);
                for (int v = 0; v <= Across; v++)
                {
                    Vector2 p = Vector2.Lerp(from, to, (float)v / Across);
                    float lumps = v == 0 || v == Across || u == 0 || u == Along ? 1f : 1f + 0.22f * Mathf.Sin(u * 2.3f + v * 1.7f);
                    grid[u, v] = new Vector3(p.x, p.y, Thick[v] * lumps);
                }
            }
            return grid;
        }

        // Up the square's side, round its corner and along its top, by the share of the way.
        private static Vector2 OnRim(float share, float side)
        {
            float top = JawGate.TopY - Inside, x = side * (2f + Past);
            float end = JawGate.At(To).x * -side, up = top - Rim, over = Mathf.Abs(x - end);
            float at = share * (up + over);
            return at <= up ? new Vector2(x, Rim + at) : new Vector2(Mathf.MoveTowards(x, end, at - up), top);
        }

        private static void Sheet(MeshPart part, int wide, int high, Func<int, int, Vector3> at, Vector3 out_)
        {
            for (int u = 0; u < wide; u++)
            {
                for (int v = 0; v < high; v++)
                    Quad(part, at(u, v), at(u + 1, v), at(u + 1, v + 1), at(u, v + 1), out_);
            }
        }

        // The strip between the two sides along one edge of the plate.
        private static void Close(MeshPart part, int steps, Func<int, Vector3> at, Vector3 out_)
        {
            for (int i = 0; i < steps; i++)
            {
                Vector3 a = at(i), b = at(i + 1);
                Quad(part, a, b, new Vector3(b.x, b.y, -b.z), new Vector3(a.x, a.y, -a.z), out_);
            }
        }

        // Two flat triangles, facing the way given; a corner doubled leaves one.
        private static void Quad(MeshPart part, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 out_)
        {
            Triangle(part, a, b, c, out_);
            Triangle(part, a, c, d, out_);
        }

        private static void Triangle(MeshPart part, Vector3 a, Vector3 b, Vector3 c, Vector3 out_)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
            if (Vector3.Dot(normal, out_) < 0f)
                normal = -normal;
            int first = part.Vertex(a, normal, Uv(a));
            part.Vertex(b, normal, Uv(b));
            part.Vertex(c, normal, Uv(c));
            part.Triangle(first, first + 1, first + 2);
        }

        private static Vector2 Uv(Vector3 p) => BoneLooks.Bone.At(p.y + p.z, Mathf.Abs(p.x) + p.z, Vector2.one, Vector2.zero);
    }
}
