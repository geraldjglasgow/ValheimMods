using System.Collections.Generic;
using StatusTemplates;
using Translations;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Allfather's Hymn on one friend (<see cref="Hymn"/>): a carrier with no icon or words that does its work as it is put
    /// on, on the friend's owner, and goes at the next status update, as Cleanse's does (<see cref="CleanseEffect"/>): the
    /// health, the harmful effects off (<see cref="CleanseList"/>), every chant begun again. Also the caster's wait
    /// (<see cref="WaitName"/>, <see cref="MakeWait"/>): a mark with the spell's icon and the game's countdown. Both in every
    /// item database with the casters' other effects (<see cref="CasterStatus"/>).
    /// </summary>
    public sealed class HymnEffect : StatusEffect
    {
        public const string PrefabName = "EE_SE_Hymn";
        public const string WaitName = "EE_SE_HymnWait";

        public static int Hash => PrefabName.GetStableHashCode();
        public static int WaitHash => WaitName.GetStableHashCode();

        public static HymnEffect Make()
        {
            HymnEffect effect = StatusTemplate.Make<HymnEffect>(PrefabName);
            effect.m_name = "";
            effect.m_tooltip = "";
            effect.m_icon = null;
            effect.m_ttl = 0f;
            return effect;
        }

        public static StatusEffect MakeWait(Spell spell)
        {
            SE_Stats effect = StatusTemplate.Make<SE_Stats>(WaitName);
            effect.m_name = Lang.Token("ee_se_hymn_wait");
            effect.m_tooltip = "";
            effect.m_icon = SpellIcons.Of(spell);
            effect.m_ttl = Hymn.Wait;
            return effect;
        }

        /// <summary>Runs on the owner, right after the game added this copy (not while it walks its effects), so removing is safe.</summary>
        public override void Setup(Character character)
        {
            base.Setup(character);
            if (character != null && character.GetSEMan() != null)
                CasterSafe.Run("allfather's hymn", () => Bless(character));
        }

        public override bool IsDone() => true;

        private static void Bless(Character friend)
        {
            friend.Heal(friend.GetMaxHealth() * Hymn.HealthShare, true);
            SEMan seman = friend.GetSEMan();
            CleanseList.Strip(seman);
            foreach (StatusEffect effect in new List<StatusEffect>(seman.GetStatusEffects()))
            {
                if (CasterStatus.IsChant(effect))
                    effect.ResetTime();
            }
        }
    }
}