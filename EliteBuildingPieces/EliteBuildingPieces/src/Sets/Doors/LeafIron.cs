using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The metal on a leaf, in whatever metal its tier uses: studs, bands right across the boards, pull rings and grips. Each
    /// is laid on one side of a leaf (side: the way it faces along z), its back sunk a little into the wood. The pointed
    /// strap hinges are the darkwood door's own (<see cref="Darkwood.DarkwoodIron"/>).
    /// </summary>
    public static class LeafIron
    {
        private const float Sunk = 0.004f;

        /// <summary>A nail head; depth is how far the leaf's side is from its middle.</summary>
        public static void Stud(Shape s, Swatch iron, float x, float y, float radius, float depth, int side) =>
            s.Lathe(Frame.At(x, y, side * (depth - Sunk)).TurnX(side * 90f), new[] { new Vector2(radius, 0f), new Vector2(0f, radius * 0.75f) }, iron, 5);

        /// <summary>A flat band from one x to another, nailed about every third of a metre.</summary>
        public static void Band(Shape s, Swatch iron, float left, float right, float y, float high, float depth, int side)
        {
            const float thick = 0.026f;
            s.Box(Frame.At((left + right) * 0.5f, y, side * (depth + thick * 0.5f - Sunk)), new Vector3(right - left, high, thick), iron, 0);
            int count = Mathf.Max(2, Mathf.RoundToInt((right - left) / 0.36f) + 1);
            for (int i = 0; i < count; i++)
                Stud(s, iron, Mathf.Lerp(left + 0.07f, right - 0.07f, i / (count - 1f)), y, high * 0.24f, depth + thick - Sunk, side);
        }

        /// <summary>A pull ring hanging from its plate, round or with as many corners as asked.</summary>
        public static void Ring(Shape s, Swatch iron, float x, float y, float radius, float depth, int side, int sides = 8)
        {
            float bar = radius * 0.2f;
            s.Box(Frame.At(x, y + radius * 0.95f, side * (depth + 0.01f)), new Vector3(radius * 1.15f, radius * 1.5f, 0.028f), iron, 1, 0.007f);
            s.Box(Frame.At(x, y + radius, side * (depth + 0.034f)), new Vector3(bar * 2.6f, bar * 2.6f, 0.056f), iron, 1, 0.006f);
            List<Vector3> round = new List<Vector3>();
            for (int i = 0; i < sides; i++)
            {
                float a = 2f * Mathf.PI * i / sides + Mathf.PI * 0.5f;
                round.Add(new Vector3(x + Mathf.Cos(a) * radius, y + Mathf.Sin(a) * radius, side * (depth + 0.042f)));
            }
            s.Sweep(round, _ => bar, iron, 5, true);
        }

        /// <summary>An upright grip standing off the leaf, its two ends beaten flat, its middle at this height.</summary>
        public static void Grip(Shape s, Swatch iron, float x, float y, float high, float depth, int side)
        {
            float half = high * 0.5f, off = depth + 0.075f;
            Vector3 At(float up, float z) => new Vector3(x, y + up, side * z);
            Vector3[] bend = { At(-half, depth), At(-half * 0.72f, depth + 0.035f), At(-half * 0.55f, off), At(half * 0.55f, off), At(half * 0.72f, depth + 0.035f), At(half, depth) };
            s.Sweep(bend, share => Mathf.Lerp(0.014f, 0.024f, 1f - Mathf.Abs(share - 0.5f) * 2f), iron, 6);
            foreach (float end in new[] { -half, half })
                s.Box(Frame.At(x, y + end, side * (depth + 0.006f)), new Vector3(0.05f, 0.08f, 0.02f), iron, 1, 0.006f);
        }
    }
}
