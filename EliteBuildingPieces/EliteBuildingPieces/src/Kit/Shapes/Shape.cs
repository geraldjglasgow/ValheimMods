using System;
using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// What a piece is made of, filled in by its <see cref="PieceDef.Build"/>: timbers, logs, round work and borrowed
    /// game meshes (gathered into one mesh a look), its colliders and its snap points, and parts that move
    /// (<see cref="Node"/>: a door's leaf, a grate, a wheel), each a shape of its own round its pivot. The piece's own
    /// frame: x across, y up, z through it, in metres. Random choices come from <see cref="Random"/>, seeded by the
    /// piece's name, so every peer builds the same piece.
    /// </summary>
    public sealed partial class Shape
    {
        private readonly List<MeshPart> parts = new List<MeshPart>();
        private readonly List<ShapeBox> boxes = new List<ShapeBox>();
        private readonly List<ShapeSnap> snaps = new List<ShapeSnap>();
        private readonly List<Shape> nodes = new List<Shape>();

        public Shape(string name, Frame pivot, System.Random random)
        {
            (Name, Pivot, Random) = (name, pivot, random);
        }

        public string Name { get; }

        /// <summary>Where the shape stands in its parent (a node's pivot).</summary>
        public Frame Pivot { get; }

        public System.Random Random { get; }
        public IReadOnlyList<MeshPart> Parts => parts;
        public IReadOnlyList<ShapeBox> Boxes => boxes;
        public IReadOnlyList<ShapeSnap> Snaps => snaps;
        public IReadOnlyList<Shape> Nodes => nodes;

        /// <summary>A piece's shape, its random choices seeded by its name.</summary>
        public static Shape For(string prefab)
        {
            int seed = 17;
            foreach (char c in prefab)
                seed = unchecked(seed * 31 + c);
            return new Shape(prefab, Frame.Identity, new System.Random(seed));
        }

        /// <summary>A part that moves on its own: a child object of this name at the pivot, filled in its own frame.</summary>
        public Shape Node(string name, Frame pivot)
        {
            Shape node = new Shape(name, pivot, Random);
            nodes.Add(node);
            return node;
        }

        /// <summary>The mesh gathering everything of one look (for corners laid by hand).</summary>
        public MeshPart Part(Look look)
        {
            MeshPart part = parts.Find(p => p.Look == look);
            if (part == null)
                parts.Add(part = new MeshPart(look));
            return part;
        }

        /// <summary>A random number between two.</summary>
        public float Vary(float min, float max) => min + (float)Random.NextDouble() * (max - min);

        // ---- Colliders and snap points ----

        /// <summary>
        /// A collider box (solid; the game finds support, the ground and hits by these). A "leaky" one is no roof and no
        /// wall to the weather, as the game's beams.
        /// </summary>
        public void Collider(Frame middle, Vector3 size, bool leaky = false) => boxes.Add(new ShapeBox(middle, size, leaky));

        /// <summary>A snap point; its place is the name the build hud shows ("top", "mid", "bottom", "end", "corner", "center").</summary>
        public void Snap(string place, float x, float y, float z) => snaps.Add(new ShapeSnap(place, new Vector3(x, y, z)));

        // ---- Timbers and stones ----

        /// <summary>A box, its middle at the frame, its grain along one of the frame's axes (0 x, 1 y, 2 z), its edges chamfered.</summary>
        public void Box(Frame middle, Vector3 size, Swatch swatch, int grain = 1, float bevel = 0f)
        {
            Solid solid = Solid.Box(size);
            if (bevel > 0f)
                solid.Bevel(size, bevel);
            Add(solid, middle, swatch, grain);
        }

        /// <summary>
        /// A squared timber from a to b, its grain along it: width across, depth toward side (default: toward z, or up for
        /// one that runs along z).
        /// </summary>
        public void Beam(Vector3 a, Vector3 b, float width, float depth, Swatch swatch, float bevel = 0.02f, Vector3? side = null)
        {
            Vector3 way = (b - a).normalized;
            Vector3 toward = side ?? (Mathf.Abs(way.z) > 0.9f ? new Vector3(0f, 1f, 0f) : new Vector3(0f, 0f, 1f));
            Box(Frame.Between(a, b, toward), new Vector3(width, Vector3.Distance(a, b), depth), swatch, 1, bevel);
        }

        /// <summary>
        /// A cut block (<see cref="Solid"/>) laid at the frame: each side in the swatch along the grain, sides that face
        /// along the grain in its end swatch.
        /// </summary>
        public void Add(Solid solid, Frame at, Swatch swatch, int grain = 1)
        {
            Vector3 along = default;
            along[grain] = 1f;
            foreach (Solid.Side side in solid.Sides)
            {
                bool end = Mathf.Abs(Vector3.Dot(side.Normal, along)) > 0.8f;
                Lay(side, at, end ? swatch.End : swatch, end ? Across(side.Normal) : along);
            }
        }

        // Any level way across a face's normal: the grain an end shows.
        private static Vector3 Across(Vector3 normal) =>
            Vector3.Cross(normal, Mathf.Abs(normal.y) < 0.9f ? new Vector3(0f, 1f, 0f) : new Vector3(1f, 0f, 0f)).normalized;

        private void Lay(Solid.Side side, Frame at, Swatch swatch, Vector3 along)
        {
            Vector3 u = (along - side.Normal * Vector3.Dot(along, side.Normal)).normalized, v = Vector3.Cross(side.Normal, u);
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = -min;
            foreach (Vector3 c in side.Corners)
            {
                Vector2 p = new Vector2(Vector3.Dot(c, u), Vector3.Dot(c, v));
                (min, max) = (Vector2.Min(min, p), Vector2.Max(max, p));
            }
            Vector2 size = max - min, place = swatch.Place(size.x, size.y, Random);
            List<Vector3> corners = side.Corners.ConvertAll(at.Point);
            List<Vector2> map = side.Corners.ConvertAll(c => swatch.At(Vector3.Dot(c, u) - min.x, Vector3.Dot(c, v) - min.y, size, place));
            Part(swatch.Look).Polygon(corners, map, at.Way(side.Normal));
        }
    }

    /// <summary>A collider box of a shape: its middle and turn, its size, whether weather leaks past it.</summary>
    public readonly struct ShapeBox
    {
        public ShapeBox(Frame middle, Vector3 size, bool leaky)
        {
            (Middle, Size, Leaky) = (middle, size, leaky);
        }

        public Frame Middle { get; }
        public Vector3 Size { get; }
        public bool Leaky { get; }
    }

    /// <summary>A snap point of a shape: its place's name in the build hud and where it is.</summary>
    public readonly struct ShapeSnap
    {
        public ShapeSnap(string place, Vector3 at)
        {
            (Place, At) = (place, at);
        }

        public string Place { get; }
        public Vector3 At { get; }
    }
}
