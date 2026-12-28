namespace Coraabia;

public class Card(string name, Dictionary<Parameter, int> stats, int points = 0, int winBonus = 0, int lossBonus = 0)
{
    public int Points { get; } = points;
    public string PointsToString => Points.ToString();
    public string Name { get; } = name;

    public int WinBonus { get; } = winBonus;

    public int LossBonus { get; } = lossBonus;
    public int GetStat(Parameter parameter) => stats.GetValueOrDefault(parameter, 0);

    public override string ToString()
    {
        string info = $"{Name} (Intellect {GetStat(Parameter.Intellect)}, Danger {GetStat(Parameter.Danger)}, Power {GetStat(Parameter.Power)}, Karma {GetStat(Parameter.Karma)}) {Points}";
        if (WinBonus > 0)
        {
            info += $" Win +{WinBonus}";
        }
        if (LossBonus > 0)
        {
            info += $" Loss +{LossBonus}";
        }
        return info;
    }

    public string StatsToString()
    {
        List<string> output = new List<string>();
        foreach (var (parameter,stat) in stats)
        {
            output.Add(parameter + ":" + stat);
        }
        
        return string.Join("\n", output);
    }

    public string BonusesToString()
    {
        List<string> output = new List<string>();
        if (WinBonus > 0)
        {
            output.Add($" Win +{WinBonus}");
        }
        if (LossBonus > 0)
        {
            output.Add($" Loss +{LossBonus}");
        }
        
        return string.Join("\n", output);
    }
    
    
}
