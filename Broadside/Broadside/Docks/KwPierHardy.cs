namespace Broadside
{
    /// <summary>
    /// What weather, fire and frost do to a dock wood, in the game's own terms (WearNTear's flags and damage modifiers), put on
    /// its docks, ladders, lanterns and the decorations made of it. The game's plain woods wear in the rain; its tarred ones
    /// (darkwood) do not, so tarred wood and the later ones do not either. Ashwood and timberwood do not burn: no ash or lava
    /// damage in the Ashlands, no fire spreading to them; timberwood bears the Deep North's snow, as the game's own does. Every
    /// peer sets the same from the wood, so its owner reckons with it whoever that is. Plain data.
    /// </summary>
    public sealed class KwPierHardy
    {
        /// <summary>As the game's plain wood: the rain wears it, fire burns it. Nothing is changed.</summary>
        public static readonly KwPierHardy Plain = new KwPierHardy(false, false, false);

        /// <summary>Tarred, or as good as: rain does nothing to it.</summary>
        public static readonly KwPierHardy Dry = new KwPierHardy(true, false, false);

        /// <summary>Been through the fire already.</summary>
        public static readonly KwPierHardy Fireproof = new KwPierHardy(true, true, false);

        /// <summary>That, and at home in the snow.</summary>
        public static readonly KwPierHardy Winterproof = new KwPierHardy(true, true, true);

        private readonly bool rain, fire, frost;

        private KwPierHardy(bool rain, bool fire, bool frost)
        {
            (this.rain, this.fire, this.frost) = (rain, fire, frost);
        }

        public void Apply(WearNTear wear)
        {
            if (rain)
                wear.m_noRoofWear = false;
            if (fire)
            {
                (wear.m_burnable, wear.m_ashDamageImmune) = (false, true);
                wear.m_damages.m_fire = HitData.DamageModifier.Immune;
            }
            if (!frost)
                return;
            wear.m_snowDamageImmune = true;
            wear.m_damages.m_frost = HitData.DamageModifier.Immune;
        }
    }
}
