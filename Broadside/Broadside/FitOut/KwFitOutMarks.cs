using System.Collections.Generic;

namespace Broadside
{
    /// <summary>
    /// Which pieces of a ship's fit-out are done (<see cref="KwFitOutStore"/>), by their place in it: a set of numbers as
    /// text, four to a hexadecimal digit, the first piece the first digit's lowest bit ("f1": pieces 0 to 4). Text that does
    /// not read marks nothing. Plain data.
    /// </summary>
    public sealed class KwFitOutMarks
    {
        private readonly HashSet<int> done = new HashSet<int>();

        public int Count => done.Count;

        public bool Has(int index) => done.Contains(index);

        /// <summary>Marks a piece done, when the fit-out has so many; false when it was already or is no piece of it.</summary>
        public bool Add(int index, int of) => index >= 0 && index < of && done.Add(index);

        public static KwFitOutMarks Read(string text)
        {
            KwFitOutMarks marks = new KwFitOutMarks();
            for (int i = 0; i < (text ?? "").Length && i * 4 < KwBpFile.MostFitOut; i++)
            {
                int digit = "0123456789abcdef".IndexOf(text![i]);
                for (int bit = 0; bit < 4 && digit > 0; bit++)
                {
                    if ((digit & (1 << bit)) != 0)
                        marks.done.Add(i * 4 + bit);
                }
            }
            return marks;
        }

        public override string ToString()
        {
            int last = -1;
            foreach (int index in done)
                last = System.Math.Max(last, index);
            char[] text = new char[last / 4 + (last < 0 ? 0 : 1)];
            for (int i = 0; i < text.Length; i++)
            {
                int digit = 0;
                for (int bit = 0; bit < 4; bit++)
                    digit |= done.Contains(i * 4 + bit) ? 1 << bit : 0;
                text[i] = "0123456789abcdef"[digit];
            }
            return new string(text);
        }
    }
}
