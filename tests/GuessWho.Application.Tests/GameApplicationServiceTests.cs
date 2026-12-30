using GuessWho.Application;
using GuessWho.Domain;
using NSubstitute;
using NUnit.Framework;

namespace GuessWho.Application.Tests;

[TestFixture]
public class GameApplicationServiceTests
{
    private IGameRepository _repository = null!;
    private ICharacterSelector _selector = null!;
    private GameApplicationService _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = Substitute.For<IGameRepository>();
        _selector = Substitute.For<ICharacterSelector>();
        _sut = new GameApplicationService(_repository, _selector);
    }

    private static Character[] CreateRoster() => Enumerable.Range(1, 24)
        .Select(i => Character.Create($"Character {i}", new CharacterAttributes("Brown", "Blue", false, false, false)))
        .ToArray();

    private static Game CreateGame()
    {
        var roster = CreateRoster();
        return Game.Create(roster, "One", "Two", roster[0].Id, roster[1].Id);
    }

    [Test]
    public async Task CreateGame_SelectsTwoMysteriesAndPersistsGame()
    {
        var roster = CreateRoster();
        _selector.Select(Arg.Any<IReadOnlyList<Character>>()).Returns(roster[0], roster[1]);
        var game = await _sut.CreateGameAsync(roster, "Alice", "Bob");
        Assert.Multiple(() =>
        {
            Assert.That(game.PlayerOne.MysteryCharacterId, Is.EqualTo(roster[0].Id));
            Assert.That(game.PlayerTwo.MysteryCharacterId, Is.EqualTo(roster[1].Id));
            Assert.That(game.PlayerOne.Name, Is.EqualTo("Alice"));
            Assert.That(game.PlayerTwo.Name, Is.EqualTo("Bob"));
        });
        await _repository.Received(1).SaveAsync(game, Arg.Any<CancellationToken>());
        _selector.Received(2).Select(Arg.Any<IReadOnlyList<Character>>());
    }

    [Test]
    public void CreateGame_InvalidRoster_DoesNotPersist()
    {
        var roster = CreateRoster()[..23];
        Assert.ThrowsAsync<ArgumentException>(async () => await _sut.CreateGameAsync(roster, "Alice", "Bob"));
        _ = _repository.DidNotReceive().SaveAsync(Arg.Any<Game>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GetGame_ReturnsStoredGame()
    {
        var game = CreateGame();
        _repository.GetAsync(game.Id, Arg.Any<CancellationToken>()).Returns(game);
        var actual = await _sut.GetGameAsync(game.Id);
        Assert.That(actual, Is.SameAs(game));
    }

    [Test]
    public void GetGame_WhenMissing_ThrowsKeyNotFoundException()
    {
        Assert.ThrowsAsync<KeyNotFoundException>(async () => await _sut.GetGameAsync(Guid.NewGuid()));
    }

    [Test]
    public async Task ToggleElimination_UpdatesCurrentPlayerAndPersists()
    {
        var game = CreateGame();
        var characterId = game.Characters.First().Id;
        _repository.GetAsync(game.Id, Arg.Any<CancellationToken>()).Returns(game);
        var result = await _sut.ToggleEliminationAsync(game.Id, game.PlayerOne.Id, characterId);
        Assert.That(result.PlayerOne.EliminatedCharacterIds, Does.Contain(characterId));
        Assert.That(result.PlayerTwo.EliminatedCharacterIds, Is.Empty);
        await _repository.Received(1).SaveAsync(game, Arg.Any<CancellationToken>());
    }

    [Test]
    public void ToggleElimination_OutOfTurn_DoesNotPersist()
    {
        var game = CreateGame();
        _repository.GetAsync(game.Id, Arg.Any<CancellationToken>()).Returns(game);
        Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await _sut.ToggleEliminationAsync(game.Id, game.PlayerTwo.Id, game.Characters.First().Id));
        _ = _repository.DidNotReceive().SaveAsync(Arg.Any<Game>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task EndTurn_SetsHandoverAndPersists()
    {
        var game = CreateGame();
        _repository.GetAsync(game.Id, Arg.Any<CancellationToken>()).Returns(game);
        await _sut.EndTurnAsync(game.Id, game.PlayerOne.Id);
        Assert.That(game.Phase, Is.EqualTo(TurnPhase.AwaitingHandover));
        await _repository.Received(1).SaveAsync(game, Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task CompleteHandover_ChangesPlayerAndPersists()
    {
        var game = CreateGame();
        game.EndTurn(game.PlayerOne.Id);
        _repository.GetAsync(game.Id, Arg.Any<CancellationToken>()).Returns(game);
        await _sut.CompleteHandoverAsync(game.Id);
        Assert.That(game.CurrentPlayerId, Is.EqualTo(game.PlayerTwo.Id));
        await _repository.Received(1).SaveAsync(game, Arg.Any<CancellationToken>());
    }

    [TestCase(true)]
    [TestCase(false)]
    public async Task SubmitGuess_CompletesGameAndPersists(bool correct)
    {
        var game = CreateGame();
        _repository.GetAsync(game.Id, Arg.Any<CancellationToken>()).Returns(game);
        var guessId = correct ? game.PlayerTwo.MysteryCharacterId : game.PlayerOne.MysteryCharacterId;
        await _sut.SubmitGuessAsync(game.Id, game.PlayerOne.Id, guessId);
        Assert.That(game.Status, Is.EqualTo(GameStatus.Completed));
        Assert.That(game.WinnerId, Is.EqualTo(correct ? game.PlayerOne.Id : game.PlayerTwo.Id));
        await _repository.Received(1).SaveAsync(game, Arg.Any<CancellationToken>());
    }
}
