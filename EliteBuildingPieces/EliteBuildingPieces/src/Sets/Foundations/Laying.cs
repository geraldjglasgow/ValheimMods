using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Foundations
{
    /// <summary>
    /// Lays field stones dry on a piece: courses along a face, big at the foot and smaller upward, joints broken from
    /// course to course; big stones bonded round an outer corner; flat ones for the level top; and behind them a dark core
    /// so no joint shows through. Every choice is the shape's own seed, the same on every peer.
    /// </summary>
    public sealed class Laying
    {
        private const float Deep = 0.52f, Fill = 1.18f, High = 1.3f;

        private static readonly Swatch Gap = new Swatch(Fieldstones.Fence, Rect.MinMaxRect(0.55f, 0.9f, 0.82f, 0.95f), false, 3f, 3f);

        private readonly Shape s;
        private readonly List<Fieldstones.Stone> stones;
        private int laid;

        public Laying(Shape s)
        {
            (this.s, stones) = (s, Fieldstones.Read());
        }

        /// <summary>
        /// One face: its line at the top, the way it looks, and how far it stands out at a height. An end moves out with an
        /// outer corner (grow 1), in with an inner one (-1), and keeps room for a corner stone (trim).
        /// </summary>
        public sealed class Run
        {
            public Vector3 From, To, Out;
            public Func<float, float> Stand = _ => 0f;
            public float GrowFrom, GrowTo, TrimFrom, TrimTo, Wide = 1f;
        }

        /// <summary>Courses up from a height, each as high as given; the stones of a course about as long as given.</summary>
        public void Courses(Run run, float from, params (float High, float Long)[] courses)
        {
            float y = from;
            for (int i = 0; i < courses.Length; i++)
            {
                Course(run, y + courses[i].High * 0.5f, courses[i].High, courses[i].Long * run.Wide, i);
                y += courses[i].High;
            }
        }

        private void Course(Run run, float y, float high, float wanted, int course)
        {
            Vector3 way = (run.To - run.From).normalized;
            float stand = run.Stand(y);
            Vector3 from = run.From - way * (run.GrowFrom * stand - run.TrimFrom), to = run.To + way * (run.GrowTo * stand - run.TrimTo);
            float length = Vector3.Dot(to - from, way);
            if (length < 0.08f)
                return;
            float lean = Mathf.Atan2(run.Stand(y - high * 0.5f) - run.Stand(y + high * 0.5f), high) * Mathf.Rad2Deg;
            float at = 0f;
            foreach (float wide in Split(length, wanted, course))
            {
                Vector3 middle = from + way * (at + wide * 0.5f) + run.Out * (stand - Deep * 0.5f + s.Vary(-0.045f, 0.035f));
                middle.y = y + s.Vary(-0.06f, 0.05f) * high;
                Frame frame = Facing(middle, run.Out).TurnX(lean).TurnZ(s.Vary(-8f, 8f)).TurnY(s.Vary(-7f, 7f));
                Put(Turned(frame), new Vector3(wide * Fill, high * High * s.Vary(0.92f, 1.08f), Deep));
                at += wide;
            }
        }

        // The length cut into stones of about the wanted one, none alike; every other course starts with a half stone.
        private List<float> Split(float length, float wanted, int course)
        {
            List<float> wide = new List<float>();
            int count = Mathf.Max(1, Mathf.RoundToInt(length / wanted));
            float sum = 0f;
            bool half = course % 2 == 1 && length > wanted * 1.4f;
            for (int i = 0; i < count + (half ? 1 : 0); i++)
            {
                float one = half && (i == 0 || i == count) ? s.Vary(0.65f, 0.85f) : s.Vary(0.75f, 1.3f);
                wide.Add(one);
                sum += one;
            }
            return wide.ConvertAll(w => w * length / sum);
        }

        /// <summary>
        /// The stones that close an end between its two faces: one a course, its end looking out. Where the next piece
        /// joins, they lie hidden inside it.
        /// </summary>
        public void End(Vector3 from, Vector3 to, Vector3 outward, float bottom, params (float High, float Long)[] courses) =>
            Courses(new Run { From = from, To = to, Out = outward }, bottom, courses);

        /// <summary>A big stone bonding two faces at their outer corner, its length along the one face and then the other.</summary>
        public void Corner(Vector3 top, Vector3 first, Vector3 second, Func<float, float> stand, float from, params (float High, float Long)[] courses)
        {
            float y = from;
            for (int i = 0; i < courses.Length; i++)
            {
                float high = courses[i].High, middle = y + high * 0.5f, out_ = stand(middle);
                Vector3 face = i % 2 == 0 ? first : second, side = i % 2 == 0 ? second : first;
                Vector3 size = new Vector3(courses[i].Long * 1.12f, high * High, 0.54f);
                Vector3 at = top + (first + second) * (out_ - 0.02f) - side * (size.x * 0.5f) - face * (size.z * 0.5f);
                at.y = middle;
                Put(Turned(Facing(at, face).TurnZ(s.Vary(-4f, 4f)).TurnY(s.Vary(-4f, 4f))), size);
                y += high;
            }
        }

        /// <summary>A frame for a stone in a face: x along it, z into it.</summary>
        public static Frame Facing(Vector3 at, Vector3 outward)
        {
            Vector3 up = new Vector3(0f, 1f, 0f), into = -outward;
            return new Frame(at, Vector3.Cross(up, into), up, into);
        }

        // Any of the four ways a stone can lie in the same room.
        private Frame Turned(Frame frame)
        {
            int way = s.Random.Next(4);
            return way == 1 ? frame.TurnY(180f) : way == 2 ? frame.TurnX(180f) : way == 3 ? frame.TurnZ(180f) : frame;
        }

        /// <summary>One stone filling a box of this size at the frame.</summary>
        public void Put(Frame at, Vector3 size) => Put(at, size, -Vector3.one * 100f, Vector3.one * 100f);

        /// <summary>A stone pressed flat where it would pass the limits (the level top, the end of a piece).</summary>
        public void Put(Frame at, Vector3 size, Vector3 min, Vector3 max)
        {
            if (stones.Count == 0)
                return;
            Fieldstones.Stone stone = stones[s.Random.Next(stones.Count)];
            MeshPart part = s.Part(Fieldstones.Fence);
            int first = part.Points.Count;
            for (int i = 0; i < stone.Points.Length; i++)
            {
                Vector3 p = at.Point(Vector3.Scale(stone.Points[i], size)), n = stone.Normals[i];
                n = at.Way(new Vector3(n.x / size.x, n.y / size.y, n.z / size.z)).normalized;
                for (int axis = 0; axis < 3; axis++)
                {
                    if (p[axis] > max[axis] || p[axis] < min[axis])
                        (n, p[axis]) = (Axis(axis, p[axis] > max[axis] ? 1f : -1f), Mathf.Clamp(p[axis], min[axis], max[axis]));
                }
                part.Vertex(p, n, stone.Uvs[i]);
            }
            for (int i = 0; i + 2 < stone.Triangles.Length; i += 3)
                part.Kept(first + stone.Triangles[i], first + stone.Triangles[i + 1], first + stone.Triangles[i + 2], false);
        }

        private static Vector3 Axis(int axis, float way)
        {
            Vector3 v = Vector3.zero;
            v[axis] = way;
            return v;
        }

        /// <summary>
        /// Flat stones for a level top between these corners (x and z), their faces at the height. Past the ends along x
        /// they are cut off; over the front and back they may hang by the given lip.
        /// </summary>
        public void Top(float x0, float x1, float z0, float z1, float top, float lip = 0.03f)
        {
            int rows = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / 0.52f));
            float deep = (z1 - z0) / rows;
            for (int row = 0; row < rows; row++)
            {
                float at = x0;
                foreach (float wide in Split(x1 - x0, 0.58f, 0))
                {
                    Flat(new Vector3(at + wide * 0.5f, top, z0 + deep * (row + 0.5f)), wide, deep,
                        new Vector3(x0, -100f, z0 - lip), new Vector3(x1, top, z1 + lip));
                    at += wide;
                }
            }
        }

        // Each lies a few millimetres under or beside the next, so that no two of its flat faces share a plane.
        private void Flat(Vector3 middle, float wide, float deep, Vector3 min, Vector3 max)
        {
            float step = 0.0025f * (laid++ % 5);
            middle.y -= 0.06f;
            Frame at = Frame.At(middle).TurnY(s.Vary(-9f, 9f) + (s.Random.Next(2) * 180f));
            Put(at, new Vector3(wide * 1.16f, 0.3f, deep * 1.18f), min + new Vector3(step, 0f, step), max - new Vector3(step, step, step));
        }

        /// <summary>The dark inside, behind the joints.</summary>
        public void Core(Vector3 min, Vector3 max) => s.Box(Frame.At((min + max) * 0.5f), max - min, Gap);
    }
}
