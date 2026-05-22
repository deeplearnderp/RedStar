namespace RedStar.Models;

public sealed class ProfileItem
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public string? CharacterClass { get; init; }
}
