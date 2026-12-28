using System.Collections.Generic;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Spirit Lash (features/casters.md, "Spells for every stage"; a Black Forest loot page): a whip of light from the wand's
    /// tip toward the aim, <see cref="Length"/> m long, striking every enemy along it at once. Each takes
    /// <see cref="Share"/> times the wand's own damage, its spirit <see cref="Spirit"/> times over, so it is strongest against
    /// the undead; the living feel only the rest. Decided on the caster's machine, sent to each target's owner by the game
    /// (<c>Character.Damage</c>); who counts as an enemy is the breath's rule (<see cref="BreathCone.Hits"/>). Its message
    /// carries the far end: each machine draws it from the wand's tip as it sees it (<see cref="StageFx"/>).
    /// </summary>
    public static class Lash
    {
        public const float Length = 12f;
        public const float Share = 1.5f;
        public const float Spirit = 1.7f;
        private const float HalfWidth = 0.9f;

        private static readonly List<Character> near = new List<Character>();

        public static void Cast(Player caster, ItemDrop.ItemData wand, Spell spell)
        {
            Transform tip = TipSpawn.Tip(caster);
            Vector3 from = tip != null ? tip.position : caster.GetEyePoint();
            Vector3 toAim = TipSpawn.AimPoint(caster) - from;
            Vector3 way = toAim.sqrMagnitude > 0.0001f ? toAim.normalized : caster.GetLookDir();
            CasterFx.Send(StageFx.CastLash, from + way * Length, caster.GetZDOID(), spell);
            HitData.DamageTypes damage = wand.GetDamage();
            damage.m_spirit *= Spirit;
            bool hitAny = false;
            near.Clear();
            Character.GetCharactersInRange(from, Length + 2f, near);
            foreach (Character target in near)
            {
                if (!BreathCone.Hits(caster, target) || !Along(from, way, target) || BreathCone.Blocked(from, target))
                    continue;
                StrikeHit.Deal(caster, wand, target, way, Share, damage);
                CasterFx.Send(StageFx.LashHit, target.GetCenterPoint(), ZDOID.None, spell);
                hitAny = true;
            }
            near.Clear();
            if (hitAny)
                BreathCone.Raise(caster, wand);
        }

        private static bool Along(Vector3 from, Vector3 way, Character target)
        {
            Vector3 to = target.GetCenterPoint() - from;
            float along = Vector3.Dot(to, way);
            float radius = target.GetRadius();
            return along > -radius && along < Length + radius && (to - way * along).magnitude <= HalfWidth + radius;
        }
    }
}
