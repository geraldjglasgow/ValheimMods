namespace EliteEquipment.Casters
{
    /// <summary>
    /// The strikes as they land (<see cref="SpellCast"/> hands them here, the eitr already paid): Elder's Volley
    /// (<see cref="VolleyCast"/>), Moder's Breath (<see cref="BreathCast"/>), Spirit Lash (<see cref="Lash"/>), Thor's Wrath
    /// (<see cref="Thunder"/>), Fimbulwinter (<see cref="Winter"/>), Rootbind (<see cref="Rootbind"/>), Hel's Mire
    /// (<see cref="Mire"/>), Gjallarhorn (<see cref="Horn"/>) and Surtr's Wake (<see cref="Surtr"/>); and the later <c>Hit</c>s of the motions that carry
    /// more than one (<see cref="Again"/>, from <see cref="SpellHits"/>).
    /// </summary>
    public static class StrikeSpells
    {
        public static void Cast(Player caster, ItemDrop.ItemData wand, Spell spell)
        {
            if (spell == Spells.Breath)
                BreathCast.Fire(caster, wand, spell);
            else if (spell == Spells.Lash)
                Lash.Cast(caster, wand, spell);
            else if (spell == Spells.Thunder)
                Thunder.Cast(caster, wand, spell);
            else if (spell == Spells.Winter)
                Winter.Cast(caster, wand, spell);
            else if (!Control(caster, wand, spell))
                VolleyCast.Fire(caster, wand, spell);
        }

        /// <summary>The ones that hold, slow and stun, and the running fire; false for any other.</summary>
        private static bool Control(Player caster, ItemDrop.ItemData wand, Spell spell)
        {
            if (spell == Spells.Rootbind)
                Rootbind.Cast(caster, wand, spell);
            else if (spell == Spells.Mire)
                Mire.Cast(caster, wand, spell);
            else if (spell == Spells.Horn)
                Horn.Cast(caster, wand, spell);
            else if (spell == Spells.Surtr)
                Surtr.Cast(caster, wand, spell);
            else
                return false;
            return true;
        }

        /// <summary>What they leave on the enemies they hit (<see cref="CasterStatus"/>).</summary>
        public static StatusEffect[] Effects() => new StatusEffect[]
        {
            RootedEffect.Make(Spells.Rootbind), MiredEffect.Make(Spells.Mire), StunnedEffect.Make(),
        };

        /// <summary>One more <c>Hit</c> of the same cast: the volley's next seed or the breath's next burst; the others strike once.</summary>
        public static void Again(Player caster, ItemDrop.ItemData wand, Spell spell)
        {
            if (spell == Spells.Breath)
                CasterSafe.Run("breath burst", () => BreathCast.Burst(caster, wand, spell));
            else if (spell == Spells.Volley)
                CasterSafe.Run("volley seed", () => VolleyCast.Seed(caster, wand, spell));
        }
    }
}
