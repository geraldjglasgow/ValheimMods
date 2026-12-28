using System.Collections.Generic;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>How a crossbow is spanned.</summary>
    public enum ReloadKind
    {
        /// <summary>Stood up like a staff, the string hauled down into the nut by hand (Meadows, Black Forest).</summary>
        Hand,

        /// <summary>A goat's-foot lever thrown forward onto the string and heaved home (Swamp, Mountains, Ashlands).</summary>
        Lever,

        /// <summary>A crank: a flick runs the claw out to the string, three turns wind it back (Plains, Mistlands, Deep North).</summary>
        Crank,
    }

    /// <summary>The three reloads, as the workshop made their clips (<c>assets/ee_ranged/reloads.py</c>; change both together).</summary>
    public static class ReloadPlans
    {
        private const int CrankTurns = 3;
        private const float Wind = 0.74f, Turn = 0.39f, Home = Wind + Turn * CrankTurns, ClawOut = 0.72f, LeverOnString = 0.64f;

        private static readonly Track Pull = new Track(0.52f, 0f, 0.64f, 0.16f, 0.76f, 0.42f, 0.90f, 0.84f, 0.96f, 1.03f, 1.01f, 1f);
        private static readonly Track Lever = new Track(0.24f, 0f, 0.42f, 62f, 0.58f, 166f, 0.64f, 163f, 0.72f, 163f, 0.92f, 128f,
            1.10f, 84f, 1.28f, 22f, 1.36f, -3f, 1.42f, 0f);
        private static readonly Track Out = new Track(0.33f, 0f, 0.42f, 0.14f, 0.54f, 0.52f, 0.64f, 0.90f, 0.70f, 1f);
        private static readonly Track Turns = Winding();

        private static readonly ReloadPlan ByHand = Loading(new ReloadPlan
        {
            Clip = "ee_reload_hand", Seconds = 2.2f, Spanned = 0.96f,
            Drawn = (shape, time) => Pull.At(time),
            Sounds = new[] { (0.50f, ReloadSound.Draw), (0.96f, ReloadSound.Nut) },
        }, 1.38f,
            new HandKey(0f, Spot.Grip), new HandKey(0.05f, Spot.Grip), new HandKey(0.42f, Spot.String, 0.10f, 0.04f, 0.03f), new HandKey(0.50f, Spot.String),
            new HandKey(1.02f, Spot.String), new HandKey(1.12f, Spot.String), new HandKey(1.33f, Spot.Hip, 0.12f));

        private static readonly ReloadPlan ByLever = Loading(new ReloadPlan
        {
            Clip = "ee_reload_lever", Seconds = 2.7f, Spanned = 1.34f,
            Drawn = (shape, time) => time >= LeverOnString ? shape.Claw(Lever.At(time)) : 0f,
            Turned = time => Lever.At(time),
            Claw = (shape, time) => shape.Claw(Lever.At(time)),
            Sounds = new[] { (0.26f, ReloadSound.Lever), (0.78f, ReloadSound.Draw), (1.34f, ReloadSound.Nut) },
        }, 1.88f,
            new HandKey(0f, Spot.Grip), new HandKey(0.03f, Spot.Grip), new HandKey(0.18f, Spot.Handle, 0f, 0.05f), new HandKey(0.24f, Spot.Handle),
            new HandKey(1.44f, Spot.Handle), new HandKey(1.54f, Spot.Handle), new HandKey(1.83f, Spot.Hip, 0.10f, 0.02f));

        private static readonly ReloadPlan ByCrank = Loading(new ReloadPlan
        {
            Clip = "ee_reload_crank", Seconds = 3.0f, Spanned = Home,
            Drawn = (shape, time) => Wound(time),
            Turned = time => time < ClawOut ? 360f * Out.At(time) : -360f * Turns.At(time),
            Claw = (shape, time) => time < ClawOut ? 1f - Out.At(time) : Wound(time),
            Sounds = new[] { (0.33f, ReloadSound.Crank), (Home, ReloadSound.Nut) },
        }, 2.18f,
            new HandKey(0f, Spot.Grip), new HandKey(0.05f, Spot.Grip), new HandKey(0.26f, Spot.Handle, 0.06f, 0.04f), new HandKey(0.33f, Spot.Handle),
            new HandKey(Home + 0.02f, Spot.Handle), new HandKey(Home + 0.10f, Spot.Handle), new HandKey(2.13f, Spot.Hip, 0.08f));

        public static ReloadPlan Of(ReloadKind kind) => kind == ReloadKind.Hand ? ByHand : kind == ReloadKind.Lever ? ByLever : ByCrank;

        private static float Wound(float time) => time < ClawOut ? 0f : Mathf.Clamp01(Turns.At(time) / CrankTurns);

        /// <summary>Each turn slow over the top and quick through the bottom, the ratchet's catch between.</summary>
        private static Track Winding()
        {
            var keys = new List<float> { Wind, 0f };
            for (int k = 0; k < CrankTurns; k++)
            {
                float from = Wind + Turn * k;
                keys.AddRange(new[] { from + 0.13f, k + 0.24f, from + 0.28f, k + 0.80f, from + 0.36f, k + 1f, from + 0.39f, k + 1f });
            }
            return new Track(keys.ToArray());
        }

        /// <summary>The bolt from the belt into the groove, the same for all three, from <paramref name="t"/> on.</summary>
        private static ReloadPlan Loading(ReloadPlan plan, float t, params HandKey[] before)
        {
            plan.Hand = new List<HandKey>(before)
            {
                new HandKey(t, Spot.Hip), new HandKey(t + 0.18f, Spot.Above, 0.10f, 0.03f, 0.05f), new HandKey(t + 0.36f, Spot.Lay), new HandKey(t + 0.44f, Spot.Lay),
                new HandKey(t + 0.52f, Spot.Press), new HandKey(t + 0.79f, Spot.Grip, 0.06f, 0.05f), new HandKey(t + 0.82f, Spot.Grip),
            }.ToArray();
            plan.Taken = t - 0.04f;
            plan.Laid = t + 0.38f;
            return plan;
        }
    }
}
