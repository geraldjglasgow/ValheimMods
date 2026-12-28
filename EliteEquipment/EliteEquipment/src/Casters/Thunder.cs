using System.Collections.Generic;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Thor's Wrath (features/casters.md, "Spells for every stage"; a Plains loot page): lightning from the sky onto what the
    /// caster aims at, within <see cref="Reach"/> m, striking every enemy in the column it falls down, <see cref="Radius"/> m
    /// round where it lands and up to <see cref="Up"/> m above it (one flying low is aimed at but the lightning lands under
    /// it), for <see cref="Share"/> times the wand's bolt, all of it lightning. Decided on the caster's machine, sent to each
    /// target's owner by the game; an enemy with something solid between it and the spot is spared.
    /// </summary>
    public static class Thunder
    {
        public const float Reach = 40f;
        public const float Radius = 3f;
        public const float Share = 2.2f;
        private const float Up = 9f;
        private const float Down = 2.5f;
        private const float Above = 1.5f;

        private static readonly List<Character> near = new List<Character>();

        public static void Cast(Player caster, ItemDrop.ItemData wand, Spell spell)
        {
            Vector3 spot = Spot(caster);
            CasterFx.Send(StageFx.CastThunder, spot, ZDOID.None, spell);
            var damage = new HitData.DamageTypes { m_lightning = StrikeHit.Bolt(wand) };
            bool hitAny = false;
            near.Clear();
            Character.GetCharactersInRange(spot, Up + Radius, near);
            foreach (Character target in near)
            {
                Vector3 to = target.GetCenterPoint() - spot;
                if (!BreathCone.Hits(caster, target) || !Under(to, target.GetRadius()) || BreathCone.Blocked(spot + Vector3.up * Above, target))
                    continue;
                StrikeHit.Deal(caster, wand, target, Vector3.ProjectOnPlane(to, Vector3.up).normalized, Share, damage);
                hitAny = true;
            }
            near.Clear();
            if (hitAny)
                BreathCone.Raise(caster, wand);
        }

        private static bool Under(Vector3 to, float radius) =>
            to.y > -Down - radius && to.y < Up + radius && new Vector2(to.x, to.z).magnitude <= Radius + radius;

        /// <summary>The ground under what the crosshair is on, or under the farthest point it reaches that way.</summary>
        private static Vector3 Spot(Player caster)
        {
            Vector3 from = caster.GetEyePoint();
            return GroundPoint.Below(from + Vector3.ClampMagnitude(TipSpawn.AimPoint(caster) - from, Reach));
        }
    }
}
