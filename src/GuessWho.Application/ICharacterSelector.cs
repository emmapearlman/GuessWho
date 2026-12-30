using GuessWho.Domain;
namespace GuessWho.Application;
public interface ICharacterSelector
{
    Character Select(IReadOnlyList<Character> characters);
}
