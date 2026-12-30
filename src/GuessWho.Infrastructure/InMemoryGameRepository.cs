using System.Collections.Concurrent;
using GuessWho.Application;
using GuessWho.Domain;

namespace GuessWho.Infrastructure;

/// <summary>Process-local repository for MVP use. Objects are stored by reference.</summary>
public sealed class InMemoryGameRepository : IGameRepository
{
    private readonly ConcurrentDictionary<Guid, Game> _games = new();

    public Task SaveAsync(Game game, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(game);
        _games[game.Id] = game;
        return Task.CompletedTask;
    }

    public Task<Game?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _games.TryGetValue(id, out var game);
        return Task.FromResult(game);
    }
}
