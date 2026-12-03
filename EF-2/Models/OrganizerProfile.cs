using System.ComponentModel.DataAnnotations;

namespace EntityFrameworkApp.Models;

public class OrganizerProfile
{
    public int OrganizerProfileId { get; set; }

    [MaxLength(1000)]
    public string? Bio { get; set; }

    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = null!;
}
