using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A harpoon mount's moving parts on its stock (<see cref="KwArmMover"/>), drawn loaded: the bow's two limbs, bent back
    /// about the block they are set in, the string from each limb's tip to the nut, and the harpoon in the groove. At a
    /// shot the limbs spring forward, the nut runs up the groove with the string and the harpoon is gone; the reload draws
    /// nut and limbs back and lays a new harpoon in from above. The gunner holds the crossbar to aim and the string to
    /// reload.
    /// </summary>
    public static class KwHarpoonWork
    {
        // The limbs' turn from drawn to sprung, degrees; how far the nut runs up the groove with the string.
        private const float Spring = 25f, Run = 0.42f;

        private static readonly Vector3 Nut = new Vector3(-0.16f, 0f, 0.065f), Laid = new Vector3(0.4f, 0f, 0.075f);

        public static void Add(KwArmDef arm, KwAboardTier tier)
        {
            Limb(arm, tier, "limb_l", 1f);
            Limb(arm, tier, "limb_r", -1f);
            StringNut(arm, tier);
            foreach ((string name, string limb, float side) in new[] { ("string_l", "limb_l", 1f), ("string_r", "limb_r", -1f) })
                arm.Cord(name, KwLook.Linen, 0.007f, new KwArmPoint(KwJoint.Pitch, Tip(side), limb), new KwArmPoint(KwJoint.Pitch, Nut, "nut"));
            Harpoon(arm, tier);
            arm.Hands = new KwArmGrip(Grip(0.16f, ""), Grip(-0.16f, "")) { Lean = 6f };
            arm.ReloadHands = new KwArmGrip(new KwArmPoint(KwJoint.Pitch, Nut + new Vector3(0f, 0.06f, 0f), "nut"), new KwArmPoint(KwJoint.Pitch, Nut + new Vector3(0f, -0.06f, 0f), "nut")) { Lean = 24f };
            arm.MostLean = 35f;
        }

        private static KwArmPoint Grip(float y, string mover) => new KwArmPoint(KwJoint.Pitch, new Vector3(-0.54f, y, -0.02f), mover);

        private static Vector3 Tip(float side) => new Vector3(0.44f, side * 0.66f, 0f);

        // A limb in two lengths, thick at the block and thin at its tip, with a band where it is set and a nock at its end.
        private static void Limb(KwArmDef arm, KwAboardTier tier, string name, float side)
        {
            Vector3 root = new Vector3(0.62f, side * 0.05f, 0f), bend = new Vector3(0.58f, side * 0.37f, 0f), tip = Tip(side);
            KwArmMover limb = arm.Mover(name, KwJoint.Pitch, root);
            limb.Part(tier.Wood, b =>
            {
                KwRound.Taper(b, root, bend, 0.042f, 0.032f, 8);
                KwRound.Taper(b, bend, tip, 0.032f, 0.018f, 8);
            });
            limb.Part(tier.Band, b =>
            {
                Solid.Log(b, Vector3.Lerp(root, bend, 0.1f), Vector3.Lerp(root, bend, 0.22f), 0.046f, 8);
                Solid.Log(b, Vector3.Lerp(bend, tip, 0.9f), Vector3.Lerp(bend, tip, 1.04f), 0.022f, 8);
            });
            Vector3 sprung = new Vector3(0f, 0f, -side * Spring);
            limb.Fire.Key(0f).Key(0.35f, turn: sprung);
            limb.Reload.Key(0f, turn: sprung).Key(0.12f, turn: sprung).Key(0.6f);
        }

        private static void StringNut(KwArmDef arm, KwAboardTier tier)
        {
            KwArmMover nut = arm.Mover("nut", KwJoint.Pitch, Nut);
            nut.Part(tier.Band, b => Solid.Box(b, Nut + new Vector3(-0.02f, -0.02f, -0.03f), Nut + new Vector3(0.015f, 0.02f, 0.012f)));
            Vector3 up = new Vector3(Run, 0f, 0f);
            nut.Fire.Key(0f).Key(0.3f, move: up);
            nut.Reload.Key(0f, move: up).Key(0.12f, move: up).Key(0.6f);
        }

        // The harpoon in the groove: gone at the shot, laid in again from above once the bow is drawn.
        private static void Harpoon(KwArmDef arm, KwAboardTier tier)
        {
            KwArmMover harpoon = arm.Mover("harpoon", KwJoint.Pitch, Laid);
            harpoon.Part(tier.Wood, b => KwHarpoonShape.Shaft(b, Laid)).Part(tier.Tip, b => KwHarpoonShape.Head(b, Laid)).Part(KwLook.Leather, b => KwHarpoonShape.Lashing(b, Laid));
            harpoon.Fire.Key(0f).Key(0.12f, move: new Vector3(0.6f, 0f, 0f), shown: false, eased: false);
            harpoon.Reload.Key(0f, shown: false).Key(0.64f, move: new Vector3(-0.3f, 0f, 0.28f)).Key(0.92f);
        }
    }
}
