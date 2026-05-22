using System.Collections.ObjectModel;
using RedStar.Models;

namespace RedStar.Services;

public sealed class LoggingService : ILoggingService
{
    private const int MaxEntries = 500;
    private readonly ObservableCollection<LogEntry> _entries = new();

    public LoggingService()
    {
        Entries = new ReadOnlyObservableCollection<LogEntry>(_entries);
        SeedInitialLogs();
    }

    public ReadOnlyObservableCollection<LogEntry> Entries { get; }
    public event EventHandler? EntriesChanged;

    public void Log(LogLevel level, string source, string message)
    {
        App.Current.Dispatcher.Invoke(() =>
        {
            _entries.Add(new LogEntry
            {
                Timestamp = DateTime.Now,
                Level = level,
                Source = source,
                Message = message
            });

            while (_entries.Count > MaxEntries)
                _entries.RemoveAt(0);

            EntriesChanged?.Invoke(this, EventArgs.Empty);
        });
    }

    public void Clear()
    {
        App.Current.Dispatcher.Invoke(() =>
        {
            _entries.Clear();
            EntriesChanged?.Invoke(this, EventArgs.Empty);
        });
    }

    private void SeedInitialLogs()
    {
        Log(LogLevel.Info, "System", "RedStar control center initialized");
        Log(LogLevel.Info, "Telemetry", "Mock telemetry provider online");
        Log(LogLevel.Debug, "Navigation", "Route engine standby — GUI-only mode");
        Log(LogLevel.Warning, "Vision", "Game capture not connected (expected in GUI phase)");
    }
}
