using Xunit;

namespace Coraabia.Tests;

public class ConsoleGameTests
{
    [Fact]
    public void Run_EnemyHasNoCards_PrintsYouWin()
    {
        var player = new Deck([TestCards.Make("Fila")]);
        var enemy = new Deck([]);
        var output = new StringWriter();
        var consoleGame = new ConsoleGame(new Game(player, enemy), new StringReader(""), output);

        consoleGame.Run();

        Assert.Contains("You win", output.ToString());
    }

    [Fact]
    public void Run_GameInProgress_PrintsPlayerCard()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);

        var screen = RunWithInput(new Game(player, enemy), "danger");

        Assert.Contains("Fila (Intellect 0, Danger 6, Power 0)", screen);
    }

    [Fact]
    public void Run_ValidInput_PlaysRoundWithThatParameter()
    {
        var player = new Deck([TestCards.Make("Fila", danger: 6)]);
        var enemy = new Deck([TestCards.Make("Enemy", danger: 5)]);
        var game = new Game(player, enemy);

        RunWithInput(game, "danger");

        Assert.Equal(2, game.PlayerCount);
    }

    private static string RunWithInput(Game game, string input)
    {
        var output = new StringWriter();

        new ConsoleGame(game, new StringReader(input), output).Run();

        return output.ToString();
    }
}
