using System.Collections.Generic;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Allfather's Hymn (features/casters.md, spell 22; Fader's page, <see cref="BossPages"/>): every friend within
    /// <see cref="Reach"/> of the caster (players and tames, the caster too) gets <see cref="HealthShare"/> of their most
    /// health back, loses every harmful effect and has their chants start again (<see cref="HymnEffect"/>, sent to each
    /// one's owner by the game). The cast puts <see cref="HymnEffect.WaitName"/> on the caster for <see cref="Wait"/>
    /// seconds, and no Hymn starts while it is on (<see cref="Refusal"/>, before any eitr is paid). Its golden runes
    /// roll out to its reach (<see cref="StageFx.CastHymn"/>), Mend's motes rise on everyone it reached.
    /// </summary>
    public static class Hymn
    {
        public const float Reach = 20f;
        public const float HealthShare = 0.5f;
        public const float Wait = 300f;

        private static readonly List<Character> near = new List<Character>();

        /// <summary>Why the cast cannot start (a word), or null.</summary>
        public static string Refusal(Player caster) =>
            caster.GetSEMan().HaveStatusEffect(HymnEffect.WaitHash) ? "ee_spell_hymn_wait" : null;

        public static void Cast(Player caster, Spell spell)
        {
            caster.GetSEMan().AddStatusEffect(HymnEffect.WaitHash, resetTime: true);
            near.Clear();
            Character.GetCharactersInRange(caster.transform.position, Reach, near);
            foreach (Character character in near)
            {
                if (!FriendTarget.Friendly(character, caster))
                    continue;
                character.GetSEMan().AddStatusEffect(HymnEffect.Hash, resetTime: true);
                CasterFx.Send(CasterFx.Mend, character.transform.position, character.GetZDOID(), spell);
            }
            near.Clear();
            CasterFx.Send(spell.ReleaseEffect, caster.transform.position, caster.GetZDOID(), spell);
        }
    }
}