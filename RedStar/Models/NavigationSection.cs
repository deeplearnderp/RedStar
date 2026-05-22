namespace RedStar.Models;

public sealed class NavigationSection
{
    public required string Title { get; init; }
    public required IReadOnlyList<NavigationItem> Items { get; init; }
}
