using GuessWho.Domain;

namespace GuessWho.Application;

public sealed class GameApplicationService(
    IGameRepository repository,
    ICharacterSelector selector)
{
    public async Task<Game> CreateGameAsync(
        IReadOnlyList<Character> characters,
        string firstPlayer,
        string secondPlayer,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(characters);
        // Validate before invoking the selector or writing to the repository.
        if (characters.Count != 24 || characters.Select(c => c.Id).Distinct().Count() != 24)
            throw new ArgumentException("The game requires 24 unique characters.", nameof(characters));

        var firstMystery = selector.Select(characters);
        var secondMystery = selector.Select(characters);
        var game = Game.Create(characters, firstPlayer, secondPlayer,
            firstMystery.Id, secondMystery.Id);

        await repository.SaveAsync(game, cancellationToken);
        return game;
    }

    public async Task<Game> GetGameAsync(
        Guid gameId, CancellationToken cancellationToken = default)
        => await repository.GetAsync(gameId, cancellationToken)
           ?? throw new KeyNotFoundException($"Game '{gameId}' was not found.");

    public async Task<Game> ToggleEliminationAsync(
        Guid gameId, Guid playerId, Guid characterId,
        CancellationToken cancellationToken = default)
    {
        var game = await GetGameAsync(gameId, cancellationToken);
        game.ToggleElimination(playerId, characterId);
        await repository.SaveAsync(game, cancellationToken);
        return game;
    }

    public async Task<Game> EndTurnAsync(
        Guid gameId, Guid playerId,
        CancellationToken cancellationToken = default)
    {
        var game = await GetGameAsync(gameId, cancellationToken);
        game.EndTurn(playerId);
        await repository.SaveAsync(game, cancellationToken);
        return game;
    }

    public async Task<Game> CompleteHandoverAsync(
        Guid gameId, CancellationToken cancellationToken = default)
    {
        var game = await GetGameAsync(gameId, cancellationToken);
        game.CompleteHandover();
        await repository.SaveAsync(game, cancellationToken);
        return game;
    }

    public async Task<Game> SubmitGuessAsync(
        Guid gameId, Guid playerId, Guid characterId,
        CancellationToken cancellationToken = default)
    {
        var game = await GetGameAsync(gameId, cancellationToken);
        game.SubmitGuess(playerId, characterId);
        await repository.SaveAsync(game, cancellationToken);
        return game;
    }
}
