using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using RedStar.Models;
using RedStar.Services;

namespace RedStar.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly ITelemetryService _telemetry;

    public DashboardViewModel(ITelemetryService telemetry)
    {
        _telemetry = telemetry;
        _telemetry.TelemetryUpdated += (_, _) => Refresh();
        Refresh();
    }

    public string Title => "Dashboard";
    public string Subtitle => "Operational overview — navigation & mapping control center";

    [ObservableProperty]
    private ObservableCollection<StatusMetric> _statusCards = [];

    [ObservableProperty]
    private ObservableCollection<StatusMetric> _runtimeStats = [];

    [ObservableProperty]
    private ObservableCollection<ActivityItem> _activityFeed = [];

    [ObservableProperty]
    private string _mapStatus = "Awaiting session";

    [ObservableProperty]
    private string _coordinates = "X: —  Y: —";

    [ObservableProperty]
    private double _routeProgress;

    private void Refresh()
    {
        StatusCards =
        [
            new StatusMetric { Label = "Connection", Value = _telemetry.ConnectionState.ToString(), IsHighlighted = true },
            new StatusMetric { Label = "FPS", Value = _telemetry.Fps > 0 ? $"{_telemetry.Fps:F0}" : "—", Unit = "fps" },
            new StatusMetric { Label = "Route", Value = _telemetry.CurrentRouteName },
            new StatusMetric { Label = "Waypoint", Value = _telemetry.CurrentWaypoint }
        ];

        RuntimeStats = new ObservableCollection<StatusMetric>(_telemetry.RuntimeMetrics);
        ActivityFeed = new ObservableCollection<ActivityItem>(_telemetry.RecentActivity);
        RouteProgress = _telemetry.RouteProgress * 100;
        MapStatus = _telemetry.Fps > 0 ? "Live tactical view (mock)" : "Awaiting session — press Start";
        Coordinates = _telemetry.Fps > 0
            ? $"X: {1200 + _telemetry.RouteProgress * 400:F0}  Y: {800 + _telemetry.RouteProgress * 200:F0}"
            : "X: —  Y: —";
    }
}
