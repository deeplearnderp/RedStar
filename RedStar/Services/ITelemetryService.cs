using RedStar.Models;

namespace RedStar.Services;

public interface ITelemetryService
{
    ConnectionState ConnectionState { get; }
    double Fps { get; }
    double FrameTimeMs { get; }
    string CurrentRouteName { get; }
    string CurrentWaypoint { get; }
    double RouteProgress { get; }
    IReadOnlyList<DiagnosticStatus> Diagnostics { get; }
    IReadOnlyList<PerformanceMetric> PerformanceMetrics { get; }
    IReadOnlyList<StatusMetric> RuntimeMetrics { get; }
    IReadOnlyList<ActivityItem> RecentActivity { get; }

    event EventHandler? TelemetryUpdated;
    void Start();
    void Stop();
}
