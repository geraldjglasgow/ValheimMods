using System.Collections.Generic;
using EliteEquipment.Casters;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// The workshop's two bundles for these (<c>assets/ee_ranged</c>): the eight crossbows, eight throwing knives and three
    /// bolts with their icons, and the clips (three reloads, the carry after one, the four throws in one clip).
    /// </summary>
    public static class RangedBundles
    {
        private const string Models = "ee_ranged";
        private const string Clips = "ee_rangedanim";

        private static readonly Dictionary<string, AnimationClip> clips = new Dictionary<string, AnimationClip>();

        public static GameObject Model(string asset) => CasterBundles.Prefab(Models, asset);

        public static Sprite Icon(string asset) => CasterBundles.Sprite(Models, asset + "_icon");

        /// <summary>A clip, or null when the bundle has none of that name.</summary>
        public static AnimationClip Clip(string name)
        {
            if (clips.TryGetValue(name, out AnimationClip clip))
                return clip;
            AssetBundle bundle = CasterBundles.Get(Clips);
            clip = bundle != null ? bundle.LoadAsset<AnimationClip>(name) : null;
            if (clip == null)
                Plugin.Log.LogWarning($"EliteEquipment: there is no animation {name}; the game's plays instead");
            clips[name] = clip;
            return clip;
        }
    }
}
