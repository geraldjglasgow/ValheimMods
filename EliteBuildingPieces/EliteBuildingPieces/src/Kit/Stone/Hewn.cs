using System;
using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// A block of the game's own rough stone, worked to size: cut by planes (<see cref="Cut"/>), bent or sheared
    /// (<see cref="Map"/>) and laid into a shape. Cutting keeps the stone's grain at the game's own scale where stretching
    /// a whole block would smear it, and bending keeps its lumps where a cut would leave it flat. <see cref="Mason"/> hands
    /// out each stone tier's blocks.
    /// </summary>
    public sealed class Hewn
    {
        private readonly Look look;
        private readonly List<Vector3> points = new List<Vector3>(), normals = new List<Vector3>();
        private readonly List<Vector2> uvs = new List<Vector2>();
        private List<int> triangles = new List<int>();

        private Hewn(string prefab, string child, Look look)
        {
            this.look = look;
            foreach (GameMesh mesh in GameMeshes.Find(prefab, child))
            {
                int first = points.Count;
                points.AddRange(mesh.Points);
                normals.AddRange(mesh.Normals);
                uvs.AddRange(mesh.Uvs);
                foreach (int corner in mesh.Triangles)
                    triangles.Add(first + corner);
            }
        }

        // A sawn block, its corners laid by hand.
        private Hewn(Look look)
        {
            this.look = look;
        }

        /// <summary>
        /// A smooth block of this size round the origin with chamfered edges, the stone's texture over it at its own scale,
        /// scored every half metre along x (and y when it is tall) so it can be bent.
        /// </summary>
        public static Hewn Sawn(Vector3 size, Swatch stone, float bevel)
        {
            Hewn block = new Hewn(stone.Look);
            foreach (Solid.Side side in Solid.Box(size).Bevel(size, bevel).Sides)
                block.Side(side, stone);
            for (float x = 0.5f; x < size.x - 0.01f; x += 0.5f)
                block.Score(new Vector3(x - size.x * 0.5f, 0f, 0f), new Vector3(1f, 0f, 0f));
            return block;
        }

        private void Side(Solid.Side side, Swatch stone)
        {
            Vector3 n = side.Normal, up = Mathf.Abs(n.y) > 0.9f ? new Vector3(0f, 0f, 1f) : new Vector3(0f, 1f, 0f);
            Vector3 v = (up - n * Vector3.Dot(up, n)).normalized, across = Vector3.Cross(v, n);
            int first = points.Count;
            foreach (Vector3 corner in side.Corners)
            {
                points.Add(corner);
                normals.Add(n);
                uvs.Add(stone.At(Vector3.Dot(corner, v), Vector3.Dot(corner, across), Vector2.one, new Vector2(0.37f * n.x + 0.21f * n.y, 0.29f * n.z)));
            }
            for (int i = 1; i + 1 < side.Corners.Count; i++)
            {
                bool turned = Vector3.Dot(Vector3.Cross(side.Corners[i] - side.Corners[0], side.Corners[i + 1] - side.Corners[0]), n) < 0f;
                triangles.AddRange(new[] { first, first + (turned ? i + 1 : i), first + (turned ? i : i + 1) });
            }
        }

        /// <summary>The game's own block from a prefab's child, in a look of the stone it is.</summary>
        public static Hewn From(string prefab, string child, Look look) => new Hewn(prefab, child, look);

        /// <summary>Puts another block's stone in with this one's, as they lie: a long block made of two.</summary>
        public Hewn With(Hewn other)
        {
            int first = points.Count;
            points.AddRange(other.points);
            normals.AddRange(other.normals);
            uvs.AddRange(other.uvs);
            foreach (int corner in other.triangles)
                triangles.Add(first + corner);
            return this;
        }

        public Hewn Scale(float x, float y, float z) => Map(p => new Vector3(p.x * x, p.y * y, p.z * z));

        public Hewn Move(float x, float y, float z) => Map(p => new Vector3(p.x + x, p.y + y, p.z + z));

        /// <summary>Moves every point; the normals follow the bend. The map has to be smooth; a mirror image is fine.</summary>
        public Hewn Map(Func<Vector3, Vector3> to)
        {
            bool[] flipped = new bool[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                Vector3 p = points[i], n = normals[i];
                Vector3 x = Slope(to, p, 0), y = Slope(to, p, 1), z = Slope(to, p, 2);
                flipped[i] = Vector3.Dot(x, Vector3.Cross(y, z)) < 0f;
                Vector3 turned = Vector3.Cross(y, z) * n.x + Vector3.Cross(z, x) * n.y + Vector3.Cross(x, y) * n.z;
                points[i] = to(p);
                normals[i] = (turned * (flipped[i] ? -1f : 1f)).normalized;
            }
            // Asked of the corners in use only: those cut away may lie where the map folds over.
            if (triangles.FindAll(i => flipped[i]).Count * 2 > triangles.Count)
                triangles.Reverse();
            return this;
        }

        // How the map stretches one of the axes at a point.
        private static Vector3 Slope(Func<Vector3, Vector3> to, Vector3 p, int axis)
        {
            const float step = 0.004f;
            Vector3 way = default;
            way[axis] = step;
            return (to(p + way) - to(p - way)) / (2f * step);
        }

        /// <summary>
        /// Cuts away what lies on the side of the plane its normal points to. With a face the cut is closed in that
        /// stone; without one it stays open, for a cut that another block hides.
        /// </summary>
        public Hewn Cut(Vector3 at, Vector3 normal, Swatch face = null)
        {
            HewnCut cut = new HewnCut(points, normals, uvs, at, normal.normalized);
            cut.Through(triangles);
            if (face != null)
                cut.Close(face);
            triangles = cut.Behind;
            return this;
        }

        /// <summary>Lays a line of corners where the plane passes and keeps both sides: where <see cref="Map"/> will crease the stone.</summary>
        public Hewn Score(Vector3 at, Vector3 normal)
        {
            HewnCut cut = new HewnCut(points, normals, uvs, at, normal.normalized);
            cut.Through(triangles);
            triangles = cut.Behind;
            triangles.AddRange(cut.Beyond);
            return this;
        }

        /// <summary>Keeps what lies between two values along an axis (0 x, 1 y, 2 z); see <see cref="Cut"/> for the face.</summary>
        public Hewn Between(int axis, float min, float max, Swatch face = null)
        {
            Vector3 way = default, low = default, high = default;
            (way[axis], low[axis], high[axis]) = (1f, min, max);
            return Cut(high, way, face).Cut(low, way * -1f, face);
        }

        /// <summary>Lays the worked stone into the shape: only the corners still in use.</summary>
        public void Lay(Shape shape, Frame at)
        {
            MeshPart part = shape.Part(look);
            Dictionary<int, int> laid = new Dictionary<int, int>();
            int Corner(int i) => laid.TryGetValue(i, out int made) ? made : laid[i] = part.Vertex(at.Point(points[i]), at.Way(normals[i]), uvs[i]);
            for (int i = 0; i < triangles.Count; i += 3)
                part.Kept(Corner(triangles[i]), Corner(triangles[i + 1]), Corner(triangles[i + 2]), false);
        }

        public void Lay(Shape shape) => Lay(shape, Frame.Identity);
    }
}