using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// What makes the vaults whole besides their undersides and ends: the course they spring from, their outer sides and the
    /// paved top. Between two bays most of it is not seen, so it stays plain.
    /// </summary>
    public static class VaultBody
    {
        private const float Half = VaultForm.Half, Low = VaultForm.Low, High = VaultForm.High, Back = 0.03f;

        private static Section Impost(Mason m)
        {
            const float top = Low + VaultForm.Impost, in_ = VaultForm.ImpostIn;
            return m.Sawn
                ? new Section((Low, 0f), (Low, in_ - 0.1f), (Low + 0.1f, in_), (top - 0.02f, in_), (top, in_ - 0.02f), (top, 0.2f))
                : new Section((Low, 0f), (Low, in_), (top, in_), (top, 0.2f));
        }

        /// <summary>The springing course along the frame's x, its middle on the grid line and its face toward the frame's -z.</summary>
        public static void Course(Shape s, Mason m, Frame middle, float length)
        {
            Line line = Line.Straight(middle, length);
            Lay(s, m, line, line.Even(m.Sawn ? 2 : 3), true);
            Cap(s, m, line, 0f, middle.X * -1f);
            Cap(s, m, line, length, middle.X);
        }

        /// <summary>The springing stone over a column in the bay's corner, which lies at the frame's origin.</summary>
        public static void Springer(Shape s, Mason m, Frame corner)
        {
            Line line = Line.Corner(corner, VaultForm.ImpostIn);
            Lay(s, m, line, line.Even(2), false);
            Cap(s, m, line, 0f, corner.X);
            Cap(s, m, line, line.Length, corner.Z);
        }

        private static void Lay(Shape s, Mason m, Line line, float[] joints, bool chamfered)
        {
            if (m.Sawn)
                SawnFace.Draw(s, m, line, Impost(m), joints, chamfered);
            else
                new HewnRib(line, Impost(m), joints) { Joined = !chamfered, Deep = chamfered ? HewnRib.Groove : HewnRib.Corner }.Lay(s, m);
        }

        // The cut through a springing course where the bay ends.
        private static void Cap(Shape s, Mason m, Line line, float along, Vector3 facing)
        {
            Section section = Impost(m);
            List<Vector2> outline = Enumerable.Range(0, section.Sides + 1).Select(section.Corner).Append(new Vector2(Low + VaultForm.Impost, 0f)).ToList();
            s.Part(m.Face.Look).Polygon(outline.ConvertAll(p => line.At(along, p.x, p.y)), outline.ConvertAll(p => m.Face.At(p.x - Low, p.y, Vector2.one, Vector2.zero)), facing);
        }

        /// <summary>The outer side of a vault along the frame's x, its middle at the frame's origin, seen from the frame's -z.</summary>
        public static void Side(Shape s, Mason m, Frame middle, float length)
        {
            if (!m.Sawn)
            {
                RoughFace.Sheet(m, length, High - VaultForm.Paved + 0.04f - Low, 0.7f).Map(p => new Vector3(p.x - length * 0.5f, Low + p.y, Back - p.z * 0.4f)).Lay(s, middle);
                return;
            }
            Vector3 Place(Vector3 p) => middle.Point(new Vector3(p.x, p.y, 0.02f - p.z));
            float[] heights = { Low, -0.02f, High - VaultForm.Paved + 0.03f };
            for (int i = 0; i < 2; i++)
            {
                float split = i == 0 ? 0f : length * 0.25f;
                SawnFace.Stone(s, m, (length * -0.5f, split), (heights[i], heights[i + 1]), Place);
                SawnFace.Stone(s, m, (split, length * 0.5f), (heights[i], heights[i + 1]), Place);
            }
        }

        /// <summary>The crown of a half vault, cut upright where it leans on its wall: a plain face at the frame's -z, seen before the wall is there.</summary>
        public static void Crown(Shape s, Mason m, Frame middle, float length)
        {
            float low = Low + VaultForm.Web - 0.05f, high = High - 0.03f, x = length * 0.5f - 0.02f;
            Vector3[] corners = { new Vector3(-x, low, 0f), new Vector3(-x, high, 0f), new Vector3(x, high, 0f), new Vector3(x, low, 0f) };
            s.Part(m.Face.Look).Polygon(corners.Select(middle.Point).ToArray(), corners.Select(p => m.Face.At(p.x + x, p.y - low, Vector2.one, Vector2.zero)).ToArray(), middle.Z * -1f);
        }

        /// <summary>The paved top over a bay of this size round the middle: the stone floor's own tiles, or sawn slabs of 2 m.</summary>
        public static void Top(Shape s, Mason m, float x, float z)
        {
            if (!m.Sawn)
            {
                Hewn flags = m.Paving().Between(1, 0.5f - VaultForm.Paved, 9f, m.PavingSide);
                if (x < Half)
                    flags.Between(0, -x, x, m.PavingSide);
                if (z < Half)
                    flags.Between(2, -z, z, m.PavingSide);
                flags.Move(0f, High - 0.5f, 0f).Lay(s);
                return;
            }
            for (float left = -x; left < x - 0.01f; left += 2f)
            {
                for (float near = -z; near < z - 0.01f; near += 2f)
                    SawnFace.Stone(s, m, (left, left + 2f), (near, near + 2f), p => new Vector3(p.x, High + p.z, p.y));
            }
            Section edge = new Section((High - VaultForm.Paved, -0.06f), (High - VaultForm.Paved, 0f), (High - SawnFace.Edge, 0f));
            foreach ((float turn, float off, float length) in new[] { (0f, z, x), (90f, x, z), (180f, z, x), (270f, x, z) })
            {
                Line line = Line.Straight(Frame.Identity.TurnY(turn).Move(0f, 0f, -off), length * 2f);
                SawnFace.Draw(s, m, line, edge, line.Even(1), false);
            }
        }
    }
}
