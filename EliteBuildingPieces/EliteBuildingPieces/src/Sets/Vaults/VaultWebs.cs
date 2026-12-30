using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// The undersides between the ribs, which is what a vault is seen by: courses that run along the vault, in rough stone one
    /// bent face of the game's wall with its joints pressed in, in marble and grausten flat stones out of step with one another.
    /// </summary>
    public static class VaultWebs
    {
        // How far short of a bay's end the web stops, behind the rib.
        private const float Behind = 0.1f, Shortest = 0.35f;

        /// <summary>The half round underside from one end to the other.</summary>
        public static void Round(Shape s, Mason m, Bay bay)
        {
            float reach = bay.End - Behind;
            if (!m.Sawn)
            {
                RoughFace.Coursed(RoughFace.Sheet(m, bay.Length, reach * 2f, 0.5f), bay.Joints, reach * 0.65f, reach * 1.35f).Map(p => bay.Arch.At(p.x, p.y - reach, p.z)).Lay(s);
                return;
            }
            for (int i = 0; i + 1 < bay.Joints.Length; i++)
            {
                float[] across = i % 2 == 0 ? new[] { -reach, 0f, reach } : new[] { -reach, reach * -0.5f, reach * 0.5f, reach };
                for (int k = 0; k + 1 < across.Length; k++)
                    SawnFace.Stone(s, m, (bay.Joints[i], bay.Joints[i + 1]), (across[k], across[k + 1]), p => bay.Arch.At(p.x, p.y, p.z));
            }
        }

        /// <summary>
        /// The cross vault's underside over its side at the bay's +z: the part of the arch across that side which lies nearer to it than to
        /// the two beside it, cut along the groins.
        /// </summary>
        public static void Quarter(Shape s, Mason m, Frame at)
        {
            Bay bay = Bay.Whole(Frame.Identity, VaultForm.Half);
            if (m.Sawn)
            {
                for (int i = 0; i + 1 < bay.Joints.Length; i++)
                    Course(s, m, at, bay.Arch, (bay.Joints[i], bay.Joints[i + 1]), i % 2 == 0);
                return;
            }
            float far = bay.End - Behind;
            Hewn sheet = RoughFace.Coursed(RoughFace.Sheet(m, bay.Length, far, 0.5f), bay.Joints, far - 0.75f).Map(p => bay.Arch.At(p.x, p.y, p.z));
            sheet.Cut(Vector3.zero, new Vector3(1f, 0f, -1f)).Cut(Vector3.zero, new Vector3(-1f, 0f, -1f)).Lay(s, at);
        }

        // One course of flat stones from the groin to the side of the bay; the one on the crown runs to a point.
        private static void Course(Shape s, Mason m, Frame at, Line arch, (float From, float To) along, bool even)
        {
            float from = Mathf.Abs(arch.At(along.From, 0f, 0f).x), to = Mathf.Abs(arch.At(along.To, 0f, 0f).x), middle = (along.From + along.To) * 0.5f;
            bool crown = Mathf.Abs(from - to) < 0.01f;
            float near = crown ? 0f : Mathf.Min(from, to), far = VaultForm.Half - Behind, split = far - (even ? 0.55f : 0.95f);
            (Vector3, Vector3)[] cuts = crown
                ? new[] { Along(along.From, from, middle, 0f), Along(middle, 0f, along.To, to) }
                : new[] { Along(along.From, from, along.To, to) };
            Vector3 Place(Vector3 p) => at.Point(arch.At(p.x, p.y, p.z));
            if (split - near < Shortest)
            {
                SawnFace.Stone(s, m, along, (near, far), Place, cuts);
                return;
            }
            SawnFace.Stone(s, m, along, (near, split), Place, cuts);
            SawnFace.Stone(s, m, along, (split, far), Place, cuts);
        }

        // The groin over a flat stone: a plane through two places of it, what lies nearer to the middle of the bay cut off.
        private static (Vector3 At, Vector3 Off) Along(float x1, float y1, float x2, float y2) =>
            (new Vector3(x1, y1, 0f), new Vector3(y2 - y1, x1 - x2, 0f));
    }
}
