using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using RedStar.Models;
using RedStar.Services;

namespace RedStar.ViewModels;

public partial class TelemetryPanelViewModel : ObservableObject
{
    private readonly ITelemetryService _telemetry;
    private readonly ILoggingService _logging;

    public TelemetryPanelViewModel(ITelemetryService telemetry, ILoggingService logging)
    {
        _telemetry = telemetry;
        _logging = logging;
        _telemetry.TelemetryUpdated += (_, _) => Refresh();
        _logging.EntriesChanged += (_, _) => Refresh();
        Refresh();
    }

    [ObservableProperty]
    private ObservableCollection<LogEntry> _recentLogs = [];

    [ObservableProperty]
    private ObservableCollection<DiagnosticStatus> _diagnostics = [];

    [ObservableProperty]
    private ObservableCollection<PerformanceMetric> _performanceMetrics = [];

    [ObservableProperty]
    private string _currentRoute = "—";

    [ObservableProperty]
    private string _currentWaypoint = "—";

    [ObservableProperty]
    private double _routeProgress;

    [ObservableProperty]
    private double _overallConfidence;

    private void Refresh()
    {
        Diagnostics = new ObservableCollection<DiagnosticStatus>(_telemetry.Diagnostics);
        PerformanceMetrics = new ObservableCollection<PerformanceMetric>(_telemetry.PerformanceMetrics);
        CurrentRoute = _telemetry.CurrentRouteName;
        CurrentWaypoint = _telemetry.CurrentWaypoint;
        RouteProgress = _telemetry.RouteProgress * 100;
        OverallConfidence = Diagnostics.Count > 0
            ? Diagnostics.Average(d => d.Confidence) * 100
            : 0;

        var entries = _logging.Entries;
        var start = Math.Max(0, entries.Count - 12);
        RecentLogs = new ObservableCollection<LogEntry>(
            entries.Skip(start).Reverse());
    }
}
