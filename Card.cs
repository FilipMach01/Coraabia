namespace Coraabia;

public class Card(string name, Dictionary<Parameter, int> stats, int points = 0)
{
    public int Points { get; } = points;
    public string Name { get; } = name;
    public int GetStat(Parameter parameter) => stats.GetValueOrDefault(parameter, 0);

    public override string ToString()
    {
        return $"{Name} (Intellect {GetStat(Parameter.Intellect)}, Danger {GetStat(Parameter.Danger)}, Power {GetStat(Parameter.Power)}, Karma {GetStat(Parameter.Karma)}) {Points}";
    }
}
