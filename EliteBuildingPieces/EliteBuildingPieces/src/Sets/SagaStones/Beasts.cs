namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>The animals of the pictures, seen from the side and looking to the right, their feet at the height of the origin.</summary>
    public static class Beasts
    {
        /// <summary>A high-stepping horse, its neck arched, 1.2 m long: the step and the small head of the picture stones.</summary>
        public static readonly Picture Horse = new Picture()
            // The legs of its far side.
            .Raise(Folk.Behind, -32, 34, -24, 20, -30, 9, -28, 0, -19, 0, -21, 8, -14, 21, -14, 36)
            .Raise(Folk.Behind, 18, 36, 19, 18, 15, 8, 16, 0, 25, 0, 23, 8, 28, 20, 32, 38)
            .Raise(Folk.Body, -50, 44, -52, 32, -46, 20, -50, 10, -48, 0, -38, 0, -40, 9, -36, 20, -26, 31, 0, 29, 24, 32, 38, 26, 50, 27, 51, 16, 46, 10, 53, 8, 59, 17, 58, 34, 46, 38,
                46, 48, 50, 62, 58, 66, 68, 56, 74, 59, 73, 66, 64, 78, 58, 88, 55, 80, 46, 80, 36, 72, 26, 57, 4, 52, -24, 55, -42, 54)
            .Taper(Folk.Body + 0.3f, 9, 3, -46, 48, -60, 48, -66, 34, -62, 18, -68, 8)
            .Eye(Folk.Body, 60, 72, 1.8f)
            .SlitLine(Folk.Body, 1.7f, 50, 78, 41, 68, 34, 52);

        /// <summary>A hound at full run, 60 cm long.</summary>
        public static readonly Picture Hound = new Picture()
            .Raise(Folk.Body, -34, 26, -30, 22, -20, 21, -22, 13, -32, 8, -40, 3, -36, 0, -26, 4, -14, 9, -10, 17, 6, 16, 14, 9, 26, 4, 34, 4, 34, 8, 27, 9, 19, 16, 18, 21, 24, 27, 38, 26, 39, 30, 31, 33, 27, 38, 23, 38,
                21, 33, 12, 27, -8, 25, -18, 27)
            .Taper(Folk.Body + 0.3f, 4.5f, 2.4f, -20, 24, -31, 29, -36, 38, -30, 42)
            .Eye(Folk.Body, 29, 30, 1.4f);

        /// <summary>A stag in flight, looking back over nothing: 80 cm long, his antlers laid back.</summary>
        public static readonly Picture Stag = new Picture()
            .Raise(Folk.Body, -36, 44, -40, 36, -36, 28, -44, 18, -56, 8, -52, 3, -36, 14, -24, 28, -6, 27, 14, 28, 24, 20, 36, 24, 48, 16, 50, 21, 38, 32, 30, 34, 34, 44, 40, 56, 54, 54, 56, 59, 46, 67, 40, 72,
                34, 70, 26, 60, 18, 48, 0, 44, -24, 47)
            .Raise(Folk.Behind, -26, 30, -34, 16, -46, 2, -40, -1, -26, 12, -16, 28)
            .Raise(Folk.Behind, 12, 30, 24, 12, 38, 8, 39, 13, 29, 17, 24, 30)
            .Taper(Folk.Before, 4.4f, 2.4f, 39, 69, 30, 80, 12, 88, -6, 88)
            .Taper(Folk.Before - 0.3f, 3.4f, 2f, 30, 79, 32, 94, 28, 102)
            .Taper(Folk.Before - 0.3f, 3.4f, 2f, 16, 86, 14, 100, 8, 106)
            .Taper(Folk.Before - 0.3f, 3.2f, 2f, 40, 70, 48, 80, 48, 90)
            .Eye(Folk.Body, 44, 63, 1.6f);
    }
}
