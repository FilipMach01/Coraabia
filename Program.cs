using System.Text;

namespace Coraabia;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Coraabia");
        Game game = Game.Create(CardLibrary.Create());
        new ConsoleGame(game, Console.In, Console.Out).Run();
        
    }
}