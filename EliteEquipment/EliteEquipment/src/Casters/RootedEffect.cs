using StatusTemplates;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Rootbind's hold on one enemy (<see cref="Rootbind"/>), on its owner: no step and no jump for
    /// <see cref="Rootbind.Seconds"/>, then <see cref="Rest"/> s more in which it cannot be held again (the effect stays on and
    /// a new cast does not start it over), so nothing is held for good. As it goes on, its owner shows the roots round it to
    /// every player near, so they are seen only on what is really held. In every item database with the casters' other
    /// effects (<see cref="CasterStatus"/>).
    /// </summary>
    public sealed class RootedEffect : StatusEffect
    {
        public const string PrefabName = "EE_SE_Rooted";
        private const float Rest = 5f;

        public static int Hash => PrefabName.GetStableHashCode();

        private bool Holds => m_time < Rootbind.Seconds;

        public static RootedEffect Make(Spell spell)
        {
            RootedEffect effect = StatusTemplate.Make<RootedEffect>(PrefabName);
            effect.m_name = spell.Token;
            effect.m_tooltip = "";
            effect.m_icon = SpellIcons.Of(spell);
            effect.m_ttl = Rootbind.Seconds + Rest;
            return effect;
        }

        public override void Setup(Character character)
        {
            base.Setup(character);
            if (character != null)
                CasterSafe.Run("rootbind", () => CasterFx.Send(StageFx.RootbindOn, character.transform.position, character.GetZDOID(), Spells.Rootbind));
        }

        public override void ModifySpeed(float baseSpeed, ref float speed, Character character, Vector3 dir)
        {
            if (Holds)
                speed = 0f;
        }

        public override void ModifyJump(Vector3 baseJump, ref Vector3 jump)
        {
            if (Holds)
                jump = Vector3.zero;
        }
    }
}
