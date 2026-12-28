using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// One painted band on planking: whole strakes From to To (0 the strake whose foot is level with the keel line on the
    /// sides, as <see cref="KwGirth"/> counts them) in one colour of <see cref="KwPaint"/>.
    /// </summary>
    public readonly struct KwBand
    {
        public KwBand(int from, int to, int colour)
        {
            From = Mathf.Max(0, Mathf.Min(from, to));
            To = Mathf.Max(from, to);
            Colour = colour;
        }

        public int From { get; }
        public int To { get; }
        public int Colour { get; }
    }

    /// <summary>
    /// Paint on a ship's parts: the palette (fourteen muted colours the game's own paint could be, and gilding) and how a part
    /// saves its paint, a segment of its saved text after the span (<see cref="KwSpan"/>, <see cref="KwCabinSpec"/>,
    /// <see cref="KwRoofRail"/>): "paint=3-3:red,6-7:blue,frames:black". An entry is a band on planking, its strakes counted
    /// from 1 at the keel line and its colour (a later band covers an earlier one where they meet; one as wide as the side
    /// paints it whole), or a coat, one of the part's surfaces (<see cref="KwCoat"/>) and its colour, or a
    /// carved strake (<see cref="KwSheer"/>). A text without the
    /// segment is unpainted, so every text saved before paint reads as it did; an entry that does not read paints nothing, so
    /// an older version passes over the coats and colours it does not know. At most <see cref="MaxBands"/> bands, each at
    /// most <see cref="MaxWide"/> strakes wide.
    /// </summary>
    public static class KwPaint
    {
        public const int MaxBands = 5, MaxWide = 40;
        internal const string Tag = "paint=";

        /// <summary>Each colour's saved name, its name in the window and its paint (sRGB), in the window's order (new ones after the first six, never between).</summary>
        public static readonly string[] Names =
        {
            "red", "blue", "black", "white", "yellow", "green", "ochre", "rust", "wine", "teal", "sky", "grey", "umber", "moss", "gold",
        };
        public static readonly string[] Labels =
        {
            "Red", "Blue", "Black", "White", "Yellow", "Green", "Ochre", "Rust", "Wine", "Teal", "Pale blue", "Grey", "Umber", "Moss", "Gilded",
        };
        public static readonly Color[] Colours =
        {
            new Color(0.5f, 0.15f, 0.11f), new Color(0.17f, 0.26f, 0.38f), new Color(0.1f, 0.09f, 0.08f),
            new Color(0.8f, 0.76f, 0.66f), new Color(0.76f, 0.58f, 0.22f), new Color(0.23f, 0.35f, 0.2f),
            new Color(0.62f, 0.4f, 0.17f), new Color(0.52f, 0.26f, 0.12f), new Color(0.31f, 0.09f, 0.13f),
            new Color(0.14f, 0.35f, 0.34f), new Color(0.44f, 0.54f, 0.58f), new Color(0.4f, 0.39f, 0.37f),
            new Color(0.25f, 0.17f, 0.11f), new Color(0.38f, 0.41f, 0.22f), new Color(0.83f, 0.61f, 0.24f),
        };

        /// <summary>The gilding, the one paint that shines as metal.</summary>
        public static readonly int Gold = Array.IndexOf(Names, "gold");

        /// <summary>A colour's place in the palette from its saved name; -1 for none.</summary>
        public static int IndexOf(string name) => Array.IndexOf(Names, name);

        /// <summary>A saved text without its paint segment (whatever follows it kept), and the segment ("" for none).</summary>
        public static string Strip(string text, out string paint)
        {
            paint = "";
            int at = (text ?? "").LastIndexOf("|" + Tag, StringComparison.Ordinal);
            if (at < 0)
                return text ?? "";
            int end = text!.IndexOf('|', at + 1);
            paint = end < 0 ? text.Substring(at + 1) : text.Substring(at + 1, end - at - 1);
            return end < 0 ? text.Substring(0, at) : text.Substring(0, at) + text.Substring(end);
        }

        /// <summary>A whole saved text's paint segment; "" for an unpainted part.</summary>
        public static string Of(string saved)
        {
            Strip(saved, out string paint);
            return paint;
        }

        /// <summary>A span's text with a paint segment after it (none for "").</summary>
        public static string Join(string text, string paint) => string.IsNullOrEmpty(paint) ? text : text + "|" + paint;

        /// <summary>The paint segment for some bands; "" for none.</summary>
        public static string Write(IEnumerable<KwBand> bands) => Write(bands, Array.Empty<(string, int)>());

        /// <summary>The paint segment for some bands and coats (a coat of no colour left out); "" for none.</summary>
        public static string Write(IEnumerable<KwBand> bands, IEnumerable<(string Coat, int Colour)> coats)
        {
            List<string> parts = new List<string>();
            foreach (KwBand band in bands)
            {
                if (parts.Count < MaxBands && Known(band.Colour))
                    parts.Add($"{band.From + 1}-{Mathf.Min(band.To, band.From + MaxWide - 1) + 1}:{Names[band.Colour]}");
            }
            foreach ((string coat, int colour) in coats)
            {
                if (Known(colour))
                    parts.Add($"{coat}:{Names[colour]}");
            }
            return parts.Count == 0 ? "" : Tag + string.Join(",", parts);
        }

        private static bool Known(int colour) => colour >= 0 && colour < Names.Length;

        /// <summary>The bands a paint segment holds (any it cannot read left out); none for "".</summary>
        public static List<KwBand> Read(string paint)
        {
            List<KwBand> bands = new List<KwBand>();
            foreach (string part in Entries(paint))
            {
                if (bands.Count < MaxBands && Band(part, out KwBand band))
                    bands.Add(band);
            }
            return bands;
        }

        /// <summary>The colour a paint segment gives one of the part's surfaces (<see cref="KwCoat"/>); -1 for bare wood.</summary>
        public static int Coat(string paint, string coat)
        {
            foreach (string part in Entries(paint))
            {
                int colon = part.IndexOf(':');
                if (colon == coat.Length && part.StartsWith(coat, StringComparison.Ordinal))
                    return IndexOf(part.Substring(colon + 1));
            }
            return -1;
        }

        /// <summary>Which colour each painted strake wears, the last band over it winning.</summary>
        public static SortedDictionary<int, int> Strakes(List<KwBand> bands, int lowest, int highest)
        {
            SortedDictionary<int, int> strakes = new SortedDictionary<int, int>();
            foreach (KwBand band in bands)
            {
                for (int k = Mathf.Max(band.From, lowest); k <= Mathf.Min(band.To, highest); k++)
                    strakes[k] = band.Colour;
            }
            return strakes;
        }

        /// <summary>A paint segment's entries, as written; none for "".</summary>
        internal static string[] Entries(string paint) =>
            string.IsNullOrEmpty(paint) || !paint.StartsWith(Tag, StringComparison.Ordinal) ? Array.Empty<string>() : paint.Substring(Tag.Length).Split(',');

        // "3-4:red": strakes 3 to 4 counted from 1, in red.
        private static bool Band(string text, out KwBand band)
        {
            band = default;
            string[] p = text.Split(':');
            string[] range = p[0].Split('-');
            int colour = p.Length == 2 ? IndexOf(p[1]) : -1;
            if (colour < 0 || range.Length != 2 || !Whole(range[0], out int from) || !Whole(range[1], out int to) || from < 1 || to < from)
                return false;
            band = new KwBand(from - 1, Mathf.Min(to, from + MaxWide - 1) - 1, colour);
            return true;
        }

        private static bool Whole(string text, out int value) => int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
    }

    /// <summary>The surfaces of a part that take a whole coat of paint, by their saved names (<see cref="KwPaint.Coat"/>).</summary>
    public static class KwCoat
    {
        /// <summary>A deck's boards; a cabin's walls and raised sides, its roof's boards; a railing, hull or roof.</summary>
        public const string Boards = "boards", Walls = "walls", Roof = "roof", Rails = "rails";

        /// <summary>The openings of a planking part or a cabin: their frames, their lids and shutters, their doors.</summary>
        public const string Frames = "frames", Lids = "lids", Doors = "doors";

        /// <summary>The surfaces a tool's part has, in its window's order (the openings' last).</summary>
        public static string[] For(string tool) => tool switch
        {
            "planking" => new[] { Frames, Lids, Doors },
            "deck" => new[] { Boards },
            KwBiomeCost.Rail => new[] { Rails },
            _ => KwHouses.Owns(tool) ? new[] { Walls, Roof, Frames, Lids, Doors } : Array.Empty<string>(),
        };

        /// <summary>Whether a surface is an opening's.</summary>
        public static bool Opening(string coat) => coat == Frames || coat == Lids || coat == Doors;

        public static string Label(string coat) => coat switch
        {
            Walls => "Walls' paint",
            Roof => "Roof's paint",
            Frames => "Frames' paint",
            Lids => "Lids' paint",
            Doors => "Doors' paint",
            _ => "Paint",
        };
    }
}
