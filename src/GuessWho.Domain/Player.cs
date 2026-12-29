namespace GuessWho.Domain;

public sealed class Player
{
    private readonly HashSet<Guid> _eliminated = [];
    public Guid Id { get; }
    public string Name { get; }
    public Guid MysteryCharacterId { get; }
    public IReadOnlyCollection<Guid> EliminatedCharacterIds => _eliminated.ToArray();

    internal Player(string name, Guid mysteryCharacterId)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("A player name is required.", nameof(name));
        Id = Guid.NewGuid();
        Name = name.Trim();
        MysteryCharacterId = mysteryCharacterId;
    }

    internal void ToggleElimination(Guid characterId)
    {
        if (!_eliminated.Add(characterId)) _eliminated.Remove(characterId);
    }
}
