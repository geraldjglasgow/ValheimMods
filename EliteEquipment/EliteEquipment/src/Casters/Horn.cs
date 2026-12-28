using System.Collections.Generic;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Gjallarhorn (features/casters.md, "Holding, slowing, stunning"; a Mistlands loot page): Heimdall's horn blown through
    /// the wand. Every enemy within <see cref="Radius"/> m of the caster, in the air too, takes <see cref="Share"/> of the
    /// wand's bolt and is stunned (<see cref="StunnedEffect"/>: the game's own stagger, in which it does nothing and is hurt
    /// twice as much). A boss, and anything the game never staggers, is only hurt. Decided on the caster's machine, sent to
    /// each target's owner by the game; nothing behind a wall is reached.
    /// </summary>
    public static class Horn
    {
        public const float Radius = 7f;
        public const float Share = 0.5f;

        private static readonly List<Character> near = new List<Character>();

        public static void Cast(Player caster, ItemDrop.ItemData wand, Spell spell)
        {
            CasterFx.Send(StageFx.CastHorn, caster.transform.position, caster.GetZDOID(), spell);
            Vector3 middle = caster.GetEyePoint();
            bool hitAny = false;
            BreathCone.Within(middle, Radius, near);
            foreach (Character target in near)
            {
                if (!BreathCone.Hits(caster, target) || BreathCone.Blocked(middle, target))
                    continue;
                StrikeHit.Deal(caster, wand, target, (target.GetCenterPoint() - middle).normalized, Share, wand.GetDamage());
                if (Stuns(target))
                    target.GetSEMan().AddStatusEffect(StunnedEffect.Hash, resetTime: false);
                hitAny = true;
            }
            near.Clear();
            if (hitAny)
                BreathCone.Raise(caster, wand);
        }

        private static bool Stuns(Character target) => !target.IsBoss() && (target.IsPlayer() || target.m_staggerDamageFactor > 0f);
    }
}
