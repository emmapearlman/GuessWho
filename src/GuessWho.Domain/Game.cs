namespace GuessWho.Domain;

public enum GameStatus { InProgress, Completed }
public enum TurnPhase { Playing, AwaitingHandover, Completed }

public sealed class Game
{
    private readonly Dictionary<Guid, Character> _characters;
    public Guid Id { get; } = Guid.NewGuid();
    public Player PlayerOne { get; }
    public Player PlayerTwo { get; }
    public Guid CurrentPlayerId { get; private set; }
    public Guid? WinnerId { get; private set; }
    public GameStatus Status { get; private set; } = GameStatus.InProgress;
    public TurnPhase Phase { get; private set; } = TurnPhase.Playing;
    public int TurnNumber { get; private set; } = 1;
    public IReadOnlyCollection<Character> Characters => _characters.Values.ToArray();

    private Game(IReadOnlyCollection<Character> characters, string firstName, string secondName,
        Guid firstMysteryId, Guid secondMysteryId)
    {
        _characters = characters.ToDictionary(c => c.Id);
        PlayerOne = new Player(firstName, firstMysteryId);
        PlayerTwo = new Player(secondName, secondMysteryId);
        CurrentPlayerId = PlayerOne.Id;
    }

    public static Game Create(IEnumerable<Character> characters, string firstName, string secondName,
        Guid firstMysteryId, Guid secondMysteryId)
    {
        ArgumentNullException.ThrowIfNull(characters);
        var roster = characters.ToArray();
        if (roster.Length != 24 || roster.Select(c => c.Id).Distinct().Count() != 24)
            throw new ArgumentException("The game requires 24 unique characters.", nameof(characters));
        if (!roster.Any(c => c.Id == firstMysteryId) || !roster.Any(c => c.Id == secondMysteryId))
            throw new ArgumentException("Mystery characters must belong to the board.");
        return new Game(roster, firstName, secondName, firstMysteryId, secondMysteryId);
    }

    public void ToggleElimination(Guid playerId, Guid characterId)
    {
        var player = RequireActivePlayer(playerId);
        if (!_characters.ContainsKey(characterId))
        {
            throw new ArgumentException("Unknown character.", nameof(characterId));
        }

        player.ToggleElimination(characterId);
    }

    public void EndTurn(Guid playerId)
    {
        RequireActivePlayer(playerId);
        Phase = TurnPhase.AwaitingHandover;
    }

    public void CompleteHandover()
    {
        if (Status != GameStatus.InProgress || Phase != TurnPhase.AwaitingHandover)
            throw new InvalidOperationException("No handover is pending.");
        CurrentPlayerId = CurrentPlayerId == PlayerOne.Id ? PlayerTwo.Id : PlayerOne.Id;
        TurnNumber++;
        Phase = TurnPhase.Playing;
    }

    public bool SubmitGuess(Guid playerId, Guid characterId)
    {
        var player = RequireActivePlayer(playerId);
        if (!_characters.ContainsKey(characterId)) throw new ArgumentException("Unknown character.", nameof(characterId));
        var opponent = player.Id == PlayerOne.Id ? PlayerTwo : PlayerOne;
        bool correct = characterId == opponent.MysteryCharacterId;
        WinnerId = correct ? player.Id : opponent.Id;
        Status = GameStatus.Completed;
        Phase = TurnPhase.Completed;
        return correct;
    }

    private Player RequireActivePlayer(Guid playerId)
    {
        if (Status != GameStatus.InProgress || Phase != TurnPhase.Playing)
            throw new InvalidOperationException("The game is not accepting moves.");
        if (CurrentPlayerId != playerId) throw new InvalidOperationException("It is not this player's turn.");
        return PlayerOne.Id == playerId ? PlayerOne : PlayerTwo;
    }
}
