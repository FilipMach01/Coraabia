namespace Coraabia;

public class ConsoleGame(Game game, TextReader textReader, TextWriter textWriter)
{
    public void Run()
    {
        while (game.IsOver)
        {
            textWriter.WriteLine("Enter parameter: ");
            string? input = textReader.ReadLine();
            if (input != null && ParameterParser.Parse(input) != null)
            {
                break;
            }

            textWriter.WriteLine("incorrect input");
        }
        
        textWriter.WriteLine(game.PlayerCard.ToString());
    }
}