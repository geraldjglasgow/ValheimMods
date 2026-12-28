using System;
using System.Collections.Generic;

namespace Broadside
{
    /// <summary>
    /// The coats of paint in the edit windows (<see cref="KwDeckEdit"/>, <see cref="KwRailEdit"/>, <see cref="KwCabinEdit"/>,
    /// <see cref="KwPlankingEdit"/>): a row for each of the part's surfaces (<see cref="KwCoat"/>), bare wood first and then
    /// the palette; an opening's rows only on a part that has openings. A part's values hold each coat by its colour's saved
    /// name, "" for bare wood, so Shift gives every part only the coats the player changed.
    /// </summary>
    public static class KwPaintField
    {
        private const string Bare = "Bare wood";

        /// <summary>A coat's key among a part's values and in its window.</summary>
        public static string Key(string coat) => "paint_" + coat;

        /// <summary>A part's coats read from its paint segment into its values.</summary>
        public static void Read(KwPartValues values, string tool, string paint)
        {
            foreach (string coat in KwCoat.For(tool))
            {
                int colour = KwPaint.Coat(paint, coat);
                values[Key(coat)] = colour < 0 ? "" : KwPaint.Names[colour];
            }
        }

        /// <summary>The rows for a part's coats; saved, its text, says whether it has openings to paint.</summary>
        public static List<KwField> Rows(KwPartValues values, string tool, string saved)
        {
            bool openings = KwOpeningText.Of(saved).Count > 0;
            List<KwField> rows = new List<KwField>();
            foreach (string coat in KwCoat.For(tool))
            {
                if (openings || !KwCoat.Opening(coat))
                    rows.Add(Row(Key(coat), KwCoat.Label(coat), KwPaint.IndexOf(values[Key(coat)])));
            }
            return rows;
        }

        /// <summary>A paint row opened on a colour of the palette (-1: bare wood).</summary>
        public static KwField Row(string key, string label, int colour) => KwField.Choice(key, label, Options(), colour + 1);

        /// <summary>The colour a paint row holds; -1 for bare wood.</summary>
        public static int Picked(KwFormValues form, string key) => form.ChoiceIndex(key) - 1;

        /// <summary>The window's coats into a part's values (a coat the window has no row for kept).</summary>
        public static void Take(KwPartValues values, KwFormValues form, string tool)
        {
            foreach (string coat in KwCoat.For(tool))
            {
                if (!form.Has(Key(coat)))
                    continue;
                int colour = Picked(form, Key(coat));
                values[Key(coat)] = colour < 0 ? "" : KwPaint.Names[colour];
            }
        }

        /// <summary>The coats a part's values hold, for its paint segment.</summary>
        public static List<(string Coat, int Colour)> Coats(KwPartValues values, string tool)
        {
            List<(string, int)> coats = new List<(string, int)>();
            foreach (string coat in KwCoat.For(tool))
                coats.Add((coat, KwPaint.IndexOf(values[Key(coat)])));
            return coats;
        }

        /// <summary>The paint segment of a part that takes coats only.</summary>
        public static string Write(KwPartValues values, string tool) => KwPaint.Write(Array.Empty<KwBand>(), Coats(values, tool));

        private static string[] Options()
        {
            string[] options = new string[KwPaint.Labels.Length + 1];
            options[0] = Bare;
            Array.Copy(KwPaint.Labels, 0, options, 1, KwPaint.Labels.Length);
            return options;
        }
    }
}
