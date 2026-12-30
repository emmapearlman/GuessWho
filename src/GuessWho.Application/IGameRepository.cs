using GuessWho.Domain;
namespace GuessWho.Application;
public interface IGameRepository
{
    Task SaveAsync(Game game, CancellationToken cancellationToken = default);
    Task<Game?> GetAsync(Guid id, CancellationToken cancellationToken = default);
}
