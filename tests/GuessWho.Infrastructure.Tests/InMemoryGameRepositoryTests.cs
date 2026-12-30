using GuessWho.Domain;
using GuessWho.Infrastructure;
using NUnit.Framework;

namespace GuessWho.Infrastructure.Tests;

[TestFixture]
public class InMemoryGameRepositoryTests
{
    private static Game NewGame()
    {
        var roster = Enumerable.Range(1, 24)
            .Select(i => Character.Create($"Character {i}", new CharacterAttributes("Brown", "Blue", false, false, false)))
            .ToArray();
        return Game.Create(roster, "One", "Two", roster[0].Id, roster[1].Id);
    }

    [Test]
    public async Task SaveThenGet_ReturnsSameGame()
    {
        var sut = new InMemoryGameRepository();
        var game = NewGame();
        await sut.SaveAsync(game);
        Assert.That(await sut.GetAsync(game.Id), Is.SameAs(game));
    }

    [Test]
    public async Task Get_WhenMissing_ReturnsNull()
    {
        var sut = new InMemoryGameRepository();
        Assert.That(await sut.GetAsync(Guid.NewGuid()), Is.Null);
    }

    [Test]
    public async Task SaveAgain_ReplacesExistingEntry()
    {
        var sut = new InMemoryGameRepository();
        var game = NewGame();
        await sut.SaveAsync(game);
        game.EndTurn(game.PlayerOne.Id);
        await sut.SaveAsync(game);
        Assert.That((await sut.GetAsync(game.Id))!.Phase, Is.EqualTo(TurnPhase.AwaitingHandover));
    }

    [Test]
    public void Save_WhenCancelled_Throws()
    {
        var sut = new InMemoryGameRepository();
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        Assert.ThrowsAsync<OperationCanceledException>(async () => await sut.SaveAsync(NewGame(), cts.Token));
    }

    [Test]
    public async Task SeparateRepositories_DoNotShareGames()
    {
        var first = new InMemoryGameRepository();
        var second = new InMemoryGameRepository();
        var game = NewGame();
        await first.SaveAsync(game);
        Assert.That(await second.GetAsync(game.Id), Is.Null);
    }
}
