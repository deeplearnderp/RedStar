namespace RedStar.Models;

public sealed class ActivityItem
{
    public required DateTime Timestamp { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public string? Category { get; init; }
}
