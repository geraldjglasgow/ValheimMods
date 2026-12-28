namespace EliteEquipment.Casters
{
    /// <summary>
    /// Ashward's status effect (features/casters.md, spell 19; an Ashlands loot page): a chant (<see cref="ChantEffect"/>) that resists
    /// fire, and which puts out the fire on its wearer as it goes on or starts again, on the wearer's owner. Neither happens
    /// while the game walks the wearer's effects, so removing one there is safe.
    /// </summary>
    public sealed class AshwardEffect : ChantEffect
    {
        public override void Setup(Character character)
        {
            base.Setup(character);
            PutOut();
        }

        public override void ResetTime()
        {
            base.ResetTime();
            PutOut();
        }

        private void PutOut()
        {
            if (m_character != null)
                m_character.GetSEMan()?.RemoveStatusEffect(SEMan.s_statusEffectBurning, quiet: true);
        }
    }
}