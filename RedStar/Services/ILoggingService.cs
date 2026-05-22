using System.Collections.ObjectModel;
using RedStar.Models;

namespace RedStar.Services;

public interface ILoggingService
{
    ReadOnlyObservableCollection<LogEntry> Entries { get; }
    event EventHandler? EntriesChanged;
    void Log(LogLevel level, string source, string message);
    void Clear();
}
