namespace RedStar.Models;

public sealed class PerformanceMetric
{
    public required string Name { get; init; }
    public required double Value { get; init; }
    public double MaxValue { get; init; } = 100;
    public string Unit { get; init; } = "%";
}
