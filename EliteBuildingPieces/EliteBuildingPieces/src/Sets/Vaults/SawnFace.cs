using System;
using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Rounds;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// The faces of smooth ashlar, as black marble and grausten are cut: every stone flat, a chamfer along the joints that show,
    /// and a place of its own in the stone's picture, so one stone is told from the next. What other stones hide is left out.
    /// </summary>
    public static class SawnFace
    {
        /// <summary>How wide the chamfers are.</summary>
        public const float Edge = 0.022f;

        private const float Deep = 0.12f;

        // A side of a section narrower than this runs through its joints: a chamfer there would not be seen.
        private const float Broad = 0.085f;

        /// <summary>
        /// A rib or a moulding: the section drawn along the line, cut into stones at the joints given (both ends too). Without
        /// chamfers the joints are only where a moulding turns its corners.
        /// </summary>
        public static void Draw(Shape s, Mason m, Line line, Section section, float[] joints, bool chamfered = true)
        {
            for (int i = 0; i + 1 < joints.Length; i++)
            {
                Vector2 place = new Vector2(s.Vary(0f, 1f), s.Vary(0f, 1f));
                float edge = chamfered ? Edge : 0f;
                for (int side = 0; side < section.Sides; side++)
                {
                    Vector4[] face = Outline(section, side, joints[i], joints[i + 1], edge);
                    Facet(s, m, line, section, side, place, face);
                    if (edge == 0f || section.Wide(side) < Broad)
                        continue;
                    foreach ((float at, float in_) in new[] { (joints[i], edge), (joints[i + 1], -edge) })
                    {
                        Vector2 low = Worn(section, side, edge), high = Worn(section, side + 1, edge), a = section.Corner(side), b = section.Corner(side + 1);
                        Facet(s, m, line, section, side, place, On(at, low), On(at, high), On(at + in_, b), On(at + in_, a));
                    }
                }
            }
        }

        private static Vector4 On(float along, Vector2 p) => new Vector4(along, p.x, p.y, 0f);

        // Where a corner of the section lies at a joint: in by a chamfer's width behind each broad side it belongs to.
        private static Vector2 Worn(Section section, int corner, float edge)
        {
            Vector2 at = section.Corner(corner);
            for (int i = corner - 1; i <= corner; i++)
            {
                int side = section.Closed ? (i + section.Sides) % section.Sides : i;
                if (side >= 0 && side < section.Sides && section.Wide(side) >= Broad)
                    at -= section.Facing(side) * edge;
            }
            return at;
        }

        /// <summary>The section's corners as they are at a joint, or at the end of a row of stones: what closes it there.</summary>
        public static Vector2[] End(Section section, bool chamfered = true) =>
            Enumerable.Range(0, section.Sides + 1).Select(i => Worn(section, i, chamfered ? Edge : 0f)).ToArray();

        // A side's own face: a broad one ends where its chamfers begin, a narrow one runs on to the joint and round the notch
        // that the chamfer of the broad side beside it cuts into its rim.
        private static Vector4[] Outline(Section section, int side, float from, float to, float edge)
        {
            Vector2 a = section.Corner(side), b = section.Corner(side + 1);
            if (edge == 0f || section.Wide(side) >= Broad)
                return new[] { On(from + edge, a), On(from + edge, b), On(to - edge, b), On(to - edge, a) };
            List<Vector4> outline = new List<Vector4>();
            void Corner(float joint, float in_, int corner, bool before)
            {
                Vector2 worn = Worn(section, corner, edge), true_ = section.Corner(corner);
                bool notched = (worn - true_).sqrMagnitude > 1e-8f;
                if (notched && before)
                    outline.Add(On(joint + in_, true_));
                outline.Add(On(joint, worn));
                if (notched && !before)
                    outline.Add(On(joint + in_, true_));
            }
            Corner(from, edge, side, true);
            Corner(from, edge, side + 1, false);
            Corner(to, -edge, side + 1, true);
            Corner(to, -edge, side, false);
            return outline.ToArray();
        }

        // One flat face, each corner given as metres along the line, across it and out of it.
        private static void Facet(Shape s, Mason m, Line line, Section section, int side, Vector2 place, params Vector4[] outline)
        {
            Vector3[] corners = Array.ConvertAll(outline, p => line.At(p.x, p.y, p.z));
            Vector2 a = section.Corner(side), b = section.Corner(side + 1), way = (b - a).normalized, middle = (a + b) * 0.5f, off = middle + section.Facing(side) * 0.01f;
            Vector2[] map = Array.ConvertAll(outline, p => m.Face.At(p.x, section.Corners[side] + Vector2.Dot(new Vector2(p.y, p.z) - a, way), Vector2.one, place));
            float half = (outline[0].x + outline[outline.Length - 1].x) * 0.5f;
            Vector3 out_ = line.At(half, off.x, off.y) - line.At(half, middle.x, middle.y), turn = Vector3.zero;
            for (int i = 1; i + 1 < corners.Length; i++)
                turn += Vector3.Cross(corners[i] - corners[0], corners[i + 1] - corners[0]);
            s.Part(m.Face.Look).Polygon(corners, map, (Vector3.Dot(turn, out_) < 0f ? turn * -1f : turn).normalized);
        }

        /// <summary>
        /// One stone of a flat or bent face, measured out flat (metres along, across and out of the face) and moved to its place
        /// by the map: its face and the chamfers round it. The cuts are planes of the flat stone, without a chamfer.
        /// </summary>
        public static void Stone(Shape s, Mason m, (float From, float To) along, (float From, float To) across, Func<Vector3, Vector3> to, params (Vector3 At, Vector3 Off)[] cuts)
        {
            Solid stone = Solid.Box(new Vector3(along.From, across.From, -Deep), new Vector3(along.To, across.To, 0f));
            foreach (float way in new[] { 1f, -1f })
            {
                stone.Cut(new Vector3(way > 0f ? along.To - Edge : along.From + Edge, 0f, 0f), new Vector3(way, 0f, 1f));
                stone.Cut(new Vector3(0f, way > 0f ? across.To - Edge : across.From + Edge, 0f), new Vector3(0f, way, 1f));
            }
            foreach ((Vector3 at, Vector3 off) in cuts)
                stone.Cut(at, off);
            Bent.Lay(s, stone, to, m.Face, 0, n => n.z < 0.1f);
        }
    }
}
