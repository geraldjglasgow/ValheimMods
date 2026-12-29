using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// What burning tar does to whoever stands in it: the game's own tar (slow, and quicker to burn) and fire, as hits by the
    /// player who tipped the cauldron. Only whom that player's weapons could hurt is hit, by the game's own rule: enemies, and
    /// with friendly fire on also tamed animals and players who have it on too. Never buildings, and never through a wall.
    /// Run by that player's game alone; the owner of each creature takes the hit, as with any weapon.
    /// </summary>
    public static class TarHarm
    {
        private const float Reach = 2.2f, Under = 1.5f, Over = 2f;
        private static readonly List<Character> standing = new List<Character>();
        private static int solid;

        /// <summary>What stops the tar, and what it lands on.</summary>
        public static int Solid => solid != 0 ? solid : solid = LayerMask.GetMask("Default", "static_solid", "Default_small", "piece", "terrain");

        public static void Strike(Player from, Vector3 at, float fire)
        {
            if (from == null)
                return;
            standing.Clear();
            foreach (Character character in Character.GetAllCharacters())
            {
                if (character != null && !character.IsDead() && Stands(character, at) && MayHurt(from, character) && !Sheltered(character, at))
                    standing.Add(character);
            }
            // Out of the game's own list first: a hit may kill, and the dead leave it.
            foreach (Character character in standing)
                character.Damage(Hit(from, character, fire));
            standing.Clear();
        }

        private static bool Stands(Character character, Vector3 at)
        {
            Vector3 way = character.transform.position - at;
            float reach = Reach + character.GetRadius();
            return way.y > -Under && way.y < Over && way.x * way.x + way.z * way.z < reach * reach;
        }

        // The game's rule for a player's blow (Attack.DoMeleeAttack), and its rule for who takes one from a player.
        private static bool MayHurt(Player from, Character character)
        {
            if (character == from)
                return false;
            BaseAI mind = character.GetBaseAI();
            if (BaseAI.IsEnemy(from, character) || (mind != null && mind.IsAggravatable()))
                return true;
            return from.IsPVPEnabled() && (!character.IsPlayer() || character.IsPVPEnabled());
        }

        private static bool Sheltered(Character character, Vector3 at) =>
            Physics.Linecast(at + Vector3.up * 0.6f, character.GetCenterPoint(), Solid, QueryTriggerInteraction.Ignore);

        private static HitData Hit(Player from, Character character, float fire)
        {
            HitData hit = new HitData
            {
                m_point = character.GetCenterPoint(), m_dir = Vector3.down, m_ranged = true, m_dodgeable = true, m_blockable = false,
                m_statusEffectHash = character.m_tolerateTar ? 0 : SEMan.s_statusEffectTared, m_hitType = HitData.HitType.PlayerHit, m_itemWorldLevel = (byte)Game.m_worldLevel,
                // One of the game's looks for burning: left at -1 it draws all of them at once.
                m_variant = 0,
            };
            hit.m_damage.m_fire = fire;
            hit.SetAttacker(from);
            return hit;
        }
    }
}
