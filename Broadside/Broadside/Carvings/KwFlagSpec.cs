using System;
using System.Globalization;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A flag's cloth as its ZDO and a fit-out keep it (<see cref="Key"/>): "flag1|size|field|pattern", its size against its
    /// kind's own, the dye of its whole field (<see cref="KwSailDye"/>'s code, "" for undyed cloth) and what is painted on it, as
    /// a sail's text writes it (<see cref="KwSailPattern"/>: stripes, quarters, a border, an emblem, the player's own picture).
    /// A text that does not read, or none, is a plain red cloth. Plain data.
    /// </summary>
    public readonly struct KwFlagSpec
    {
        public const string Key = "bs_flag";
        public const float Least = 0.6f, Most = 2f;
        public static readonly int Hash = Key.GetStableHashCode();
        public static readonly KwFlagSpec Standard = new KwFlagSpec(1f, 0, default);
        private const string Tag = "flag1";

        public KwFlagSpec(float size, int field, KwSailPattern pattern) => (Size, Field, Pattern) = (Mathf.Clamp(size, Least, Most), field, pattern);

        public float Size { get; }

        /// <summary>The field's place among the dyes; -1 for undyed cloth.</summary>
        public int Field { get; }

        public KwSailPattern Pattern { get; }

        public override string ToString() => string.Join("|", Tag, Size.ToString("0.##", CultureInfo.InvariantCulture), Field >= 0 ? KwSailDye.Code(Field) : "", Pattern);

        public static KwFlagSpec Read(string? text)
        {
            string[] p = (text ?? "").Split('|');
            if (p.Length != 4 || p[0] != Tag || !float.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float size) || float.IsNaN(size))
                return Standard;
            return new KwFlagSpec(size, p[2].Length == 0 ? -1 : KwSailDye.Index(p[2]), KwSailPattern.Read(p[3]));
        }
    }

    /// <summary>
    /// A kind of flag: its prefab's end, its name, its cloth's width (from the hoist, or across a banner) and height, its staff's
    /// length and rake (none for a banner, which hangs from a bar), and its recipe. Plain data.
    /// </summary>
    public sealed class KwFlagKind
    {
        public static readonly KwFlagKind[] All =
        {
            new KwFlagKind("ensign", "Ensign staff", 1.5f, 1f, 2.4f, 15f, ("Wood", 4), ("DeerHide", 2), ("LeatherScraps", 2)),
            new KwFlagKind("jack", "Jack staff", 0.8f, 0.55f, 1.45f, 8f, ("Wood", 2), ("DeerHide", 1), ("LeatherScraps", 1)),
            new KwFlagKind("banner", "Hanging banner", 0.8f, 1.5f, 0f, 0f, ("Wood", 2), ("DeerHide", 2), ("LeatherScraps", 1)),
        };

        private KwFlagKind(string id, string label, float wide, float high, float staff, float rake, params (string Item, int Amount)[] cost) =>
            (Id, Label, Wide, High, Staff, Rake, Cost) = (id, label, wide, high, staff, rake, cost);

        public string Id { get; }
        public string Label { get; }
        public float Wide { get; }
        public float High { get; }

        /// <summary>The staff's length and how far it leans out over the water, degrees; no staff for a banner.</summary>
        public float Staff { get; }
        public float Rake { get; }
        public (string Item, int Amount)[] Cost { get; }

        public bool Flies => Staff > 0f;

        public string Prefab => KwFlags.Prefix + Id;

        public static KwFlagKind Of(string prefab) => Array.Find(All, k => k.Prefab == prefab) ?? All[0];
    }
}
