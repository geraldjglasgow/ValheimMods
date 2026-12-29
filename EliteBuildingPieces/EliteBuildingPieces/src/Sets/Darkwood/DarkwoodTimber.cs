using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Darkwood
{
    /// <summary>A plane a timber is sawn on: a point of it, and the way to what is cut off.</summary>
    public readonly struct Saw
    {
        public Saw(float x, float y, Vector3 off)
        {
            (At, Off) = (new Vector3(x, y, 0f), off);
        }

        public Vector3 At { get; }
        public Vector3 Off { get; }
    }

    /// <summary>
    /// The timbers every darkwood piece is made of: tarred frame timbers, and rows of brown boards of
    /// uneven width and depth, chamfered along their edges only (a row's board ends are always hidden in the frame). Each
    /// can be sawn on the slant for gables, stairs and door panels.
    /// </summary>
    public static class DarkwoodTimber
    {
        /// <summary>A sill's height, and how deep frame and boards are.</summary>
        public const float Sill = 0.19f, FrameDeep = 0.3f, BoardDeep = 0.2f;

        private const float BoardWide = 0.5f, Uneven = 0.035f, Chamfer = 0.018f;

        /// <summary>
        /// How much shorter than the piece its frame is at each end: the boards alone reach the ends and meet the next
        /// piece's, so no two faces lie in one plane there and no light comes through.
        /// </summary>
        public const float Short = 0.004f;

        /// <summary>A tarred timber, its middle at <paramref name="at"/> (given in <paramref name="piece"/>), its grain along x (0) or y (1).</summary>
        public static void Tarred(Shape s, Frame piece, Frame at, Vector3 size, int grain, params Saw[] saws) =>
            Squared(s, piece, at, size, Swatches.DarkTimber, grain, 0.028f, saws);

        /// <summary>
        /// A timber chamfered along the edges one sees from the front and the back. Those that run through the piece stay
        /// sharp: where the corners of four pieces meet, chamfers there would leave a hole one can look through.
        /// </summary>
        public static void Squared(Shape s, Frame piece, Frame at, Vector3 size, Swatch swatch, int grain, float chamfer, params Saw[] saws)
        {
            Solid timber = Chamfered(Chamfered(Solid.Box(size), size, chamfer, 0), size, chamfer, 1);
            s.Add(Sawn(timber, at, saws), at.In(piece), swatch, grain);
        }

        /// <summary>A level tarred timber between a piece's left and right ends, standing on this height.</summary>
        public static void Level(Shape s, Frame piece, float left, float right, float bottom, params Saw[] saws) =>
            Tarred(s, piece, Frame.At((left + right) * 0.5f, bottom + Sill * 0.5f, 0f), new Vector3(right - left - Short * 2f, Sill, FrameDeep), 0, saws);

        /// <summary>A row of upright brown boards that fills the space, half a metre wide or so each.</summary>
        public static void Boards(Shape s, Frame piece, float left, float right, float bottom, float top, params Saw[] saws)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt((right - left) / BoardWide));
            float from = left;
            for (int i = 1; i <= count; i++)
            {
                float to = i == count ? right : left + (right - left) * i / count + s.Vary(-Uneven, Uneven);
                Frame at = Frame.At((from + to) * 0.5f, (bottom + top) * 0.5f, s.Vary(-0.012f, 0.012f));
                Board(s, piece, at, new Vector3(to - from, top - bottom, BoardDeep), Swatches.TimberBoard, saws);
                from = to;
            }
        }

        /// <summary>One board, its grain along the frame's y.</summary>
        public static void Board(Shape s, Frame piece, Frame at, Vector3 size, Swatch swatch, params Saw[] saws) =>
            s.Add(Sawn(Chamfered(Solid.Box(size), size, Chamfer, 1), at, saws), at.In(piece), swatch);

        // The four edges that run along one axis taken off.
        private static Solid Chamfered(Solid timber, Vector3 size, float chamfer, int axis)
        {
            int u = (axis + 1) % 3, v = (axis + 2) % 3;
            for (int i = 0; i < 4; i++)
            {
                Vector3 way = default, at = default;
                (way[u], way[v]) = (i % 2 == 0 ? 1f : -1f, i < 2 ? 1f : -1f);
                (at[u], at[v]) = (way[u] * (size[u] * 0.5f - chamfer), way[v] * size[v] * 0.5f);
                timber.Cut(at, way);
            }
            return timber;
        }

        // The planes are the piece's: here in the timber's own frame.
        private static Solid Sawn(Solid timber, Frame at, Saw[] saws)
        {
            foreach (Saw saw in saws)
                timber.Cut(Into(at, saw.At - at.Origin), Into(at, saw.Off));
            return timber;
        }

        /// <summary>A way given in the piece, in this frame.</summary>
        public static Vector3 Into(Frame at, Vector3 way) =>
            new Vector3(Vector3.Dot(way, at.X), Vector3.Dot(way, at.Y), Vector3.Dot(way, at.Z));
    }
}
