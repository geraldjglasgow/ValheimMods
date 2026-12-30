using System.Collections.Generic;
using System.Linq;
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

        /// <summary>A flat face over the last corner of a moulding that goes all round.</summary>
        public bool Capped { get; set; }

        /// <summary>A last corner of the section at the line's two ends, where they are closed; null leaves them open.</summary>
        public Vector2? Ended { get; set; }

        private bool Together(Vector2 at) => (line.At(0f, at.x, at.y) - line.At(line.Length * 0.4f, at.x, at.y)).sqrMagnitude < 1e-6f;

        // All round a column the line ends where it began.
        private bool Round => (line.At(0f, 0f, 0.1f) - line.At(line.Length, 0f, 0.1f)).sqrMagnitude < 1e-6f;

        public void Lay(Shape s, Mason m)
        {
            Vector3[,] points = Corners(s, out int edge);
            Vector2 place = m.Face.Place(line.Length, section.Length, s.Random);
            Skin(s, m, points, 0, edge, place);
            Skin(s, m, points, edge, section.Sides, place);
            int last = rows.Count - 1;
            if (Capped)
                Flat.Lay(s, m, Enumerable.Range(0, last).Select(row => points[row, section.Sides]), new Vector3(0f, 1f, 0f));
            foreach (int row in section.Closed || Ended.HasValue ? new[] { 0, last } : new int[0])
            {
                IEnumerable<Vector3> outline = Enumerable.Range(0, section.Sides + (section.Closed ? 0 : 1)).Select(i => points[row, i]);
                if (Ended.HasValue)
                    outline = outline.Append(line.At(rows[row], Ended.Value.x, Ended.Value.y));
                Flat.Lay(s, m, outline, line.Way(row == 0 ? 0f : line.Length) * (row == 0 ? -1f : 1f), Ended.HasValue ? Flat.Behind : 0f);
            }
        }

        // Every corner of the skin, along the line and across it, and the corner where it turns sharply.
        private Vector3[,] Corners(Shape s, out int edge)
        {
            Vector3[,] points = new Vector3[rows.Count, section.Sides + 1];
            edge = section.Sides;
            for (int i = 0; i <= section.Sides; i++)
            {
                Vector2 way = section.Mitre(i);
                bool stays = Mathf.Abs(section.Corner(i).x) > Plane - 0.001f;
                // What meets a wall's face on the grid line stays, and where the rows run together to a point.
                if ((Ended.HasValue && section.Corner(i).y == 0f) || Together(section.Corner(i)))
                    way = Vector2.zero;
                if (stays && section.Corner(i).y > 0f)
                    (edge, way) = (i, new Vector2(0f, way.y));
                for (int row = 0; row < rows.Count; row++)
                {
                    Vector2 at = section.Corner(i) + way * Proud(s, row, stays);
                    points[row, i] = section.Closed && i == section.Sides ? points[row, 0] : line.At(rows[row], at.x, at.y);
                }
                if (Round)
                    points[rows.Count - 1, i] = points[0, i];
            }
            return points;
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
        private void Skin(Shape s, Mason m, Vector3[,] points, int from, int to, Vector2 place)
        {
            if (to <= from)
                return;
            MeshPart part = s.Part(m.Face.Look);
            int first = part.Points.Count, across = to - from + 1;
            Vector2 size = new Vector2(line.Length, section.Length);
            for (int row = 0; row < rows.Count; row++)
            {
                for (int i = from; i <= to; i++)
                    part.Vertex(points[row, i], Normal(points, row, i, from, to), m.Face.At(rows[row], section.Corners[i], size, place));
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

        // The way the skin faces at a corner, from its neighbours along and across, on the side of its own face.
        private Vector3 Normal(Vector3[,] points, int row, int i, int from, int to)
        {
            int last = rows.Count - 1;
            bool turn = section.Closed && (i == from || i == to);
            Vector3 along = points[Mathf.Min(last, row + 1), i] - points[Mathf.Max(0, row - 1), i];
            Vector3 over = points[row, turn ? from + 1 : Mathf.Min(to, i + 1)] - points[row, turn ? to - 1 : Mathf.Max(from, i - 1)];
            Vector3 normal = Vector3.Cross(along, over);
            Vector2 at = section.Corner(i), off = at + section.Facing(Mathf.Clamp(i, from, to - 1)) * 0.01f;
            Vector3 out_ = line.At(rows[row], off.x, off.y) - line.At(rows[row], at.x, at.y);
            // Where the line runs together to a point there are no neighbours along it.
            return normal.sqrMagnitude < 1e-10f ? out_ : Vector3.Dot(normal, out_) < 0f ? normal * -1f : normal;
        }
    }
}
