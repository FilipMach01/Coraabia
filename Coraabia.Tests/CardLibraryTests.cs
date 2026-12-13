using Xunit;

namespace Coraabia.Tests;

public class CardLibraryTests
{
    [Fact]
    public void Create_FirstCard_HasPoints()
    {
        var cards = CardLibrary.Create();

        Assert.NotEqual(0, cards[0].Points);
    }

    [Fact]
    public void Create_Library_HasAtLeastOneCardWithWinBonus()
    {
        var cards = CardLibrary.Create();

        Assert.Contains(cards, card => card.WinBonus > 0);
    }

    [Fact]
    public void Create_Library_HasAtLeastOneCardWithLossBonus()
    {
        var cards = CardLibrary.Create();

        Assert.Contains(cards, card => card.LossBonus > 0);
    }
}
