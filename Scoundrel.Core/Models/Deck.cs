namespace Scoundrel.Core;   
public class Deck
{
    private readonly List<Card> _cards;
    private static readonly Random rng = new();
    public int CardsRemaining => _cards.Count;

    public Deck(){
    _cards = new List<Card>();
    
    foreach (var suit in Enum.GetValues<Suit>())
        {
            foreach (var rank in Enum.GetValues<Rank>())
            {
                bool isRed = false, isFaceOrAce = false;
                if(suit == Suit.Diamonds || suit == Suit.Hearts) isRed = true;
                if(rank >= Rank.Jack) isFaceOrAce = true;

                if(isRed && isFaceOrAce) continue;
                
                _cards.Add(new Card(suit, rank));
            }
        }
    }

    public void Shuffle()
    {
        for (int i = _cards.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1); // Random index from 0 to i
            (_cards[i], _cards[j]) = (_cards[j], _cards[i]); // Swap
        }
    }

    public Card? Deal()
    {
        if(_cards.Count == 0) return null;
        
        var card = _cards[^1];
        _cards.RemoveAt(_cards.Count -1);
        return card;
    }

    public void AddBack(Card c)
    {
        _cards.Insert(0, c);
    }

}