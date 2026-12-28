using System;
using System.Collections.Generic;
using StatusTemplates;
using Translations;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// The casters' status effects, made once and added to every item database the game wakes or copies (on every peer:
    /// a status effect travels by name hash, so the owner of a character a chant lands on must know it): one per chant
    /// (<see cref="Spell.Effect"/>, <see cref="ChantEffect"/>, <see cref="Spell.ChantSeconds"/> long) and its longer
    /// twin for a Mossweave wearer (<see cref="LongSuffix"/>), each robe set's bonus (<see cref="RobeSet.Bonus"/>: a
    /// resistance or Blood Magic, or only a mark that the set is complete, read by <see cref="SpellCost"/> and
    /// <see cref="SpellCast"/>), the stamina a Sunweave wearer's heals give (<see cref="HealStaminaName"/>) and Cleanse's
    /// carrier (<see cref="CleanseEffect"/>), Ward's shield (<see cref="WardEffect"/>) and Sanctuary's shelter and cooldown
    /// (<see cref="SanctuaryEffect"/>), and what the strikes leave on enemies (<see cref="StrikeSpells.Effects"/>).
    /// </summary>
    public static class CasterStatus
    {
        public const string LongSuffix = "_Long";
        public const string HealStaminaName = "EE_SE_SunweaveStamina";
        private const float LongChant = 1.5f;
        private const float HealStamina = 10f;
        private const float Instant = 0.1f;
        private const float BarkArmour = 10f;

        private static bool built;
        private static readonly List<StatusEffect> made = new List<StatusEffect>();
        private static readonly Dictionary<int, Spell> chants = new Dictionary<int, Spell>();

        public static int HealStaminaHash => HealStaminaName.GetStableHashCode();

        public static void Prepare(List<StatusEffect> effects)
        {
            if (effects == null)
                return;
            Build();
            GameBorrow.Take(effects);
            foreach (StatusEffect effect in made)
                StatusTable.Put(effects, effect);
        }

        private static void Build()
        {
            if (built)
                return;
            built = true;
            foreach (RobeSet set in RobeSets.All)
                Bonus(set);
            SE_Stats stamina = Make<SE_Stats>(HealStaminaName, "", "", null, Instant);
            stamina.m_staminaUpFront = HealStamina;
            made.Add(stamina);
            made.Add(CleanseEffect.Make());
            Chants();
            made.AddRange(new StatusEffect[] { WardEffect.Make(Spells.Ward), SanctuaryEffect.Make(Spells.Sanctuary), SanctuaryEffect.MakeCooldown(Spells.Sanctuary) });
            HealSpells.Effects(made);
            made.AddRange(StrikeSpells.Effects());
        }

        private static void Chants()
        {
            Chant<ChantEffect>(Spells.Hearthsong, se => se.m_healthRegenMultiplier = 1.5f);
            Chant<ChantEffect>(Spells.Swiftness, se =>
            {
                se.m_speedModifier = 0.1f;
                se.m_runStaminaDrainModifier = -0.2f;
            });
            Chant<ChantEffect>(Spells.WarChant, WarChant.Stats);
            Chant<ChantEffect>(Spells.FeatherFall, FeatherFall.Stats);
            Chant<ChantEffect>(Spells.BarkSkin, se => se.m_addArmor = BarkArmour);
            Chant<ChantEffect>(Spells.Purity, RobeSet.Resist(HitData.DamageType.Poison));
            Chant<AshwardEffect>(Spells.Ashward, RobeSet.Resist(HitData.DamageType.Fire));
        }

        /// <summary>A chant's effect and its longer twin.</summary>
        private static void Chant<T>(Spell spell, Action<SE_Stats> stats) where T : ChantEffect
        {
            T effect = Make<T>(spell.Effect, spell.Token, "", spell, Spell.ChantSeconds);
            T longer = Make<T>(spell.Effect + LongSuffix, spell.Token, "", spell, Spell.ChantSeconds * LongChant);
            foreach (T chant in new[] { effect, longer })
            {
                stats(chant);
                made.Add(chant);
                chants[chant.NameHash()] = spell;
            }
        }

        /// <summary>A chant of any caster's (Allfather's Hymn starts them again, <see cref="HymnEffect"/>).</summary>
        public static bool IsChant(StatusEffect effect) => ChantOf(effect) != null;

        /// <summary>The chant whose effect this is, whichever of its two lengths, or null.</summary>
        public static Spell ChantOf(StatusEffect effect) =>
            effect != null && chants.TryGetValue(effect.NameHash(), out Spell chant) ? chant : null;

        private static void Bonus(RobeSet set)
        {
            SE_Stats effect = Make<SE_Stats>(set.BonusName, Lang.Token(set.SetWord), Lang.Token(set.SetWord + "_tip"), Spells.Mend, 0f);
            set.Bonus?.Invoke(effect);
            set.SetBonus = effect;
            made.Add(effect);
            RobeItems.Join(set);
        }

        /// <summary>An effect with a spell's icon (none: the game shows no icon for it).</summary>
        private static T Make<T>(string name, string word, string tooltip, Spell icon, float seconds) where T : SE_Stats
        {
            T effect = StatusTemplate.Make<T>(name);
            effect.m_name = word;
            effect.m_tooltip = tooltip;
            effect.m_icon = icon != null ? SpellIcons.Of(icon) : null;
            effect.m_ttl = seconds;
            return effect;
        }
    }
}
