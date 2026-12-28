using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The ship cannons that fill the ladder between the first four (<see cref="KwShipCannons"/>), so every stage of the game
    /// past the Meadows has its own gun, each hitting harder than the one before (2026-12-25, the user's words: "things just
    /// get more powerful as you go on"): the silver ship cannon (<c>BS_cannon_silver</c>, Mountains), the small iron cannon's
    /// gun and carriage in silver on weathered dark wood; the dvergr ship cannon (<c>BS_cannon_dvergr</c>, Mistlands), the
    /// long hooped gun in dvergr bronze on Yggdrasil wood, charged with eitr, the quickest and flattest shooting of them all;
    /// and the bloodgold ship cannon (<c>BS_cannon_gold</c>, Deep North), the large cannon's gun in bloodgold on
    /// timberwood with a cold glow in its chamber, its own ball bursting in frost. Their handling, grips, recoil, haul and
    /// gunport snap are the other cannons' in every way.
    /// </summary>
    public sealed class KwShipCannonsLater : IKwArmSet
    {
        public IEnumerable<KwArmDef> Arms()
        {
            yield return Silver();
            yield return Dvergr();
            yield return Gold();
        }

        private static KwArmDef Silver()
        {
            KwShipSpec ship = KwShipCannons.SmallIronSpec(KwLook.DarkWood, KwLook.Silver);
            KwArmDef arm = KwShipCannons.Ship(KwCannons.Silver, "Silver ship cannon", KwTiers.Mountains, KwCannons.SilverShot(), ship, KwSmallIronCannonShape.ShipFace + 0.05f);
            arm.Description = "A bright silver breech-loading cannon on a naval truck carriage of dark, weathered wood. It fires iron cannonballs harder and flatter than the iron cannon. Fired by a pull cord; each shot burns one black powder.";
            (arm.TurnSpeed, arm.TiltSpeed, arm.Health) = (22f, 30f, 600f);
            arm.Cost.AddRange(new[] { ("Silver", 14), ("FineWood", 20), ("Obsidian", 8) });
            KwSmallIronCannonShape.AddShip(arm, ship);
            KwShipCannons.Stance(arm, ship.Behind(KwSmallIronCannonShape.ShipBreech));
            return arm;
        }

        private static KwArmDef Dvergr()
        {
            KwShipSpec ship = new KwShipSpec(KwLook.Yggdrasil, KwLook.Bronze)
            {
                Size = 0.35f, Height = 0.68f, Width = 0.1f, Rope = 0.016f, Recoil = 0.8f, Down = -4f, Up = 14f, Slope = 0.9f,
                Bears = KwShipCannons.Bearing(KwSmallCannonShape.Long.X(-0.43f), 0.158f, 0.12f, KwSmallCannonShape.ShipBreech),
            };
            KwArmDef arm = KwShipCannons.Ship(KwCannons.Dvergr, "Dvergr ship cannon", KwTiers.Mistlands, KwCannons.DvergrShot(), ship, KwSmallCannonShape.ShipFace + 0.05f);
            arm.Description = "A long hooped cannon of dvergr make on a carriage of Yggdrasil wood, its charge quickened with refined eitr: the flattest and fastest shooting gun there is. It fires iron cannonballs. Fired by a pull cord; each shot burns two black powder.";
            (arm.TurnSpeed, arm.TiltSpeed, arm.Health) = (24f, 32f, 850f);
            arm.Cost.AddRange(new[] { ("Bronze", 16), ("YggdrasilWood", 24), ("Eitr", 10), ("BlackCore", 1) });
            KwSmallCannonShape.AddShip(arm, ship);
            KwShipCannons.Stance(arm, ship.Behind(KwSmallCannonShape.ShipBreech));
            return arm;
        }

        private static KwArmDef Gold()
        {
            KwShipSpec ship = new KwShipSpec(KwLook.Timberwood, KwLook.Bloodgold)
            {
                Size = 0.41f, Height = 0.8f, Width = 0.12f, Rope = 0.02f, Recoil = 0.95f, Down = -4f, Up = 14f, Slope = 0.9f,
                Bears = KwShipCannons.Bearing(KwLargeCannonShape.Long.X(-0.55f), 0.228f, 0.18f, KwLargeCannonShape.ShipBreech),
            };
            KwArmDef arm = KwShipCannons.Ship(KwCannons.Gold, "Bloodgold ship cannon", KwTiers.DeepNorth, KwCannons.GoldShot(), ship, KwLargeCannonShape.ShipFace + 0.06f);
            arm.Description = "A great cannon of bloodgold fired from a frostcore, on a timberwood naval truck carriage with bloodgold fittings. Its shot bursts in biting frost. Fired by a pull cord; each shot takes a bloodgold cannonball and burns three black powder.";
            (arm.TurnSpeed, arm.TiltSpeed, arm.Health) = (17f, 23f, 1200f);
            arm.Cost.AddRange(new[] { ("Gold", 18), ("Frostwood", 26), ("FrostCore", 4), ("LinenThread", 6) });
            KwLargeCannonShape.AddShip(arm, ship, KwLook.Eitr);
            KwShipCannons.Stance(arm, ship.Behind(KwLargeCannonShape.ShipBreech));
            return arm;
        }
    }
}
