using GuessWho.Domain;
using GuessWho.Infrastructure;
using NSubstitute;
using NUnit.Framework;

namespace GuessWho.Infrastructure.Tests;

[TestFixture]
public class RandomCharacterSelectorTests
{
    private static Character[] Roster() => Enumerable.Range(1, 24)
        .Select(i => Character.Create($"Character {i}", new CharacterAttributes("Brown", "Blue", false, false, false)))
        .ToArray();

    [TestCase(0)]
    [TestCase(12)]
    [TestCase(23)]
    public void Select_UsesIndexFromRandomProvider(int index)
    {
        var random = Substitute.For<IRandomIndexProvider>();
        random.Next(24).Returns(index);
        var roster = Roster();
        var sut = new RandomCharacterSelector(random);
        Assert.That(sut.Select(roster), Is.SameAs(roster[index]));
        random.Received(1).Next(24);
    }

    [Test]
    public void Select_EmptyRoster_ThrowsWithoutCallingRandom()
    {
        var random = Substitute.For<IRandomIndexProvider>();
        var sut = new RandomCharacterSelector(random);
        Assert.Throws<ArgumentException>(() => sut.Select([]));
        random.DidNotReceiveWithAnyArgs().Next(default);
    }

    [Test]
    public void Select_NullRoster_Throws()
    {
        var sut = new RandomCharacterSelector(Substitute.For<IRandomIndexProvider>());
        Assert.Throws<ArgumentNullException>(() => sut.Select(null!));
    }

    [TestCase(-1)]
    [TestCase(24)]
    public void Select_InvalidIndex_Throws(int index)
    {
        var random = Substitute.For<IRandomIndexProvider>();
        random.Next(24).Returns(index);
        Assert.Throws<InvalidOperationException>(() => new RandomCharacterSelector(random).Select(Roster()));
    }

    [Test]
    public void CryptoProvider_AlwaysReturnsIndexWithinBounds()
    {
        var random = new CryptoRandomIndexProvider();
        for (int i = 0; i < 100; i++)
            Assert.That(random.Next(24), Is.InRange(0, 23));
    }

    [Test]
    public void CryptoProvider_RejectsInvalidUpperBound()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CryptoRandomIndexProvider().Next(0));
    }
}
