using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RedStar.Models;
using RedStar.Services;

namespace RedStar.ViewModels;

public partial class NavigationViewModel : ObservableObject
{
    private readonly INavigationService _navigation;

    public NavigationViewModel(INavigationService navigation)
    {
        _navigation = navigation;
        Sections = BuildSections();
        SyncSelection(_navigation.CurrentRoute);
    }

    public ObservableCollection<NavigationSection> Sections { get; }

    [ObservableProperty]
    private string? _selectedRoute = "dashboard";

    [RelayCommand]
    private void Navigate(string? route)
    {
        if (string.IsNullOrWhiteSpace(route)) return;
        _navigation.NavigateTo(route);
        SelectedRoute = route;
    }

    public void SyncSelection(string route) => SelectedRoute = route;

    private static ObservableCollection<NavigationSection> BuildSections() =>
    [
        new NavigationSection
        {
            Title = "OVERVIEW",
            Items =
            [
                new NavigationItem { Route = "dashboard", Title = "Dashboard", IconGlyph = "◈" },
                new NavigationItem { Route = "map", Title = "Map", IconGlyph = "◫" }
            ]
        },
        new NavigationSection
        {
            Title = "NAVIGATION",
            Items =
            [
                new NavigationItem { Route = "navigation", Title = "Navigation", IconGlyph = "◎" },
                new NavigationItem { Route = "waypoints", Title = "Waypoints", IconGlyph = "◇" },
                new NavigationItem { Route = "routes", Title = "Routes", IconGlyph = "➜" }
            ]
        },
        new NavigationSection
        {
            Title = "SYSTEMS",
            Items =
            [
                new NavigationItem { Route = "dungeon", Title = "Dungeon Learning", IconGlyph = "▣" },
                new NavigationItem { Route = "vision", Title = "Vision", IconGlyph = "◉" },
                new NavigationItem { Route = "overlay", Title = "Overlay", IconGlyph = "▢" }
            ]
        },
        new NavigationSection
        {
            Title = "MONITOR",
            Items =
            [
                new NavigationItem { Route = "telemetry", Title = "Telemetry", IconGlyph = "◬" }
            ]
        },
        new NavigationSection
        {
            Title = "APPLICATION",
            Items =
            [
                new NavigationItem { Route = "settings", Title = "Settings", IconGlyph = "⚙" }
            ]
        }
    ];
}
