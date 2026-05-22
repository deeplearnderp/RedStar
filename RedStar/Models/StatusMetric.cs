namespace RedStar.Models;

public sealed class StatusMetric
{
    public required string Label { get; init; }
    public required string Value { get; init; }
    public string? Unit { get; init; }
    public string? Trend { get; init; }
    public bool IsHighlighted { get; init; }
}
