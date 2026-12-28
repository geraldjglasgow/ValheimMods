using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Fimbulwinter (features/casters.md, "Spells for every stage"; Kall's page, <see cref="BossPages"/>): a storm round the
    /// caster that goes where they go for <see cref="Seconds"/>, striking every enemy within <see cref="Radius"/> m each
    /// second for <see cref="Share"/> of the wand's bolt, all of it frost, which slows by the game's own rule. A coroutine on
    /// the caster's machine, over when they die, leave, swim or put the wand away; one storm at a time
    /// (<see cref="Refusal"/>, before any eitr is paid).
    /// </summary>
    public static class Winter
    {
        public const float Seconds = 8f;
        public const float Radius = 8f;
        public const float Share = 0.6f;
        private const float Every = 1f;

        private static readonly List<Character> near = new List<Character>();
        private static readonly WaitForSeconds wait = new WaitForSeconds(Every);
        private static float until;

        /// <summary>Why the cast cannot start (a word), or null.</summary>
        public static string Refusal() => Time.time < until ? "ee_spell_winter_on" : null;

        public static void Cast(Player caster, ItemDrop.ItemData wand, Spell spell)
        {
            until = Time.time + Seconds;
            CasterFx.Send(StageFx.CastWinter, caster.transform.position, caster.GetZDOID(), spell);
            caster.StartCoroutine(Blow(caster, wand));
        }

        private static IEnumerator Blow(Player caster, ItemDrop.ItemData wand)
        {
            while (Time.time < until)
            {
                yield return wait;
                if (!VolleyCast.CanCast(caster, wand))
                {
                    Over(caster);
                    yield break;
                }
                CasterSafe.Run("fimbulwinter", () => Strike(caster, wand));
            }
        }

        /// <summary>The storm ends before its time: every player near sees it die down.</summary>
        private static void Over(Player caster)
        {
            until = 0f;
            if (caster != null)
                CasterFx.Send(StageFx.WinterOver, caster.transform.position, caster.GetZDOID(), Spells.Winter);
        }

        private static void Strike(Player caster, ItemDrop.ItemData wand)
        {
            var damage = new HitData.DamageTypes { m_frost = StrikeHit.Bolt(wand) };
            Vector3 middle = caster.GetCenterPoint();
            bool hitAny = false;
            BreathCone.Within(middle, Radius, near);
            foreach (Character target in near)
            {
                if (!BreathCone.Hits(caster, target) || BreathCone.Blocked(middle, target))
                    continue;
                StrikeHit.Deal(caster, wand, target, (target.GetCenterPoint() - middle).normalized, Share, damage);
                hitAny = true;
            }
            near.Clear();
            if (hitAny)
                BreathCone.Raise(caster, wand);
        }
    }
}
