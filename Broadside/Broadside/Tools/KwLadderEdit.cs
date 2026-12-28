using System.Collections.Generic;

namespace Broadside
{
    /// <summary>
    /// Editing ladders (<see cref="KwEdit"/>): the ladder tool builds a ladder in one click to the floor it finds, with no
    /// window (<see cref="KwLadderTool"/>); its click on a ladder opens a window on the ladder's one size, its length down
    /// from the edge it hangs from, within the ladder's limits, and its material: the timber it is cut from
    /// (<see cref="KwTimber"/>), which the next ladders are built in too (<see cref="Picked"/>). A ladder saved before they
    /// had one is Meadows.
    /// </summary>
    public sealed class KwLadderEdit : KwEditKind
    {
        // The longest a ladder reads as: the tool's reach down from the hatch and the little it hangs past that.
        private const float Longest = KwLadder.MaxLength + 0.5f;

        /// <summary>The material last picked in a ladder's window this session; null before any.</summary>
        public static KwBiomeTier? Picked { get; private set; }

        public KwLadderEdit() : base(KwLadderTool.Tool, "ladder", "ladders")
        {
        }

        public override KwPartValues? Read(string saved, KwBiomeTier tier)
        {
            if (!KwLadder.TryLength(saved, out float length))
                return null;
            KwPartValues values = new KwPartValues();
            values.Set("length", length);
            values[KwBiomeField.Key] = tier.Id;
            return values;
        }

        /// <summary>A ladder's text; as long as a ladder reads (the tool hangs one a little past its reach to stand on a floor).</summary>
        public override string? Write(KwPartValues values, string saved, out string why)
        {
            float length = values.Number("length");
            return Within(length, KwLadder.MinLength, Longest, "a ladder would be {0} m long; ladders are {1} to {2} m", out why)
                ? KwLadder.Save(length) : null;
        }

        public override List<KwField> Fields(KwPartValues values, string saved)
        {
            float length = values.Number("length");
            return new List<KwField>
            {
                KwField.Number("length", "Length", length, KwLadder.MinLength, Longest, Step(length, 0.1f)),
                Material(KwPart.Deck, values),
            };
        }

        public override KwPartValues Values(KwFormValues form, KwPartValues was)
        {
            KwPartValues values = was.Copy();
            values.Set("length", form.Number("length"));
            string before = values[KwBiomeField.Key];
            Material(values, form);
            if (values[KwBiomeField.Key] != before)
                Picked = Tier(values);
            return values;
        }
    }
}
