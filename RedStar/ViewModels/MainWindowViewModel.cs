using CommunityToolkit.Mvvm.ComponentModel;
using RedStar.Services;

namespace RedStar.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    public MainWindowViewModel(
        TopBarViewModel topBar,
        NavigationViewModel navigation,
        TelemetryPanelViewModel telemetry,
        ConsoleViewModel console,
        INavigationService navigationService)
    {
        TopBar = topBar;
        Navigation = navigation;
        Telemetry = telemetry;
        Console = console;
        _navigationService = navigationService;
        _navigationService.CurrentViewModelChanged += OnCurrentViewChanged;
        CurrentContent = _navigationService.CurrentViewModel;
    }

    private readonly INavigationService _navigationService;

    public TopBarViewModel TopBar { get; }
    public NavigationViewModel Navigation { get; }
    public TelemetryPanelViewModel Telemetry { get; }
    public ConsoleViewModel Console { get; }

    [ObservableProperty]
    private object? _currentContent;

    private void OnCurrentViewChanged(object? sender, EventArgs e)
    {
        CurrentContent = _navigationService.CurrentViewModel;
        Navigation.SyncSelection(_navigationService.CurrentRoute);
    }
}
