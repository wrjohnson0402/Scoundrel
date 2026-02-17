namespace Scoundrel.Core;
public enum Suit
{
    Hearts,
    Diamonds,
    Clubs,
    Spades
}

public enum Rank
{
    Two = 2, Three = 3, Four = 4, Five = 5, Six = 6, Seven = 7, 
    Eight = 8, Nine = 9, Ten = 10, Jack = 11, Queen = 12, King = 13, Ace = 14
}

public enum CardType
{
    Monster, Weapon, Potion
}

public class Card
{
    public Suit Suit { get; }
    public Rank Rank { get; }
    public CardType Type { get; }
    public int Value => (int)Rank;
    public int? LastMonsterKilled {get; set;} = null;

    public Card (Suit suit, Rank rank)
    {
        Suit = suit;
        Rank = rank;
        Type = DetermineType(suit, rank);
    }

    private static CardType DetermineType(Suit suit, Rank rank)
    {
        if(suit == Suit.Clubs || suit == Suit.Spades)
        {
            return CardType.Monster;
        }
        else if(suit == Suit.Diamonds)
        {
            return CardType.Weapon;
        }
        else
            return CardType.Potion;
    }
    
}