using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// The spells' own motions (features/casters.md, "Spell animations"): one humanoid upper-body clip a spell in the
    /// <c>ee_casteranim</c> bundle, played in the charged staff's cast slot (<see cref="SpellMotion"/>), each with the game's
    /// <c>Hit</c> event where the spell is cast (Elder's Volley six, one a seed). The times are the workshop's
    /// (<c>Assets/Animations/ee_casteranim/out/spells.json</c>, 2026-11-02; the stage spells' thirteen in
    /// <c>ee_casteranim_stages</c>, <c>motions.py</c>, 2026-12-25), clip seconds: where the motion ends and the
    /// still idle it holds after begins (<c>motionEnd</c>), and its first <c>Hit</c>. Loaded once; none where nothing is
    /// drawn or the bundle lacks the clip.
    /// </summary>
    public static class SpellClips
    {
        public const string Reach = "ee_spell_reach";
        public const string Raise = "ee_spell_raise";
        public const string Sweep = "ee_spell_sweep";
        public const string Thrust = "ee_spell_thrust";

        public const string Plant = "ee_spell_plant";
        public const string Circle = "ee_spell_circle";
        public const string Heart = "ee_spell_heart";
        public const string Fling = "ee_spell_fling";
        public const string Skyward = "ee_spell_skyward";
        public const string Lift = "ee_spell_lift";
        public const string Whip = "ee_spell_whip";
        public const string Smite = "ee_spell_smite";
        public const string Whirl = "ee_spell_whirl";
        public const string Pull = "ee_spell_pull";
        public const string Stir = "ee_spell_stir";
        public const string Blow = "ee_spell_blow";
        public const string Bowl = "ee_spell_bowl";

        private static readonly string[] Bundles = { "ee_casteranim", "ee_casteranim_stages" };

        private sealed class Timing
        {
            public float End;
            public float Hit;
        }

        private static readonly Dictionary<string, Timing> timings = new Dictionary<string, Timing>
        {
            { Reach, new Timing { End = 0.90f, Hit = 0.40f } },
            { Raise, new Timing { End = 1.30f, Hit = 0.92f } },
            { Sweep, new Timing { End = 0.80f, Hit = 0.42f } },
            { Thrust, new Timing { End = 1.30f, Hit = 0.30f } },
            { Plant, new Timing { End = 1.15f, Hit = 0.62f } },
            { Circle, new Timing { End = 1.30f, Hit = 0.84f } },
            { Heart, new Timing { End = 1.15f, Hit = 0.66f } },
            { Fling, new Timing { End = 0.98f, Hit = 0.46f } },
            { Skyward, new Timing { End = 1.75f, Hit = 1.02f } },
            { Lift, new Timing { End = 1.50f, Hit = 0.88f } },
            { Whip, new Timing { End = 0.86f, Hit = 0.40f } },
            { Smite, new Timing { End = 1.32f, Hit = 0.80f } },
            { Whirl, new Timing { End = 1.60f, Hit = 0.98f } },
            { Pull, new Timing { End = 1.12f, Hit = 0.56f } },
            { Stir, new Timing { End = 1.36f, Hit = 0.84f } },
            { Blow, new Timing { End = 1.34f, Hit = 0.66f } },
            { Bowl, new Timing { End = 1.10f, Hit = 0.54f } },
        };

        private static readonly Dictionary<string, AnimationClip> loaded = new Dictionary<string, AnimationClip>();

        /// <summary>The clip, or null (nothing drawn here, no bundle, or the bundle lacks it: the game's cast plays instead).</summary>
        public static AnimationClip Get(string name)
        {
            if (name == null)
                return null;
            if (loaded.TryGetValue(name, out AnimationClip clip))
                return clip;
            clip = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null ? null : Load(name);
            loaded[name] = clip;
            return clip;
        }

        private static AnimationClip Load(string name)
        {
            foreach (string from in Bundles)
            {
                AssetBundle bundle = CasterBundles.Get(from);
                AnimationClip clip = bundle != null ? bundle.LoadAsset<AnimationClip>(name) : null;
                if (clip != null)
                    return clip;
            }
            Plugin.Log.LogWarning($"EliteEquipment: there is no motion {name}, that spell keeps the game's cast");
            return null;
        }

        /// <summary>Clip seconds where the motion ends (its own exit follows on the still idle); the clip's end if unknown.</summary>
        public static float End(string name, AnimationClip clip) => timings.TryGetValue(name, out Timing t) ? t.End : clip.length;

        /// <summary>Clip seconds of the first <c>Hit</c>, where the spell is cast and its charge ends.</summary>
        public static float Hit(string name, AnimationClip clip) => timings.TryGetValue(name, out Timing t) ? t.Hit : clip.length * 0.5f;
    }
}
