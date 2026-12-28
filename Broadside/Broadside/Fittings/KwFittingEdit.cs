using System;
using System.Collections.Generic;

namespace Broadside
{
    /// <summary>
    /// Editing deck fittings (<see cref="KwEdit"/>; <see cref="KwFitted"/>): a window on the one thing a hatch, a captain's
    /// wheel, an anchor windlass or a name board has to pick, its material; the note says what it is worth and costs a ship
    /// built from the hammer. A fitting is a hammer piece, not a tool's part: a click on one with any Broadside tool in hand
    /// (<see cref="KwToolSwitch"/>) or with a fitting in hand (<see cref="KwFittedClick"/>) opens it, what is in hand staying
    /// there, and it is built again from its own prefab with all else it kept (a hatch's state, a board's name). Shift:
    /// every one of its kind on the dock, hatches of every size together. One that saves no tier takes one only when
    /// another than the Meadows it opens on is picked, so OK on an untouched window leaves it as it was.
    /// </summary>
    public sealed class KwFittingEdit : KwEditKind
    {
        private const string PrefabKey = "prefab";
        private readonly Func<string, bool> mine;
        private string note = "";

        public KwFittingEdit(string tool, string one, string many, Func<string, bool> mine) : base(tool, one, many) => this.mine = mine;

        /// <summary>What the tool hint line says over a fitting: "Click: change this hatch's material (Shift: every one's)".</summary>
        public static string Hint(string one) => $"Click: change this {one}'s material (Shift: every one's on this dock)";

        public override bool Edits(string prefab) => mine(prefab);

        public override KwPartValues? Read(string saved, KwBiomeTier tier) => Read(saved, tier, true);

        /// <summary>A fitting's one value, its tier; none for one that saves none.</summary>
        public override KwPartValues? Read(string saved, KwBiomeTier tier, bool tiered)
        {
            KwPartValues values = new KwPartValues();
            if (tiered)
                values[KwBiomeField.Key] = tier.Id;
            return values;
        }

        /// <summary>The same for one standing: which piece it is too, never changed, for the note's cost.</summary>
        public override KwPartValues? Read(Piece piece, string saved, KwBiomeTier tier, bool tiered)
        {
            KwPartValues? values = Read(saved, tier, tiered);
            if (values != null)
                values[PrefabKey] = Utils.GetPrefabName(piece.gameObject);
            return values;
        }

        /// <summary>A fitting saves no text of its own.</summary>
        public override string? Write(KwPartValues values, string saved, out string why)
        {
            why = "";
            return saved;
        }

        public override List<KwField> Fields(KwPartValues values, string saved) => new List<KwField>
        {
            KwBiomeField.Field(KwPart.Deck, Tier(values) ?? KwBiomeTiers.Meadows),
        };

        public override KwPartValues Values(KwFormValues form, KwPartValues was)
        {
            KwPartValues values = was.Copy();
            Material(values, form);
            note = Words(values[PrefabKey], KwBiomeField.Shown(form));
            return values;
        }

        /// <summary>What the material picked is worth and costs, on the note line.</summary>
        public override string Said(string text) => note;

        /// <summary>"Takes 1.4 times ... On a ship from the hammer: 5 Fine wood, 1 Silver."</summary>
        public static string Words(string prefab, KwBiomeTier tier)
        {
            string worth = KwFitted.Worth(prefab, tier);
            return (worth.Length > 0 ? worth + ". " : "") + $"On a ship from the hammer: {KwBpCost.Words(KwFittedCost.Of(prefab, tier))}.";
        }

        /// <summary>Each built again from its own prefab (the plans' tool: none).</summary>
        public override void Rebuild(Player player, List<KwEditPlan> work, Action replace)
        {
            foreach (KwEditPlan plan in work)
                plan.Tool = "";
            replace();
        }
    }
}
