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

        // From the grid line round the course's face; along a wall it is closed toward the wall too.
        private static Section Impost(Mason m, bool wall)
        {
            const float top = Low + VaultForm.Impost, in_ = VaultForm.ImpostIn;
            (float, float)[] face = m.Sawn
                ? new[] { (Low, 0f), (Low, in_ - 0.1f), (Low + 0.1f, in_), (top - 0.035f, in_), (top, in_ - 0.035f), (top, 0.2f) }
                : new[] { (Low, 0f), (Low, in_), (top, in_), (top, 0.2f) };
            return new Section((wall ? face.Prepend((Low + 0.08f, 0f)) : face).ToArray());
        }

        /// <summary>The springing course along the frame's x, its middle on the grid line and its face toward the frame's -z.</summary>
        public static void Course(Shape s, Mason m, Frame middle, float length)
        {
            Line line = Line.Straight(middle, length);
            Lay(s, m, line, line.Even(m.Sawn ? 2 : 3), true);
        }

        /// <summary>The springing stone over a column in the bay's corner, which lies at the frame's origin.</summary>
        public static void Springer(Shape s, Mason m, Frame corner)
        {
            Line line = Line.Corner(corner, VaultForm.ImpostIn);
            Lay(s, m, line, line.Even(2), false);
        }

        // A course's stones are parted by joints; a springer is one stone, its joint only the turn of its corner.
        private static void Lay(Shape s, Mason m, Line line, float[] joints, bool course)
        {
            Section section = Impost(m, course);
            Vector2 back = new Vector2(Low + VaultForm.Impost, 0f);
            if (!m.Sawn)
            {
                new HewnRib(line, section, joints) { Joined = !course, Deep = course ? HewnRib.Groove : HewnRib.Corner, Ended = back }.Lay(s, m);
                return;
            }
            SawnFace.Draw(s, m, line, section, joints, course);
            foreach (float end in new[] { 0f, line.Length })
                Flat.Lay(s, m, SawnFace.End(section, course).Append(back).Select(p => line.At(end, p.x, p.y)), line.Way(end) * (end > 0f ? 1f : -1f), Flat.Behind);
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
            float low = Low + VaultForm.Web + 0.015f, high = High - 0.03f, x = length * 0.5f - 0.02f;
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
            foreach ((float turn, float off, float length) in new[] { (0f, z, x), (90f, x, z), (180f, z, x), (270f, x, z) })
            {
                Line line = Line.Straight(Frame.Identity.TurnY(turn).Move(0f, 0f, -off), length * 2f);
                // Two of the four a little lower: their undersides cross at the corners.
                float low = High - VaultForm.Paved - (turn % 180f > 0f ? 0.003f : 0f);
                SawnFace.Draw(s, m, line, new Section((low, -0.06f), (low, 0f), (High - SawnFace.Edge, 0f)), line.Even(1), false);
            }
        }
    }
}
