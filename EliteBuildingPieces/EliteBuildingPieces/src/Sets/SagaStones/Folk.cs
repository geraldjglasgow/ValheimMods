namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// The people of the pictures, seen from the side and looking to the right, their feet at the origin: pointed helmets, pointed
    /// beards, round shields and flared coats, as on the picture stones.
    /// </summary>
    public static class Folk
    {
        /// <summary>70 cm high: a spear raised to throw, the shield before him.</summary>
        public static readonly Picture Spearman = new Picture()
            // Coat, legs and head in one.
            .Raise(2.6f, -13, 0, -4, 0, -3, 4, -6, 6, -6, 18, 1, 21, 6, 8, 5, 0, 15, 0, 15, 4, 11, 6, 11, 22, 14, 27, 9, 34, 8, 44, 6, 48, 13, 47, 10, 53, 10, 57, 6, 63, 1, 69, -4, 62, -6, 55, -5, 48, -8, 44, -9, 33, -14, 25, -11, 20, -12, 5)
            // The arm that throws.
            .Line(3.6f, 5f, -4, 42, -14, 46, -12, 58)
            .Line(3.2f, 2.4f, -36, 55, 30, 65)
            .Raise(3.9f, 28, 60.5f, 40, 66.5f, 27, 68.5f)
            .Disc(4.4f, 13, 34, 11.5f)
            .Disc(5.0f, 13, 34, 3.4f, 8)
            .SlitLine(2.6f, 1.8f, 1, 56, 10, 56);
    }
}
