namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>Every saga stone, in the order the hammer shows them.</summary>
    public static class Sagas
    {
        public static readonly SagaStone[] All =
        {
            new SagaStone("SagaEikthyr", Tablet.Large, new Picture().Put(Folk.Spearman, -50f, 4f), 9, "TrophyEikthyr"),
        };
    }
}
