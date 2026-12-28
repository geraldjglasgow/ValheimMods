using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The painted bands in the planking windows (the tool's, <see cref="KwSpanForm"/>, and an edit's,
    /// <see cref="KwPlankingEdit"/>): how many bands, none to <see cref="Bands"/>, and for each the strake it starts at, counted
    /// up from 1, the strake whose foot is level with the keel line on the hull's sides (0 for no band; the unit says the
    /// highest strake the parts planned reach, <see cref="KwGirth"/>), how many strakes wide it is (as many as the side has
    /// paints it whole), and its colour (<see cref="KwPaint"/>). A band covers those before it, so a stripe goes over a painted
    /// side. Picking another number of bands builds the window again with that many rows (<see cref="Grown"/>). The side
    /// strakes run level, so a strake counted from the keel line is the same height on every part of the hull and a band runs
    /// on unbroken from part to part; the bottom's strakes under the first are not painted. The tool's window opens on the
    /// bands last picked; OK saves them in each part's text as its paint segment. Local to this player.
    /// </summary>
    public static class KwBandField
    {
        /// <summary>How many bands the window offers.</summary>
        public const int Bands = KwPaint.MaxBands;

        /// <summary>The row that says how many bands there are.</summary>
        public const string Count = "bands";

        private const int Most = 40;
        private static readonly string[] Counts = { "None", "1", "2", "3", "4", "5" };
        private static readonly (int Strake, int Wide, int Colour)[] last = { Fresh(0), Fresh(1), Fresh(2), Fresh(3), Fresh(4) };
        private static int shown;

        /// <summary>A band as it is first added: up the side from the last, a strake wide, each its own colour.</summary>
        public static (int Strake, int Wide, int Colour) Fresh(int band) => (3 + band * 2, 1, band);

        /// <summary>The band rows for a tool's window, as last picked; none for any tool but planking.</summary>
        public static List<KwField> Fields(string tool, List<KwPlan> plans)
        {
            List<(int, int, int)> bands = new List<(int, int, int)>(last);
            return tool == "planking" ? Rows(Strakes(plans), bands.GetRange(0, shown)) : new List<KwField>();
        }

        /// <summary>The rows for these bands (strake from 1, 0 for none; strakes wide; colour), the unit naming the highest strake.</summary>
        public static List<KwField> Rows(int strakes, IReadOnlyList<(int Strake, int Wide, int Colour)> bands)
        {
            List<KwField> fields = new List<KwField> { KwField.Choice(Count, "Painted bands", Counts, bands.Count) };
            string of = $"of {strakes}";
            for (int i = 0; i < bands.Count; i++)
            {
                fields.Add(KwField.Number(Key(i, "at"), $"Band {i + 1} at strake", bands[i].Strake, 0f, Most, 1f, of));
                fields.Add(KwField.Number(Key(i, "wide"), $"Band {i + 1} strakes wide", bands[i].Wide, 1f, KwPaint.MaxWide, 1f, of));
                fields.Add(KwField.Choice(Key(i, "colour"), $"Band {i + 1} colour", KwPaint.Labels, bands[i].Colour));
            }
            return fields;
        }

        /// <summary>Whether the window asks for another number of bands than it has rows for (it is then built again).</summary>
        public static bool Grown(KwFormValues form)
        {
            int rows = 0;
            while (rows < Bands && form.Has(Key(rows, "at")))
                rows++;
            return form.Has(Count) && form.ChoiceIndex(Count) != rows;
        }

        /// <summary>The paint segment the window's bands make, kept as the ones last picked; "" for no band, or another tool.</summary>
        public static string Picked(KwFormValues values, string tool)
        {
            if (tool != "planking")
                return "";
            Keep(values);
            List<KwBand> bands = new List<KwBand>();
            for (int i = 0; i < shown; i++)
            {
                if (last[i].Strake > 0)
                    bands.Add(new KwBand(last[i].Strake - 1, last[i].Strake - 2 + Mathf.Max(1, last[i].Wide), last[i].Colour));
            }
            return KwPaint.Write(bands);
        }

        /// <summary>The tool's window's bands kept as the last picked, and how many it asks for.</summary>
        public static void Keep(KwFormValues values)
        {
            shown = Mathf.Clamp(values.ChoiceIndex(Count), 0, Bands);
            for (int i = 0; i < Bands && values.Has(Key(i, "at")); i++)
                last[i] = (Mathf.RoundToInt(values.Number(Key(i, "at"))), Mathf.RoundToInt(values.Number(Key(i, "wide"))), values.ChoiceIndex(Key(i, "colour")));
        }

        /// <summary>A band row's key: "band0at", "band1colour".</summary>
        public static string Key(int band, string what) => $"band{band}{what}";

        // The highest strake the planned parts reach, counted from 1 at the keel line.
        private static int Strakes(List<KwPlan> plans)
        {
            int most = 1;
            foreach (KwPlan plan in plans)
                most = Mathf.Max(most, Strakes(plan.Span));
            return most;
        }

        /// <summary>The highest strake a planking span reaches, counted from 1 at the keel line.</summary>
        public static int Strakes(KwSpan span)
        {
            KwDef def = span.Def("planking");
            return def.Stations.Count > 1 ? new KwGirth(def.Stations, def.Level).Highest + 1 : 1;
        }
    }
}
