using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// Simple client-side session state for the signed-in registrant.
/// </summary>
public class SessionState
{
    public UserSession Current { get; private set; } = new();

    public event Action? OnChange;

    public void SignIn(string displayName, string email)
    {
        Current = new UserSession
        {
            DisplayName = displayName.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            SignedInAt = DateTime.UtcNow
        };
        Notify();
    }

    public void SignOut()
    {
        Current = new UserSession();
        Notify();
    }

    private void Notify() => OnChange?.Invoke();
}
