using System.ComponentModel.DataAnnotations;

namespace EntityFrameworkApp.Models;

public class Badge
{
    public int BadgeId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; } = null!;
}
