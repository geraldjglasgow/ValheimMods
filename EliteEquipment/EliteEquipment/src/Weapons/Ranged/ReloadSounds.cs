using System.Collections.Generic;
using LocalEffects;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    public enum ReloadSound
    {
        /// <summary>The string creaking back.</summary>
        Draw,

        /// <summary>The lever swung over.</summary>
        Lever,

        /// <summary>The Arbalest's own winding.</summary>
        Crank,

        /// <summary>The string caught.</summary>
        Nut,
    }

    /// <summary>
    /// The reloads' sounds, all the game's own, each played on every machine that draws the reload, at its moment in the clip
    /// (our clips carry no events: they are paced to the skill's reload time, which would fire an event twice or never). The
    /// winding and the catch hang on the Arbalest's own reload clips, the creak on the game's bows; the lever is a sound prefab.
    /// </summary>
    public static class ReloadSounds
    {
        private const string LeverSound = "sfx_lever";
        private static readonly Dictionary<ReloadSound, GameObject> found = new Dictionary<ReloadSound, GameObject>();

        /// <summary>The creak out of a bow's own effects.</summary>
        public static void FromBow(ItemDrop bow)
        {
            EffectList.EffectData[] effects = bow != null ? bow.m_itemData.m_shared.m_holdStartEffect?.m_effectPrefabs : null;
            foreach (EffectList.EffectData effect in effects ?? new EffectList.EffectData[0])
            {
                if (effect.m_prefab != null && effect.m_prefab.name.StartsWith("sfx_"))
                    found[ReloadSound.Draw] = effect.m_prefab;
            }
        }

        /// <summary>The winding and the catch out of the game's reload clips' events.</summary>
        public static void FromClips(RuntimeAnimatorController game)
        {
            if (found.ContainsKey(ReloadSound.Nut) || game == null)
                return;
            foreach (AnimationClip clip in game.animationClips)
            {
                if (clip == null || clip.events.Length == 0)
                    continue;
                if (clip.name == CrossbowReload.ReloadSlot)
                    found[ReloadSound.Crank] = clip.events[0].objectReferenceParameter as GameObject;
                else if (clip.name == CrossbowReload.DoneSlot)
                    found[ReloadSound.Nut] = clip.events[0].objectReferenceParameter as GameObject;
            }
        }

        public static void Play(ReloadSound sound, Vector3 at)
        {
            if (!found.TryGetValue(sound, out GameObject prefab) && sound == ReloadSound.Lever && ZNetScene.instance != null)
                found[sound] = prefab = ZNetScene.instance.GetPrefab(LeverSound);
            if (prefab != null)
                LocalEffect.Sound(prefab, at);
        }
    }
}
