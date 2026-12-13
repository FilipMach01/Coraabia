namespace Coraabia;

public class CardLibrary
{
    private static Card CreateCard(string name, int danger, int intellect, int power, int karma, int points,
        int winBonus = 0, int lossBonus = 0)
    {
        return new Card(name, new Dictionary<Parameter, int>()
        {
            { Parameter.Danger, danger },
            { Parameter.Intellect, intellect },
            { Parameter.Power, power },
            { Parameter.Karma, karma }
        }, points, winBonus, lossBonus);
    }

    public static List<Card> Create()
    {
        List<Card> cards =
        [
            CreateCard("ddneg", 5, 2, 7, 3, 4, 2),
            CreateCard("Aldric", 5, 2, 7, 3, 5, lossBonus: 3),
            CreateCard("Brynna", 3, 5, 1, 2, 1),
            CreateCard("Caelum", 5, 1, 7, 5, 2, lossBonus: 2),
            CreateCard("Dorian", 3, 6, 8, 4, 3, 4),
            CreateCard("Elowen", 2, 1, 1, 2, 4),
            CreateCard("Fenris", 2, 1, 6, 4, 5, lossBonus: 1),
            CreateCard("Galdor", 1, 4, 3, 1, 1),
            CreateCard("Hestia", 4, 5, 5, 3, 2, 3, 4),
            CreateCard("Ilvane", 1, 9, 9, 2, 3),
            CreateCard("Jorund", 8, 5, 4, 5, 5, lossBonus: 2),
            CreateCard("Kaelith", 9, 3, 7, 3, 4, 1),
        ];
        return cards;
    }
}