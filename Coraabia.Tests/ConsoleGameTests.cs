using Xunit;

namespace Coraabia.Tests;

public class ConsoleGameTests
{
    [Fact]
    public void Run_EnemyHasNoCards_PrintsYouWin()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6, points: 3)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("You win", screen);
    }

    [Fact]
    public void Run_PlayerHasNoCards_PrintsYouLose()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 6, points: 2)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("You lose", screen);
    }

    [Fact]
    public void Run_ScoresEqualAtTheEnd_PrintsYouDraw()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("You draw", screen);
    }

    [Fact]
    public void Run_GameInProgress_PrintsPlayerCardStatsInRows()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("│Danger:6", screen);
    }

    [Fact]
    public void Run_PlayerCardHasLossBonus_PrintsBonusBoxNextToTheCard()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6, lossBonus: 3)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");
        var bonusLine = screen.Split('\n').First(line => line.Contains("Loss +3"));

        Assert.Contains("│Danger:6", bonusLine);
    }

    [Fact]
    public void Run_PlayerCardHasPoints_PrintsPointsBox()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6, points: 3)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("╭─ Points ─", screen);
    }

    [Fact]
    public void Run_GameInProgress_PrintsPlayerCardInBoxWithNameAsTitle()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("╭─ Fila ─", screen);
    }

    [Fact]
    public void Run_ValidInput_PlaysRoundWithThatParameter()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6, power: 1, points: 3)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5, power: 9, points: 2)]);
        var game = new Game(player, enemy);

        RunWithInput(game, "danger");

        Assert.Equal(3, game.PlayerScore);
    }

    [Fact]
    public void Run_TwoRoundGame_PromptsOncePerRound()
    {
        var player = new Deck([TestCards.Make("Strong", danger: 9), TestCards.Make("Stronger", danger: 8)]);
        var enemy = new Deck([TestCards.Make("Weak", danger: 1), TestCards.Make("Weaker", danger: 2)]);

        var screen = RunWithInput(new Game(player, enemy), "danger\ndanger");

        Assert.Equal(2, screen.Split("Enter parameter:").Length - 1);
    }

    [Fact]
    public void Run_EnemyWonLastRound_DoesNotAskPlayerAgain()
    {
        var screen = RunWithInput(GameWithEnemyOnTurn(), "danger");

        Assert.Equal(1, screen.Split("Enter parameter:").Length - 1);
    }

    [Fact]
    public void Run_EnemyTurn_AnnouncesTheStatTheEnemyChose()
    {
        var screen = RunWithInput(GameWithEnemyOnTurn(), "danger");

        Assert.Contains("Enemy chooses Power", screen);
    }

    [Fact]
    public void Run_PlayerWinsRound_PrintsYouWinTheRound()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5), TestCards.Make("Other")]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("You win the round", screen);
    }

    [Fact]
    public void Run_RoundPlayed_ShowsEnemyCard()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5), TestCards.Make("Other")]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("╭─ Enemy ─", screen);
        Assert.Contains("│Danger:5", screen);
    }

    [Fact]
    public void Run_RoundPlayed_RevealsEnemyCardAfterThePlayerChose()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6)]);
        var enemy = new Deck([TestCards.Make("Bruiser", danger: 5)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");
        var afterTheChoice = screen.Split("Enter parameter:")[1];

        Assert.Contains("╭─ Bruiser ─", afterTheChoice);
    }

    [Fact]
    public void Run_RoundPlayed_PrintsPlayerScore()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6, points: 3)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("Your score: 3", screen);
    }

    [Fact]
    public void Run_RoundPlayed_PrintsEnemyScore()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 6, points: 4)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("Enemy score: 4", screen);
    }

    [Fact]
    public void Run_CriticalRound_PrintsCritical()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 3)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("Critical!", screen);
    }

    [Fact]
    public void Run_GameOver_PrintsFinalScore()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6, points: 3)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("Final score 3:0", screen);
    }

    [Fact]
    public void Run_Shootout_DoesNotAskForParameterAgain()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5), TestCards.Make("Second", danger: 6)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5), TestCards.Make("Other", danger: 4)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Equal(1, screen.Split("Enter parameter:").Length - 1);
    }

    [Fact]
    public void Run_Shootout_AnnouncesTheComparedParameter()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5), TestCards.Make("Second", danger: 6)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5), TestCards.Make("Other", danger: 4)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("Shootout on Danger", screen);
    }

    [Fact]
    public void Run_RoundPlayed_PrintsCardsLeftInThePlayerDeck()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6), TestCards.Make("Second")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5), TestCards.Make("Other")]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("Your cards left: 1", screen);
    }

    [Fact]
    public void Run_RoundPlayed_PrintsCardsLeftInTheEnemyDeck()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5), TestCards.Make("Other")]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("Enemy cards left: 1", screen);
    }

    [Fact]
    public void Run_RoundIsDraw_PrintsThePointsAtStake()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5, points: 3), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5, points: 2), TestCards.Make("Other")]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("Points at stake: 3", screen);
    }

    [Fact]
    public void Run_RoundIsDraw_PrintsTheEnemyPointsAtStake()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 5, points: 3), TestCards.Make("Other")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5, points: 2), TestCards.Make("Other")]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("Enemy points at stake: 2", screen);
    }

    [Fact]
    public void Run_PlayerTypesChampionAndCardNumber_ShowsThatCardInTheDuel()
    {
        var player = new Deck([TestCards.Make("Fila"), TestCards.Make("Second")]);
        var enemy = new Deck([TestCards.Make("Enemy")]);

        var screen = RunWithInput(new Game(player, enemy), "champion 2\ndanger");

        Assert.Contains("╭─ Second ─", screen);
    }

    [Fact]
    public void Run_PlayerHasSeveralCards_PrintsNumberedDeckList()
    {
        var player = new Deck([TestCards.Make("Fila"), TestCards.Make("Second"), TestCards.Make("Third")]);
        var enemy = new Deck([TestCards.Make("Enemy")]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("Deck:", screen);
        Assert.Contains("(1) Fila", screen);
        Assert.Contains("(2) Second", screen);
        Assert.Contains("(3) Third", screen);
    }

    [Fact]
    public void Run_PlayerHasCards_PrintsDeckListNextToTheCard()
    {
        var player = new Deck([TestCards.Make("Fila"), TestCards.Make("Second")]);
        var enemy = new Deck([TestCards.Make("Enemy")]);

        var screen = RunWithInput(new Game(player, enemy), "danger");
        var deckLine = screen.Split('\n').First(line => line.Contains("Deck:"));

        Assert.Contains("╭─ Fila ─", deckLine);
    }

    [Fact]
    public void Run_PlayerTypesChampion_ShowsChampionFirstInTheDeckList()
    {
        var player = new Deck([TestCards.Make("Fila"), TestCards.Make("Second"), TestCards.Make("Third")]);
        var enemy = new Deck([TestCards.Make("Enemy")]);

        var screen = RunWithInput(new Game(player, enemy), "champion 2\ndanger");

        Assert.Contains("(1) Second", screen);
        Assert.Contains("(2) Fila", screen);
    }

    [Fact]
    public void Run_PlayerTypesChampionTwice_PrintsMessageAndKeepsPlaying()
    {
        var player = new Deck([TestCards.Make("Fila"), TestCards.Make("Second", danger: 6), TestCards.Make("Third")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);

        var screen = RunWithInput(new Game(player, enemy), "champion 2\nchampion 3\ndanger");

        Assert.Contains("You already sent champion", screen);
        Assert.Contains("You win the round", screen);
    }

    [Fact]
    public void Run_PlayerTypesChampionZero_PrintsInvalidIndexAndKeepsPlaying()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6), TestCards.Make("Second")]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);

        var screen = RunWithInput(new Game(player, enemy), "champion 0\ndanger");

        Assert.Contains("invalid index", screen);
        Assert.Contains("You win the round", screen);
    }

    [Fact]
    public void Run_PlayerSendsChampion_TellsThatItCostOnePoint()
    {
        var player = new Deck([TestCards.Make("Fila"), TestCards.Make("Second")]);
        var enemy = new Deck([TestCards.Make("Enemy")]);

        var screen = RunWithInput(new Game(player, enemy), "champion 2\ndanger");

        Assert.Contains("Champion costs 1 point", screen);
    }

    // The enemy wins the first round on Danger, so the second round is its turn,
    // and the card it holds by then is strongest on Power.
    private static Game GameWithEnemyOnTurn()
    {
        var player = new Deck([TestCards.Make("Weak", danger: 1), TestCards.Make("Brawler", danger: 9)]);
        var enemy = new Deck([TestCards.Make("Bruiser", danger: 9), TestCards.Make("Thinker", power: 9)]);

        return new Game(player, enemy);
    }

    private static string RunWithInput(Game game, string input)
    {
        var output = new StringWriter();

        new ConsoleGame(game, new StringReader(input), output).Run();

        return output.ToString();
    }
}
