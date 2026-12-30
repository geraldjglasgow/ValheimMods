using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// Ribs and mouldings of rough stone: the section drawn along the line as single stones, each a little uneven and bulging, with
    /// worn joints between them, in the face of the game's stone walls. A rib has too many stones to make each of a block of
    /// the game's; these keep its soft edges with a tenth of the corners.
    /// </summary>
    public static class HewnRib
    {
        private const float Groove = 0.04f, Worn = 0.045f, Uneven = 0.012f, Belly = 0.022f;

        /// <summary>
        /// The section along the line, parted at the joints. What lies on the plane where the next bay begins (so far across)
        /// stays true, so that two halves of a rib make a whole one.
        /// </summary>
        public static void Draw(Shape s, Mason m, Line line, Section section, float[] joints, float plane = float.MaxValue)
        {
            List<float> rows = Rows(joints);
            Vector3[,] points = new Vector3[rows.Count, section.Sides + 1], out_ = new Vector3[rows.Count, section.Sides + 1];
            for (int row = 0; row < rows.Count; row++)
            {
                for (int i = 0; i <= section.Sides; i++)
                {
                    Vector2 corner = section.Corner(i), facing = section.Mitre(i), at = corner + facing * Proud(s, row, Mathf.Abs(corner.x) > plane - 0.001f);
                    points[row, i] = line.At(rows[row], at.x, at.y);
                    out_[row, i] = line.At(rows[row], at.x + facing.x * 0.01f, at.y + facing.y * 0.01f) - points[row, i];
                }
            }
            Skin(s, m, rows, section, points, out_);
        }

        // Four lines of corners to a stone: its joint, where its worn edge ends, its middle and the other edge.
        private static List<float> Rows(float[] joints)
        {
            List<float> rows = new List<float>();
            for (int i = 0; i + 1 < joints.Length; i++)
                rows.AddRange(new[] { joints[i], joints[i] + Worn, (joints[i] + joints[i + 1]) * 0.5f, joints[i + 1] - Worn });
            rows.Add(joints[joints.Length - 1]);
            return rows;
        }

        // How far a corner stands out of the true section: in at a joint, out on a stone's middle.
        private static float Proud(Shape s, int row, bool true_)
        {
            float uneven = s.Vary(-Uneven, Uneven);
            return row % 4 == 0 ? -Groove : true_ ? 0f : row % 4 == 2 ? Belly * 0.5f + uneven : uneven;
        }

        private static void Skin(Shape s, Mason m, List<float> rows, Section section, Vector3[,] points, Vector3[,] out_)
        {
            MeshPart part = s.Part(m.Face.Look);
            int first = part.Points.Count, across = section.Sides + 1;
            float length = rows[rows.Count - 1];
            Vector2 size = new Vector2(length, section.Length), place = m.Face.Place(length, section.Length, s.Random);
            for (int row = 0; row < rows.Count; row++)
            {
                for (int i = 0; i < across; i++)
                    part.Vertex(points[row, i], Normal(points, row, i, out_[row, i]), m.Face.At(rows[row], section.Corners[i], size, place));
            }
            for (int row = 0; row + 1 < rows.Count; row++)
            {
                for (int i = 0; i + 1 < across; i++)
                {
                    int a = first + row * across + i, c = a + across;
                    part.Triangle(a, a + 1, c + 1);
                    part.Triangle(a, c + 1, c);
                }
            }
        }

        // The way the skin faces at a corner, from its neighbours along and across.
        private static Vector3 Normal(Vector3[,] points, int row, int i, Vector3 out_)
        {
            int rows = points.GetLength(0) - 1, across = points.GetLength(1) - 1;
            Vector3 along = points[Mathf.Min(rows, row + 1), i] - points[Mathf.Max(0, row - 1), i];
            Vector3 over = points[row, Mathf.Min(across, i + 1)] - points[row, Mathf.Max(0, i - 1)];
            Vector3 normal = Vector3.Cross(along, over);
            return Vector3.Dot(normal, out_) < 0f ? normal * -1f : normal;
        }
    }
}
