namespace RedStar.Models;

public sealed class DiagnosticStatus
{
    public required string Name { get; init; }
    public required string Status { get; init; }
    public double Confidence { get; init; }
    public bool IsHealthy { get; init; }
}
