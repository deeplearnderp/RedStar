using CommunityToolkit.Mvvm.ComponentModel;
using RedStar.ViewModels;

namespace RedStar.Services;

public sealed class NavigationService : INavigationService
{
    private readonly Func<string, ObservableObject> _viewFactory;
    private ObservableObject? _currentViewModel;
    private string _currentRoute = "dashboard";

    public NavigationService(Func<string, ObservableObject> viewFactory)
    {
        _viewFactory = viewFactory;
        _currentViewModel = viewFactory("dashboard");
    }

    public ObservableObject? CurrentViewModel => _currentViewModel;
    public string CurrentRoute => _currentRoute;

    public event EventHandler? CurrentViewModelChanged;

    public void NavigateTo(string route)
    {
        if (string.Equals(_currentRoute, route, StringComparison.OrdinalIgnoreCase))
            return;

        _currentRoute = route;
        _currentViewModel = _viewFactory(route);
        CurrentViewModelChanged?.Invoke(this, EventArgs.Empty);
    }
}
