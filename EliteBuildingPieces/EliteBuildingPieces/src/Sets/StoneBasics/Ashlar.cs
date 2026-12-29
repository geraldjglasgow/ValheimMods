using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StoneBasics
{
    /// <summary>
    /// Smooth stone laid in courses, as black marble and grausten are cut: blocks with chamfered edges that show their
    /// joints, half a block out of step from one course to the next. Marble has low courses, uneven by a finger's width;
    /// grausten has tall even slabs and walls much thinner than the other stones'. How thick a wall of each stone is, and
    /// where the game's walls of it have their snap points, is kept here too.
    /// </summary>
    public static class Ashlar
    {
        private const float Wide = 1f, Shortest = 0.3f, Uneven = 0.012f;

        /// <summary>Its walls are thin slabs with one row of snap points along their middle.</summary>
        public static bool Thin(Mason m) => m.Tier == Tier.Grausten;

        /// <summary>How thick the game's walls of the stone look.</summary>
        public static float Deep(Mason m) => Thin(m) ? 0.38f : 1f;

        /// <summary>How thick they are to walk into.</summary>
        public static float BoxDeep(Mason m) => Thin(m) ? 0.4f : 1f;

        /// <summary>Snap points where the game's walls of this stone have them: at both faces, or in the middle of a thin one.</summary>
        public static void Snaps(Shape s, Mason m, string place, float x, float y)
        {
            if (Thin(m))
                s.Snap(place, x, y, 0f);
            else
                CastleStone.Snaps(s, place, x, y);
        }

        /// <summary>One block between two corners, given in the piece's frame, sawn on the planes.</summary>
        public static void Block(Shape s, Mason m, Frame piece, Vector3 min, Vector3 max, params Saw[] saws) =>
            Joinery.Squared(s, piece, Frame.At((min + max) * 0.5f), max - min, m.Face, 0, Edge(m), saws);

        /// <summary>A flat slab, chamfered round its upper and lower face.</summary>
        public static void Tile(Shape s, Mason m, Frame piece, Vector3 min, Vector3 max, params Saw[] saws)
        {
            Vector3 size = max - min;
            Joinery.Squared(s, piece, Frame.At((min + max) * 0.5f).TurnX(90f), new Vector3(size.x, size.z, size.y), m.Face, 0, Edge(m), saws);
        }

        /// <summary>
        /// A slanted joint through a block as thick as twice the half: the cut itself, at x on the piece's level line, and the
        /// chamfers along it on both faces, so that it shows like the square ones.
        /// </summary>
        public static Saw[] Joint(Mason m, float x, Vector3 off, float half)
        {
            float in_ = half - Edge(m);
            return new[]
            {
                new Saw(x, 0f, off), new Saw(x + off.x * in_, off.y * in_, new Vector3(off.x, off.y, 1f)),
                new Saw(x + off.x * in_, off.y * in_, new Vector3(off.x, off.y, -1f)),
            };
        }

        /// <summary>Courses of blocks that fill the space between two corners, sawn on the planes.</summary>
        public static void Courses(Shape s, Mason m, Frame piece, Vector3 min, Vector3 max, params Saw[] saws)
        {
            float high = max.y - min.y;
            int rows = Mathf.Max(1, Mathf.RoundToInt(high / (Thin(m) ? 1f : 0.5f)));
            for (int row = 0; row < rows; row++)
            {
                float bottom = min.y + high * row / rows, top = min.y + high * (row + 1) / rows;
                Row(s, m, piece, new Vector3(min.x, bottom, min.z), new Vector3(max.x, top, max.z), row % 2 == 1, saws);
            }
        }

        private static void Row(Shape s, Mason m, Frame piece, Vector3 min, Vector3 max, bool shifted, Saw[] saws)
        {
            float left = min.x, wide = shifted ? Wide * 0.5f : Wide;
            while (left < max.x - 0.001f)
            {
                float right = left + wide > max.x - Shortest ? max.x : left + wide;
                float front = Thin(m) ? 0f : s.Vary(0f, Uneven), back = Thin(m) ? 0f : s.Vary(0f, Uneven);
                Block(s, m, piece, new Vector3(left, min.y, min.z + front), new Vector3(right, max.y, max.z - back), saws);
                (left, wide) = (right, Wide);
            }
        }

        private static float Edge(Mason m) => Thin(m) ? 0.022f : 0.032f;
    }
}
