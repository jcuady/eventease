using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class RegistrationModel
{
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be 2–80 characters")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Select an event")]
    [Range(1, int.MaxValue, ErrorMessage = "Select an event")]
    public int EventId { get; set; }

    [Required(ErrorMessage = "Ticket type is required")]
    public string TicketType { get; set; } = "General";

    [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the terms")]
    public bool AcceptTerms { get; set; }
}
