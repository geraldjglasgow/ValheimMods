using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The harpoon mounts (2026-12-25, the user's "do all of the decoration things", a harpoon mount among them): a heavy
    /// bow on a swivel post for a launched ship's rail or deck, on the cannons' framework (<see cref="KwArm"/>: manned,
    /// aimed, reloaded and fired as they are), one a biome (<see cref="KwHarpoonTiers"/>), and the harpoons they fire. A
    /// harpoon makes what it strikes fast on a line (<see cref="KwHarpoonLine"/>). No powder, no carriage: it is not hauled
    /// about, the captain's broadside passes it over (<see cref="KwBroadside.Aboard"/>), and the harpoons' ammunition type
    /// is their own, so no ammunition pile takes them. Found by reflection (<see cref="KwArmory"/>).
    /// </summary>
    public sealed class KwHarpoons : IKwArmSet, IKwItemSet
    {
        public const string FirstId = "cannon_harpoon", ItemPrefix = "BS_Harpoon_", AmmoType = "$bs_ammo_harpoon";

        /// <summary>Harpoons to a craft.</summary>
        public const int Batch = 4;

        private const string Projectile = "projectile_chitinharpoon";

        public IEnumerable<KwArmDef> Arms() => KwHarpoonTiers.All.Select(Mount);

        public IEnumerable<KwItemDef> Items() => KwHarpoonTiers.All.Select(Harpoon);

        private static KwArmDef Mount(KwHarpoonTier tier)
        {
            KwArmDef arm = new KwArmDef(tier.Id, tier.Label, tier.Tier.Number, Shot(tier))
            {
                Harpoon = tier,
                Description = $"A heavy bow on a swivel post. Its harpoon makes what it strikes fast on a line of up to {tier.Range:0} m: hold attack to reel in, the secondary attack lets go. Strained too far, the line parts.",
                YawPivot = KwHarpoonShape.Swivel,
                PitchPivot = KwHarpoonShape.Trunnions,
                Muzzle = KwHarpoonShape.Muzzle,
                Stand = KwHarpoonShape.Stand,
                YawLimit = 110f, PitchDown = -35f, PitchUp = 40f, TurnSpeed = 140f, TiltSpeed = 100f,
                Health = tier.Health,
                FireTime = 0.3f,
            };
            arm.Cost.AddRange(tier.Cost);
            KwHarpoonShape.Add(arm, tier.Tier);
            KwHarpoonWork.Add(arm, tier.Tier);
            return arm;
        }

        // A harpoon a pull: thrown flat and fast, on under the water as a cannonball goes (a serpent's back lies awash).
        private static KwShot Shot(KwHarpoonTier tier)
        {
            KwShot shot = new KwShot(tier.Id)
            {
                Projectile = Projectile,
                Wears = tier.Item,
                Speed = tier.Speed, Gravity = 6f, Spread = 0.4f, Life = 4f,
                Damage = new HitData.DamageTypes { m_pierce = tier.Pierce },
                Push = 10f, Reload = tier.Reload, Dives = true,
                Skill = Skills.SkillType.Spears,
                Finish = KwHarpoonShot.Fit,
            };
            shot.Ammo.Add(tier.Item);
            shot.Effects.Clear();
            shot.Effects.Add("sfx_arbalest_fire");
            return shot;
        }

        private static KwItemDef Harpoon(KwHarpoonTier tier)
        {
            (string station, int level) = KwTiers.Station(tier.Tier.Number);
            KwItemDef item = new KwItemDef(tier.Item, tier.ItemLabel, tier.Tier.Number)
            {
                Description = $"A barbed harpoon with an eye for its line, for the {tier.Label.ToLowerInvariant()}.",
                Base = "Catapult_ammo",
                Type = ItemDrop.ItemData.ItemType.AmmoNonEquipable,
                AmmoType = AmmoType,
                Stack = 20, Weight = 2f, Amount = Batch,
                Station = station, StationLevel = level,
            };
            item.Cost.AddRange(tier.ItemCost);
            Vector3 at = new Vector3(0f, 0f, 0.03f);
            return item.Part(tier.Tier.Wood, b => KwHarpoonShape.Shaft(b, at)).Part(tier.Tier.Tip, b => KwHarpoonShape.Head(b, at))
                .Part(KwLook.Leather, b => KwHarpoonShape.Lashing(b, at));
        }
    }
}
