namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// The people of the pictures, about 70 cm high, seen from the side and looking to the right, their feet at the origin: pointed
    /// helmets and beards, round shields, flared coats and baggy trousers, as on the picture stones of Gotland.
    /// </summary>
    public static class Folk
    {
        /// <summary>How far a body stands out; arms and weapons before it stand higher, what is behind it lower.</summary>
        public const float Body = 2.8f, Behind = 2f, Before = 3.5f, Front = 4.2f, Top = 4.9f;

        /// <summary>A round shield seen from its face, its middle at the origin.</summary>
        public static readonly Picture Shield = new Picture()
            .Disc(Front, 0, 0, 13f, 14)
            .SlitLine(Front, 2f, 9.6f, 0.2f, 9.4f, 2.4f, 7.6f, 6, 3.2f, 9.2f, -2, 9.5f, -6.6f, 7.1f, -9.3f, 2.8f, -9.4f, -2.2f, -7, -6.6f, -2.6f, -9.4f, 2.6f, -9.4f, 7.2f, -6.4f, 9.3f, -2.6f, 9.6f, -0.2f)
            .Disc(Top, 0, 0, 3.6f, 8);

        /// <summary>A man in a stride without his arms and his belt.</summary>
        public static readonly Picture Unbelted = new Picture()
            .Raise(Body, -19, 0, -9, 0, -9, 4, -11, 7, -7, 17, 0, 20, 7, 14, 6, 6, 5, 0, 17, 0, 17, 3, 12, 6, 14, 20, 17, 22, 9, 36, 10, 45, 6, 50, 13, 48, 9, 55, 11, 58, 7, 60, 8, 63, 0, 74, -7, 63, -6, 54,
                -10, 49, -8, 36, -18, 23, -15, 20, -18, 7)
            .SlitLine(Body, 1.7f, -5, 62, 7, 62);

        public static readonly Picture Man = new Picture().Put(Unbelted, 0, 0).SlitLine(Body, 1.7f, -7, 36, 8, 36);

        /// <summary>He throws a spear, his shield before him.</summary>
        public static readonly Picture Spearman = new Picture().Put(Man, 0, 0)
            .Line(Before, 5.5f, -3, 46, -17, 49, -15, 61)
            .Line(Behind, 2.6f, -33, 58.3f, 34, 66.5f)
            .Raise(Behind + 0.3f, 30, 62, 46, 68, 29, 71)
            .Put(Shield, 13, 34);

        /// <summary>He swings an axe over his head.</summary>
        public static readonly Picture Axeman = new Picture().Put(Man, 0, 0)
            .Line(Before, 5.5f, -2, 46, -13, 55, -8, 68)
            .Line(Before + 0.5f, 5f, 6, 45, 16, 54, 9, 68)
            .Line(Behind, 2.8f, -24, 60, 24, 84)
            .Raise(Behind + 0.4f, 15, 78, 13, 66, 21, 60, 32, 68, 27, 84);

        /// <summary>He holds a sword up and his shield before him.</summary>
        public static readonly Picture Swordsman = new Picture().Put(Man, 0, 0)
            .Line(Before, 5.5f, -2, 46, -14, 50, -17, 62)
            .Raise(Behind, -20, 63, -15.5f, 61, -9, 78, -5.5f, 91, -8, 92, -13, 81)
            .Line(Before + 0.4f, 2.6f, -23, 66, -12, 61.5f)
            .Put(Shield, 13, 34);

        /// <summary>He draws a bow.</summary>
        public static readonly Picture Archer = new Picture().Put(Man, 0, 0)
            .Line(Before, 5f, 2, 46, 14, 48, 30, 48)
            .Line(Before + 0.5f, 5f, -4, 46, -15, 50, -3, 53)
            .Line(Behind, 3f, 20, 74, 29, 65, 33, 48, 29, 31, 20, 22)
            .Line(Behind - 0.4f, 1.6f, 20, 73, -3, 51, 20, 23)
            .Line(Behind + 0.3f, 1.8f, -3, 51, 46, 51)
            .Raise(Behind + 0.5f, 43, 48, 51, 51, 43, 54);
    }
}
