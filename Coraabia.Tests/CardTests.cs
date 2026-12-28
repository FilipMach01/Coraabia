using Xunit;

namespace Coraabia.Tests;

public class CardTests
{
    [Fact]
    public void Name_CardCreatedWithName_ReturnsThatName()
    {
        var card = new Card("Fila", new Dictionary<Parameter, int>());

        Assert.Equal("Fila", card.Name);
    }

    [Fact]
    public void GetStat_StatProvided_ReturnsItsValue()
    {
        var stats = new Dictionary<Parameter, int> { [Parameter.Danger] = 5 };
        var card = new Card("Fila", stats);

        Assert.Equal(5, card.GetStat(Parameter.Danger));
    }

    [Fact]
    public void ToString_Card_ListsNameStatsAndPoints()
    {
        var stats = new Dictionary<Parameter, int>
        {
            [Parameter.Intellect] = 3,
            [Parameter.Danger] = 5,
            [Parameter.Power] = 7
        };
        var card = new Card("Fila", stats, points: 2);

        var text = card.ToString();

        Assert.Equal("Fila (Intellect 3, Danger 5, Power 7, Karma 0) 2", text);
    }

    [Fact]
    public void StatsToString_CardWithPoints_EndsWithPointsRow()
    {
        var stats = new Dictionary<Parameter, int> { [Parameter.Danger] = 5 };
        var card = new Card("Fila", stats, points: 2);

        var text = card.StatsToString();

        Assert.Equal("Danger:5\nPoints:2", text);
    }

    [Fact]
    public void GetStat_StatNotProvided_ReturnsZero()
    {
        var card = new Card("Fila", new Dictionary<Parameter, int>());

        var value = card.GetStat(Parameter.Power);

        Assert.Equal(0, value);
    }

    [Fact]
    public void ToString_CardWithWinBonus_ShowsTheBonus()
    {
        var card = new Card("Fila", new Dictionary<Parameter, int>(), points: 2, winBonus: 3);

        var text = card.ToString();

        Assert.Equal("Fila (Intellect 0, Danger 0, Power 0, Karma 0) 2 Win +3", text);
    }

    [Fact]
    public void ToString_CardWithLossBonus_ShowsTheBonus()
    {
        var card = new Card("Fila", new Dictionary<Parameter, int>(), points: 2, lossBonus: 3);

        var text = card.ToString();

        Assert.Equal("Fila (Intellect 0, Danger 0, Power 0, Karma 0) 2 Loss +3", text);
    }

    [Fact]
    public void Points_CardCreatedWithPoints_ReturnsThem()
    {
        var card = new Card("Fila", new Dictionary<Parameter, int>(), points: 3);

        Assert.Equal(3, card.Points);
    }
}
