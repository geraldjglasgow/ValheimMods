using UnityEngine;

using SharedData = ItemDrop.ItemData.SharedData;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// One hit of a stage strike (<see cref="Lash"/>, <see cref="Thunder"/>, <see cref="Winter"/>), built as Elder's Volley
    /// and Moder's Breath build theirs (<see cref="VolleyHit.Base"/>, the game's bolt): the damage given, times its share,
    /// the bolt attack's multiplier and the caster's random Elemental Magic factor, then the caster's status effects
    /// (<c>SEMan.ModifyAttack</c>). So a strike grows with the wand, its quality and the caster, like the bolt.
    /// </summary>
    public static class StrikeHit
    {
        public static void Deal(Player caster, ItemDrop.ItemData wand, Character target, Vector3 way, float share, HitData.DamageTypes damage)
        {
            SharedData shared = wand.m_shared;
            HitData hit = VolleyHit.Base(caster, wand);
            hit.m_damage = damage;
            hit.m_damage.Modify(share * shared.m_attack.m_damageMultiplier * caster.GetRandomSkillFactor(shared.m_skillType));
            hit.m_point = target.GetCenterPoint();
            hit.m_dir = way;
            caster.GetSEMan().ModifyAttack(shared.m_skillType, ref hit);
            target.Damage(hit);
        }

        /// <summary>Everything a bolt of this wand deals, in one number, whatever its types.</summary>
        public static float Bolt(ItemDrop.ItemData wand)
        {
            HitData.DamageTypes d = wand.GetDamage();
            return d.m_blunt + d.m_slash + d.m_pierce + d.m_fire + d.m_frost + d.m_lightning + d.m_poison + d.m_spirit;
        }
    }
}
