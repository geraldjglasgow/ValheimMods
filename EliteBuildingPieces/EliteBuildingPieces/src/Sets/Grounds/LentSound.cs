using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// A looping sound of the game's, lent to a piece: the audio source of one of its prefabs, copied onto a part of ours on
    /// this player's own game. Null when the game no longer has it.
    /// </summary>
    public static class LentSound
    {
        public const string Raft = "Raft", Lapping = "WaterEffects/WakeSounds/speedo", Creak = "WaterEffects/InWaterSounds/Decksound";

        /// <summary>The sound at a child of a prefab, silent until it is played.</summary>
        public static AudioSource Loop(string prefab, string child, Transform parent, Vector3 at, float pitch, float reach)
        {
            GameObject source = ZNetScene.instance.GetPrefab(prefab);
            Transform part = source != null ? source.transform.Find(child) : null;
            return part != null ? Copy(part.GetComponent<AudioSource>(), null, parent, at, pitch, reach) : null;
        }

        /// <summary>The cart's rolling wheels.</summary>
        public static AudioSource Wheels(Transform parent, float pitch, float reach)
        {
            GameObject cart = ZNetScene.instance.GetPrefab("Cart");
            ZSFX[] loops = cart != null && cart.TryGetComponent(out Vagon vagon) ? vagon.m_wheelLoops : null;
            if (loops == null || loops.Length == 0 || loops[0] == null)
                return null;
            AudioClip[] clips = loops[0].m_audioClips;
            return Copy(loops[0].GetComponent<AudioSource>(), clips != null && clips.Length > 0 ? clips[0] : null, parent, Vector3.zero, pitch, reach);
        }

        // A source of our own with the game's clip, mixer and falloff; none of the scripts that drive the original.
        private static AudioSource Copy(AudioSource from, AudioClip clip, Transform parent, Vector3 at, float pitch, float reach)
        {
            if (from == null || (clip == null && from.resource == null))
                return null;
            GameObject made = new GameObject("ebp_sound");
            made.transform.SetParent(parent, false);
            made.transform.localPosition = at;
            AudioSource sound = made.AddComponent<AudioSource>();
            // The game keeps its sounds in the source's resource, not in its clip.
            (sound.resource, sound.outputAudioMixerGroup, sound.pitch) = (clip != null ? clip : from.resource, from.outputAudioMixerGroup, pitch);
            (sound.loop, sound.playOnAwake, sound.volume, sound.spatialBlend) = (true, false, 0f, 1f);
            (sound.rolloffMode, sound.minDistance, sound.maxDistance) = (AudioRolloffMode.Linear, 1.5f, reach);
            return sound;
        }

        /// <summary>Brings a sound toward a loudness, and stops it when it is silent. A null sound is none.</summary>
        public static void Toward(AudioSource sound, float loud, float step)
        {
            if (sound == null)
                return;
            sound.volume = Mathf.MoveTowards(sound.volume, loud, step);
            if (sound.volume > 0f && !sound.isPlaying)
                sound.Play();
            else if (sound.volume <= 0f && sound.isPlaying)
                sound.Stop();
        }
    }
}
