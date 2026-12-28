using System.Collections.Generic;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// One Hel's Mire on the caster's machine (<see cref="Mire"/>): every half second the slow is put again on each enemy in
    /// it, which lasts little longer than that, so it ends as they step out; every second they are hurt. Gone when its time is
    /// up, when the caster leaves the game or when the switch goes off.
    /// </summary>
    public sealed class MirePool : MonoBehaviour
    {
        private const float Every = 0.5f;
        private const float Opening = 0.35f;

        private static readonly List<Character> found = new List<Character>();

        private Player caster;
        private ItemDrop.ItemData wand;
        private float next;
        private float ends;
        private int steps;

        public static void Open(Player caster, ItemDrop.ItemData wand, Vector3 spot)
        {
            var go = new GameObject("EE_Mire");
            go.transform.position = spot;
            MirePool pool = go.AddComponent<MirePool>();
            (pool.caster, pool.wand) = (caster, wand);
            (pool.next, pool.ends) = (Time.time + Opening, Time.time + Mire.Seconds);
        }

        private void Update()
        {
            if (caster == null || !CastersSettings.On || Time.time >= ends)
            {
                Destroy(gameObject);
                return;
            }
            if (Time.time < next)
                return;
            next += Every;
            CasterSafe.Run("hel's mire", Step);
        }

        private void Step()
        {
            bool hurts = steps++ % 2 == 0;
            GroundTargets.Find(caster, transform.position, Mire.Radius, found);
            foreach (Character target in found)
            {
                target.GetSEMan().AddStatusEffect(MiredEffect.Hash, resetTime: true);
                if (hurts)
                    StrikeHit.Deal(caster, wand, target, Vector3.zero, Mire.Share, wand.GetDamage());
            }
            if (hurts && found.Count > 0)
                BreathCone.Raise(caster, wand);
            found.Clear();
        }
    }
}
