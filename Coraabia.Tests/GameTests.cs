using Xunit;

namespace Coraabia.Tests;

public class GameTests
{
    [Fact]
    public void Play_PlayerTopCardHigher_ReturnsPlayerWins()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);
        var game = new Game(player, enemy);

        var outcome = game.Play(Parameter.Danger);

        Assert.Equal(Outcome.PlayerWins, outcome);
    }

    [Fact]
    public void Play_PlayerTopCardHigher_BothCardsLeaveTheGame()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.Equal(0, player.Count);
        Assert.Equal(0, enemy.Count);
    }

    [Fact]
    public void Play_EnemyTopCardHigher_BothCardsLeaveTheGame()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 6)]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.Equal(0, player.Count);
        Assert.Equal(0, enemy.Count);
    }

    [Fact]
    public void Play_EqualStats_BothCardsLeaveTheGame()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5), TestCards.Make("Other")]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.Equal(1, player.Count);
        Assert.Equal(1, enemy.Count);
    }

    [Fact]
    public void PlayerScore_PlayerWinsAfterTie_AddsPointsOfBothPlayerCards()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5, points: 1), TestCards.Make("Second", danger: 6, points: 2)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5, points: 4), TestCards.Make("Other", danger: 5, points: 3)]);
        var game = new Game(player, enemy);
        game.Play(Parameter.Danger);

        game.Play(Parameter.Danger);

        Assert.Equal(3, game.PlayerScore);
    }

    [Fact]
    public void PlayerScore_PlayerStatIsDoubleTheEnemyStat_AddsDoubledPoints()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6, points: 3)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 3)]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.Equal(6, game.PlayerScore);
    }

    [Fact]
    public void LastRoundWasCritical_PlayerStatIsDoubleTheEnemyStat_ReturnsTrue()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 3)]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.True(game.LastRoundWasCritical);
    }

    [Fact]
    public void PlayerScore_LastDuelTiedAndPlayerHasCardsLeft_AddsPointsOfTiedCard()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5, points: 2), TestCards.Make("Spare", points: 7)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5, points: 1)]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.Equal(2, game.PlayerScore);
    }

    [Fact]
    public void DumpCount_OneRoundPlayed_ReturnsTwo()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5), TestCards.Make("Other")]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.Equal(2, game.DumpCount);
    }

    [Fact]
    public void ShootoutParameter_RoundIsDraw_ReturnsComparedParameter()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5), TestCards.Make("Other")]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.Equal(Parameter.Danger, game.ShootoutParameter);
    }

    [Fact]
    public void ShootoutParameter_ShootoutWon_ReturnsNull()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5), TestCards.Make("Second", danger: 6)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5), TestCards.Make("Other", danger: 5)]);
        var game = new Game(player, enemy);
        game.Play(Parameter.Danger);

        game.Play(Parameter.Danger);

        Assert.Null(game.ShootoutParameter);
    }

    [Fact]
    public void PlayerScore_WinningCardHasWinBonus_AddsBonus()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6, points: 3, winBonus: 2)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.Equal(5, game.PlayerScore);
    }

    [Fact]
    public void PlayerScore_LosingCardHasLossBonus_AddsBonus()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5, lossBonus: 2)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 6)]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.Equal(2, game.PlayerScore);
    }

    [Fact]
    public void Dump_OneRoundPlayed_ContainsBothCards()
    {
        var playerCard = TestCards.Make("Fila", danger: 6);
        var enemyCard = TestCards.Make("Enemy", danger: 5);
        var game = new Game(new Deck([playerCard]), new Deck([enemyCard]));

        game.Play(Parameter.Danger);

        Assert.Equal([playerCard, enemyCard], game.Dump);
    }

    [Fact]
    public void SendChampion_PlayerSendsCard_ItBecomesThePlayerCard()
    {
        var champion = TestCards.Make("Champion");
        var player = new Deck([TestCards.Make("Fila"), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy")]);
        var game = new Game(player, enemy);

        game.SendChampion(champion);

        Assert.Same(champion, game.PlayerCard);
    }

    [Fact]
    public void SendChampion_PlayerSendsCard_CostsThePlayerOnePoint()
    {
        var champion = TestCards.Make("Champion");
        var player = new Deck([TestCards.Make("Fila"), champion]);
        var enemy = new Deck([TestCards.Make("Enemy")]);
        var game = new Game(player, enemy);

        game.SendChampion(champion);

        Assert.Equal(-1, game.PlayerScore);
    }

    [Fact]
    public void SendChampion_SecondChampionInTheSameRound_CostsTwoPoints()
    {
        var second = TestCards.Make("Second");
        var third = TestCards.Make("Third");
        var player = new Deck([TestCards.Make("Winner", danger: 9, points: 10), TestCards.Make("Other"), second, third]);
        var enemy = new Deck([TestCards.Make("Loser", danger: 1), TestCards.Make("Enemy")]);
        var game = new Game(player, enemy);
        game.Play(Parameter.Danger);

        game.SendChampion(second);
        game.SendChampion(third);

        Assert.Equal(7, game.PlayerScore);
    }

    [Fact]
    public void ShootoutParameter_TieEndsTheGame_ReturnsNull()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.Null(game.ShootoutParameter);
    }

    [Fact]
    public void PlayerCarry_RoundIsDraw_ReturnsTiedCardPoints()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5, points: 3), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5, points: 2), TestCards.Make("Other")]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.Equal(3, game.PlayerCarry);
    }

    [Fact]
    public void EnemyCarry_RoundIsDraw_ReturnsTiedCardPoints()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5, points: 3), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5, points: 2), TestCards.Make("Other")]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.Equal(2, game.EnemyCarry);
    }

    [Fact]
    public void SendChampion_SecondChampionInTheSameDuel_ThrowsInvalidOperationException()
    {
        var player = new Deck([TestCards.Make("Fila"), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy")]);
        var game = new Game(player, enemy);
        game.SendChampion(TestCards.Make("First"));

        void Act() => game.SendChampion(TestCards.Make("Second"));

        Assert.Throws<InvalidOperationException>(Act);
    }

    [Fact]
    public void SendChampion_ChampionInThePreviousDuel_IsAllowedAgainAfterPlay()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6), TestCards.Make("Second"), TestCards.Make("Third")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5), TestCards.Make("Other")]);
        var game = new Game(player, enemy);
        game.SendChampion(TestCards.Make("First"));
        game.Play(Parameter.Danger);

        void Act() => game.SendChampion(TestCards.Make("Second champion"));

        var exception = Record.Exception(Act);
        Assert.Null(exception);
    }

    [Fact]
    public void IsOver_EnemyDeckEmpty_ReturnsTrue()
    {
        var player = new Deck([TestCards.Make("Fila")]);
        var enemy = new Deck([]);
        var game = new Game(player, enemy);

        var isOver = game.IsOver;

        Assert.True(isOver);
    }

    [Fact]
    public void Result_BothDecksEmptyAndEnemyHasHigherScore_ReturnsEnemyWins()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5, points: 2)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 6, points: 3)]);
        var game = new Game(player, enemy);
        game.Play(Parameter.Danger);

        var result = game.Result;

        Assert.Equal(Outcome.EnemyWins, result);
    }

    [Fact]
    public void Result_BothDecksEmptyAndScoresEqual_ReturnsDraw()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);
        var game = new Game(player, enemy);
        game.Play(Parameter.Danger);

        var result = game.Result;

        Assert.Equal(Outcome.Draw, result);
    }

    [Fact]
    public void Result_BothDecksEmptyAndPlayerHasHigherScore_ReturnsPlayerWins()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6, points: 3)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5, points: 2)]);
        var game = new Game(player, enemy);
        game.Play(Parameter.Danger);

        var result = game.Result;

        Assert.Equal(Outcome.PlayerWins, result);
    }

    [Fact]
    public void Result_GameNotOver_ReturnsNull()
    {
        var player = new Deck([TestCards.Make("Fila")]);
        var enemy = new Deck([TestCards.Make("Enemy")]);
        var game = new Game(player, enemy);

        var result = game.Result;

        Assert.Null(result);
    }

    [Fact]
    public void Play_GameIsOver_ThrowsInvalidOperationException()
    {
        var player = new Deck([TestCards.Make("Fila")]);
        var enemy = new Deck([]);
        var game = new Game(player, enemy);

        void Act() => game.Play(Parameter.Danger);

        Assert.Throws<InvalidOperationException>(Act);
    }

    [Fact]
    public void IsPlayerTurn_NewGame_ReturnsTrue()
    {
        var player = new Deck([TestCards.Make("Fila")]);
        var enemy = new Deck([TestCards.Make("Enemy")]);
        var game = new Game(player, enemy);

        var isPlayerTurn = game.IsPlayerTurn;

        Assert.True(isPlayerTurn);
    }

    [Fact]
    public void IsPlayerTurn_EnemyWinsRound_ReturnsFalse()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 6), TestCards.Make("Other")]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.False(game.IsPlayerTurn);
    }

    [Fact]
    public void IsPlayerTurn_RoundIsDraw_PlayerKeepsTurn()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5), TestCards.Make("Other")]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.True(game.IsPlayerTurn);
    }

    [Fact]
    public void PlayerScore_PlayerWinsRound_AddsPointsOfPlayerCard()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6, points: 3), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5, points: 2), TestCards.Make("Other")]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.Equal(3, game.PlayerScore);
    }

    [Fact]
    public void PlayerScore_EnemyWinsRound_StaysZero()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5, points: 3), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 6, points: 2), TestCards.Make("Other")]);
        var game = new Game(player, enemy);

        game.Play(Parameter.Danger);

        Assert.Equal(0, game.PlayerScore);
    }

    [Fact]
    public void PlayerCard_PlayerHasCards_ReturnsTopCard()
    {
        var top = TestCards.Make("Fila");
        var player = new Deck([top, TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy")]);
        var game = new Game(player, enemy);

        var card = game.PlayerCard;

        Assert.Same(top, card);
    }

    [Fact]
    public void EnemyCard_EnemyHasCards_ReturnsTopCard()
    {
        var top = TestCards.Make("Enemy");
        var player = new Deck([TestCards.Make("Fila")]);
        var enemy = new Deck([top, TestCards.Make("Other")]);
        var game = new Game(player, enemy);

        var card = game.EnemyCard;

        Assert.Same(top, card);
    }

    [Fact]
    public void ChooseEnemyParameter_EnemyTopCard_ReturnsItsHighestStat()
    {
        var player = new Deck([TestCards.Make("Fila")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 2, intellect: 3, power: 9)]);
        var game = new Game(player, enemy);

        var parameter = game.ChooseEnemyParameter();

        Assert.Equal(Parameter.Power, parameter);
    }

    [Fact]
    public void PlayerCount_PlayerDeckWithThreeCards_ReturnsThree()
    {
        var player = new Deck([TestCards.Make("A"), TestCards.Make("B"), TestCards.Make("C")]);
        var enemy = new Deck([TestCards.Make("Enemy")]);
        var game = new Game(player, enemy);

        var count = game.PlayerCount;

        Assert.Equal(3, count);
    }

    [Fact]
    public void Create_SixCards_DealsThreeToEachSide()
    {
        List<Card> cards = [.. Enumerable.Range(0, 6).Select(i => TestCards.Make($"Card{i}"))];

        var game = Game.Create(cards);

        Assert.Equal(3, game.PlayerCount);
        Assert.Equal(3, game.EnemyCount);
    }

    [Fact]
    public void Create_CalledManyTimes_DealsDifferentTopCards()
    {
        var topCardNames = Enumerable.Range(0, 50)
            .Select(_ => Game.Create(MakeCards(20)).PlayerCard.Name);

        var differentNames = topCardNames.Distinct().Count();

        Assert.True(differentNames > 1);
    }

    [Fact]
    public void Create_CalledManyTimes_SometimesEnemyDeclaresFirst()
    {
        var games = Enumerable.Range(0, 50)
            .Select(_ => Game.Create(MakeCards(2)));

        var enemyStarted = games.Any(game => !game.IsPlayerTurn);

        Assert.True(enemyStarted);
    }

    private static List<Card> MakeCards(int count) =>
        [.. Enumerable.Range(0, count).Select(i => TestCards.Make($"Card{i}"))];

    [Fact]
    public void EnemyCount_EnemyDeckWithTwoCards_ReturnsTwo()
    {
        var player = new Deck([TestCards.Make("Fila")]);
        var enemy = new Deck([TestCards.Make("A"), TestCards.Make("B")]);
        var game = new Game(player, enemy);

        var count = game.EnemyCount;

        Assert.Equal(2, count);
    }
}
