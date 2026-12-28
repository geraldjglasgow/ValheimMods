using MannedWeapons;

namespace Broadside
{
    /// <summary>A harpoon mount's words: its hover (loaded or not, what its line holds and how strained it is, man it or let go, what it fires) and the gunner's hint as he takes hold.</summary>
    public static class KwHarpoonWords
    {
        private const string Use = "[<color=yellow><b>$KEY_Use</b></color>]", Grey = "<color=#888888>{0}</color>";
        private const string Attack = "[<color=yellow><b>$KEY_Attack</b></color>]", Secondary = "[<color=yellow><b>$KEY_SecondaryAttack</b></color>]";

        public static string Hint(KwHarpoonTier tier) =>
            $"Aim with the mouse. {Attack} fires a {tier.ItemLabel.ToLowerInvariant()}. With the line fast, hold {Attack} to reel in; {Secondary} lets the line go. {Use} or jump lets go of the mount.";

        public static string Hover(KwArm arm, KwHarpoonLine line, in WeaponState s, bool mine, bool takeable, string? barred)
        {
            if (arm.Frame == null)
                return "";
            string head = $"{arm.Def.Label} ({State(line, s)})";
            if (mine)
                return $"{head}\n{Use} Let go";
            return $"{head}{ManLine(arm, takeable, barred)}\nFires {line.Tier.ItemLabel}";
        }

        private static string State(KwHarpoonLine line, in WeaponState s)
        {
            if (line.Out)
                return line.Caught != null ? $"{line.Caught.m_name} on the line, {line.Strain * 100f:0}% strained" : "Line out";
            return s.Loaded ? "Loaded" : s.Busy ? "Reloading" : "Empty";
        }

        private static string ManLine(KwArm arm, bool takeable, string? barred)
        {
            if (!takeable)
                return "\n" + string.Format(Grey, "Someone mans it");
            if (barred != null)
                return barred.Length == 0 ? "" : "\n" + string.Format(Grey, barred.TrimEnd('.'));
            return $"\n{Use} Man the {arm.Def.Label.ToLowerInvariant()}";
        }
    }
}
