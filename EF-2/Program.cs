using EntityFrameworkApp.Data;
using EntityFrameworkApp.Models;
using Microsoft.EntityFrameworkCore;

var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
    ?? "Server=.;Database=EntityFrameworkAppDb;Trusted_Connection=True;TrustServerCertificate=True;";

var options = new DbContextOptionsBuilder<EventContext>()
    .UseSqlServer(connectionString)
    .Options;

using var context = new EventContext(options);
context.Database.EnsureCreated();

var organizer = new Organizer
{
    Name = "Contoso Events",
    CompanyName = "Contoso Ltd.",
    Profile = new OrganizerProfile { Bio = "Community event organizer" }
};
organizer.Events.Add(new Event
{
    Title = "Entity Framework Conference",
    StartsAt = DateTime.UtcNow.AddDays(30)
});

var attendee = new Attendee
{
    FullName = "Ada Lovelace",
    Email = "ada@example.com",
    Street = "1 Analytical Engine Way",
    City = "London",
    Country = "United Kingdom",
    PostalCode = "W1A 1AA",
    Badge = new Badge { Code = "BADGE-001" }
};

context.AddRange(organizer, attendee);
context.SaveChanges();

Console.WriteLine($"Created event organizer: {organizer.Name}");
Console.WriteLine($"Attendee address: {attendee.FullAddress}");
Console.WriteLine($"Badge code: {attendee.Badge!.Code}");
