namespace Coraabia;

public class ConsoleGame(Game game, TextReader textReader, TextWriter textWriter)
{
    private Parameter? ReadPlayerParameter()
    {
        while (true)
        {
            textWriter.WriteLine("Enter parameter: ");
            string? input = textReader.ReadLine();
                
            if (input == null) return null;
            Parameter? inputParameter = ParameterParser.Parse(input);

            if (inputParameter == null)
            {
                textWriter.WriteLine("incorrect input");
                continue;
            }

            return inputParameter;

        }
    }

    private Parameter AnnounceEnemyParameter()
    {
        Parameter chosen = game.ChooseEnemyParameter();
        textWriter.WriteLine($"Enemy chooses {chosen}");
        return chosen;
    }
    public void Run()
    { 
        
        while (!game.IsOver)
        {
            textWriter.WriteLine(game.PlayerCard.ToString());
            Parameter? chosen = game.IsPlayerTurn ? ReadPlayerParameter() : AnnounceEnemyParameter();
            if (chosen == null) return;
            
            
            game.Play(chosen.Value);
        }

        string result = game.Result switch
        {
            Outcome.EnemyWins => "You lose",
            Outcome.PlayerWins => "You win",
            _ => "game not finished"
        };
        
        textWriter.WriteLine(result);  


    }
}