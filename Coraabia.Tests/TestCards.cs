namespace Coraabia.Tests;

public static class TestCards
{
    public static Card Make(string name, int danger = 0, int intellect = 0, int power = 0, int points = 0, int winBonus = 0, int lossBonus = 0) =>
        new(name, new Dictionary<Parameter, int>
        {
            [Parameter.Danger] = danger,
            [Parameter.Intellect] = intellect,
            [Parameter.Power] = power
        }, points, winBonus, lossBonus);
}
