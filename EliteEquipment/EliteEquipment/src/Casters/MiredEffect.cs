using StatusTemplates;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Hel's Mire on one enemy (<see cref="Mire"/>), on its owner: half its speed gone, a quarter of a boss's, for as long as
    /// the bog keeps putting it on (<see cref="MirePool"/>). In every item database with the casters' other effects
    /// (<see cref="CasterStatus"/>).
    /// </summary>
    public sealed class MiredEffect : StatusEffect
    {
        public const string PrefabName = "EE_SE_Mired";
        private const float Lasts = 1.1f;
        private const float Slow = 0.5f;
        private const float BossSlow = 0.25f;

        public static int Hash => PrefabName.GetStableHashCode();

        public static MiredEffect Make(Spell spell)
        {
            MiredEffect effect = StatusTemplate.Make<MiredEffect>(PrefabName);
            effect.m_name = spell.Token;
            effect.m_tooltip = "";
            effect.m_icon = SpellIcons.Of(spell);
            effect.m_ttl = Lasts;
            return effect;
        }

        public override void ModifySpeed(float baseSpeed, ref float speed, Character character, Vector3 dir) =>
            speed = Mathf.Max(0f, speed - baseSpeed * (character != null && character.IsBoss() ? BossSlow : Slow));
    }
}
