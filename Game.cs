namespace Coraabia;

public class Game(Deck player, Deck enemy)
{
    
    public Card PlayerCard => player.TopCard;
    public int PlayerScore { get; private set; } = 0;
    public int PlayerCount => player.Count;
    public Card EnemyCard => enemy.TopCard;

    public int EnemyScore { get; private set; } = 0;
    public int EnemyCount => enemy.Count;

    public bool IsOver => player.Count == 0 || enemy.Count == 0;

    private Outcome _lastWinner = Outcome.PlayerWins;

    private int _playerCarry = 0;

    private int _enemyCarry = 0;
    public bool IsPlayerTurn => _lastWinner == Outcome.PlayerWins;

    public Parameter ChooseEnemyParameter() =>
        Enum.GetValues<Parameter>().MaxBy(parameter => EnemyCard.GetStat(parameter));

    public static Game Create(List<Card> cards)
    {
        Deck cardsDeck = new Deck(cards);
        cardsDeck.Shuffle();
        (Deck playerDeck, Deck enemyDeck) = cardsDeck.Deal();
        return new Game(playerDeck, enemyDeck);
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
        if (IsOver) { throw new InvalidOperationException("The game is over."); }
        Card playerCard = player.Draw();
        Card enemyCard = enemy.Draw();
        var playerStat = playerCard.GetStat(parameter);
        var enemyStat = enemyCard.GetStat(parameter);

        var outcome = playerStat.CompareTo(enemyStat) switch
        {
            < 0 => Outcome.EnemyWins,
            0 => Outcome.Draw,
            > 0 => Outcome.PlayerWins
        };
        
        _lastWinner = outcome == Outcome.Draw ? _lastWinner : outcome;
        var winner = outcome switch
        {
            Outcome.EnemyWins => enemy,
            Outcome.PlayerWins => player,
            _ => null
        };

        if (winner != null)
        {
            if (winner == player)
            {
                PlayerScore += playerCard.Points;
            }
            else
            {
                EnemyScore += enemyCard.Points;
            }
        }
        
        return outcome;
    }

    
}