using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// The round window: a boarded 2 m wall panel with a wheel in it. The rim is one mitred ring; inside it the spokes, the
    /// hub and the rim's rebate are one sheet with six openings cut in it (<see cref="Fretwork"/>), a crystal pane in each,
    /// and a turned boss covers the hub.
    /// </summary>
    public static class CrystalRoundWindow
    {
        /// <summary>The rim's inner and outer radius.</summary>
        public const float RimIn = 0.56f, RimOut = 0.73f;

        private const float Opening = 0.66f, Hub = 0.13f, Joint = 0.018f;

        // The dressed stones' ring in a stone wall, to its corners.
        private const float Reveal = 0.63f, RingOut = 0.84f;

        private const int Boards = 8, Spokes = 6;

        /// <summary>The rim has twice as many sides as there are spokes.</summary>
        public const int Sides = Spokes * 2;

        // How far the middle of a side is from the middle, for a corner at 1.
        private static readonly float Flat = Mathf.Cos(Mathf.PI / Sides);

        public static void Panel(Shape s, Timber t)
        {
            Rim(s, t);
            Wheel(s, CrystalWindows.Sheet(t));
            Boss(s, Frame.Identity, 0.11f, 0.21f, TimberCasing.Bars(t));
        }

        /// <summary>The panel with an open rim, for a wheel or for stained glass.</summary>
        public static void Rim(Shape s, Timber t)
        {
            Rect clear = TimberCasing.Round(s, t, 1f, -1f, 1f);
            Boarding(s, clear, t.Board);
            Ring(s, Frame.Identity, RimIn, RimOut, 0.34f, 0.025f, TimberCasing.Bars(t));
            CrystalWindows.Body(s, 1f, -1f, 1f);
        }

        /// <summary>
        /// The same in a stone wall: a ring of twelve dressed stones, standing out a little on both faces, round a metal wheel.
        /// The wall round it ends inside the ring, so its rough face never shows in the reveal.
        /// </summary>
        public static void Panel(Shape s, Mason m)
        {
            float deep = StoneCasing.Deep(m), ring = deep * (m.Sawn ? 1.05f : 1.3f);
            for (int i = 0; i < Sides; i++)
            {
                Wall(s, m, i, deep);
                s.Add(Dressed(i, ring, Reveal, RingOut), Frame.Identity, m.Face);
            }
            Ring(s, Frame.Identity, RimIn, RimOut - 0.07f, 0.16f, 0.015f, m.Iron);
            Wheel(s, StoneCasing.Bars(m));
            Boss(s, Frame.Identity, 0.09f, 0.16f, m.Iron);
            Colliders(s, deep);
            StoneCasing.Body(s, m, Rect.MinMaxRect(-RimIn, -RimIn, RimIn, RimIn), 1f, -1f, 1f);
        }

        // The wall between two corners of the ring, out to the panel's edge.
        private static void Wall(Shape s, Mason m, int i, float deep)
        {
            const float hidden = (Reveal + RingOut) * 0.5f;
            if (m.Sawn)
            {
                s.Add(Dressed(i, deep, hidden, 2f), Frame.Identity, m.Face);
                return;
            }
            (Vector3 middle, Vector3 besideA, Vector3 besideB) = Between(i);
            m.Slab().Between(0, -1f, 1f, m.Face).Cut(middle * (hidden * Flat), middle * -1f).Cut(Vector3.zero, besideA).Cut(Vector3.zero, besideB).Lay(s);
        }

        // The way out between two corners of the ring, and the ways past the one and the other.
        private static (Vector3 Middle, Vector3 BesideA, Vector3 BesideB) Between(int i)
        {
            Vector2 a = Way(i), b = Way(i + 1), middle = (a + b).normalized;
            return (new Vector3(middle.x, middle.y, 0f), new Vector3(a.y, -a.x, 0f), new Vector3(-b.y, b.x, 0f));
        }

        // A smooth wedge between two radii (to its corners), within the panel, its edges chamfered on both faces.
        private static Solid Dressed(int i, float deep, float inner, float outer)
        {
            (Vector3 middle, Vector3 besideA, Vector3 besideB) = Between(i);
            Vector3 near = middle * (inner * Flat), far = middle * (outer * Flat);
            Solid stone = Solid.Box(new Vector3(2f, 2f, deep)).Cut(Vector3.zero, besideA).Cut(Vector3.zero, besideB).Cut(near, middle * -1f).Cut(far, middle);
            foreach (float side in new[] { 1f, -1f })
            {
                Vector3 out_ = new Vector3(0f, 0f, side), face = out_ * (deep * 0.5f);
                foreach (Vector3 joint in new[] { besideA, besideB })
                    stone.Cut(face - joint * Joint, joint + out_);
                stone.Cut(face + near + middle * Joint, out_ - middle);
                stone.Cut(face + far - middle * Joint, out_ + middle);
            }
            return stone;
        }
        // Four boxes round the opening and one across each corner of it.
        private static void Colliders(Shape s, float deep)
        {
            const float side = 1f - RimIn, middle = (1f + RimIn) * 0.5f;
            foreach (float way in new[] { -1f, 1f })
            {
                s.Collider(Frame.At(0f, way * middle, 0f), new Vector3(2f, side, deep));
                s.Collider(Frame.At(way * middle, 0f, 0f), new Vector3(side, RimIn * 2f, deep));
                foreach (float up in new[] { -1f, 1f })
                    s.Collider(Frame.At(way * 0.53f, up * 0.53f, 0f).TurnZ(45f), new Vector3(0.24f, 0.24f, deep));
            }
        }

        /// <summary>The boards round the opening, their ends sunk in the casing.</summary>
        public static void Boarding(Shape s, Rect clear, Swatch wood)
        {
            float left = clear.xMin - 0.02f, wide = (clear.width + 0.04f) / Boards;
            for (int i = 0; i < Boards; i++)
                Board(s, left + wide * i, left + wide * (i + 1), clear.yMax + 0.02f, wood);
        }

        // A board beside the opening runs through; one that meets it is two, sawn on the slant along it (under the rim).
        private static void Board(Shape s, float left, float right, float high, Swatch wood)
        {
            float middle = (left + right) * 0.5f, deep = 0.14f + s.Vary(-0.012f, 0.012f);
            if (Mathf.Min(Mathf.Abs(left), Mathf.Abs(right)) > Opening - 0.03f)
            {
                s.Add(TimberCasing.Plank(new Vector3(right - left, high * 2f, deep), 1, 0.014f), Frame.At(middle, 0f, 0f), wood);
                return;
            }
            foreach (float side in new[] { 1f, -1f })
            {
                Vector3 centre = new Vector3(middle, side * high * 0.5f, 0f);
                Vector3 a = new Vector3(left, side * Edge(left), 0f), b = new Vector3(right, side * Edge(right), 0f);
                Vector3 toOpening = new Vector3(a.y - b.y, b.x - a.x, 0f) * -side;
                s.Add(TimberCasing.Plank(new Vector3(right - left, high, deep), 1, 0.014f).Cut(a - centre, toOpening), Frame.At(centre), wood);
            }
        }

        private static float Edge(float x) => Mathf.Sqrt(Mathf.Max(0f, Opening * Opening - x * x));

        /// <summary>A mitred ring in the frame's x-y plane, one flat a side, chamfered inside and out.</summary>
        public static void Ring(Shape s, Frame at, float inner, float outer, float deep, float bevel, Swatch swatch)
        {
            float face = deep * 0.5f, wall = face - bevel;
            Vector2[] profile =
            {
                new Vector2(inner, -wall), new Vector2(inner, wall), new Vector2(inner + bevel, face), new Vector2(outer - bevel, face),
                new Vector2(outer, wall), new Vector2(outer, -wall), new Vector2(outer - bevel, -face), new Vector2(inner + bevel, -face),
            };
            for (int i = 0; i < Sides; i++)
            {
                Vector2 a = Way(i), b = Way(i + 1), out_ = (a + b).normalized;
                Vector3 along = new Vector3(b.x - a.x, b.y - a.y, 0f).normalized;
                for (int p = 0; p < profile.Length; p++)
                {
                    Vector2 from = profile[p], to = profile[(p + 1) % profile.Length], way = to - from;
                    Vector3 facing = new Vector3(-out_.x * way.y, -out_.y * way.y, way.x).normalized;
                    Fretwork.Face(s, at, swatch, along, facing, Turned(a, from), Turned(b, from), Turned(b, to), Turned(a, to));
                }
            }
        }

        private static Vector3 Turned(Vector2 way, Vector2 place) => new Vector3(way.x * place.x, way.y * place.x, place.y);

        // Toward the ring's corners: the spokes stand on every second one, the first straight up.
        private static Vector2 Way(int i)
        {
            float angle = 2f * Mathf.PI * i / Sides;
            return new Vector2(-Mathf.Sin(angle), Mathf.Cos(angle));
        }

        /// <summary>The sheet of spokes, hub and rebate, and the panes.</summary>
        private static void Wheel(Shape s, Fretwork.Cut cut)
        {
            float half = cut.Bar * 0.5f, rim = RimIn - cut.Rebate;
            for (int i = 0; i < Spokes; i++)
            {
                Vector2 a = Way(i * 2), middle = Way(i * 2 + 1), b = Way(i * 2 + 2);
                Vector2 besideA = new Vector2(-a.y, a.x) * half, besideB = new Vector2(b.y, -b.x) * half;
                Vector2[] opening = { a * Hub + besideA, b * Hub + besideB, Meet(besideB, b, middle * rim, b - middle), middle * rim, Meet(besideA, a, middle * rim, middle - a) };
                System.Array.Reverse(opening);
                Fretwork.Opening(s, Frame.Identity, cut, opening);
                CrystalPanes.Pane(s, Frame.At(0f, 0f, s.Vary(-0.012f, 0.012f)), Fretwork.Outset(opening, CrystalPanes.Sunk));
                Flats(s, cut, a, middle, b, Fretwork.Outset(opening, cut.Bevel));
            }
        }

        // Where a line from a point meets another one.
        private static Vector2 Meet(Vector2 p, Vector2 way, Vector2 q, Vector2 other)
        {
            float cross = way.x * other.y - way.y * other.x;
            return p + way * (((q.x - p.x) * other.y - (q.y - p.y) * other.x) / cross);
        }

        // The spoke before an opening (its other side is the same mirrored), its share of the hub and the rebate under the
        // rim. The rebate's corners start under the rim, from where all of it can be seen.
        private static void Flats(Shape s, Fretwork.Cut cut, Vector2 a, Vector2 middle, Vector2 b, IReadOnlyList<Vector2> o)
        {
            const float under = RimIn + Fretwork.Sunk;
            (Vector2 outA, Vector2 outM, Vector2 outB, Vector2 hubB, Vector2 hubA) = (o[0], o[1], o[2], o[3], o[4]);
            Vector2 topA = On(outA, a), topB = On(outB, b), footA = On(hubA, a), footB = On(hubB, b);
            Fretwork.Flat(s, Frame.Identity, cut, a, hubA, outA, topA * 2f - outA, footA * 2f - hubA);
            Fretwork.Flat(s, Frame.Identity, cut, middle, Vector2.zero, footA, hubA, hubB, footB);
            Fretwork.Flat(s, Frame.Identity, cut, middle - a, a * under, topA, outA, outM, middle * under);
            Fretwork.Flat(s, Frame.Identity, cut, b - middle, b * under, topB, outB, outM, middle * under);
        }

        // The point of a line from the middle nearest to another point.
        private static Vector2 On(Vector2 p, Vector2 way) => way * Vector2.Dot(p, way);

        /// <summary>A turned boss through the middle, its edge rounded off.</summary>
        public static void Boss(Shape s, Frame at, float radius, float deep, Swatch swatch)
        {
            float face = deep * 0.5f;
            s.Lathe(at.TurnX(90f), new[] { new Vector2(0f, -face), new Vector2(radius * 0.62f, -face), new Vector2(radius, -face + 0.035f),
                new Vector2(radius, face - 0.035f), new Vector2(radius * 0.62f, face), new Vector2(0f, face) }, swatch, Sides);
        }
    }
}
