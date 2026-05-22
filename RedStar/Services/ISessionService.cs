using RedStar.Models;

namespace RedStar.Services;

public interface ISessionService
{
    IReadOnlyList<ProfileItem> Profiles { get; }
    ProfileItem? SelectedProfile { get; set; }
    bool IsRunning { get; set; }
    event EventHandler? SessionStateChanged;
}
