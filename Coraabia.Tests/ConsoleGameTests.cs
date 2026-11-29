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
}
