namespace Coraabia;

public class Game(Deck player, Deck enemy)
{
    public Card PlayerCard => player.TopCard;
    public int PlayerScore { get; private set; }
    public int PlayerCount => player.Count;
    public Card EnemyCard => enemy.TopCard;
    public int EnemyScore { get; private set; }
    public int EnemyCount => enemy.Count;
    public int DumpCount => _dump.Count;

    public IReadOnlyList<Card> Dump => _dump;

    private readonly List<Card> _dump = [];

    public int PlayerCarry => _playerCarry;
    
    private int _playerCarry;

    public int EnemyCarry => _enemyCarry;
    private int _enemyCarry;

    public Parameter? ShootoutParameter { get; private set; }

    public bool IsOver => player.Count == 0 || enemy.Count == 0;

    private Outcome _lastWinner = Outcome.PlayerWins;

    public bool LastRoundWasCritical { get; private set; }

    public bool IsPlayerTurn => _lastWinner == Outcome.PlayerWins;
    
    public bool SentChampion{ get; private set; }
    public int ChampionCost{ get; private set; }
    

    public Card GetPlayerCard(int index) => player.GetCard(index - 1);

    public void SendChampion(Card champion)
    {
        if (SentChampion)
        {
            throw new InvalidOperationException("You already sent champion");
        }
        SentChampion = true;
        player.ReplaceTop(champion);
        PlayerScore--;
        ChampionCost++;
    }
    

    private void ResetCarry()
    {
        _playerCarry = 0;
        _enemyCarry = 0;
    }

    private int WithCritical(int points, int winnerStat, int loserStat)
    {
        LastRoundWasCritical = winnerStat >= loserStat * 2;
        return LastRoundWasCritical ? points * 2 : points;
    }

    public Parameter ChooseEnemyParameter() =>
        Enum.GetValues<Parameter>().MaxBy(parameter => EnemyCard.GetStat(parameter));

    public static Game Create(List<Card> cards)
    {
        Deck cardsDeck = new Deck(cards);
        cardsDeck.Shuffle();
        (Deck playerDeck, Deck enemyDeck) = cardsDeck.Deal();
        var game = new Game(playerDeck, enemyDeck);
        game._lastWinner = Random.Shared.Next(2) == 0 ? Outcome.PlayerWins : Outcome.EnemyWins;
        return game;
    }

    public Outcome? Result => IsOver
        ? PlayerScore.CompareTo(EnemyScore) switch
        {
            < 0 => Outcome.EnemyWins,
            0 => Outcome.Draw,
            > 0 => Outcome.PlayerWins
        }
        : null;

    public Outcome Play(Parameter parameter)
    {
        if (IsOver)
        {
            throw new InvalidOperationException("The game is over.");
        }

        

        LastRoundWasCritical = false;
        ShootoutParameter = null;
        SentChampion = false;

        Card playerCard = player.Draw();
        Card enemyCard = enemy.Draw();
        var playerStat = playerCard.GetStat(parameter);
        _dump.Add(playerCard);
        var enemyStat = enemyCard.GetStat(parameter);
        _dump.Add(enemyCard);
        var outcome = playerStat.CompareTo(enemyStat) switch
        {
            < 0 => Outcome.EnemyWins,
            0 => Outcome.Draw,
            > 0 => Outcome.PlayerWins
        };

        _playerCarry += playerCard.Points;
        _enemyCarry += enemyCard.Points;

        _lastWinner = outcome == Outcome.Draw ? _lastWinner : outcome;

        switch (outcome)
        {
            case Outcome.PlayerWins:
                PlayerScore += WithCritical(_playerCarry, playerStat, enemyStat) + playerCard.WinBonus;
                EnemyScore += enemyCard.LossBonus;
                ResetCarry();
                break;
            case Outcome.EnemyWins:
                EnemyScore += WithCritical(_enemyCarry, enemyStat, playerStat) + enemyCard.WinBonus;
                PlayerScore += playerCard.LossBonus;
                ResetCarry();
                break;
            case Outcome.Draw:
                if (IsOver)
                {
                    if (PlayerCount > 0)
                    {
                        PlayerScore += _playerCarry;
                    }
                    else if (EnemyCount > 0)
                    {
                        EnemyScore += _enemyCarry;
                    }
                }

                if (!IsOver)
                {
                    ShootoutParameter = parameter;
                }

                break;
        }

        return outcome;
    }
}