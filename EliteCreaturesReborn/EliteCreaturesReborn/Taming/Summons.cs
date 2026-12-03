namespace EliteCreaturesReborn.Taming
{
    /// <summary>
    /// A player's summon, such as the Dead Raiser's skeletons: a kind the game sends away when it strays from its summoner
    /// or its summoner logs out, or whose hits train its summoner's skill. The game gives a summon its level from the
    /// summoner's skill (Blood Magic) the moment it appears, so this mod's roll must not park that level: `15 - Tamed`
    /// always takes a summon's stars (<see cref="TameStrip.Wanted"/>), and the level comes back the same frame
    /// (<see cref="GameLevel"/>). Before this, a summon hit and lasted like a level 1 creature whatever its summoner's
    /// Blood Magic (Discord, 2026-12-02). Read from the prefab's Tameable, so every machine agrees.
    /// </summary>
    internal static class Summons
    {
        public static bool Is(Character creature)
        {
            Tameable tameable = creature.GetComponent<Tameable>();
            return tameable != null && (tameable.m_unsummonDistance > 0f || tameable.m_unsummonOnOwnerLogoutSeconds > 0f
                || tameable.m_levelUpOwnerSkill != Skills.SkillType.None);
        }
    }
}
