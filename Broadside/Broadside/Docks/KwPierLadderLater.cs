using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A dock ladder in a later material (<see cref="KwPierLadderShape"/> has the first three), in the same frame and the same
    /// size: its rails and rungs as its style asks (<see cref="KwPierStyle.Ladder"/>: crooked logs with sticks across, planed
    /// rails with dowels, metal bars or flat treads, twisted vines), and a metal hook from each rail lying back over the deck's
    /// edge. From the ladder's seed. Plain geometry.
    /// </summary>
    public static class KwPierLadderLater
    {
        private const float Half = KwPierLadderShape.Half, Out = KwPierLadderShape.Out, Rung = KwPierLadderShape.Rung, Top = 0.06f, TopRung = -0.12f, Hook = 0.3f;

        public static void Build(KwPierMesh mesh, KwPierKind kind, KwPierStyle style, float length, int seed)
        {
            KwPierPen pen = new KwPierPen(mesh, KwPierUv.For(kind, seed));
            System.Random random = new System.Random(seed);
            KwPierRungs made = style.Ladder;
            foreach (float side in new[] { -1f, 1f })
                Rail(pen, made, random, side, length);
            for (float y = -length + Rung; y <= TopRung + 0.01f; y += Rung)
                Across(pen, made, random, y);
            foreach (float side in new[] { -1f, 1f })
                Hang(pen, made, side);
        }

        private static void Rail(KwPierPen pen, KwPierRungs made, System.Random random, float side, float length)
        {
            Vector3 foot = new Vector3(side * Half, -length, Out), top = new Vector3(side * Half, Top, Out);
            float lean = KwPierRough.Draw(random, -0.02f, 0.02f), bend = KwPierRough.Draw(random, -0.018f, 0.018f), start = KwPierRough.Draw(random, 0f, 6.28f);
            if (made.Rail == "square")
            {
                pen.Timber(foot, top, Vector3.forward, made.Thick * 2f, made.Thick * 2.2f, made.Thick * 0.3f, made.Thick * 0.3f);
                return;
            }
            if (made.Rail == "log")
            {
                Vector3 middle = Vector3.Lerp(foot, top, 0.5f) + Vector3.right * bend;
                KwPierStem.Draw(pen, new[] { foot + Vector3.right * lean, middle, top }, i => made.Thick * (1.1f - 0.08f * i), 8, true);
                return;
            }
            foreach (float turn in new[] { 0f, Mathf.PI })
                KwPierStem.Draw(pen, KwPierStem.Wound(foot, top, made.Thick * 0.62f, start + turn, 8f * length * side, 0.12f), _ => made.Thick * 0.8f, 5, true);
        }

        // One rung across at a height: a stick with its ends past the rails, a bar between them, or a flat tread.
        private static void Across(KwPierPen pen, KwPierRungs made, System.Random random, float y)
        {
            float left = KwPierRough.Draw(random, 0.02f, 0.06f), right = KwPierRough.Draw(random, 0.02f, 0.06f), tilt = KwPierRough.Draw(random, -0.01f, 0.01f);
            Vector3 a = new Vector3(-Half, y, Out), b = new Vector3(Half, y, Out);
            if (made.Rung == "bar")
                pen.Mesh.Round(a, b, made.Round, made.Round, Bar(pen), pen.Uv, true, true);
            else if (made.Rung == "tread")
                pen.Board(a, b, Vector3.up, 0.11f, made.Round * 2f, 0.005f);
            else if (made.Rail == "square")
                pen.Mesh.Round(a - Vector3.right * 0.045f, b + Vector3.right * 0.045f, made.Round, made.Round, pen.Uv.Timber, pen.Uv, true, true);
            else
                KwPierStem.Draw(pen, new[] { a + new Vector3(-left, -tilt, 0.012f), b + new Vector3(right, tilt, 0.012f) }, i => made.Round * (1f - 0.12f * i), 6, true);
        }

        private static System.Func<float, Vector3> Bar(KwPierPen pen) => length => pen.Uv.Band(length, 0.1f);

        // A rail's hook: a flat bar up the rail's outer face, over its head and back over the deck's edge, its end turned down a little.
        private static void Hang(KwPierPen pen, KwPierRungs made, float side)
        {
            float x = side * Half, face = Out + made.Thick * 1.1f + 0.006f, over = Top + 0.007f;
            pen.Strap(new Vector3(x, -0.26f, face), new Vector3(x, over + 0.006f, face), Vector3.forward, 0.05f, 0.012f);
            pen.Strap(new Vector3(x, over, face), new Vector3(x, over, -0.02f), Vector3.up, 0.05f, 0.012f);
            pen.Strap(new Vector3(x, over, -0.02f), new Vector3(x, 0.012f, -0.11f), new Vector3(0f, 1f, -0.55f).normalized, 0.05f, 0.012f);
            pen.Strap(new Vector3(x, 0.012f, -0.105f), new Vector3(x, 0.012f, -Hook), Vector3.up, 0.05f, 0.012f);
            pen.Stud(new Vector3(x, 0.018f, -Hook + 0.045f), Vector3.up, 0.015f, 0.01f);
            pen.Stud(new Vector3(x, -0.2f, face + 0.006f), Vector3.forward, 0.015f, 0.01f);
        }
    }
}
