using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// A looping effect that stays on a character for a time (<see cref="StageFx"/>: Renewal's lights, Fimbulwinter's storm),
    /// on this machine only. As its time ends it makes no more particles, its lights go out, and the last particles fade
    /// before the copy is removed, so nothing vanishes at once.
    /// </summary>
    public sealed class StageStay : MonoBehaviour
    {
        private const string Suffix = "_on";
        private const float Fading = 2.5f;

        private float ends;
        private bool ending;

        /// <summary>The effect of this name on the character that is not ending yet, or null.</summary>
        public static StageStay On(Character character, string effect)
        {
            Transform found = character != null ? character.transform.Find(effect + Suffix) : null;
            return found != null ? found.GetComponent<StageStay>() : null;
        }

        public static StageStay Begin(GameObject copy, string effect)
        {
            copy.name = effect + Suffix;
            return copy.AddComponent<StageStay>();
        }

        public void Keep(float seconds) => ends = Time.time + seconds;

        public void End() => ends = Time.time;

        private void Update()
        {
            if (ending || Time.time < ends)
                return;
            ending = true;
            name += "_ending";
            foreach (ParticleSystem system in GetComponentsInChildren<ParticleSystem>())
                system.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            foreach (LightLod lod in GetComponentsInChildren<LightLod>())
                lod.enabled = false;
            foreach (Light light in GetComponentsInChildren<Light>())
                light.enabled = false;
            Destroy(gameObject, Fading);
        }
    }
}
