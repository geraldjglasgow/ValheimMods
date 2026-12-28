namespace EliteCrafting.Stones
{
    /// <summary>
    /// Where a rune use is paid from when no rune stack is carried: the Rune Table (its own store, and the essence that
    /// steers the roll). The pipeline asks it instead of the carried stack; it pays in
    /// the same frame as the write, on the client that holds the table open.
    /// </summary>
    internal interface IRuneSupply
    {
        /// <summary>How many of the rune can be paid now.</summary>
        int Held(string? runeId);

        /// <summary>Why this use cannot be paid besides the rune count (no essence, the table lost), or null.</summary>
        StoneMessage? Shortfall(StoneJob job);

        /// <summary>Takes the cost: the runes and the essence. Called once, right after the item was written.</summary>
        void Pay(StoneJob job);

        /// <summary>The essence added to the rune (<c>Rules.EssenceKinds</c>): one of the new inscriptions is its own; null = a plain roll.</summary>
        string? Essence { get; }
    }
}
