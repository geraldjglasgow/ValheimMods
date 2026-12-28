using System.Collections.Generic;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// The caster's enemies standing on a round patch of ground (<see cref="Rootbind"/>, <see cref="MirePool"/>,
    /// <see cref="Surtr"/>): who counts as an enemy is the breath's rule (<see cref="BreathCone.Hits"/>); inside is within the
    /// radius across, from the feet, and <see cref="Height"/> m up or down; nobody flying; nothing solid between the spot and
    /// the body.
    /// </summary>
    public static class GroundTargets
    {
        private const float Height = 2.5f;
        private const float Above = 1f;

        private static readonly List<Character> near = new List<Character>();

        public static void Find(Player caster, Vector3 spot, float radius, List<Character> found)
        {
            found.Clear();
            near.Clear();
            Character.GetCharactersInRange(spot, radius + Height + 1f, near);
            foreach (Character target in near)
            {
                if (BreathCone.Hits(caster, target) && !target.IsFlying() && Inside(target, spot, radius)
                    && !BreathCone.Blocked(spot + Vector3.up * Above, target))
                    found.Add(target);
            }
            near.Clear();
        }

        private static bool Inside(Character target, Vector3 spot, float radius)
        {
            Vector3 offset = target.transform.position - spot;
            return Mathf.Abs(offset.y) <= Height && new Vector2(offset.x, offset.z).magnitude <= radius + target.GetRadius();
        }
    }
}
