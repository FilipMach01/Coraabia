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
}
