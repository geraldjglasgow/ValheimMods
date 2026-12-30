namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// The fights with the first four of the forsaken, 182 cm each way: the boss large on the right, looking to the left, where small
    /// men stand before it. Each is drawn so that its outline alone tells who it is.
    /// </summary>
    public static class Fights
    {
        /// <summary>The great stag: antlers over half the stone, chains in them, lightning.</summary>
        public static Picture Eikthyr() => new Picture()
            .Raise(Folk.Body, 85, 76, 78, 82, 58, 82, 34, 79, 10, 88, -6, 104, -14, 118, -28, 119, -48, 106, -54, 98, -48, 92, -34, 94, -27, 90, -32, 78, -25, 79, -29, 66, -21, 68, -22, 54, -13, 57, -11, 44,
                -13, 30, -9, 16, -14, 4, -1, 4, -2, 16, 0, 30, 8, 44, 30, 46, 52, 53, 58, 40, 68, 29, 69, 20, 64, 4, 77, 4, 77, 18, 81, 28, 79, 38, 87, 54)
            .Raise(Folk.Behind, 14, 48, 16, 30, 17, 16, 14, 4, 26, 4, 25, 17, 25, 32, 30, 48).Raise(Folk.Behind, 44, 52, 62, 44, 56, 32, 58, 24, 52, 4, 40, 4, 45, 18, 43, 28, 46, 38)
            .Eye(Folk.Body, -30, 109, 2.4f).SlitLine(Folk.Body, 1.7f, -51, 98, -40, 99)
            .SlitLine(Folk.Body, 1.7f, -16, 100, -20, 90).SlitLine(Folk.Body, 1.7f, -8, 90, -12, 80).SlitLine(Folk.Body, 1.7f, -14, 76, -16, 66).SlitLine(Folk.Body, 1.7f, 0, 80, -4, 69)
            .Taper(Folk.Body + 0.3f, 7, 3, 80, 78, 88, 70, 88, 58)
            // The antlers, a beam to each side with its tines.
            .Taper(Folk.Before, 8, 2.6f, -22, 116, -42, 123, -66, 128, -80, 144, -80, 174).Taper(Folk.Before, 8, 2.6f, -14, 115, 4, 123, 26, 131, 38, 148, 34, 175)
            .Taper(Folk.Behind + 0.4f, 5.5f, 2, -34, 120, -54, 116, -70, 104).Taper(Folk.Behind + 0.4f, 5.5f, 2, -46, 123, -44, 142, -50, 156)
            .Taper(Folk.Behind + 0.4f, 5.5f, 2, -64, 127, -60, 146, -66, 164).Taper(Folk.Behind + 0.4f, 5.5f, 2, -78, 140, -88, 150, -89, 160)
            .Taper(Folk.Behind + 0.4f, 5.5f, 2, -2, 121, -6, 138, 0, 152).Taper(Folk.Behind + 0.4f, 5.5f, 2, 14, 126, 12, 144, 18, 160)
            .Taper(Folk.Behind + 0.4f, 5.5f, 2, 30, 136, 48, 142, 54, 156).Taper(Folk.Behind + 0.1f, 5.5f, 2, 10, 124, 28, 119, 42, 124)
            .Put(Links, -70, 124, 1, 180, false, 0.6f).Put(Links, 27, 128, 1, 180, false, 0.6f)
            .Raise(Folk.Before, 64, 179, 84, 179, 74, 154, 86, 154, 57, 99, 54, 100, 64, 139, 52, 139)
            .Put(Folk.Spearman, -58, 3, 0.8f);
        // Three links of a chain, upwards from the origin.
        internal static readonly Picture Links = new Picture().Put(Link(Folk.Before), 0, 0).Put(Link(Folk.Before + 0.3f), 0, 9).Put(Link(Folk.Before), 0, 18);

        private static Picture Link(float up) => new Picture().Raise(up, -3, 0, 3, 0, 4.4f, 5.5f, 3, 11, -3, 11, -4.4f, 5.5f).SlitLine(up, 2, 0, 3, 0, 8);

        /// <summary>The walking tree: thin and tall, roots for feet, boughs out of one shoulder.</summary>
        public static Picture Elder() => new Picture()
            .Put(Tree, 24, 4)
            .Put(Folk.Axeman, -70, 3, 0.8f).Put(Folk.Spearman, -32, 3, 0.66f, 0f, false, 0.4f);

        private static readonly Picture Tree = new Picture()
            .Raise(Folk.Body, -38, 0, -26, 4, -24, 0, -14, 4, -5, 0, -8, 12, -7, 40, -5, 72, 0, 77, 5, 72, 7, 40, 8, 12, 5, 0, 14, 4, 24, 0, 26, 4, 38, 0, 24, 14, 20, 40, 19, 72, 25, 90, 13, 92, 11, 104, 19, 122,
                31, 130, 28, 139, 0, 142, -28, 139, -31, 130, -19, 122, -11, 104, -13, 92, -25, 90, -19, 72, -20, 40, -24, 14)
            .SlitLine(Folk.Body, 1.8f, -14, 18, -13, 62).SlitLine(Folk.Body, 1.8f, 13, 24, 13, 70).SlitLine(Folk.Body, 1.8f, -6, 88, -4, 112).SlitLine(Folk.Body, 1.8f, 6, 86, 7, 108)
            // The arm that hangs and the arm that strikes.
            .Taper(Folk.Before, 11, 6, 27, 134, 38, 108, 44, 78, 47, 58)
            .Taper(Folk.Before + 0.3f, 4, 1.6f, 45, 62, 39, 40).Taper(Folk.Before + 0.5f, 4, 1.6f, 47, 62, 48, 36).Taper(Folk.Before + 0.7f, 4, 1.6f, 48, 62, 57, 42)
            .Taper(Folk.Before, 11, 6, -27, 134, -50, 118, -72, 132)
            .Taper(Folk.Before + 0.3f, 4, 1.6f, -69, 130, -90, 126).Taper(Folk.Before + 0.5f, 4, 1.6f, -70, 131, -86, 144).Taper(Folk.Before + 0.7f, 4, 1.6f, -70, 131, -74, 152)
            // His face, bearded with moss.
            .Raise(Folk.Front, -8, 158, 0, 162, 8, 158, 10, 147, 6, 136, 4, 122, 0, 112, -4, 122, -6, 136, -10, 147)
            .Slit(Folk.Front, -7, 151, -1.5f, 148, -3, 145, -7, 146.5f).Slit(Folk.Front, 7, 151, 1.5f, 148, 3, 145, 7, 146.5f)
            .Taper(Folk.Before, 4, 1.6f, -6, 157, -13, 164, -12, 172).Taper(Folk.Before, 4, 1.6f, 6, 157, 12, 163, 10, 171)
            // His boughs.
            .Taper(Folk.Before, 9, 2.5f, 17, 136, 28, 150, 44, 156, 52, 174).Taper(Folk.Behind, 5, 2, 28, 149, 24, 162, 29, 174).Taper(Folk.Behind, 5, 2, 42, 155, 38, 168, 42, 175)
            .Taper(Folk.Behind + 0.3f, 5, 2, 44, 156, 58, 156, 65, 164)
            .Taper(Folk.Behind, 6, 2, 38, 108, 52, 116, 58, 134).Taper(Folk.Behind + 0.3f, 4.5f, 2, 51, 115, 64, 114)
            .Taper(Folk.Behind, 5, 2, 20, 48, 32, 58, 33, 72).Taper(Folk.Behind, 5, 2, -20, 50, -32, 60, -32, 74).Taper(Folk.Behind, 6, 2, -50, 119, -52, 134, -46, 146);

        /// <summary>The heap of slime and bones, its arms spread, its mouth wide.</summary>
        public static Picture Bonemass() => new Picture()
            .Raise(Folk.Body, -30, 4, 84, 4, 78, 28, 69, 48, 72, 54, 63, 76, 65, 82, 56, 104, 45, 118, 41, 134, 34, 150, 23, 157, 12, 154, 4, 144, 1, 130, -2, 118, -10, 104, -14, 84, -11, 78, -20, 56, -17, 50, -26, 28)
            // Its face.
            .Slit(Folk.Body, 9, 143, 19, 139, 18, 136, 10, 138).Slit(Folk.Body, 34, 143, 26, 139, 27, 136, 34, 138)
            .Slit(Folk.Body, 6, 114, 12, 128, 22, 131, 32, 128, 39, 114, 30, 118, 14, 118)
            .Raise(Folk.Body + 0.9f, 13, 129, 19, 130, 16, 122).Raise(Folk.Body + 0.9f, 25, 130, 31, 128, 28, 121)
            // Its arms, dripping, and the bones in its fist.
            .Taper(Folk.Before, 19, 10, 2, 108, -26, 112, -50, 104, -66, 88).Taper(Folk.Before + 0.3f, 6, 2.5f, -62, 92, -72, 76).Taper(Folk.Before + 0.5f, 6, 2.5f, -60, 91, -61, 72).Taper(Folk.Before + 0.3f, 6, 2.5f, -56, 97, -50, 78)
            .Taper(Folk.Before, 19, 10, 48, 106, 66, 112, 73, 134)
            .Put(Bone, 72, 138, 1f, 62, false, 0.4f).Put(Bone, 73, 138, 0.86f, -40, false, 0.8f)
            .Disc(Folk.Front + 0.7f, 73, 137, 8, 9)
            // What lies in it.
            .Inlay(Folk.Body, Skull, 26, 62, 1.15f)
            .Inlay(Folk.Body, Bone, 50, 38, 0.95f, 24).Inlay(Folk.Body, Bone, 0, 37, 0.95f, -34).Inlay(Folk.Body, Bone, 30, 14, 0.9f, 4).Inlay(Folk.Body, Bone, 52, 78, 0.6f, 74)
            .Disc(1.8f, -42, 9, 6, 9).Disc(1.8f, -40, 28, 3.6f, 7).Disc(1.6f, -30, 80, 4, 7)
            .Put(Folk.Swordsman, -68, 3, 0.78f);

        // Lying along x, its middle at the origin.
        internal static readonly Picture Bone = new Picture()
            .Raise(Folk.Before, -13, -2.2f, 13, -2.2f, 16, -5.5f, 20, -3.5f, 19, 0, 20, 3.5f, 16, 5.5f, 13, 2.2f, -13, 2.2f, -16, 5.5f, -20, 3.5f, -19, 0, -20, -3.5f, -16, -5.5f);

        internal static readonly Picture Skull = new Picture()
            .Raise(Folk.Before, -8, -12, 8, -12, 9, -4, 14, 2, 13, 11, 6, 17, -6, 17, -13, 11, -14, 2, -9, -4)
            .Eye(Folk.Before, -6, 4, 3.8f).Eye(Folk.Before, 6, 4, 3.8f).Slit(Folk.Before, -2, -3.5f, 2, -3.5f, 0, 0.5f).SlitLine(Folk.Before, 1.5f, -3, -12, -3, -7).SlitLine(Folk.Before, 1.5f, 3, -12, 3, -7);

        private static readonly Picture Shard = new Picture().Raise(1.8f, -10, 0, 1, -3.8f, 8, 0, 1, 3.8f);

        /// <summary>The dragon upright on two legs, both wings spread, her breath of ice.</summary>
        public static Picture Moder() => new Picture()
            .Raise(Folk.Behind, 24, 100, 38, 128, 48, 158, 54, 168, 60, 159, 89, 179, 77, 155, 90, 142, 72, 130, 84, 108, 61, 108, 44, 86)
            .Raise(Folk.Behind - 0.4f, 16, 102, 2, 128, -8, 158, -14, 168, -20, 159, -49, 179, -38, 155, -52, 142, -33, 131, -44, 121, -20, 118, 4, 100)
            .SlitLine(Folk.Behind, 1.7f, 56, 154, 80, 141).SlitLine(Folk.Behind, 1.7f, 53, 148, 74, 113).SlitLine(Folk.Behind, 1.7f, 48, 142, 52, 104)
            .SlitLine(Folk.Behind - 0.4f, 1.7f, -16, 154, -42, 141).SlitLine(Folk.Behind - 0.4f, 1.7f, -13, 148, -34, 125).SlitLine(Folk.Behind - 0.4f, 1.7f, -8, 142, -8, 122)
            // Head, neck, body, a leg and the tail in one.
            .Raise(Folk.Body, -52, 82, -46, 91, -34, 95, -24, 100, -8, 105, 8, 107, 24, 104, 37, 92, 45, 68, 52, 46, 66, 30, 78, 26, 89, 36, 90, 26, 80, 15, 62, 14, 46, 24, 44, 14, 48, 8, 46, 4, 14, 4, 18, 10, 30, 13,
                31, 26, 16, 36, 11, 50, 1, 70, -6, 87, -18, 86, -24, 74, -34, 66, -46, 64, -36, 74, -30, 83)
            .Raise(Folk.Behind, 12, 48, 2, 34, 8, 20, 4, 13, -10, 9, -10, 4, 13, 4, 15, 12, 17, 22, 14, 32, 24, 44)
            .Eye(Folk.Body, -33, 90, 2f).SlitLine(Folk.Body, 1.7f, 4, 74, 26, 70).SlitLine(Folk.Body, 1.7f, 12, 56, 34, 56).SlitLine(Folk.Body, 1.7f, -2, 90, 12, 92)
            .Taper(Folk.Before, 6.5f, 1.8f, -28, 95, -14, 110, 4, 117, 22, 116).Taper(Folk.Before + 0.3f, 5, 1.8f, -34, 93, -28, 107, -16, 118)
            // Ice.
            .Put(Shard, -62, 84, 1f, -28).Put(Shard, -82, 94, 1.1f, -28).Put(Shard, -64, 73, 1f, -4).Put(Shard, -82, 76, 1.1f, -4).Put(Shard, -58, 63, 0.9f, 20)
            .Put(Folk.Swordsman, -64, 3, 0.8f);
    }
}
