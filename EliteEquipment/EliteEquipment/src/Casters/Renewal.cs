using System.Collections.Generic;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Renewal (features/casters.md, spell 21; a Deep North loot page): every friend within <see cref="Reach"/> of the caster
    /// (players and tames, the caster too) heals <see cref="Share"/> times the wand's heal power over
    /// <see cref="Seconds"/>. The amount travels as the skill level of <see cref="RenewalEffect"/>, as Ward's does, which the
    /// game sends to each one's owner; cast again it starts over, never twice at once. Its northern lights
    /// roll out to its reach and stay over each friend while they heal (<see cref="StageFx"/>).
    /// </summary>
    public static class Renewal
    {
        public const float Reach = 15f;
        public const float Seconds = 10f;
        public const float Share = 1.5f;

        private static readonly List<Character> near = new List<Character>();

        public static void Cast(Player caster, ItemDrop.ItemData wand, Spell spell)
        {
            float amount = HealPower.Of(caster, wand) * Share;
            near.Clear();
            Character.GetCharactersInRange(caster.transform.position, Reach, near);
            foreach (Character character in near)
            {
                if (!FriendTarget.Friendly(character, caster))
                    continue;
                character.GetSEMan().AddStatusEffect(RenewalEffect.Hash, resetTime: true, itemLevel: 0, skillLevel: amount);
                CasterFx.Send(StageFx.RenewalOn, character.transform.position, character.GetZDOID(), spell);
            }
            near.Clear();
            CasterFx.Send(spell.ReleaseEffect, caster.transform.position, caster.GetZDOID(), spell);
        }
    }
}