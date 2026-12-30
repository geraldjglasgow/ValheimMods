using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// A shape drawn somewhere else in a piece: its meshes and colliders moved there, its snap points left out, since the
    /// larger piece has its own.
    /// </summary>
    public static class Placed
    {
        public static void At(Shape s, Vector3 place, Action<Shape> build)
        {
            Shape drawn = new Shape(s.Name, Frame.Identity, s.Random);
            build(drawn);
            foreach (MeshPart part in drawn.Parts)
                Move(part, s.Part(part.Look), place);
            foreach (ShapeBox box in drawn.Boxes)
            {
                Frame f = box.Middle;
                s.Collider(new Frame(f.Origin + place, f.X, f.Y, f.Z), box.Size, box.Leaky);
            }
        }

        private static void Move(MeshPart from, MeshPart to, Vector3 place)
        {
            int first = to.Points.Count;
            for (int i = 0; i < from.Points.Count; i++)
                to.Vertex(from.Points[i] + place, from.Normals[i], from.Uvs[i]);
            for (int i = 0; i + 2 < from.Triangles.Count; i += 3)
                to.Kept(first + from.Triangles[i], first + from.Triangles[i + 1], first + from.Triangles[i + 2], false);
        }
    }
}
