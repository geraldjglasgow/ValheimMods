using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// The vaults' ribs: along both ends of a bay, each half as wide as it looks once the next bay stands beside it, along the
    /// groins of the cross vault, and the boss where those meet. Plain ribs of single stones in rough stone, stepped ones as the
    /// game's own arches have in marble and grausten.
    /// </summary>
    public static class VaultRibs
    {
        private const float In = VaultForm.RibHalf, Out = VaultForm.Proud, Groin = 0.14f, GroinOut = 0.15f, Sunk = -0.2f;

        // From the web round the rib to its end face, which the ring of the arch is seen by at an open end.
        private static Section Side(Mason m, float end) => m.Sawn
            ? new Section((end - In, -0.03f), (end - In, 0.05f), (end - 0.09f, 0.05f), (end - 0.09f, Out), (end, Out), (end, -0.14f), (end - 0.06f, -0.14f))
            : new Section((end - In, -0.1f), (end - In, Out), (end, Out), (end, -0.14f), (end - 0.08f, -0.14f));

        private static Section Middle(Mason m) => m.Sawn
            ? new Section((-Groin, Sunk), (-Groin, 0.06f), (-0.08f, 0.06f), (-0.08f, GroinOut), (0.08f, GroinOut), (0.08f, 0.06f), (Groin, 0.06f), (Groin, Sunk))
            : new Section((-Groin, Sunk), (0.02f - Groin, GroinOut - 0.01f), (0f, GroinOut + 0.01f), (Groin - 0.02f, GroinOut - 0.01f), (Groin, Sunk));

        /// <summary>The two half ribs along a bay's ends.</summary>
        public static void Ends(Shape s, Mason m, Bay bay)
        {
            Lay(s, m, bay.Arch, Side(m, bay.End), bay.Joints, bay.End);
            Lay(s, m, bay.Arch, Side(m, bay.End).Mirrored(), bay.Joints, bay.End);
        }

        /// <summary>The ribs under the cross vault's groins, and the boss they meet at.</summary>
        public static void Groins(Shape s, Mason m)
        {
            for (int i = 0; i < 4; i++)
            {
                Line groin = Line.Groin(Frame.Identity.TurnY(45f + 90f * i));
                Lay(s, m, groin, Middle(m), groin.Even(6), float.MaxValue);
            }
            Boss(s, m);
        }

        private static void Lay(Shape s, Mason m, Line line, Section section, float[] joints, float plane)
        {
            if (m.Sawn)
                SawnFace.Draw(s, m, line, section, joints);
            else
                new HewnRib(line, section, joints) { Plane = plane }.Lay(s, m);
        }

        // A turned disc with a knob, in rough stone a flower of six petals.
        private static void Boss(Shape s, Mason m)
        {
            const float crown = VaultForm.Low + VaultForm.Web;
            if (!m.Sawn)
            {
                Line round = Line.Circle(0.3f);
                new HewnRib(round, new Section((crown - 0.24f, -0.3f), (crown - 0.28f, -0.16f), (crown - 0.24f, -0.04f), (crown - 0.16f, 0.02f), (crown, 0.02f)), round.Even(6)).Lay(s, m);
                return;
            }
            Vector2[] turned =
            {
                new Vector2(0f, -0.3f), new Vector2(0.09f, -0.29f), new Vector2(0.12f, -0.25f), new Vector2(0.12f, -0.23f), new Vector2(0.2f, -0.23f),
                new Vector2(0.24f, -0.2f), new Vector2(0.24f, -0.17f), new Vector2(0.32f, -0.15f), new Vector2(0.32f, 0f),
            };
            s.Lathe(Frame.At(0f, crown, 0f), turned, m.Face, 16);
        }
    }
}
