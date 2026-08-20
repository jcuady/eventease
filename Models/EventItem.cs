namespace EventEase.Models;

public class EventItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Today.AddDays(7);
    public string Location { get; set; } = string.Empty;
    public int Capacity { get; set; } = 50;
    public List<string> Attendees { get; set; } = new();

    public int SpotsRemaining => Math.Max(0, Capacity - Attendees.Count);
    public bool IsFull => Attendees.Count >= Capacity;
}
