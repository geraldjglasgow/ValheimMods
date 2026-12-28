using System.Collections.Generic;
using Translations;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Where Eir's Spring, Chain Mend, Second Wind, Revive, Renewal, Allfather's Hymn and Valkyrie's Grace (features/casters.md,
    /// "Nine more spells", "Six more spells") join the shared casting code: <see cref="SpellCast"/> asks <see cref="Ready"/> as a cast starts, takes the marked friend only for a
    /// spell that is <see cref="Marked"/>, and hands the landing to <see cref="Cast"/>; <see cref="CasterStatus"/> takes
    /// their status effects from <see cref="Effects"/>.
    /// </summary>
    public static class HealSpells
    {
        public static bool Casts(Spell spell) =>
            spell == Spells.Spring || spell == Spells.ChainMend || spell == Spells.SecondWind || spell == Spells.Revive
            || spell == Spells.Renewal || spell == Spells.Hymn || spell == Spells.Grace;

        /// <summary>
        /// Aimed at the marked friend (the cast locks on to them and turns to them): Ward, Valkyrie's Grace and the heals but
        /// the spring (at the ground), Revive (at a grave) and those all round the caster.
        /// </summary>
        public static bool Marked(Spell spell) =>
            spell == Spells.Mend || spell == Spells.Cleanse || spell == Spells.ChainMend || spell == Spells.Ward || spell == Spells.Grace;

        public static void Cast(Player caster, ItemDrop.ItemData wand, Spell spell, Character locked, Vector3 tip)
        {
            if (spell == Spells.Spring)
                Spring.Cast(caster, wand, spell);
            else if (spell == Spells.ChainMend)
                ChainMend.Cast(caster, wand, spell, locked, tip);
            else if (spell == Spells.SecondWind)
                SecondWind.Cast(caster, spell);
            else if (spell == Spells.Revive)
                Revive.Cast(caster, spell);
            else if (spell == Spells.Renewal)
                Renewal.Cast(caster, wand, spell);
            else if (spell == Spells.Hymn)
                Hymn.Cast(caster, spell);
            else if (spell == Spells.Grace)
                Grace.Cast(caster, spell, locked);
        }

        /// <summary>False, with the message why, when the spell cannot start now (Revive without a grave; one that waits).</summary>
        public static bool Ready(Player caster, Spell spell, out string why)
        {
            string word = spell == Spells.Revive ? Revive.Refusal(caster)
                : spell == Spells.Hymn ? Hymn.Refusal(caster)
                : spell == Spells.Grace ? Grace.Refusal(caster)
                : spell == Spells.Winter ? Winter.Refusal() : null;
            why = word != null ? Lang.Get(word) : null;
            return word == null;
        }

        public static void Effects(List<StatusEffect> made)
        {
            made.Add(SecondWind.Make());
            made.Add(ReviveCooldown.Make());
            made.Add(RenewalEffect.Make(Spells.Renewal));
            made.Add(HymnEffect.Make());
            made.Add(HymnEffect.MakeWait(Spells.Hymn));
            made.Add(GraceEffect.Make(Spells.Grace));
            made.Add(GraceEffect.MakeWait(Spells.Grace));
        }
    }
}
