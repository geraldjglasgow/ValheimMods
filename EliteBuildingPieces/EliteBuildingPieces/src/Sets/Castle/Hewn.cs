using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Castle
{
    /// <summary>
    /// A block of the game's own rough stone, worked to size: cut by planes (<see cref="Cut"/>), bent or sheared
    /// (<see cref="Map"/>) and laid into a shape. Cutting keeps the stone's grain at the game's own scale where stretching
    /// a whole block would smear it, and bending keeps its lumps where a cut would leave it flat.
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

        /// <summary>The stone wall's block, 1 m each way, its middle at the origin.</summary>
        public static Hewn Block() => new Hewn("stone_wall_1x1", "new/stone_hgih", Looks.Stone);

        /// <summary>The long block, 2 m by 1 m by 1 m.</summary>
        public static Hewn Long() => new Hewn("stone_wall_2x1", "new/stone_hgih", Looks.Stone);

        /// <summary>The big wall slab, 4 m by 2 m by 1 m.</summary>
        public static Hewn Slab() => new Hewn("stone_wall_4x2", "New/stone_high", Looks.Stone);

        /// <summary>The paved floor, 4 m by 4 m in tiles of 1 m, 1 m thick.</summary>
        public static Hewn Paving() => new Hewn("stone_floor", "new/high", CastleStone.PavingLook);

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