using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RedStar.Models;
using RedStar.Services;

namespace RedStar.ViewModels;

public partial class ConsoleViewModel : ObservableObject
{
    private readonly ILoggingService _logging;

    public ConsoleViewModel(ILoggingService logging)
    {
        _logging = logging;
        Entries = _logging.Entries;
        _logging.EntriesChanged += (_, _) => UpdateCount();
    }

    public ILoggingService Logging => _logging;
    public ReadOnlyObservableCollection<LogEntry> Entries { get; }

    [ObservableProperty]
    private bool _autoScroll = true;

    [ObservableProperty]
    private bool _isPaused;

    [ObservableProperty]
    private int _entryCount;

    [RelayCommand]
    private void Clear()
    {
        _logging.Clear();
        _logging.Log(LogLevel.Info, "Console", "Log buffer cleared");
        UpdateCount();
    }

    [RelayCommand]
    private void TogglePause()
    {
        IsPaused = !IsPaused;
        AutoScroll = !IsPaused;
    }

    public void UpdateCount() => EntryCount = Entries.Count;
}
