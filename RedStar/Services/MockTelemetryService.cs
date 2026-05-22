using System.Windows.Threading;
using RedStar.Models;

namespace RedStar.Services;

public sealed class MockTelemetryService : ITelemetryService, IDisposable
{
    private readonly ILoggingService _logging;
    private readonly DispatcherTimer _timer;
    private readonly Random _random = new();
    private readonly List<DiagnosticStatus> _diagnostics;
    private readonly List<PerformanceMetric> _performance;
    private readonly List<StatusMetric> _runtime;
    private readonly List<ActivityItem> _activity;
    private ConnectionState _connectionState = ConnectionState.Disconnected;
    private double _fps;
    private double _frameTimeMs;
    private string _currentRoute = "—";
    private string _currentWaypoint = "—";
    private double _routeProgress;
    private int _tick;

    public MockTelemetryService(ILoggingService logging)
    {
        _logging = logging;
        _diagnostics =
        [
            new DiagnosticStatus { Name = "Screen Detection", Status = "Standby", Confidence = 0, IsHealthy = false },
            new DiagnosticStatus { Name = "Minimap Localization", Status = "Standby", Confidence = 0, IsHealthy = false },
            new DiagnosticStatus { Name = "Player Position", Status = "Standby", Confidence = 0, IsHealthy = false },
            new DiagnosticStatus { Name = "Path Planner", Status = "Ready", Confidence = 1, IsHealthy = true }
        ];

        _performance =
        [
            new PerformanceMetric { Name = "CPU", Value = 12, MaxValue = 100, Unit = "%" },
            new PerformanceMetric { Name = "Memory", Value = 340, MaxValue = 1024, Unit = "MB" },
            new PerformanceMetric { Name = "Vision Pipeline", Value = 0, MaxValue = 100, Unit = "%" },
            new PerformanceMetric { Name = "Nav Tick", Value = 0, MaxValue = 60, Unit = "Hz" }
        ];

        _runtime =
        [
            new StatusMetric { Label = "Uptime", Value = "00:00:00", IsHighlighted = false },
            new StatusMetric { Label = "Session", Value = "Idle", IsHighlighted = true },
            new StatusMetric { Label = "Waypoints", Value = "0", Unit = "active" },
            new StatusMetric { Label = "Routes", Value = "0", Unit = "loaded" }
        ];

        _activity = [];

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(800) };
        _timer.Tick += OnTick;
    }

    public ConnectionState ConnectionState => _connectionState;
    public double Fps => _fps;
    public double FrameTimeMs => _frameTimeMs;
    public string CurrentRouteName => _currentRoute;
    public string CurrentWaypoint => _currentWaypoint;
    public double RouteProgress => _routeProgress;
    public IReadOnlyList<DiagnosticStatus> Diagnostics => _diagnostics;
    public IReadOnlyList<PerformanceMetric> PerformanceMetrics => _performance;
    public IReadOnlyList<StatusMetric> RuntimeMetrics => _runtime;
    public IReadOnlyList<ActivityItem> RecentActivity => _activity;

    public event EventHandler? TelemetryUpdated;

    public void Start()
    {
        if (_timer.IsEnabled) return;
        _tick = 0;
        _timer.Start();
        _logging.Log(LogLevel.Info, "Telemetry", "Mock telemetry stream started");
    }

    public void Stop()
    {
        if (!_timer.IsEnabled) return;
        _timer.Stop();
        ResetToIdle();
        _logging.Log(LogLevel.Info, "Telemetry", "Mock telemetry stream stopped");
        TelemetryUpdated?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose() => _timer.Stop();

    private void OnTick(object? sender, EventArgs e)
    {
        _tick++;
        SimulateSession();
        TelemetryUpdated?.Invoke(this, EventArgs.Empty);
    }

    private void SimulateSession()
    {
        if (_tick < 3)
        {
            _connectionState = ConnectionState.Connecting;
            UpdateDiagnostics("Initializing", 0.2, false);
            return;
        }

        _connectionState = _tick % 40 < 38 ? ConnectionState.Connected : ConnectionState.Degraded;
        _fps = 58 + _random.NextDouble() * 8;
        _frameTimeMs = 1000.0 / _fps + (_random.NextDouble() - 0.5);
        _currentRoute = "Fractured Peaks — Circuit A";
        _currentWaypoint = $"WP-{(_tick % 12) + 1:D2}";
        _routeProgress = (_tick % 100) / 100.0;

        UpdateDiagnostics("Tracking", 0.78 + _random.NextDouble() * 0.18, true);
        UpdatePerformance();
        UpdateRuntime();
        MaybeAddActivity();
    }

    private void UpdateDiagnostics(string status, double baseConfidence, bool healthy)
    {
        var names = new[] { "Screen Detection", "Minimap Localization", "Player Position", "Path Planner" };
        for (var i = 0; i < _diagnostics.Count; i++)
        {
            var jitter = (_random.NextDouble() - 0.5) * 0.08;
            var confidence = Math.Clamp(baseConfidence + jitter - (i * 0.02), 0, 1);
            _diagnostics[i] = new DiagnosticStatus
            {
                Name = names[i],
                Status = i == 3 ? "Active" : status,
                Confidence = confidence,
                IsHealthy = healthy || i == 3
            };
        }
    }

    private void UpdatePerformance()
    {
        _performance[0] = new PerformanceMetric { Name = "CPU", Value = 18 + _random.Next(25), MaxValue = 100, Unit = "%" };
        _performance[1] = new PerformanceMetric { Name = "Memory", Value = 380 + _random.Next(80), MaxValue = 1024, Unit = "MB" };
        _performance[2] = new PerformanceMetric { Name = "Vision Pipeline", Value = 55 + _random.Next(35), MaxValue = 100, Unit = "%" };
        _performance[3] = new PerformanceMetric { Name = "Nav Tick", Value = 28 + _random.Next(8), MaxValue = 60, Unit = "Hz" };
    }

    private void UpdateRuntime()
    {
        var uptime = TimeSpan.FromSeconds(_tick * 0.8);
        _runtime[0] = new StatusMetric { Label = "Uptime", Value = uptime.ToString(@"hh\:mm\:ss") };
        _runtime[1] = new StatusMetric { Label = "Session", Value = "Active", IsHighlighted = true };
        _runtime[2] = new StatusMetric { Label = "Waypoints", Value = $"{12 + _tick % 5}", Unit = "active" };
        _runtime[3] = new StatusMetric { Label = "Routes", Value = "3", Unit = "loaded" };
    }

    private void MaybeAddActivity()
    {
        if (_tick % 5 != 0) return;

        var events = new[]
        {
            ("Waypoint reached", "Advanced to next route node"),
            ("Localization", "Minimap match confidence stable"),
            ("Route", "Recomputed segment ETA"),
            ("Vision", "Frame buffer synchronized"),
            ("Overlay", "HUD alignment within tolerance")
        };

        var pick = events[_random.Next(events.Length)];
        _activity.Insert(0, new ActivityItem
        {
            Timestamp = DateTime.Now,
            Title = pick.Item1,
            Description = pick.Item2,
            Category = "Nav"
        });

        while (_activity.Count > 30)
            _activity.RemoveAt(_activity.Count - 1);

        if (_tick % 10 == 0)
            _logging.Log(LogLevel.Debug, "Navigation", pick.Item2);
    }

    private void ResetToIdle()
    {
        _connectionState = ConnectionState.Disconnected;
        _fps = 0;
        _frameTimeMs = 0;
        _currentRoute = "—";
        _currentWaypoint = "—";
        _routeProgress = 0;
        UpdateDiagnostics("Standby", 0, false);
        _performance[0] = new PerformanceMetric { Name = "CPU", Value = 8, MaxValue = 100, Unit = "%" };
        _performance[1] = new PerformanceMetric { Name = "Memory", Value = 320, MaxValue = 1024, Unit = "MB" };
        _performance[2] = new PerformanceMetric { Name = "Vision Pipeline", Value = 0, MaxValue = 100, Unit = "%" };
        _performance[3] = new PerformanceMetric { Name = "Nav Tick", Value = 0, MaxValue = 60, Unit = "Hz" };
        _runtime[0] = new StatusMetric { Label = "Uptime", Value = "00:00:00" };
        _runtime[1] = new StatusMetric { Label = "Session", Value = "Idle", IsHighlighted = true };
        _activity.Clear();
    }
}
