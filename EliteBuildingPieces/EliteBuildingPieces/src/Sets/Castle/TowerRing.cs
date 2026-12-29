using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Castle
{
    /// <summary>
    /// The round tower's ground plan: eight sections of 45 degrees, 4 m out to the wall's outer face and 3 m to its inner
    /// one, so eight of them close a tower 8 m across. A section stands on the middle of its wall, the tower's middle 3.5 m
    /// behind it (-z). Straight stone is bent onto the ring here.
    /// </summary>
    public static class TowerRing
    {
        public const float Inner = 3f, Outer = 4f, Middle = 3.5f, Section = 45f;

        /// <summary>The tower's middle in a wall section's frame.</summary>
        public static readonly Frame Heart = Frame.At(0f, 0f, -Middle);

        /// <summary>A point of the ring: degrees round from the section's middle (to +x), metres from the tower's middle.</summary>
        public static Vector3 At(float degrees, float radius, float y)
        {
            float a = degrees * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(a) * radius, y, Mathf.Cos(a) * radius);
        }

        /// <summary>Bends a straight block, its middle at the origin and so many metres along x, over the degrees given.</summary>
        public static Hewn Bend(Hewn block, float length, float degrees) =>
            block.Map(p => At(p.x / length * degrees, Middle + p.z, p.y));

        /// <summary>Boxes following the ring over the degrees given, a few of them, each a flat piece of it.</summary>
        public static void Colliders(Shape s, float degrees, int count, float y, float high)
        {
            float each = degrees / count, wide = 2f * Outer * Mathf.Tan(each * 0.5f * Mathf.Deg2Rad);
            for (int i = 0; i < count; i++)
            {
                Frame box = Heart.TurnY(-degrees * 0.5f + each * (i + 0.5f)).Move(0f, y, Middle);
                s.Collider(box, new Vector3(wide, high, 1f));
            }
        }

        /// <summary>Snap points where the section meets the next one, on both faces of the wall.</summary>
        public static void Snaps(Shape s, string place, float y)
        {
            foreach (float side in new[] { Section * 0.5f, -Section * 0.5f })
            {
                foreach (float radius in new[] { Outer, Inner })
                {
                    Vector3 p = Heart.Point(At(side, radius, y));
                    s.Snap(place, p.x, p.y, p.z);
                }
            }
        }
    }
}