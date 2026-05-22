using RedStar.Models;

namespace RedStar.Services;

public sealed class SessionService : ISessionService
{
    private ProfileItem? _selectedProfile;
    private bool _isRunning;

    public SessionService()
    {
        Profiles =
        [
            new ProfileItem { Id = "default", DisplayName = "Default Profile", CharacterClass = "—" },
            new ProfileItem { Id = "sorc", DisplayName = "Sorcerer — Mapping", CharacterClass = "Sorcerer" },
            new ProfileItem { Id = "barb", DisplayName = "Barbarian — Speed", CharacterClass = "Barbarian" }
        ];
        _selectedProfile = Profiles[0];
    }

    public IReadOnlyList<ProfileItem> Profiles { get; }

    public ProfileItem? SelectedProfile
    {
        get => _selectedProfile;
        set
        {
            if (_selectedProfile == value) return;
            _selectedProfile = value;
            SessionStateChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool IsRunning
    {
        get => _isRunning;
        set
        {
            if (_isRunning == value) return;
            _isRunning = value;
            SessionStateChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? SessionStateChanged;
}
