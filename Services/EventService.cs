using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// In-memory event catalog + attendance tracker.
/// </summary>
public class EventService
{
    private readonly List<EventItem> _events =
    [
        new()
        {
            Id = 1,
            Title = "Community Tech Meetup",
            Description = "Lightning talks on Blazor, APIs, and cloud.",
            Date = DateTime.Today.AddDays(10),
            Location = "Downtown Hub",
            Capacity = 40,
            Attendees = ["jordan@example.com", "sam@example.com"]
        },
        new()
        {
            Id = 2,
            Title = "Charity 5K Fun Run",
            Description = "Morning run supporting local youth programs.",
            Date = DateTime.Today.AddDays(21),
            Location = "Riverside Park",
            Capacity = 120,
            Attendees = ["alex@example.com"]
        },
        new()
        {
            Id = 3,
            Title = "Design Systems Workshop",
            Description = "Hands-on session for reusable UI components.",
            Date = DateTime.Today.AddDays(5),
            Location = "Innovation Lab",
            Capacity = 25,
            Attendees = []
        }
    ];

    public IReadOnlyList<EventItem> GetEvents() => _events.OrderBy(e => e.Date).ToList();

    public EventItem? GetById(int id) => _events.FirstOrDefault(e => e.Id == id);

    public bool RegisterAttendee(int eventId, string email, string displayName)
    {
        var evt = GetById(eventId);
        if (evt is null || evt.IsFull) return false;

        var normalized = email.Trim().ToLowerInvariant();
        if (evt.Attendees.Any(a => a.Equals(normalized, StringComparison.OrdinalIgnoreCase)))
        {
            return true; // already registered — idempotent success
        }

        evt.Attendees.Add(normalized);
        return true;
    }

    public bool MarkAttendance(int eventId, string email)
    {
        var evt = GetById(eventId);
        if (evt is null) return false;
        var normalized = email.Trim().ToLowerInvariant();
        if (!evt.Attendees.Contains(normalized, StringComparer.OrdinalIgnoreCase))
        {
            evt.Attendees.Add(normalized);
        }
        return true;
    }

    public void UpdateEvent(EventItem updated)
    {
        var existing = GetById(updated.Id);
        if (existing is null) return;
        existing.Title = updated.Title.Trim();
        existing.Description = updated.Description.Trim();
        existing.Date = updated.Date;
        existing.Location = updated.Location.Trim();
        existing.Capacity = updated.Capacity;
    }
}
