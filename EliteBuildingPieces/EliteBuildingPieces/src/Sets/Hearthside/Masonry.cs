using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hearthside
{
    /// <summary>
    /// The set's stonework: the game's own irregular stone block laid to size, tapered or dressed as a slab, and the open
    /// end of a flue (a dark hole in a stone collar), so every section shows a chimney's mouth when nothing stands on it.
    /// </summary>
    public static class Masonry
    {
        /// <summary>Half the chimney's outside, half its collar's and half the hole in it, in metres.</summary>
        public const float Outer = 0.45f, Collar = 0.48f, Hole = 0.27f;

        /// <summary>How tall the collar at the top of every section is.</summary>
        public const float CollarTall = 0.16f;

        private const string Rock = "stone_wall_1x1", RockChild = "new/stone_hgih";

        /// <summary>The dark laid stones of the game's hearth, on its inside.</summary>
        public static readonly Swatch Lining = new Swatch(Look.Of("hearth", "HearthNew_mat", "HearthBroken_mat"), Rect.MinMaxRect(0.185f, 0.60f, 0.285f, 0.90f), true, 3.4f, 1f);

        /// <summary>Black cinders, the unlit bed of the game's hearth: the depth of a flue and the floor of a firebox.</summary>
        public static readonly Swatch Cinders = new Swatch(Look.Of("hearth", "HearthAshes_mat"), Rect.MinMaxRect(0.02f, 0.1f, 0.3f, 0.9f), true, 2f, 1f);

        /// <summary>The game's one metre stone block, filling this size round the frame.</summary>
        public static void Block(Shape s, Frame at, Vector3 size) =>
            s.Borrow(Rock, RockChild, at, size);

        /// <summary>A dressed slab with worn edges (the game's stone floor, in the walls' stone).</summary>
        public static void Slab(Shape s, Frame at, Vector3 size) =>
            s.Carve("stone_floor_2x2", "new/high", at, new Vector3(size.x * 0.5f, size.y, size.z * 0.5f), Swatches.Stone);

        /// <summary>
        /// The stone block stretched between a foot and a head of other sizes (x, z ranges at two heights). A range from its high
        /// end to its low one lays the block mirrored.
        /// </summary>
        public static void Tapered(Shape s, Vector4 foot, float low, Vector4 head, float high) =>
            RockMesh.Lay(s, Rock, RockChild, p => Between(p, foot, low, head, high), (p, n) => Turned(p, n, foot, low, head, high) * (foot.y < foot.x ? -1f : 1f), foot.y < foot.x);

        private static Vector3 Between(Vector3 p, Vector4 foot, float low, Vector4 head, float high)
        {
            float up = p.y + 0.5f;
            Vector4 span = foot + (head - foot) * up;
            return new Vector3(span.x + (span.y - span.x) * (p.x + 0.5f), low + (high - low) * up, span.z + (span.w - span.z) * (p.z + 0.5f));
        }

        // The normal carried through the stretch, by how the block's three ways come out of it at that point.
        private static Vector3 Turned(Vector3 p, Vector3 n, Vector4 foot, float low, Vector4 head, float high)
        {
            const float step = 0.01f;
            Vector3 at = Between(p, foot, low, head, high);
            Vector3 x = Between(p + new Vector3(step, 0f, 0f), foot, low, head, high) - at;
            Vector3 y = Between(p + new Vector3(0f, step, 0f), foot, low, head, high) - at;
            Vector3 z = Between(p + new Vector3(0f, 0f, step), foot, low, head, high) - at;
            return (Vector3.Cross(y, z) * n.x + Vector3.Cross(z, x) * n.y + Vector3.Cross(x, y) * n.z) * 1e4f;
        }

        /// <summary>A flue's length in rough blocks a metre or less tall, closed off by its collar.</summary>
        public static void Shaft(Shape s, float height)
        {
            float tall = height - CollarTall;
            int courses = Mathf.Max(1, Mathf.RoundToInt(tall));
            for (int i = 0; i < courses; i++)
                Block(s, Frame.At(0f, tall * (i + 0.5f) / courses, 0f).TurnY(90f * s.Random.Next(4)), new Vector3(Outer * 2f, tall / courses, Outer * 2f));
            Mouth(s, height);
        }

        /// <summary>The open top of a flue: a collar of four stones round a dark hole.</summary>
        public static void Mouth(Shape s, float top)
        {
            const float wide = Collar - Hole, middle = (Collar + Hole) * 0.5f;
            float y = top - CollarTall * 0.5f;
            foreach (float side in new[] { -1f, 1f })
            {
                s.Box(Frame.At(0f, y, side * middle), new Vector3(Collar * 2f, CollarTall, wide), Swatches.Stone, 0, 0.025f);
                s.Box(Frame.At(side * middle, y - 0.004f, 0f), new Vector3(wide, CollarTall, Hole * 2f + 0.04f), Swatches.Stone, 2, 0.025f);
            }
            s.Box(Frame.At(0f, top - 0.07f, 0f), new Vector3(Hole * 2f + 0.02f, 0.05f, Hole * 2f + 0.02f), Cinders);
        }

        /// <summary>The snap points that stack flues: one on the axis at each end.</summary>
        public static void Stack(Shape s, float bottom, float top)
        {
            s.Snap("bottom", 0f, bottom, 0f);
            s.Snap("top", 0f, top, 0f);
        }
    }
}