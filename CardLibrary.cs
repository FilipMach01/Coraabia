namespace Coraabia;

public class CardLibrary
{
    private static Card CreateCard(string name, int danger, int intellect, int power, int points)
    {
        return new Card(name, new Dictionary<Parameter, int>()
        {
            { Parameter.Danger, danger },
            { Parameter.Intellect, intellect },
            { Parameter.Power, power }
        },points);
    }
    public static List<Card> Create()
    {
        List<Card> cards =
        [
            CreateCard("ddneg", 5, 2, 7,4),
            CreateCard("Aldric", 5, 2, 7,5),
            CreateCard("Brynna", 3, 5, 1,1),
            CreateCard("Caelum", 5, 1, 7,2),
            CreateCard("Dorian", 3, 6, 8,3),
            CreateCard("Elowen", 2, 1, 1,4),
            CreateCard("Fenris", 2, 1, 6,5),
            CreateCard("Galdor", 1, 4, 3,1),
            CreateCard("Hestia", 4, 5, 5,2),
            CreateCard("Ilvane", 1, 9, 9,3),
            CreateCard("Jorund", 8, 5, 4,5),
            CreateCard("Kaelith", 9, 3, 7,4),
        ];
        return cards;
    }
    
}