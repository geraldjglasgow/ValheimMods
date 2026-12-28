using System.Collections.Generic;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// A chant's status effect: the game's <c>SE_Stats</c>, of which a character carries at most <see cref="Most"/> at once
    /// (features/casters.md, "Spells"): a third ends the oldest, whoever cast it, so chants are chosen and do not pile up.
    /// The same chant from a Mossweave wearer and from another caster is one chant: the new one takes the other's place.
    /// Looked at as it goes on, on the owner, right after the game added this copy (never while it walks its effects), so
    /// taking others off is safe.
    /// </summary>
    public class ChantEffect : SE_Stats
    {
        public const int Most = 2;

        public override void Setup(Character character)
        {
            base.Setup(character);
            if (character != null && character.GetSEMan() != null)
                CasterSafe.Run("chants", () => Limit(character.GetSEMan()));
        }

        private void Limit(SEMan seman)
        {
            Spell own = CasterStatus.ChantOf(this);
            var others = new List<StatusEffect>();
            foreach (StatusEffect effect in new List<StatusEffect>(seman.GetStatusEffects()))
            {
                Spell chant = effect != this ? CasterStatus.ChantOf(effect) : null;
                if (chant == null)
                    continue;
                if (chant == own)
                    seman.RemoveStatusEffect(effect.NameHash(), quiet: true);
                else
                    others.Add(effect);
            }
            others.Sort((a, b) => b.GetDuration().CompareTo(a.GetDuration()));
            for (int i = 0; i <= others.Count - Most; i++)
                seman.RemoveStatusEffect(others[i].NameHash(), quiet: true);
        }
    }
}
