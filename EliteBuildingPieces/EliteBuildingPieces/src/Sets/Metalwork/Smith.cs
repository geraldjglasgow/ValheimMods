using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// How each metal is worked, so that a bronze gate is not a copper one in another colour: copper is sheet held by rivets,
    /// bronze is cast in knobs, iron is plain square work, silver is cut in lozenges, black metal ends in spikes, flametal is
    /// forged in twists and bloodgold is beaten into round bosses and scrolls. The shapes ask for a bar, the mark where two
    /// bars cross (<see cref="Boss"/>) or the end of an upright (<see cref="Tip"/>) and get the metal's own.
    /// </summary>
    public static class Smith
    {
        private const int TwistSteps = 6;

        /// <summary>Flametal where the fire has coloured it blue and red: the same picture as its plain metal, so nothing more to draw.</summary>
        private static readonly Swatch tempered = new Swatch(Metal.Flametal.Swatch.Look, Rect.MinMaxRect(0.01f, 0.06f, 0.22f, 0.8f), true, 0.7f, 0.25f);

        /// <summary>The metal for small raised work.</summary>
        public static Swatch Fine(Metal m) => m == Metal.Flametal ? tempered : m.Swatch;

        /// <summary>The metal for round and sheet work: its picture once over it, where a tiling one would repeat many times.</summary>
        public static Swatch Sheet(Metal m) =>
            m == Metal.Flametal ? m.Swatch : new Swatch(m.Swatch.Look, Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 2f, 1.3f);

        /// <summary>A squared bar from a to b; flametal's is twisted round itself in the middle.</summary>
        public static void Bar(Shape s, Metal m, Vector3 a, Vector3 b, float thick)
        {
            float length = Vector3.Distance(a, b), twist = Mathf.Min(0.45f, length * 0.5f);
            if (m != Metal.Flametal || length < 0.3f)
            {
                s.Beam(a, b, thick, thick, m.Swatch, 0f);
                return;
            }
            Vector3 way = (b - a) / length, middle = (a + b) * 0.5f, from = middle - way * (twist * 0.5f), to = middle + way * (twist * 0.5f);
            s.Beam(a, from, thick, thick, m.Swatch, 0f);
            s.Beam(to, b, thick, thick, m.Swatch, 0f);
            Twist(s, Frame.Between(from, to, Side(way)), twist, _ => thick, 0.5f, tempered);
        }

        // As Shape.Beam turns its timbers, so the twist begins and ends on the bar's own faces.
        private static Vector3 Side(Vector3 way) => Mathf.Abs(way.z) > 0.9f ? new Vector3(0f, 1f, 0f) : new Vector3(0f, 0f, 1f);

        /// <summary>A square length round the frame's y, its middle at the frame, turned round itself so many times from end to end.</summary>
        public static void Twist(Shape s, Frame at, float length, Func<float, float> thick, float turns, Swatch swatch)
        {
            MeshPart part = s.Part(swatch.Look);
            Vector2 size = new Vector2(length, thick(0f)), place = swatch.Place(size.x, size.y, s.Random);
            for (int side = 0; side < 4; side++)
            {
                int first = part.Points.Count;
                for (int i = 0; i <= TwistSteps; i++)
                {
                    float share = (float)i / TwistSteps, turned = side * 90f + share * turns * 360f, half = thick(share) * 0.7071f;
                    Vector3 up = new Vector3(0f, (share - 0.5f) * length, 0f), out_ = at.Way(Round(turned, 1f));
                    part.Vertex(at.Point(Round(turned - 45f, half) + up), out_, swatch.At(share * length, 0f, size, place));
                    part.Vertex(at.Point(Round(turned + 45f, half) + up), out_, swatch.At(share * length, size.y, size, place));
                }
                for (int i = 0; i < TwistSteps * 2; i += 2)
                {
                    part.Triangle(first + i, first + i + 1, first + i + 3);
                    part.Triangle(first + i, first + i + 3, first + i + 2);
                }
            }
        }

        private static Vector3 Round(float degrees, float radius)
        {
            float a = degrees * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(a) * radius, 0f, Mathf.Cos(a) * radius);
        }

        // ---- The mark where two bars cross ----

        /// <summary>
        /// The metal's mark on a face, this wide each way from its middle; the frame's y points out of the face. Low is for a
        /// floor: nothing one would stub a foot on.
        /// </summary>
        public static void Boss(Shape s, Metal m, Frame at, float size, bool low = false)
        {
            Swatch metal = Fine(m);
            if (m == Metal.Copper)
                Plate(s, at, size, metal);
            else if (m == Metal.Bronze)
                Turned(s, at, metal, 6, low ? 0.5f : 1f, size, (1.1f, 0f), (1.05f, 0.7f), (0f, 1.25f));
            else if (m == Metal.Silver)
                Turned(s, at, metal, 4, 1f, size, (1.75f, 0f), (1.5f, 0.35f), (0f, 0.8f));
            else if (m == Metal.BlackMetal)
                Turned(s, at.TurnY(45f), metal, 4, low ? 0.25f : 1f, size, (1.45f, 0f), (1.05f, 0.45f), (0f, 2.6f));
            else if (m == Metal.Bloodgold)
                Turned(s, at, metal, 7, low ? 0.6f : 1f, size, (1.6f, 0f), (1.35f, 0.5f), (0.85f, 0.35f), (0f, 1.05f));
            else
                Turned(s, at.TurnY(45f), metal, 4, 1f, size, (1.3f, 0f), (1.1f, 0.45f), (0f, 0.6f));
        }

        // A square of sheet and the rivet that holds it.
        private static void Plate(Shape s, Frame at, float size, Swatch metal)
        {
            float thick = size * 0.45f;
            s.Box(at.Move(0f, thick * 0.5f, 0f), new Vector3(size * 3f, thick, size * 3f), metal, 0);
            Turned(s, at.Move(0f, thick, 0f), metal, 5, 1f, size, (0.75f, 0f), (0f, 0.55f));
        }

        // A profile of (radius, height) in sizes, turned round the frame's y.
        private static void Turned(Shape s, Frame at, Swatch metal, int sides, float high, float size, params (float Radius, float Height)[] profile) =>
            s.Lathe(at, Array.ConvertAll(profile, p => new Vector2(p.Radius * size, p.Height * size * high)), metal, sides);

        // ---- The end of an upright ----

        /// <summary>A squared bar's end drawn out to a plain point this long.</summary>
        public static void Point(Shape s, Metal m, Frame at, float thick, float high) =>
            s.Lathe(at.TurnY(45f), new[] { new Vector2(thick * 0.7071f, 0f), new Vector2(0f, high) }, m.Swatch, 4);

        /// <summary>How an upright of this thickness ends: the frame at the middle of its end, y going on out of it.</summary>
        public static void Tip(Shape s, Metal m, Frame at, float thick)
        {
            Swatch metal = Fine(m);
            Frame square = at.TurnY(45f);
            if (m == Metal.Copper)
                Turned(s, square, metal, 4, 1f, thick, (0.7f, 0f), (1.1f, 0.05f), (1.1f, 0.45f), (0f, 0.95f));
            else if (m == Metal.Bronze)
                Turned(s, at, metal, 7, 1f, thick, (0.55f, 0f), (0.5f, 0.25f), (0.95f, 0.75f), (0.8f, 1.4f), (0f, 1.75f));
            else if (m == Metal.Silver)
                Turned(s, at, metal, 4, 1f, thick, (0.5f, 0f), (0.4f, 0.25f), (1.05f, 1.1f), (0f, 3f));
            else if (m == Metal.BlackMetal)
                Turned(s, square, metal, 4, 1f, thick, (0.7071f, 0f), (1.15f, 0.12f), (0f, 3.6f));
            else if (m == Metal.Flametal)
                Twist(s, at.Move(0f, thick * 1.5f, 0f), thick * 3f, t => thick * (1f - t * 0.94f), 0.5f, metal);
            else if (m == Metal.Bloodgold)
                Lily(s, at, thick, metal);
            else
                Point(s, m, at, thick, thick * 1.6f);
        }

        // A leaf between two curls.
        private static void Lily(Shape s, Frame at, float thick, Swatch metal)
        {
            Turned(s, at, metal, 4, 1f, thick, (0.5f, 0f), (0.75f, 0.2f), (0.4f, 0.45f), (0.85f, 1.35f), (0f, 2.7f));
            foreach (float side in new[] { 1f, -1f })
            {
                Vector3[] curl =
                {
                    at.Point(new Vector3(0f, thick * 0.3f, 0f)), at.Point(new Vector3(side * thick * 0.9f, thick * 1.1f, 0f)),
                    at.Point(new Vector3(side * thick * 1.6f, thick * 1.5f, 0f)), at.Point(new Vector3(side * thick * 1.9f, thick * 0.9f, 0f)),
                };
                s.Sweep(curl, t => thick * Curling(t, 0.42f, 0.3f), metal, 4);
            }
        }

        /// <summary>How thick a curl is along its length: from one to the other, its very end drawn out to nothing, which closes it.</summary>
        public static float Curling(float along, float from, float to) => along > 0.97f ? 0f : Mathf.Lerp(from, to, along);

        /// <summary>The frame of a face that looks this way along z, at this point of it: its y out of the face.</summary>
        public static Frame Facing(float x, float y, float z, float way) => Frame.At(x, y, z).TurnX(way * 90f);
    }
}
