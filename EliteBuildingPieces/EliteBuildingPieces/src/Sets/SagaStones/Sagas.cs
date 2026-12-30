namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>Every saga stone, in the order the hammer shows them.</summary>
    public static class Sagas
    {
        public static readonly SagaStone[] All =
        {
            new SagaStone("SagaShip", Tablet.Large, Scenes.Ship(), 9),
            new SagaStone("SagaShieldWall", Tablet.Large, Scenes.ShieldWall(), 9),
            new SagaStone("SagaHunt", Tablet.Large, Scenes.Hunt(), 9),
            new SagaStone("SagaFeast", Tablet.Large, Scenes.Feast(), 9),
            new SagaStone("SagaSerpent", Tablet.Large, Scenes.Serpent(), 9),
            new SagaStone("SagaWelcome", Tablet.Tall, Scenes.Welcome(), 6),
            new SagaStone("SagaEikthyr", Tablet.Large, Fights.Eikthyr(), 9, "TrophyEikthyr"),
            new SagaStone("SagaElder", Tablet.Large, Fights.Elder(), 9, "TrophyTheElder"),
            new SagaStone("SagaBonemass", Tablet.Large, Fights.Bonemass(), 9, "TrophyBonemass"),
            new SagaStone("SagaModer", Tablet.Large, Fights.Moder(), 9, "TrophyDragonQueen"),
            new SagaStone("SagaYagluth", Tablet.Large, LateFights.Yagluth(), 9, "TrophyGoblinKing"),
            new SagaStone("SagaQueen", Tablet.Large, LateFights.Queen(), 9, "TrophySeekerQueen"),
            new SagaStone("SagaFader", Tablet.Large, LateFights.Fader(), 9, "TrophyFader"),
            new SagaStone("SagaFrozenKing", Tablet.Large, LateFights.King(), 9, "FrozenKingDrop"),
            new SagaStone("SagaKnotwork", Tablet.Strip, Borders.Knotwork(), 3),
            new SagaStone("SagaRunes", Tablet.Strip, Borders.Runes(), 3),
            new SagaStone("SagaUpright", Tablet.Upright, Borders.Upright(), 3),
            new SagaStone("SagaCorner", Tablet.Corner, Borders.Corner(), 2),
        };
    }
}
