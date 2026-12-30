using System.Security.Cryptography;
using GuessWho.Application;
using GuessWho.Domain;

namespace GuessWho.Infrastructure;

public interface IRandomIndexProvider
{
    int Next(int exclusiveUpperBound);
}

public sealed class CryptoRandomIndexProvider : IRandomIndexProvider
{
    public int Next(int exclusiveUpperBound)
    {
        if (exclusiveUpperBound <= 0) throw new ArgumentOutOfRangeException(nameof(exclusiveUpperBound));
        return RandomNumberGenerator.GetInt32(exclusiveUpperBound);
    }
}

public sealed class RandomCharacterSelector(IRandomIndexProvider random) : ICharacterSelector
{
    public Character Select(IReadOnlyList<Character> characters)
    {
        ArgumentNullException.ThrowIfNull(characters);
        if (characters.Count == 0) throw new ArgumentException("The roster must not be empty.", nameof(characters));
        int index = random.Next(characters.Count);
        if (index < 0 || index >= characters.Count)
            throw new InvalidOperationException("Random provider returned an invalid index.");
        return characters[index];
    }
}
