namespace Scoundrel.Core;
public class GameService
{
    private GameState _state;
    private List<Card> _dealtCards;

    public GameState State => _state;
    public bool CanPlayCard => _state.CardsPlayedThisTurn < 3 && !_state.GameOver;
    public bool CanSkipRoom => !_state.SkippedLastRoom && (_state.CardsPlayedThisTurn == 0 || _state.CardsPlayedThisTurn >= 3);


    public void StartNewGame()
    {
        _state = new GameState();
        _state.Deck.Shuffle();
        DealToBoard(); // Fill the initial 4-card board
    }

    // Deal cards from the deck into any open board slots
    private void DealToBoard()
    {
        _dealtCards = new List<Card>();
        while (_state.HasOpenSlot)
        {
            var card = _state.Deck.Deal();
            if (card == null) break; // Deck is empty
            _dealtCards.Add(card);
            _state.Board.Add(card);
        }
    }

    // The player clicks a card on the board — this is the main entry point
    public void PlayCard(Card card)
    {
        if (_state.GameOver) return;
        if (!_state.Board.Contains(card)) return; // Safety check

        

        switch (card.Type)
        {
            case CardType.Potion:
                ApplyPotion(card);
                break;
            case CardType.Weapon:
                EquipWeapon(card);
                break;
            case CardType.Monster:
                FightMonster(card);
                break;
        }

        // After playing, remove the card and refill the board
        _state.Board.Remove(card);
        _state.CardsPlayedThisTurn++;
        if(_state.CardsPlayedThisTurn == 3)
        {
            _state.CardsPlayedThisTurn = 0;
            _state.SkippedLastRoom = false;
            DealToBoard();
        }
        
        CheckGameOver();
    }

    private void FightMonster(Card monster)
    {
        bool canUseWeapon = _state.EquippedWeapon != null &&
                        (_state.EquippedWeapon.LastMonsterKilled == null ||
                         monster.Value <= _state.EquippedWeapon.LastMonsterKilled);
        if (canUseWeapon)
        {
            int damage = monster.Value - _state.EquippedWeapon!.Value;
            if (damage > 0) _state.HeroHealth -= damage;
            _state.EquippedWeapon.LastMonsterKilled = monster.Value;
        }
        else _state.HeroHealth -= monster.Value;

    }

    
    public bool CanUseWeaponOn(Card monster)
    {
    if (monster.Type != CardType.Monster) return false;
    if (_state.EquippedWeapon == null) return false;
    if (_state.EquippedWeapon.LastMonsterKilled == null) return true;

    return monster.Value <= _state.EquippedWeapon.LastMonsterKilled;
    }
    
    private void ApplyPotion(Card card)
    {
        // Heal, but cap at 20
        _state.HeroHealth = Math.Min(20, _state.HeroHealth + card.Value);
    }

    private void EquipWeapon(Card card)
    {
        card.LastMonsterKilled = null;
        _state.EquippedWeapon = card;
    }

    public void skipRoom()
    {
        if (!CanSkipRoom) return; // Use the property we defined earlier
    
        // Put all cards from the board back to the bottom of the deck
        foreach (var card in _state.Board.ToList())
        {
            _state.Deck.AddBack(card);
        }
    
        _state.Board.Clear();
        _state.SkippedLastRoom = true;
        _state.CardsPlayedThisTurn = 0;
    
        DealToBoard();
    }
    

    private void CheckGameOver()
    {
        if (_state.HeroHealth <= 0)
        {
            _state.GameOver = true;
            _state.PlayerWon = false;
        }
        // You win if the deck is empty and the board is cleared
        else if (_state.Deck.CardsRemaining == 0 && _state.Board.Count == 0)
        {
            _state.GameOver = true;
            _state.PlayerWon = true;
        }
    }
}