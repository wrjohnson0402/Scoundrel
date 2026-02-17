namespace Scoundrel.Core;
public class GameState
{
    public int HeroHealth { get; set; } = 20;   // Starting health
    public Card? EquippedWeapon { get; set;}    // Currently equipped weapon (if any)
    public List<Card> Board { get; set; } = new(); // The 4 face-up cards
    public int CardsPlayedThisTurn { get; set; } = 0;
    public bool SkippedLastRoom { get; set; } = false;
    public Deck Deck { get; set; } = new();
    public bool GameOver { get; set; }
    public bool PlayerWon { get; set; }

    // Helper to check if the board has room for more cards
    public bool HasOpenSlot => Board.Count < 4;
}