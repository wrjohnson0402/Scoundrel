using Scoundrel.Core;

var deck = new Deck();
Console.WriteLine($"Cards in deck: {deck.CardsRemaining}");

deck.Shuffle();
Console.WriteLine("\nShuffled cards:");

for (int i = 0; i < 10; i++) // Just print first 10 to verify shuffle
{
    var card = deck.Deal();
    if (card != null)
    {
        Console.WriteLine($"{card.Rank} of {card.Suit} :: Value = {card.Value} and type is {card.Type}");
    }
}