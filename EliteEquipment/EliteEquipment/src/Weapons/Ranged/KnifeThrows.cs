using System;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>One throw's place in the throws' clip and its moments, in seconds from its own start.</summary>
    public sealed class KnifeThrow
    {
        public float Start;

        /// <summary>When the knife is in the hand, for a throw that begins by drawing it.</summary>
        public float Draw;
        public float Hit;

        /// <summary>When a click may start the next throw; 0 for the last.</summary>
        public float Chain;

        /// <summary>When the next knife is in the hand.</summary>
        public float Redraw;
        public float End;
        public bool Fan;
    }

    /// <summary>
    /// The four throws, one clip (<c>ee_throws</c>, the workshop's <c>assets/ee_ranged/throws.py</c> and <c>out/times.json</c>;
    /// change both together): overhand, falling to the left hip; backhand, drawn there, opening to the right; underhand, drawn
    /// at the right hip; and the secondary attack's fan of three. One clip, because the next throw fades in while the last
    /// still plays, and a clip changed under it would jump. Each carries the game's <c>Hit</c>, where the knife leaves the hand.
    /// </summary>
    public static class KnifeThrows
    {
        public const int Fan = 3;

        /// <summary>Which way the body faced as the throws were made, degrees right of ahead (<see cref="TorsoAim"/>).</summary>
        public const float MadeFacing = 46.14f;

        /// <summary>When the fan's knives are pulled from the belt.</summary>
        public const float FanDrawn = 0.24f;

        private const string Clip = "ee_throws";
        private const string ChainEvent = "Chain";

        public static readonly KnifeThrow[] All =
        {
            new KnifeThrow { Start = 0f, Hit = 0.34f, Chain = 0.46f, Redraw = 0.64f, End = 1.00f },
            new KnifeThrow { Start = 1.2667f, Draw = 0.03f, Hit = 0.28f, Chain = 0.40f, Redraw = 0.58f, End = 0.92f },
            new KnifeThrow { Start = 2.45f, Draw = 0.03f, Hit = 0.40f, Redraw = 0.82f, End = 1.02f },
            new KnifeThrow { Start = 3.7333f, Hit = 0.61f, Redraw = 1.02f, End = 1.25f, Fan = true },
        };

        /// <summary>The clip, with the game's <c>Chain</c> event (a sword's "the next swing may start") where a throw has one.</summary>
        public static AnimationClip Prepared()
        {
            AnimationClip clip = RangedBundles.Clip(Clip);
            if (clip == null || Array.Exists(clip.events, e => e.functionName == ChainEvent))
                return clip;
            foreach (KnifeThrow one in All)
            {
                if (one.Chain > 0f)
                    clip.AddEvent(new AnimationEvent { functionName = ChainEvent, time = one.Start + one.Chain });
            }
            return clip;
        }
    }
}
