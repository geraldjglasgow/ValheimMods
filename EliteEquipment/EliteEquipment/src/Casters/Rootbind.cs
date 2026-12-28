using System.Collections.Generic;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Rootbind (features/casters.md, "Holding, slowing, stunning"; a Black Forest loot page): thorned roots burst out of
    /// the ground where the caster aims within <see cref="Reach"/> m. Every enemy standing within <see cref="Radius"/> m takes
    /// <see cref="Share"/> of the wand's bolt and is held where it stands for <see cref="Seconds"/> s
    /// (<see cref="RootedEffect"/>); it can still strike at what is beside it. A boss is hurt but not held; one in the air is
    /// not reached. Decided on the caster's machine, sent to each target's owner by the game.
    /// </summary>
    public static class Rootbind
    {
        public const float Reach = 25f;
        public const float Radius = 3.5f;
        public const float Seconds = 3f;
        public const float Share = 0.5f;

        private static readonly List<Character> found = new List<Character>();

        public static void Cast(Player caster, ItemDrop.ItemData wand, Spell spell)
        {
            Vector3 spot = GroundPoint.Aimed(caster, Reach);
            CasterFx.Send(StageFx.CastRootbind, spot, ZDOID.None, spell);
            GroundTargets.Find(caster, spot, Radius, found);
            foreach (Character target in found)
            {
                StrikeHit.Deal(caster, wand, target, Vector3.zero, Share, wand.GetDamage());
                if (!target.IsBoss())
                    target.GetSEMan().AddStatusEffect(RootedEffect.Hash, resetTime: false);
            }
            if (found.Count > 0)
                BreathCone.Raise(caster, wand);
            found.Clear();
        }
    }
}
