namespace RedStar.Models;

public sealed class LogEntry
{
    public required DateTime Timestamp { get; init; }
    public required LogLevel Level { get; init; }
    public required string Source { get; init; }
    public required string Message { get; init; }

    public string FormattedLine =>
        $"[{Timestamp:HH:mm:ss.fff}] [{Level,-7}] [{Source}] {Message}";
}
