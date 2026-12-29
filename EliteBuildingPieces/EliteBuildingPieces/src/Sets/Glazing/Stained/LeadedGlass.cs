using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Glazing.Stained
{
    /// <summary>
    /// A window of coloured panes held in iron cames, drawn like one is designed: first the signs (each lies in front of what
    /// comes after it), then the ground's panes, then the ground's lines. Every pane is cut to what still shows of it, so no
    /// two lie over each other and one always looks through a single layer.
    /// </summary>
    public sealed class LeadedGlass
    {
        private const float CameWide = 0.034f, CameDeep = 0.06f, Thick = 0.012f, Tilt = 0.14f;

        private readonly Shape shape;
        private readonly Vector2[] rim;
        private readonly List<List<Vector2>> taken = new List<List<Vector2>>();

        /// <summary>Glass within this rim, a little of it hidden in the frame.</summary>
        public LeadedGlass(Shape shape, Vector2[] rim)
        {
            (this.shape, this.rim) = (shape, rim);
        }

        /// <summary>A sign's part, of any outline, with a came all round it.</summary>
        public void Sign(Look colour, params Vector2[] outline)
        {
            if (PaneCutter.Area(outline) < 0f)
                System.Array.Reverse(outline);
            for (int i = 0; i < outline.Length; i++)
                Line(outline[i], outline[(i + 1) % outline.Length]);
            List<List<Vector2>> triangles = PaneCutter.Triangles(outline);
            Panes(colour, triangles);
            taken.AddRange(triangles);
        }

        /// <summary>One given by its right side, from top to bottom, both ends on the middle line.</summary>
        public void Even(Look colour, params Vector2[] right) =>
            Sign(colour, right.Concat(right.Reverse().Where(p => p.x > 0.0001f).Select(Mirrored)).ToArray());

        /// <summary>One on the right side, and the same on the left.</summary>
        public void Pair(Look colour, params Vector2[] right)
        {
            Sign(colour, (Vector2[])right.Clone());
            Sign(colour, right.Select(Mirrored).ToArray());
        }

        private static Vector2 Mirrored(Vector2 p) => new Vector2(-p.x, p.y);

        /// <summary>A pane of the ground, convex; what the signs cover of it is left out.</summary>
        public void Ground(Look colour, params Vector2[] outline)
        {
            if (PaneCutter.Area(outline) < 0f)
                System.Array.Reverse(outline);
            Panes(colour, new List<List<Vector2>> { PaneCutter.Inside(outline, rim) });
        }

        private void Panes(Look colour, List<List<Vector2>> panes)
        {
            foreach (List<Vector2> gone in taken)
                panes = PaneCutter.Without(panes, gone);
            // Each pane sits a little askew in its came, so each takes the light its own way.
            Vector2 lean = new Vector2(shape.Vary(-Tilt, Tilt), shape.Vary(-Tilt, Tilt)), place = new Vector2(shape.Vary(0f, 1f), shape.Vary(0f, 1f));
            foreach (List<Vector2> pane in panes.Where(p => p.Count > 2))
            {
                Vector2[] map = pane.Select(p => Swatches.Crystal.At(p.y, p.x, Vector2.one, place)).ToArray();
                foreach (float side in new[] { 1f, -1f })
                    shape.Part(colour).Polygon(pane.Select(p => new Vector3(p.x, p.y, side * Thick)).ToArray(), map, new Vector3(lean.x, lean.y, side).normalized);
            }
        }

        /// <summary>A came between two points, where no sign lies over it. Its section is a flat diamond, so crossing ones never share a face.</summary>
        public void Line(Vector2 a, Vector2 b)
        {
            IEnumerable<(Vector2 A, Vector2 B)> parts = PaneCutter.Line(a, b, rim, true);
            foreach (List<Vector2> gone in taken)
                parts = parts.SelectMany(p => PaneCutter.Line(p.A, p.B, gone, false)).ToList();
            foreach ((Vector2 from, Vector2 to) in parts.ToList())
            {
                if (Vector2.Distance(from, to) > 0.012f)
                    Came(from, to);
            }
        }

        private void Came(Vector2 a, Vector2 b)
        {
            Vector2 way = (b - a).normalized * (CameWide * 0.35f), aside = new Vector2(-way.y, way.x).normalized * (CameWide * 0.5f);
            (a, b) = (a - way, b + way);
            Vector3 On(Vector2 p, float z) => new Vector3(p.x, p.y, z);
            foreach (float side in new[] { 1f, -1f })
            {
                foreach (float face in new[] { 1f, -1f })
                {
                    Vector3 facing = new Vector3(aside.x * side / (CameWide * CameWide) * 2f, aside.y * side / (CameWide * CameWide) * 2f, face / CameDeep).normalized;
                    Crystal.Fretwork.Face(shape, Frame.Identity, Swatches.Iron, On(way, 0f).normalized, facing,
                        On(a + aside * side, 0f), On(b + aside * side, 0f), On(b, face * CameDeep * 0.5f), On(a, face * CameDeep * 0.5f));
                }
            }
        }
    }
}
