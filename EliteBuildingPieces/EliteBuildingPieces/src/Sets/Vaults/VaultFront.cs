using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// The masonry over the arch at a bay's end, from the ring of the rib to the paving and the bay's side. Seen where nothing
    /// stands against the vault, so it is plain, a little behind the ring.
    /// </summary>
    public static class VaultFront
    {
        private const float Half = VaultForm.Half, Low = VaultForm.Low, High = VaultForm.High, Ring = VaultForm.Web + 0.11f, Back = 0.03f, Turn = 180f - 2f * VaultForm.Start;

        /// <summary>At the bay's +z end (1) or its other (-1).</summary>
        public static void Lay(Shape s, Mason m, Bay bay, float way)
        {
            float z = (bay.End - Back) * way;
            if (m.Sawn)
            {
                for (int i = 0; i + 1 < bay.Joints.Length; i++)
                    Panel(s, m, bay, Degrees(bay, bay.Joints[i]), Degrees(bay, bay.Joints[i + 1]), z, way);
                return;
            }
            const float high = 0.7f, under = VaultForm.Paved - 0.04f;
            Hewn sheet = RoughFace.Crease(RoughFace.Sheet(m, bay.Length, high, 0.3f), 0, bay.Joints);
            RoughFace.Crease(sheet, 0, Corners(under).Select(a => (a - VaultForm.Start) / Turn * bay.Arch.Length).Where(a => a < bay.Length).ToArray());
            sheet.Map(p => Vector3.LerpUnclamped(Line.Round(Degrees(bay, p.x), Ring, 0f), Edge(Degrees(bay, p.x), under), p.y / high) + new Vector3(0f, 0f, z + (p.z * 0.4f - 0.02f) * way)).Lay(s, bay.At);
        }

        private static float Degrees(Bay bay, float along) => VaultForm.Start + along / bay.Arch.Length * Turn;

        // The rays from the arch's middle to the two upper corners of the bay's end, whose top lies this far under the vault's.
        private static float[] Corners(float under)
        {
            float corner = Mathf.Atan2(High - under - Low, Half) * Mathf.Rad2Deg;
            return new[] { corner, 180f - corner };
        }

        // Where a ray leaves the bay's end.
        private static Vector3 Edge(float degrees, float under)
        {
            float a = degrees * Mathf.Deg2Rad, x = Mathf.Cos(a), y = Mathf.Sin(a);
            float far = Mathf.Min(Half / Mathf.Max(Mathf.Abs(x), 0.001f), (High - under - Low) / y);
            return new Vector3(x * far, Low + y * far, 0f);
        }

        private static void Panel(Shape s, Mason m, Bay bay, float from, float to, float z, float way)
        {
            const float under = VaultForm.Paved - 0.03f;
            List<Vector3> outline = new List<Vector3> { Line.Round(from, Ring, 0f), Edge(from, under) };
            outline.AddRange(Corners(under).Where(turn => turn > from && turn < to).Select(turn => Edge(turn, under)));
            outline.Add(Edge(to, under));
            outline.Add(Line.Round(to, Ring, 0f));
            Vector2 place = new Vector2(s.Vary(0f, 1f), s.Vary(0f, 1f));
            s.Part(m.Face.Look).Polygon(outline.ConvertAll(p => bay.At.Point(new Vector3(p.x, p.y, z))),
                outline.ConvertAll(p => m.Face.At(p.y, p.x, Vector2.one, place)), bay.At.Z * way);
        }
    }
}
