using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// The parts a column is stacked of, 0.8 m thick: a base and a capital of half a metre, square so that they go with the round
    /// shaft and the square one, and shafts of 1 and 2 m: 3, 4, 5 or 6 m in all. Each has its pivot in its middle, as the
    /// game's stone pillar. A capital's top carries the corners of four cross vaults.
    /// </summary>
    public static class ColumnShapes
    {
        private const float Thick = 0.4f, End = 0.25f;

        public static void Base(Shape s, Mason m)
        {
            Moulding(s, m, new Section((-End, 0.17f), (-0.09f, 0.17f), (-0.06f, 0.14f), (-0.06f, 0.11f), (0f, 0.125f), (0.05f, 0.105f), (0.05f, 0.08f), (0.13f, 0.05f), (End, 0.05f)));
            Boxes(s, (-End, -0.06f, 0.57f), (-0.06f, End, 0.48f));
            Snaps(s, End);
        }

        public static void Capital(Shape s, Mason m)
        {
            Moulding(s, m, new Section((-End, -0.14f), (-End, 0.03f), (-0.21f, 0.055f), (-0.17f, 0.03f), (-0.17f, 0.01f), (-0.08f, 0.02f), (0f, 0.06f), (0.06f, 0.12f), (0.06f, 0.14f), (0.09f, 0.17f), (End, 0.17f)));
            Boxes(s, (-End, 0f, 0.46f), (0f, End, 0.57f));
            Snaps(s, End);
        }

        // Once round the column; rough stone wears at the turns.
        private static void Moulding(Shape s, Mason m, Section section)
        {
            Line round = Line.Square(Thick);
            if (m.Sawn)
                SawnFace.Draw(s, m, round, section, round.Even(4), false);
            else
                new HewnRib(round, section, round.Even(4)) { Deep = HewnRib.Corner }.Lay(s, m);
            float half = Thick + section.Corner(section.Sides).y + (m.Sawn ? 0f : 0.03f);
            Cap(s, m, m.Sawn ? End : End - 0.004f, new[] { (-half, half), (half, half), (half, -half), (-half, -half) });
        }

        public static Action<Shape, Mason> Round(float high) => (s, m) =>
        {
            if (m.Sawn)
                Drums(s, m, high);
            else
                Rough(s, m, high, Enumerable.Range(0, 11).Select(i => i * 36f).Select(a => (Thick * Mathf.Sin(a * Mathf.Deg2Rad), Thick * Mathf.Cos(a * Mathf.Deg2Rad))));
            Boxes(s, (high * -0.5f, high * 0.5f, 0.37f));
            Snaps(s, high * 0.5f);
        };

        // Drums of a metre, turned smooth, their edges taken off.
        private static void Drums(Shape s, Mason m, float high)
        {
            const float edge = 0.025f, drum = 1f;
            List<Vector2> outline = new List<Vector2> { new Vector2(0f, high * -0.5f) };
            for (float low = high * -0.5f; low < high * 0.5f - 0.01f; low += drum)
                outline.AddRange(new[] { new Vector2(Thick - edge, low), new Vector2(Thick, low + edge), new Vector2(Thick, low + drum - edge), new Vector2(Thick - edge, low + drum) });
            outline.Add(new Vector2(0f, high * 0.5f));
            s.Lathe(Frame.Identity, outline.Where((p, i) => i == 0 || (p - outline[i - 1]).sqrMagnitude > 1e-6f).ToArray(), m.Face, 16);
        }

        public static Action<Shape, Mason> Square(float high) => (s, m) =>
        {
            if (m.Sawn)
            {
                Line up = Line.Upright(high);
                SawnFace.Draw(s, m, up, new Section(Plan(m).ToArray()), up.Even(Mathf.RoundToInt(high * (m.Tier == Tier.Grausten ? 1f : 2f))));
                Caps(s, m, high, Plan(m).Skip(1));
            }
            else
            {
                Rough(s, m, high, Plan(m));
            }
            Boxes(s, (high * -0.5f, high * 0.5f, Thick));
            Snaps(s, high * 0.5f);
        };

        // The pier cut through, clockwise from above: corners taken off, in grausten stepped as the game's own pillars are.
        private static IEnumerable<(float, float)> Plan(Mason m)
        {
            const float a = Thick, b = Thick - 0.06f, c = Thick - 0.1f, d = Thick - 0.08f;
            (float X, float Z)[] corner = m.Tier == Tier.Grausten ? new[] { (-d, a), (d, a), (d, d) } : m.Sawn ? new[] { (-b, a), (b, a) } : new[] { (-c, a), (0f, a + 0.01f), (c, a) };
            for (int side = 0; side < 4; side++)
            {
                Frame turn = Frame.Identity.TurnY(90f * side);
                foreach ((float x, float z) in corner)
                {
                    Vector3 p = turn.Way(new Vector3(x, 0f, z));
                    yield return (p.x, p.z);
                }
            }
            yield return corner[0];
        }

        // Rough stones of half a metre one on the other.
        private static void Rough(Shape s, Mason m, float high, IEnumerable<(float, float)> plan)
        {
            Line up = Line.Upright(high);
            new HewnRib(up, new Section(plan.ToArray()), up.Even(Mathf.RoundToInt(high * 2f))).Lay(s, m);
            Caps(s, m, high, plan.Skip(1));
        }

        // The ends, seen only while nothing stands on them.
        private static void Caps(Shape s, Mason m, float high, IEnumerable<(float X, float Z)> plan)
        {
            foreach (float way in new[] { 0.5f, -0.5f })
                Cap(s, m, high * way, plan);
        }

        // A level face over the plan, looking up over the middle and down under it.
        private static void Cap(Shape s, Mason m, float y, IEnumerable<(float X, float Z)> plan)
        {
            List<Vector2> outline = plan.Select(p => new Vector2(p.X, p.Z) * (m.Sawn ? 1f : 0.96f)).ToList();
            s.Part(m.Face.Look).Polygon(outline.ConvertAll(p => new Vector3(p.x, y, p.y)), outline.ConvertAll(p => m.Face.At(p.x + 0.6f, p.y + 0.6f, Vector2.one, Vector2.zero)), new Vector3(0f, y, 0f));
        }

        private static void Boxes(Shape s, params (float Low, float High, float Half)[] boxes)
        {
            foreach ((float low, float high, float half) in boxes)
                s.Collider(Frame.At(0f, (low + high) * 0.5f, 0f), new Vector3(half * 2f, high - low, half * 2f));
        }

        private static void Snaps(Shape s, float end)
        {
            s.Snap("top", 0f, end, 0f);
            s.Snap("bottom", 0f, -end, 0f);
        }
    }
}
