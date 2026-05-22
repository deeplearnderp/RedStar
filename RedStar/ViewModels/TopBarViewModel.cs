using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RedStar.Models;
using RedStar.Services;

namespace RedStar.ViewModels;

public partial class TopBarViewModel : ObservableObject
{
    private readonly ISessionService _session;
    private readonly ITelemetryService _telemetry;
    private readonly ILoggingService _logging;

    public TopBarViewModel(ISessionService session, ITelemetryService telemetry, ILoggingService logging)
    {
        _session = session;
        _telemetry = telemetry;
        _logging = logging;
        _session.SessionStateChanged += (_, _) => Refresh();
        _telemetry.TelemetryUpdated += (_, _) => Refresh();
        Refresh();
    }

    public IReadOnlyList<ProfileItem> Profiles => _session.Profiles;

    [ObservableProperty]
    private ProfileItem? _selectedProfile;

    [ObservableProperty]
    private bool _isRunning;

    [ObservableProperty]
    private bool _canStart = true;

    [ObservableProperty]
    private bool _canStop;

    [ObservableProperty]
    private ConnectionState _connectionState;

    [ObservableProperty]
    private string _connectionLabel = "Offline";

    [ObservableProperty]
    private string _fpsDisplay = "— FPS";

    [ObservableProperty]
    private string _frameTimeDisplay = "— ms";

    [ObservableProperty]
    private string _statusSummary = "GUI-only mode";

    partial void OnSelectedProfileChanged(ProfileItem? value)
    {
        _session.SelectedProfile = value;
    }

    [RelayCommand]
    private void Start()
    {
        if (_session.IsRunning) return;
        _session.IsRunning = true;
        _telemetry.Start();
        _logging.Log(LogLevel.Info, "Session", $"Started session — {_session.SelectedProfile?.DisplayName ?? "Unknown"}");
        Refresh();
    }

    [RelayCommand]
    private void Stop()
    {
        if (!_session.IsRunning) return;
        _session.IsRunning = false;
        _telemetry.Stop();
        _logging.Log(LogLevel.Info, "Session", "Session stopped");
        Refresh();
    }

    [RelayCommand]
    private void OpenSettings()
    {
        _logging.Log(LogLevel.Debug, "UI", "Settings requested (not implemented in GUI phase)");
    }

    private void Refresh()
    {
        SelectedProfile = _session.SelectedProfile;
        IsRunning = _session.IsRunning;
        CanStart = !IsRunning;
        CanStop = IsRunning;
        ConnectionState = _telemetry.ConnectionState;
        ConnectionLabel = ConnectionState switch
        {
            ConnectionState.Connected => "Connected",
            ConnectionState.Connecting => "Connecting…",
            ConnectionState.Degraded => "Degraded",
            _ => "Offline"
        };
        FpsDisplay = IsRunning ? $"{_telemetry.Fps:F0} FPS" : "— FPS";
        FrameTimeDisplay = IsRunning ? $"{_telemetry.FrameTimeMs:F1} ms" : "— ms";
        StatusSummary = IsRunning ? "Navigation active (mock)" : "GUI-only mode";
    }
}
