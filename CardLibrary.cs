namespace Coraabia;

public class CardLibrary
{
    private static Card CreateCard(string name, int danger, int intellect, int power)
    {
        return new Card(name, new Dictionary<Parameter, int>()
        {
            { Parameter.Danger, danger },
            { Parameter.Intellect, intellect },
            { Parameter.Power, power }
        });
    }
    public static List<Card> Create()
    {
        List<Card> cards =
        [
            CreateCard("ddneg", 5, 2, 7),
            CreateCard("Aldric", 5, 2, 7),
            CreateCard("Brynna", 3, 5, 1),
            CreateCard("Caelum", 5, 1, 7),
            CreateCard("Dorian", 3, 6, 8),
            CreateCard("Elowen", 2, 1, 1),
            CreateCard("Fenris", 2, 1, 6),
            CreateCard("Galdor", 1, 4, 3),
            CreateCard("Hestia", 4, 5, 5),
            CreateCard("Ilvane", 1, 9, 9),
            CreateCard("Jorund", 8, 5, 4),
            CreateCard("Kaelith", 9, 3, 7),
        ];
        return cards;
    }
    
}