using CommunityToolkit.Mvvm.ComponentModel;

namespace RedStar.ViewModels;

public partial class PlaceholderViewModel : ObservableObject
{
    public PlaceholderViewModel(string title)
    {
        Title = title;
    }

    public string Title { get; }

    public string Message =>
        $"{Title} module will be implemented in a future phase. The shell navigation and layout are ready.";
}
