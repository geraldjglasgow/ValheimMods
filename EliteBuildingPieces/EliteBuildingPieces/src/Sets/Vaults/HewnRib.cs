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
    public sealed class HewnRib
    {
        private const float Worn = 0.045f, Uneven = 0.012f, Belly = 0.022f;

        /// <summary>How deep a joint is, and how much comes off a moulding's corner: just more than its edge.</summary>
        public const float Groove = 0.04f, Corner = 0.018f;

        private readonly Line line;
        private readonly Section section;
        private readonly List<float> rows = new List<float>();

        /// <summary>The section along the line, parted at the joints (both ends too).</summary>
        public HewnRib(Line line, Section section, float[] joints)
        {
            (this.line, this.section) = (line, section);
            // Four lines of corners to a stone: its joint, where its worn edge ends, its middle and the other edge.
            for (int i = 0; i + 1 < joints.Length; i++)
                rows.AddRange(new[] { joints[i], joints[i] + Worn, (joints[i] + joints[i + 1]) * 0.5f, joints[i + 1] - Worn });
            rows.Add(joints[joints.Length - 1]);
        }

        /// <summary>
        /// Where the next bay begins, so far across: what lies there stays true and keeps a sharp edge, so that two halves of a
        /// rib make a whole one.
        /// </summary>
        public float Plane { get; set; } = float.MaxValue;

        /// <summary>How deep the joints are. Where they are only the turns of a square moulding they are <see cref="Corner"/> deep.</summary>
        public float Deep { get; set; } = Groove;

        /// <summary>The line's two ends are no joints: the next piece's stone goes on from them.</summary>
        public bool Joined { get; set; }

        public void Lay(Shape s, Mason m)
        {
            Vector3[,] points = new Vector3[rows.Count, section.Sides + 1], out_ = new Vector3[rows.Count, section.Sides + 1];
            int edge = section.Sides;
            for (int i = 0; i <= section.Sides; i++)
            {
                Vector2 way = section.Mitre(i);
                bool stays = Mathf.Abs(section.Corner(i).x) > Plane - 0.001f;
                if (stays && section.Corner(i).y > 0f)
                    (edge, way) = (i, new Vector2(0f, way.y));
                for (int row = 0; row < rows.Count; row++)
                {
                    Vector2 at = section.Corner(i) + way * Proud(s, row, stays);
                    points[row, i] = line.At(rows[row], at.x, at.y);
                    out_[row, i] = line.At(rows[row], at.x + way.x * 0.01f, at.y + way.y * 0.01f) - points[row, i];
                }
            }
            Vector2 place = m.Face.Place(line.Length, section.Length, s.Random);
            Skin(s, m, points, out_, 0, edge, place);
            Skin(s, m, points, out_, edge, section.Sides, place);
        }

        // How far a corner stands out of the true section: in at a joint, out on a stone's middle.
        private float Proud(Shape s, int row, bool stays)
        {
            float uneven = s.Vary(-Uneven, Uneven);
            if (Joined && (row == 0 || row == rows.Count - 1))
                return 0f;
            return row % 4 == 0 ? -Deep : stays ? 0f : row % 4 == 2 ? Belly * 0.5f + uneven : uneven;
        }

        // The skin between two of the section's corners, soft in between, sharp at both.
        private void Skin(Shape s, Mason m, Vector3[,] points, Vector3[,] out_, int from, int to, Vector2 place)
        {
            if (to <= from)
                return;
            MeshPart part = s.Part(m.Face.Look);
            int first = part.Points.Count, across = to - from + 1;
            Vector2 size = new Vector2(line.Length, section.Length);
            for (int row = 0; row < rows.Count; row++)
            {
                for (int i = from; i <= to; i++)
                    part.Vertex(points[row, i], Normal(points, row, i, from, to, out_[row, i]), m.Face.At(rows[row], section.Corners[i], size, place));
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
        private static Vector3 Normal(Vector3[,] points, int row, int i, int from, int to, Vector3 out_)
        {
            int last = points.GetLength(0) - 1;
            Vector3 along = points[Mathf.Min(last, row + 1), i] - points[Mathf.Max(0, row - 1), i];
            Vector3 over = points[row, Mathf.Min(to, i + 1)] - points[row, Mathf.Max(from, i - 1)];
            Vector3 normal = Vector3.Cross(along, over);
            return Vector3.Dot(normal, out_) < 0f ? normal * -1f : normal;
        }
    }
}
