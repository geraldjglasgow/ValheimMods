using StatusTemplates;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Gjallarhorn's stun on one enemy (<see cref="Horn"/>), on its owner: the game's stagger as it goes on, with stars round
    /// its head for every player near, then nothing more but that it cannot be stunned by the horn again until it ends
    /// (a new cast does not start it over), so nothing is kept stunned for good. In every item database with the casters'
    /// other effects (<see cref="CasterStatus"/>).
    /// </summary>
    public sealed class StunnedEffect : StatusEffect
    {
        public const string PrefabName = "EE_SE_Stunned";
        private const float Lasts = 8f;

        public static int Hash => PrefabName.GetStableHashCode();

        public static StunnedEffect Make()
        {
            StunnedEffect effect = StatusTemplate.Make<StunnedEffect>(PrefabName);
            effect.m_name = "";
            effect.m_tooltip = "";
            effect.m_icon = null;
            effect.m_ttl = Lasts;
            return effect;
        }

        public override void Setup(Character character)
        {
            base.Setup(character);
            if (character != null)
                CasterSafe.Run("gjallarhorn", () => Stun(character));
        }

        private static void Stun(Character character)
        {
            if (character.IsDead())
                return;
            character.Stagger(Vector3.zero);
            CasterFx.Send(StageFx.HornHit, character.GetTopPoint(), character.GetZDOID(), Spells.Horn);
        }
    }
}
