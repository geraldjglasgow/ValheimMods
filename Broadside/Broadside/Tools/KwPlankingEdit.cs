using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Editing planking (<see cref="KwEdit"/>): the planking tool's click on a planking part, while no first click waits
    /// (one that waits takes the next click, as before), opens the planking window on that part's material, painted
    /// bands (<see cref="KwBandField"/>: how many, and each band's strake, width and colour; a band at strake 0 is none), a
    /// carved strake along its sheer and its paint (<see cref="KwSheer"/>) and the paint on its openings' frames, lids and doors (<see cref="KwPaintField"/>). Its shape is the ribs' it was built
    /// between and stays.
    /// </summary>
    public sealed class KwPlankingEdit : KwEditKind
    {
        private const string At = "at", Wide = "wide", Colour = "colour", Sheer = "sheer", SheerPaint = "sheer_paint";

        public KwPlankingEdit() : base("planking", "planking part", "planking parts")
        {
        }

        public override bool Keeps(KwClick click) => KwTools.Pending(Tool) != null;

        public override KwPartValues? Read(string saved, KwBiomeTier tier)
        {
            if (!KwSpan.TryParse(saved, out KwSpan span))
                return null;
            KwPartValues values = new KwPartValues();
            List<KwBand> bands = KwPaint.Read(span.Paint);
            for (int i = 0; i < KwBandField.Bands; i++)
            {
                KwBand band = i < bands.Count ? bands[i] : new KwBand(-1, -1, i);
                Band(values, i, i < bands.Count ? band.From + 1 : 0, i < bands.Count ? band.To - band.From + 1 : 1, band.Colour);
            }
            (int pattern, int paint) = KwSheer.Read(span.Paint);
            (values[Sheer], values[SheerPaint]) = (KwSheer.Names[pattern], paint < 0 ? "" : KwPaint.Names[paint]);
            KwPaintField.Read(values, Tool, span.Paint);
            values[KwBiomeField.Key] = tier.Id;
            return values;
        }

        private static void Band(KwPartValues values, int i, int at, int wide, int colour)
        {
            values.Set(KwBandField.Key(i, At), at);
            values.Set(KwBandField.Key(i, Wide), wide);
            values[KwBandField.Key(i, Colour)] = KwPaint.Names[Mathf.Clamp(colour, 0, KwPaint.Names.Length - 1)];
        }

        // A band as the values hold it: its strake from 1 (0 for none), how wide, its colour.
        private static (int Strake, int Wide, int Colour) Band(KwPartValues values, int i) =>
            (values.Whole(KwBandField.Key(i, At)), Mathf.Max(1, values.Whole(KwBandField.Key(i, Wide), 1)), Math.Max(0, KwPaint.IndexOf(values[KwBandField.Key(i, Colour)])));

        /// <summary>The part's own span with the values' bands painted on it (none at strake 0) and its openings' coats.</summary>
        public override string? Write(KwPartValues values, string saved, out string why)
        {
            why = "the planking's saved span does not read";
            if (!KwSpan.TryParse(saved, out KwSpan span))
                return null;
            List<KwBand> bands = new List<KwBand>();
            for (int i = 0; i < KwBandField.Bands; i++)
            {
                (int at, int wide, int colour) = Band(values, i);
                if (at > 0)
                    bands.Add(new KwBand(at - 1, at - 2 + wide, colour));
            }
            span.Paint = KwSheer.Join(KwPaint.Write(bands, KwPaintField.Coats(values, Tool)), Array.IndexOf(KwSheer.Names, values[Sheer]), KwPaint.IndexOf(values[SheerPaint]));
            return span.ToString();
        }

        /// <summary>The material, as many bands' rows as the values have bands (up to the last one that is one), the openings' paint.</summary>
        public override List<KwField> Fields(KwPartValues values, string saved) => Fields(values, saved, Used(values));

        private List<KwField> Fields(KwPartValues values, string saved, int count)
        {
            List<(int Strake, int Wide, int Colour)> bands = new List<(int Strake, int Wide, int Colour)>();
            for (int i = 0; i < count; i++)
                bands.Add(Band(values, i));
            List<KwField> fields = new List<KwField> { Material(KwPart.Hull, values) };
            fields.AddRange(KwBandField.Rows(KwSpan.TryParse(saved, out KwSpan span) ? KwBandField.Strakes(span) : 1, bands));
            fields.Add(KwField.Choice(Sheer, "Carved strake", KwSheer.Labels, Math.Max(0, Array.IndexOf(KwSheer.Names, values[Sheer]))));
            fields.Add(KwPaintField.Row(SheerPaint, "Its paint", KwPaint.IndexOf(values[SheerPaint])));
            fields.AddRange(KwPaintField.Rows(values, Tool, saved));
            return fields;
        }

        private static int Used(KwPartValues values)
        {
            int used = 0;
            for (int i = 0; i < KwBandField.Bands; i++)
                used = Band(values, i).Strake > 0 ? i + 1 : used;
            return used;
        }

        /// <summary>The window's values: the bands it has rows for, those past the number asked for none, one just asked for a fresh one.</summary>
        public override KwPartValues Values(KwFormValues form, KwPartValues was)
        {
            KwPartValues values = was.Copy();
            int count = form.ChoiceIndex(KwBandField.Count);
            for (int i = 0; i < KwBandField.Bands; i++)
            {
                (int at, int wide, int colour) = !form.Has(KwBandField.Key(i, At)) ? KwBandField.Fresh(i)
                    : (Mathf.RoundToInt(form.Number(KwBandField.Key(i, At))), Mathf.RoundToInt(form.Number(KwBandField.Key(i, Wide))), form.ChoiceIndex(KwBandField.Key(i, Colour)));
                if (i < count)
                    Band(values, i, at, wide, colour);
                else
                    values.Set(KwBandField.Key(i, At), 0f);
            }
            int paint = KwPaintField.Picked(form, SheerPaint);
            (values[Sheer], values[SheerPaint]) = (KwSheer.Names[form.ChoiceIndex(Sheer)], paint < 0 ? "" : KwPaint.Names[paint]);
            KwPaintField.Take(values, form, Tool);
            Material(values, form);
            return values;
        }

        /// <summary>The edit's window, built again with the rows for another number of bands when that is picked.</summary>
        public override void Open(KwEditSession session)
        {
            KwEditTarget clicked = session.Clicked;
            KwForm.Open(session.Title, Fields(clicked.Values, clicked.Saved), form => Change(session, form),
                form => session.Done(form != null ? Values(form, session.Now ?? clicked.Values) : null), true);
        }

        private void Change(KwEditSession session, KwFormValues form)
        {
            KwPartValues values = Values(form, session.Now ?? session.Clicked.Values);
            session.Changed(values);
            if (KwBandField.Grown(form))
                KwForm.Refill(session.Title, Fields(values, session.Clicked.Saved, form.ChoiceIndex(KwBandField.Count)));
        }

        public override string Note(List<string> changed, int count) =>
            changed.Exists(key => key.StartsWith("band", StringComparison.Ordinal)) ? "A band covers those before it; one as wide as the side paints it whole." : "";
    }
}
