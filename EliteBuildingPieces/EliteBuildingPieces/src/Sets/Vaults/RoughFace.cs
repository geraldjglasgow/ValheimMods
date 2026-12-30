using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// The face of the game's big stone wall as a sheet of lumpy stone, a metre of it a metre long: wrapped round ribs, bent to
    /// vaults and columns, with the joints between the stones pressed into it. Only the side somebody sees, so it costs little,
    /// and its facets stay as large as the game's.
    /// </summary>
    public static class RoughFace
    {
        // The middle of the wall's face, clear of its rounded edges, and how much of its lumps is kept.
        private const float Long = 3.6f, High = 1.7f, Front = -0.5f, Relief = 0.5f;
        private const float Groove = 0.04f, Wide = 0.045f;

        /// <summary>A sheet from the origin along x and up y, its lumps standing out toward +z; the shift (0 to 1) picks the part of the wall.</summary>
        public static Hewn Sheet(Mason m, float along, float high, float shift)
        {
            float x = Mathf.Min(Long, along), y = Mathf.Min(High, high);
            float left = (Long - x) * (shift - 0.5f) - x * 0.5f, low = (High - y) * (0.5f - shift) - y * 0.5f;
            Hewn face = m.Slab().Between(2, -9f, Front + 0.2f).Between(0, left, left + x).Between(1, low, low + y);
            return face.Map(p => new Vector3((p.x - left) * along / x, (p.y - low) * high / y, (Front - p.z) * Relief));
        }

        /// <summary>
        /// Presses the joints of a wall into a sheet: courses across x at the places given, and a joint across y in the even
        /// courses at one place, in the odd ones at another or none.
        /// </summary>
        public static Hewn Coursed(Hewn sheet, float[] courses, float even, float? odd = null)
        {
            foreach (float off in new[] { -Wide, 0f, Wide })
            {
                Crease(sheet, 0, Array.ConvertAll(courses, place => place + off));
                Crease(sheet, 1, odd.HasValue ? new[] { even + off, odd.Value + off } : new[] { even + off });
            }
            return sheet.Map(p =>
            {
                int course = Array.FindLastIndex(courses, place => place <= p.x + 0.001f);
                float nearest = Mathf.Min(Wide, Mathf.Abs(p.y - (course % 2 == 0 ? even : odd ?? float.MaxValue)));
                foreach (float place in courses)
                    nearest = Mathf.Min(nearest, Mathf.Abs(p.x - place));
                return new Vector3(p.x, p.y, p.z - Groove * (1f - nearest / Wide));
            });
        }

        /// <summary>Lays a line of corners in a sheet across x (0) or y (1), where it will be bent.</summary>
        public static Hewn Crease(Hewn sheet, int axis, params float[] places)
        {
            Vector3 way = default;
            way[axis] = 1f;
            foreach (float place in places)
                sheet.Score(way * place, way);
            return sheet;
        }
    }
}
