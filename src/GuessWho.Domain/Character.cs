namespace GuessWho.Domain;

public sealed record Character(Guid Id, string Name, CharacterAttributes Attributes)
{
    public static Character Create(string name, CharacterAttributes attributes)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("A character name is required.", nameof(name));
        ArgumentNullException.ThrowIfNull(attributes);
        return new Character(Guid.NewGuid(), name.Trim(), attributes);
    }
}

public sealed record CharacterAttributes(string HairColour, string EyeColour, bool HasGlasses, bool HasBeard, bool HasHat);
