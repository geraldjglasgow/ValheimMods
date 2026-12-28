using StatusTemplates;
using Translations;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Valkyrie's Grace on one friend (<see cref="Grace"/>), on their owner: waiting for a blow that would kill, then, once
    /// it has saved them, holding them for <see cref="Grace.Hold"/> seconds more and gone. It ends by its own time, never
    /// removed as it saves: a burn or poison tick lands while the game walks the effects. Also the friend's wait
    /// (<see cref="WaitName"/>, <see cref="MakeWait"/>): a mark with the spell's icon and the game's countdown. Both in every
    /// item database with the casters' other effects (<see cref="CasterStatus"/>).
    /// </summary>
    public sealed class GraceEffect : StatusEffect
    {
        public const string PrefabName = "EE_SE_Grace";
        public const string WaitName = "EE_SE_GraceWait";

        private bool saved;

        public static int Hash => PrefabName.GetStableHashCode();
        public static int WaitHash => WaitName.GetStableHashCode();

        public static GraceEffect Make(Spell spell)
        {
            GraceEffect effect = StatusTemplate.Make<GraceEffect>(PrefabName);
            effect.m_name = spell.Token;
            effect.m_tooltip = Lang.Token("ee_se_grace_tip");
            effect.m_icon = SpellIcons.Of(spell);
            effect.m_ttl = Grace.Seconds;
            return effect;
        }

        public static StatusEffect MakeWait(Spell spell)
        {
            SE_Stats effect = StatusTemplate.Make<SE_Stats>(WaitName);
            effect.m_name = Lang.Token("ee_se_grace_wait");
            effect.m_tooltip = Lang.Token("ee_se_grace_wait_tip");
            effect.m_icon = SpellIcons.Of(spell);
            effect.m_ttl = Grace.Wait;
            return effect;
        }

        public override bool CanAdd(Character character) => !Grace.Waits(character);

        /// <summary>Cast again it starts over, but not once it has saved: the hold is not made longer.</summary>
        public override void ResetTime()
        {
            if (!saved)
                base.ResetTime();
        }

        /// <summary>A blow would kill: the first is the save and starts the hold; the rest within the hold are held too.</summary>
        public void Save()
        {
            if (saved)
                return;
            saved = true;
            m_ttl = m_time + Grace.Hold;
            Grace.Saved(m_character);
        }
    }
}