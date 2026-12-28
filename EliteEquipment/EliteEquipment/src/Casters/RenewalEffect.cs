using StatusTemplates;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Renewal's healing on one friend (<see cref="Renewal"/>): a tenth of the amount it was sent with (its skill level)
    /// every second for <see cref="Renewal.Seconds"/>, on the healed one's owner. In every item database with the casters'
    /// other effects (<see cref="CasterStatus"/>).
    /// </summary>
    public sealed class RenewalEffect : StatusEffect
    {
        public const string PrefabName = "EE_SE_Renewal";
        private const float Every = 1f;

        private float tick;
        private float timer;

        public static int Hash => PrefabName.GetStableHashCode();

        public static RenewalEffect Make(Spell spell)
        {
            RenewalEffect effect = StatusTemplate.Make<RenewalEffect>(PrefabName);
            effect.m_name = spell.Token;
            effect.m_tooltip = "";
            effect.m_icon = SpellIcons.Of(spell);
            effect.m_ttl = Renewal.Seconds;
            return effect;
        }

        public override void SetLevel(int itemLevel, float skillLevel) => tick = skillLevel * Every / Renewal.Seconds;

        public override void UpdateStatusEffect(float dt)
        {
            base.UpdateStatusEffect(dt);
            timer += dt;
            if (timer < Every)
                return;
            timer -= Every;
            m_character.Heal(tick, true);
        }
    }
}