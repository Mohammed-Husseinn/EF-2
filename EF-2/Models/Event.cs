using System.ComponentModel.DataAnnotations;

namespace EntityFrameworkApp.Models;

public class Event
{
    public int EventId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public DateTime StartsAt { get; set; }

    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = null!;
}
