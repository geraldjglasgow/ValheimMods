namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>The fights with the last four of the forsaken, laid out as the first four (<see cref="Fights"/>).</summary>
    public static class LateFights
    {
        /// <summary>The fallen king: a skull under a crown of swords, bare ribs, no legs; he leans on one hand and burns with the other.</summary>
        public static Picture Yagluth()
        {
            Picture p = new Picture()
                .Raise(Folk.Before, 0, 142, 40, 142, 44, 128, 38, 114, 32, 110, 31, 99, 9, 99, 8, 110, 2, 114, -4, 128)
                .Eye(Folk.Before, 10, 126, 5.4f).Eye(Folk.Before, 30, 126, 5.4f).Slit(Folk.Before, 17, 113, 23, 113, 20, 119)
                .SlitLine(Folk.Before, 1.6f, 15, 99, 15, 107).SlitLine(Folk.Before, 1.6f, 20, 99, 20, 107).SlitLine(Folk.Before, 1.6f, 25, 99, 25, 107)
                .Raise(Folk.Front, -7, 138, 47, 138, 49, 148, -9, 148)
                // The spine, hanging free, and the collar bones.
                .Taper(Folk.Body, 11, 4, 20, 102, 20, 58, 24, 34, 16, 16, 2, 10)
                .Line(Folk.Body + 0.3f, 8, -12, 92, 20, 96, 52, 92);
            foreach (float side in new[] { 1f, -1f })
            {
                for (int i = 0; i < 4; i++)
                    p.Line(Folk.Behind + i * 0.2f, 5, 20 + side * 2, 88 - i * 10, 20 + side * (22 - i * 2), 86 - i * 10, 20 + side * (25 - i * 3), 76 - i * 10, 20 + side * 12, 70 - i * 9);
                p.Taper(Folk.Body, 5, 2, 20 + side * 26, 143, 20 + side * 42, 148);
            }
            for (int i = 0; i < 7; i++)
                p.Raise(Folk.Body + i % 2 * 0.3f, -7 + i * 8, 146, -1 + i * 8, 146, -7 + i * 9.3f, 176 - System.Math.Abs(i - 3) * 5, -9 + i * 9.3f, 176 - System.Math.Abs(i - 3) * 5);
            // The arm he leans on, the hand that burns.
            return p.Taper(Folk.Before, 12, 7, -10, 94, -32, 84, -34, 50, -28, 14)
                .Taper(Folk.Before + 0.3f, 5, 2, -28, 17, -46, 6).Taper(Folk.Before + 0.5f, 5, 2, -28, 17, -30, 4).Taper(Folk.Before + 0.7f, 5, 2, -28, 17, -13, 5)
                .Taper(Folk.Before, 12, 7, 50, 94, 72, 88, 74, 128)
                .Raise(1.6f, -30, 82, -24, 60, -20, 70, -14, 52, -12, 68, -4, 88).Raise(1.6f, 48, 88, 52, 58, 56, 72, 62, 50, 66, 70, 72, 86)
                .Raise(Folk.Behind, 60, 126, 58, 140, 62, 150, 58, 162, 68, 156, 74, 176, 78, 158, 88, 164, 84, 148, 90, 138, 84, 124).Disc(Folk.Front, 74, 134, 9.5f, 9)
                .Put(Folk.Spearman, -66, 3, 0.74f).Put(Folk.Axeman, 66, 3, 0.62f, 0f, true);
        }

        /// <summary>The seekers' mother: a fan of plates over her back, two scythes before her, her belly on the ground behind.</summary>
        public static Picture Queen()
        {
            Picture p = new Picture();
            float[] far = { 26, 175, 50, 167, 69, 149, 80, 125, 86, 100, 85, 74 };
            for (int i = 0; i < 6; i++)
                p.Taper(1.7f + i % 2 * 0.5f, 9, 22, 6 + i * 3, 98 - i * 8, far[i * 2], far[i * 2 + 1]);
            return p
                .Raise(Folk.Body, 90, 4, 8, 4, -9, 8, -19, 22, -21, 40, -15, 60, -11, 74, -17, 90, -14, 102, 4, 106, 11, 92, 12, 74, 15, 60, 24, 48, 40, 40, 62, 31, 80, 17)
                .SlitLine(Folk.Body, 1.8f, -18, 24, 6, 32).SlitLine(Folk.Body, 1.8f, -20, 41, 4, 44).SlitLine(Folk.Body, 1.8f, -15, 58, 7, 58).SlitLine(Folk.Body, 1.8f, -11, 74, 7, 73)
                .SlitLine(Folk.Body, 1.8f, 8, 6, 20, 40).SlitLine(Folk.Body, 1.8f, 28, 6, 38, 34).SlitLine(Folk.Body, 1.8f, 48, 6, 56, 27)
                // Her head, its horns and jaws.
                .Raise(Folk.Before, 8, 104, 10, 118, -2, 128, -18, 124, -32, 114, -44, 101, -30, 100, -14, 95, 0, 96)
                .Slit(Folk.Before, -26, 113, -14, 116, -16, 109, -24, 107)
                .Taper(Folk.Before + 0.3f, 8, 3, 0, 122, 4, 142, -4, 158).Taper(Folk.Behind + 0.3f, 8, 3, -10, 122, -14, 140, -26, 152)
                .Taper(Folk.Front, 5, 1.8f, -34, 104, -48, 96, -44, 84).Taper(Folk.Body + 0.3f, 5, 1.8f, -24, 100, -34, 88, -28, 78)
                // The scythes.
                .Taper(Folk.Before + 0.4f, 8, 7, 2, 86, -28, 80, -48, 122).Raise(Folk.Front, -43, 118, -48, 130, -60, 128, -76, 112, -88, 80, -86, 78, -70, 98, -54, 112)
                .Taper(Folk.Front, 8, 6, -2, 72, -18, 58, -32, 74).Raise(Folk.Front + 0.4f, -28, 70, -30, 80, -39, 78, -46, 60, -47, 24, -45, 23, -38, 50)
                .Taper(Folk.Behind, 5, 1.8f, -16, 30, -30, 24, -34, 10).Taper(Folk.Behind, 5, 1.8f, -10, 14, -20, 12, -24, 4)
                .Put(Folk.Swordsman, -68, 3, 0.74f);
        }

        /// <summary>The dead dragon on four legs: a mane of horns, bare ribs, one torn wing, fire.</summary>
        public static Picture Fader() => new Picture()
            .Raise(Folk.Behind, 12, 98, 20, 126, 30, 154, 34, 166, 42, 157, 89, 179, 70, 158, 86, 146, 66, 140, 76, 122, 56, 124, 54, 104, 34, 88)
            .Slit(Folk.Behind, 44, 146, 60, 154, 55, 141).Slit(Folk.Behind, 38, 124, 47, 136, 46, 118).SlitLine(Folk.Behind, 1.8f, 30, 146, 34, 104)
            .Raise(Folk.Body, -68, 97, -64, 104, -47, 107, -37, 115, -22, 116, -6, 108, 8, 99, 30, 91, 50, 89, 62, 80, 67, 62, 59, 46, 69, 32, 64, 14, 69, 4, 43, 4, 48, 13, 53, 28, 41, 42, 34, 56, 16, 51, 3, 46, 5, 30, -1, 14, 4, 4,
                -26, 4, -18, 13, -16, 32, -24, 50, -29, 66, -26, 80, -31, 91, -41, 88, -63, 78, -57, 87, -40, 98)
            .Raise(Folk.Behind, 2, 52, 18, 54, 20, 32, 16, 14, 20, 4, 8, 4).Raise(Folk.Behind, 28, 52, 44, 42, 36, 30, 40, 14, 38, 4, 24, 4, 28, 14, 25, 30)
            .Taper(Folk.Body + 0.3f, 12, 2.5f, 56, 80, 78, 72, 85, 88, 81, 110, 86, 126)
            .Slit(Folk.Body, -44, 105, -33, 108, -36, 102)
            // Ribs, and the horns of his mane.
            .SlitLine(Folk.Body, 2, -4, 92, -9, 76, -4, 58).SlitLine(Folk.Body, 2, 6, 91, 1, 76, 6, 57).SlitLine(Folk.Body, 2, 16, 88, 11, 75, 16, 58).SlitLine(Folk.Body, 2, 26, 86, 21, 75, 25, 62)
            .Taper(Folk.Before, 7, 1.8f, -30, 113, -20, 132, 2, 142).Taper(Folk.Before + 0.3f, 7, 1.8f, -36, 113, -38, 134, -24, 152).Taper(Folk.Before + 0.3f, 6, 1.8f, -20, 113, -4, 124, 14, 122)
            .Taper(Folk.Before, 5, 1.8f, -50, 105, -56, 118, -50, 130).Taper(Folk.Before, 5, 1.8f, -32, 90, -40, 78, -38, 66).Taper(Folk.Before + 0.2f, 5, 1.8f, -26, 76, -36, 66, -34, 54)
            .Taper(Folk.Before, 5, 1.8f, 50, 86, 54, 98, 62, 104).Taper(Folk.Before, 5, 1.8f, 38, 88, 40, 99, 48, 106)
            // Fire, from his mouth and on the ground.
            .Raise(1.5f, -56, 90, -72, 94, -70, 87, -90, 86, -80, 78, -91, 66, -78, 68, -84, 48, -70, 60, -66, 48, -56, 66, -50, 78)
            .Put(Flame, -38, 3, 0.8f).Put(Flame, 80, 3, 1f, 0f, true)
            .Put(Folk.Spearman, -66, 3, 0.72f);

        private static readonly Picture Flame = new Picture().Raise(1.7f, -7, 0, 7, 0, 10, 10, 6, 20, 5, 13, -1, 30, -4, 17, -8, 22, -10, 9);

        /// <summary>An empty hood under two horns, a long coat, his hands in chains that hang from the sky.</summary>
        public static Picture King() => new Picture()
            .Put(Hooded, 10, 4)
            .Put(Chain, -38, 74, 1f, 32, false, 0.5f).Put(Chain, 58, 74, 1f, -17, false, 0.5f)
            .Put(Folk.Axeman, -68, 3, 0.78f).Put(Folk.Spearman, 70, 3, 0.62f, 0f, true)
            .Raise(1.7f, -41, 4, -32, 4, -36, 22, -39, 22).Raise(1.7f, 52, 4, 60, 4, 57, 18, 55, 18);

        private static readonly Picture Chain = new Picture().Put(Fights.Links, 0, 0, 1.45f).Put(Fights.Links, 0, 39.4f, 1.45f, 0f, false, 0.6f);

        private static readonly Picture Hooded = new Picture()
            .Raise(Folk.Body, -42, 0, -22, 4, 0, 0, 22, 4, 42, 0, 33, 40, 25, 80, 34, 88, 36, 102, 29, 116, 16, 124, 14, 138, 0, 151, -14, 138, -16, 124, -29, 116, -36, 102, -34, 88, -25, 80, -33, 40)
            .Slit(Folk.Body, -9, 116, 9, 116, 10, 133, 0, 142, -10, 133).Disc(Folk.Before, -4, 130, 1.9f, 6).Disc(Folk.Before, 4, 130, 1.9f, 6)
            .SlitLine(Folk.Body, 2, -14, 8, -10, 74).SlitLine(Folk.Body, 2, 14, 8, 10, 74).SlitLine(Folk.Body, 2, 0, 6, 0, 82).SlitLine(Folk.Body, 2, -26, 8, -20, 60).SlitLine(Folk.Body, 2, 26, 8, 20, 60)
            .Raise(Folk.Body + 0.5f, -34, 84, -24, 92, -16, 86, -8, 94, 0, 87, 8, 94, 16, 86, 24, 92, 34, 84, 32, 100, 14, 112, -14, 112, -32, 100)
            .Taper(Folk.Before, 8, 2, -9, 139, -20, 148, -17, 160, -24, 174).Taper(Folk.Before, 8, 2, 9, 139, 20, 148, 17, 160, 24, 174)
            .Taper(Folk.Before, 13, 8, -29, 106, -40, 90, -46, 72).Taper(Folk.Before, 13, 8, 29, 106, 40, 90, 46, 72)
            .Disc(Folk.Front, -47, 68, 7, 8).Disc(Folk.Front, 47, 68, 7, 8)
            .Taper(Folk.Behind, 5, 1.8f, -38, 96, -52, 98).Taper(Folk.Behind, 5, 1.8f, 38, 96, 52, 98).Taper(Folk.Behind, 5, 1.8f, -30, 112, -42, 120).Taper(Folk.Behind, 5, 1.8f, 30, 112, 42, 120);
    }
}
