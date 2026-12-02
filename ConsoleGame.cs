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
    public void Run()
    {
        
        while (!game.IsOver)
        {
            textWriter.WriteLine(game.PlayerCard.ToString());
            if (game.IsPlayerTurn)
            {
                
                Parameter? parameter = ReadPlayerParameter();
                if (parameter == null) return;
                game.Play(parameter.Value);

            }
            else
            {
                Parameter enemyParameter = game.ChooseEnemyParameter();
                game.Play(enemyParameter);
            }

            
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