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
                    if (number <= game.PlayerCount)
                    {
                        Card champion = game.GetPlayerCard(number);
                        if (!game.SentChampion)
                        {
                            game.SendChampion(champion);
                            textWriter.WriteLine(PlayerScreen(game.PlayerCard));
                        }
                        else
                        {
                            textWriter.WriteLine("You already sent champion");
                        }
                    }
                    else
                    {
                        textWriter.WriteLine("invalid index");
                    }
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

    private string DeckToString()
    {
        List<string> output = ["Deck:"];
        for (int i = 1; i <= game.PlayerCount; i++)
        {
            output.Add($"-({i}) {game.GetPlayerCard(i)}");
        }

        return string.Join("\n", output);
    }

    private Parameter AnnounceEnemyParameter()
    {
        Parameter chosen = game.ChooseEnemyParameter();
        textWriter.WriteLine($"Enemy chooses {chosen}");
        return chosen;
    }

    string CardBox(Card card)
    {
        string cardBox = Box.Draw(card.StatsToString(), card.Name);

        string cardBonusesBox = Box.Draw(card.BonusesToString(), "Bonuses");
        string cardPointsBox = Box.Draw(card.PointsToString, "Points");
        string cardToStringBonusAndPoints = cardPointsBox;

        if (!string.IsNullOrEmpty(card.BonusesToString()))
        {
            cardToStringBonusAndPoints = string.Join("\n", cardBonusesBox, cardPointsBox);
        }

        return SideBySideBonuses();

        string SideBySideBonuses()
        {
            string[] cardToString = [cardBox, cardToStringBonusAndPoints];

            string sideBySideBonuses = Layout.SideBySide(cardToString);

            return sideBySideBonuses;
        }
    }

    private string PlayerScreen(Card playerCard) => Layout.SideBySide([CardBox(playerCard), DeckToString()]);

    public void Run()
    {
        while (!game.IsOver)
        {
            Card enemyCard = game.EnemyCard;
            Card playerCard = game.PlayerCard;

            string playerScreen = PlayerScreen(playerCard);
            string enemyCardBox = CardBox(enemyCard);

            textWriter.WriteLine(playerScreen);

            if (game.ShootoutParameter is not null)
            {
                textWriter.WriteLine($"Shootout on {game.ShootoutParameter.Value}");
            }

            Parameter? chosen = game.ShootoutParameter ??
                                (game.IsPlayerTurn ? ReadPlayerParameter() : AnnounceEnemyParameter());
            if (chosen == null) return;

            textWriter.WriteLine(enemyCardBox);
            Outcome outcome = game.Play(chosen.Value);

            string roundResult = outcome switch
            {
                Outcome.EnemyWins => "You lose the round",
                Outcome.PlayerWins => "You win the round",
                _ => "the round is draw"
            };

            if (game.LastRoundWasCritical)
            {
                textWriter.WriteLine("Critical!");
            }

            textWriter.WriteLine(roundResult);
            if (game.PlayerCarry > 0)
            {
                textWriter.WriteLine($"Points at stake: {game.PlayerCarry}");
            }

            if (game.EnemyCarry > 0)
            {
                textWriter.WriteLine($"Enemy points at stake: {game.EnemyCarry}");
            }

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