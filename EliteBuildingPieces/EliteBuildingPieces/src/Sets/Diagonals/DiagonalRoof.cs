using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Roofing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Diagonals
{
    /// <summary>
    /// The roof over a cut corner, where an outer corner would stand over a whole one, on its pivot: a triangle whose eave runs
    /// over the diagonal wall and whose head is the tile's back left corner. It climbs as high over the tile as the straight
    /// slopes to its left and right and meets each of them right on the tile's side, so those stay whole tiles, the rows
    /// run on round the house at one height, and above its head the roof goes on square, with an outer corner or a ridge.
    /// </summary>
    public static class DiagonalRoof
    {
        private const float Solid = 0.2f, Out = 0.05f, EaveCap = 0.09f, Hair = 0.004f;
        private const int Boxes = 6;

        public static void Lay(Shape s, RoofPitch pitch, RoofCover cover)
        {
            float length = Mathf.Sqrt(2f + pitch.Rise * pitch.Rise), across = Mathf.Sqrt(0.5f);
            Vector3 up = new Vector3(-1f, pitch.Rise, -1f) / length, x = new Vector3(across, 0f, -across);
            Frame whole = new Frame(new Vector3(-0.5f, pitch.Rise * 0.5f, -0.5f), x, up, Vector3.Cross(x, up));
            foreach (float way in new[] { -1f, 1f })
            {
                // Two tiles side by side meet under the head; each is cut off along the side the straight slope goes on from.
                Vector3 off = way < 0f ? new Vector3(-1f, 0f, 0f) : new Vector3(0f, 0f, -1f);
                cover.Lay(new RoofPlane(s, whole.Move(way, 0f, 0f), length, off, off) { LeftSide = way > 0f, RightSide = way < 0f, Share = length / pitch.Length }, pitch.Length);
                Hip(s, pitch, cover, whole.Z, way);
            }
            Colliders(s, whole, length);
            s.Snap("bottom", 1f, 0f, -1f);
            s.Snap("bottom", -1f, 0f, 1f);
            s.Snap("top", -1f, pitch.Rise, -1f);
        }

        // The line where it meets the straight slope on its left (-1) or its right: the beam under it and what covers it.
        private static void Hip(Shape s, RoofPitch pitch, RoofCover cover, Vector3 normal, float way)
        {
            Vector3 foot = Sided(new Vector3(-1f, 0f, 1f), way), head = new Vector3(-1f, pitch.Rise, -1f);
            Vector3 down = Sided(new Vector3(0f, -pitch.Up, pitch.Over), way), slope = Sided(new Vector3(0f, pitch.Over, pitch.Up), way);
            // Both lie half on the straight slope: a hair further down than its ends, and the right cap a hair higher than the left
            // one, with which it meets at the head, or their faces would lie in one plane.
            Vector3 lower = down * Hair, higher = normal * (way > 0f ? Hair : 0f);
            RoofSpine under = new RoofSpine(s, foot + lower, head + lower, normal, slope);
            cover.Beam(under);
            cover.Cap(new RoofSpine(s, foot + down * (cover.Lap(pitch.Length) + EaveCap) + higher, head + lower + higher, normal, slope));
            s.Collider(under.Place(under.Length * 0.5f), new Vector3(0.3f, under.Length, 0.3f));
        }

        // Boxes side by side, each as long as the triangle is at its middle.
        private static void Colliders(Shape s, Frame whole, float length)
        {
            float half = Diagonal.Half, wide = half * 2f / Boxes;
            for (int i = 0; i < Boxes; i++)
            {
                float x = -half + wide * (i + 0.5f), high = length * (1f - Mathf.Abs(x) / half);
                s.Collider(whole.Move(x, (high - length) * 0.5f, Out), new Vector3(wide, high, Solid));
            }
        }

        // The right side is the left one's mirror image in the line through the corner.
        private static Vector3 Sided(Vector3 v, float way) => way < 0f ? v : new Vector3(v.z, v.y, v.x);
    }
}
