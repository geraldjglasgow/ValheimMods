using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// What the alarm bell rings for: a creature within 40 m that is roused and after a player, a tamed animal or a building.
    /// Not for tamed animals, nor for deer and other prey, nor for wolves after a deer or monsters fighting each other. What a
    /// creature is after only its owner's game knows for certain; of one owned elsewhere the bell sees that it is roused and has
    /// a target, and takes it for a hunter when a player is near it.
    /// </summary>
    public static class BellWatch
    {
        private const float Near = 40f;

        /// <summary>The first such creature; null when all is quiet.</summary>
        public static Character Hunter(Vector3 bell)
        {
            foreach (BaseAI mind in BaseAI.BaseAIInstances)
            {
                if (mind is MonsterAI monster && (mind.transform.position - bell).sqrMagnitude < Near * Near && Hunts(monster))
                    return monster.m_character;
            }
            return null;
        }

        private static bool Hunts(MonsterAI monster)
        {
            Character character = monster.m_character;
            if (character == null || !monster.IsAlerted() || character.IsDead() || !Hostile(monster, character))
                return false;
            if (!monster.m_nview.IsOwner())
                return (monster.HaveTarget() || monster.HuntPlayer()) && Player.IsPlayerInRange(character.transform.position, Near);
            Character prey = monster.GetTargetCreature();
            if (prey != null)
                return prey.IsPlayer() || prey.IsTamed();
            return monster.GetStaticTarget() != null || monster.HuntPlayer();
        }

        // An enemy of the players': by its kind, as there may be no player on this peer (a dedicated server) to ask the game with.
        private static bool Hostile(MonsterAI monster, Character character)
        {
            if (character.IsTamed())
                return false;
            switch (character.GetFaction())
            {
                case Character.Faction.Players:
                case Character.Faction.PlayerSpawned:
                case Character.Faction.AnimalsVeg:
                case Character.Faction.TrainingDummy:
                case Character.Faction.Dverger:
                    return monster.IsAggravated();
                default:
                    return true;
            }
        }
    }
}
