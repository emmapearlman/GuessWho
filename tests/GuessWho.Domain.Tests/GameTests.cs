using GuessWho.Domain;
using NUnit.Framework;

namespace GuessWho.Domain.Tests;

[TestFixture]
public class GameTests
{
    private static Character[] Roster() => Enumerable.Range(1, 24)
        .Select(i => Character.Create($"Character {i}", new CharacterAttributes("Brown", "Blue", false, false, false)))
        .ToArray();

    private static Game NewGame()
    {
        var roster = Roster();
        return Game.Create(roster, "Player 1", "Player 2", roster[0].Id, roster[1].Id);
    }

    [Test]
    public void Create_StartsWithTwoPlayersAndPlayerOneTurn()
    {
        var game = NewGame();
        Assert.Multiple(() =>
        {
            Assert.That(game.Characters, Has.Count.EqualTo(24));
            Assert.That(game.CurrentPlayerId, Is.EqualTo(game.PlayerOne.Id));
            Assert.That(game.Status, Is.EqualTo(GameStatus.InProgress));
            Assert.That(game.TurnNumber, Is.EqualTo(1));
        });
    }

    [Test]
    public void Create_RejectsIncompleteBoard()
    {
        var roster = Roster()[..23];
        Assert.Throws<ArgumentException>(() => Game.Create(roster, "A", "B", roster[0].Id, roster[1].Id));
    }

    [Test]
    public void Elimination_CanBeToggledAndIsPrivateToPlayer()
    {
        var game = NewGame();
        var id = game.Characters.First().Id;
        game.ToggleElimination(game.PlayerOne.Id, id);
        Assert.That(game.PlayerOne.EliminatedCharacterIds, Does.Contain(id));
        Assert.That(game.PlayerTwo.EliminatedCharacterIds, Is.Empty);
        game.ToggleElimination(game.PlayerOne.Id, id);
        Assert.That(game.PlayerOne.EliminatedCharacterIds, Is.Empty);
    }

    [Test]
    public void EndTurn_RequiresHandoverBeforeNextPlayerActs()
    {
        var game = NewGame();
        game.EndTurn(game.PlayerOne.Id);
        Assert.That(game.Phase, Is.EqualTo(TurnPhase.AwaitingHandover));
        Assert.Throws<InvalidOperationException>(() => game.EndTurn(game.PlayerOne.Id));
        game.CompleteHandover();
        Assert.That(game.CurrentPlayerId, Is.EqualTo(game.PlayerTwo.Id));
        Assert.That(game.TurnNumber, Is.EqualTo(2));
    }

    [Test]
    public void GuessCorrectly_AwardsCurrentPlayerVictory()
    {
        var game = NewGame();
        Assert.That(game.SubmitGuess(game.PlayerOne.Id, game.PlayerTwo.MysteryCharacterId), Is.True);
        Assert.That(game.WinnerId, Is.EqualTo(game.PlayerOne.Id));
        Assert.That(game.Status, Is.EqualTo(GameStatus.Completed));
        Assert.Throws<InvalidOperationException>(() => game.EndTurn(game.PlayerOne.Id));
    }

    [Test]
    public void GuessIncorrectly_AwardsOpponentVictory()
    {
        var game = NewGame();
        Assert.That(game.SubmitGuess(game.PlayerOne.Id, game.PlayerOne.MysteryCharacterId), Is.False);
        Assert.That(game.WinnerId, Is.EqualTo(game.PlayerTwo.Id));
    }

    [Test]
    public void OutOfTurnMove_IsRejected()
    {
        var game = NewGame();
        Assert.Throws<InvalidOperationException>(() => game.EndTurn(game.PlayerTwo.Id));
    }
}
