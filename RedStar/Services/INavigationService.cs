using CommunityToolkit.Mvvm.ComponentModel;

namespace RedStar.Services;

public interface INavigationService
{
    ObservableObject? CurrentViewModel { get; }
    string CurrentRoute { get; }
    event EventHandler? CurrentViewModelChanged;
    void NavigateTo(string route);
}
