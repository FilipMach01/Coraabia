namespace Coraabia;
using TUI;

public class ConsoleGame(Game game, TextReader textReader, TextWriter textWriter)
{
    private Parameter? ReadPlayerParameter()
    {
        while (true)
        {
            textWriter.WriteLine("Enter parameter: ");
            string? input = textReader.ReadLine();

            if (input == null) return null;
            if (input.StartsWith("champion"))
            {
                string[] inputSplit = input.Split(" ");
                if (inputSplit.Length > 1 && int.TryParse(inputSplit[1], out int number))
                {
                    Card champion = game.GetPlayerCard(number);
                    game.SendChampion(champion);
                }
                else
                {
                    textWriter.WriteLine("incorrect input");
                }
                continue;
                
            }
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
            textWriter.WriteLine(Box.Draw(game.PlayerCard.StatsToString(), game.PlayerCard.Name));
            if (game.ShootoutParameter is not null)
            {
                textWriter.WriteLine($"Shootout on {game.ShootoutParameter.Value}");
            }
            Parameter? chosen = game.ShootoutParameter ??
                                (game.IsPlayerTurn ? ReadPlayerParameter() : AnnounceEnemyParameter());
            if (chosen == null) return;

            string enemyCard = game.EnemyCard.ToString();
            Outcome outcome = game.Play(chosen.Value);

            string roundResult = outcome switch
            {
                Outcome.EnemyWins => "You lose the round",
                Outcome.PlayerWins => "You win the round",
                _ => "the round is draw"
            };
            textWriter.WriteLine(enemyCard);
            if (game.LastRoundWasCritical)
            {
                textWriter.WriteLine("Critical!");
            }

            textWriter.WriteLine(roundResult);
            if (game.PlayerCarry > 0){textWriter.WriteLine($"Points at stake: {game.PlayerCarry}"); }
            if (game.EnemyCarry > 0){textWriter.WriteLine($"Enemy points at stake: {game.EnemyCarry}"); }
            textWriter.WriteLine($"Your score: {game.PlayerScore}");
            textWriter.WriteLine($"Enemy score: {game.EnemyScore}");
            textWriter.WriteLine($"Your cards left: {game.PlayerCount}");
            textWriter.WriteLine($"Enemy cards left: {game.EnemyCount}");
            textWriter.WriteLine("-----------------------");
        }

        string result = game.Result switch
        {
            Outcome.EnemyWins => "You lose",
            Outcome.PlayerWins => "You win",
            Outcome.Draw => "You draw",
            _ => "game not finished"
        };

        textWriter.WriteLine(result);
        textWriter.WriteLine($"Final score {game.PlayerScore}:{game.EnemyScore}");
    }
}