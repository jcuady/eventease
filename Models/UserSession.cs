namespace EventEase.Models;

public class UserSession
{
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime SignedInAt { get; set; }
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(Email);
}
