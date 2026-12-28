namespace EliteCrafting.Tables.Window
{
    /// <summary>
    /// One inscription shown as a pill: its name and hover text, and, on a strip to pick from, its id, whether it is the
    /// one picked and whether it cannot be.
    /// </summary>
    internal readonly struct Pill
    {
        public Pill(string name, string text, string id = "", bool chosen = false, bool closed = false)
        {
            Name = name;
            Text = text;
            Id = id;
            Chosen = chosen;
            Closed = closed;
        }

        public string Name { get; }
        public string Text { get; }
        public string Id { get; }
        public bool Chosen { get; }
        public bool Closed { get; }
    }
}
