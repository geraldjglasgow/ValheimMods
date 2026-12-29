using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>A shape's mirror image across x, its colliders and snap points with it: the spiral stair that turns the other way.</summary>
    public static class OtherHand
    {
        public static void Of(Shape s, Action<Shape> build)
        {
            Shape other = new Shape(s.Name, Frame.Identity, s.Random);
            build(other);
            foreach (MeshPart part in other.Parts)
                Turn(part, s.Part(part.Look));
            foreach (ShapeBox box in other.Boxes)
            {
                // A box looks the same from both sides, so its x may point back: that keeps the frame's own handedness.
                Frame f = box.Middle;
                s.Collider(new Frame(Flip(f.Origin), Flip(f.X) * -1f, Flip(f.Y), Flip(f.Z)), box.Size, box.Leaky);
            }
            foreach (ShapeSnap snap in other.Snaps)
                s.Snap(snap.Place, -snap.At.x, snap.At.y, snap.At.z);
        }

        private static void Turn(MeshPart from, MeshPart to)
        {
            int first = to.Points.Count;
            for (int i = 0; i < from.Points.Count; i++)
                to.Vertex(Flip(from.Points[i]), Flip(from.Normals[i]), from.Uvs[i]);
            for (int i = 0; i + 2 < from.Triangles.Count; i += 3)
                to.Kept(first + from.Triangles[i], first + from.Triangles[i + 1], first + from.Triangles[i + 2], true);
        }

        private static Vector3 Flip(Vector3 p) => new Vector3(-p.x, p.y, p.z);
    }
}
