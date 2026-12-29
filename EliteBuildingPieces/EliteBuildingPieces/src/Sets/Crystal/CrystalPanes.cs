using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;
using UnityEngine.Rendering;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// The crystal panes of the windows: each a thin slab split into a few flat facets round a high point, so its
    /// thickness is uneven and its facets catch the light apart, like hammered crystal. A pane has no edges of its own
    /// (its rim is always sunk in the timber round it), so from any side one sees a single see-through layer.
    /// </summary>
    public static class CrystalPanes
    {
        /// <summary>How far a pane's rim reaches into the timber round it.</summary>
        public const float Sunk = 0.025f;

        /// <summary>A pane in the frame's x-y plane, its rim's corners in order round it.</summary>
        public static void Pane(Shape s, Frame at, params Vector2[] rim)
        {
            Vector2 middle = Vector2.zero, place = new Vector2(s.Vary(0f, 1f), s.Vary(0f, 1f));
            foreach (Vector2 corner in rim)
                middle += corner / rim.Length;
            middle = Vector2.Lerp(middle, rim[s.Random.Next(rim.Length)], s.Vary(0.1f, 0.35f));
            float half = s.Vary(0.016f, 0.024f);
            foreach (float side in new[] { 1f, -1f })
            {
                Vector3 top = new Vector3(middle.x, middle.y, side * (half + s.Vary(0.014f, 0.03f)));
                for (int i = 0; i < rim.Length; i++)
                    Facet(s, at, place, side, On(rim[i], side * half), On(rim[(i + 1) % rim.Length], side * half), top);
            }
        }

        /// <summary>A four-cornered pane filling the opening between two corners, its rim sunk in the timber.</summary>
        public static void Pane(Shape s, Frame at, float left, float right, float bottom, float top) =>
            Pane(s, at, new Vector2(left - Sunk, bottom - Sunk), new Vector2(right + Sunk, bottom - Sunk),
                new Vector2(right + Sunk, top + Sunk), new Vector2(left - Sunk, top + Sunk));

        private static Vector3 On(Vector2 p, float z) => new Vector3(p.x, p.y, z);

        private static void Facet(Shape s, Frame at, Vector2 place, float side, params Vector3[] corners)
        {
            Vector3 normal = Vector3.Cross(corners[1] - corners[0], corners[2] - corners[0]).normalized;
            if (normal.z * side < 0f)
                normal *= -1f;
            List<Vector3> laid = new List<Vector3>();
            List<Vector2> map = new List<Vector2>();
            foreach (Vector3 corner in corners)
            {
                laid.Add(at.Point(corner));
                map.Add(Swatches.Crystal.At(corner.y, corner.x, Vector2.one, place));
            }
            s.Part(Looks.Crystal).Polygon(laid, map, at.Way(normal));
        }

        /// <summary>The see-through looks: the crystal and its coloured copies, all named after it.</summary>
        public static bool IsPane(string look) => look.StartsWith("crystal", System.StringComparison.Ordinal);

        /// <summary>
        /// Lets the sun through: the panes throw no shadow, where the game's crystal wall throws a thin one. In the game
        /// only, on the prefab.
        /// </summary>
        public static void LetLightIn(GameObject piece)
        {
            foreach (MeshRenderer renderer in piece.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (IsPane(renderer.name))
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
            }
        }
    }
}
