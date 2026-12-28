using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Hel's Mire (features/casters.md, "Holding, slowing, stunning"; a Swamp loot page): a bog <see cref="Radius"/> m round on
    /// the ground where the caster aims within <see cref="Reach"/> m, dead hands reaching out of it, for <see cref="Seconds"/> s.
    /// Every enemy in it goes at half speed, a boss at three quarters (<see cref="MiredEffect"/>), and takes
    /// <see cref="Share"/> of the wand's bolt each second. It works on the caster's machine (<see cref="MirePool"/>) and is
    /// drawn on every machine near for the same seconds from one message.
    /// </summary>
    public static class Mire
    {
        public const float Reach = 25f;
        public const float Radius = 5f;
        public const float Seconds = 8f;
        public const float Share = 0.25f;

        public static void Cast(Player caster, ItemDrop.ItemData wand, Spell spell)
        {
            Vector3 spot = GroundPoint.Aimed(caster, Reach);
            CasterFx.Send(StageFx.CastMire, spot, ZDOID.None, spell);
            MirePool.Open(caster, wand, spot);
        }
    }
}
