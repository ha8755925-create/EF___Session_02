using Microsoft.EntityFrameworkCore;

using var context = new EventHubContext();

if (!context.Organizers.Any())
{
    var organizer = new Organizer
    {
        Name = "Ahmed Ali",
        CompanyName = "Cairo Events Co.",
        IsVerified = true,
        Profile = new OrganizerProfile
        {
            Biography = "Organizing tech events since 2015.",
            Website = "https://cairoevents.example.com",
            LogoUrl = "logos/cairo-events.png"
        }
    };

    organizer.Events.Add(new Event
    {
        Title = "EF Core Workshop",
        Description = "A hands-on workshop about EF Core.",
        StartDate = new DateTime(2027, 1, 15, 10, 0, 0),
        MaxAttendees = 100
    });

    var attendee = new Attendee
    {
        FullName = "Sara Hassan",
        Email = "sara@email.com",
        Street = "10 Tahrir St",
        City = "Cairo",
        Country = "Egypt",
        PostalCode = "11511",
        Badge = new Badge { BadgeNumber = 1001, Tier = BadgeTier.VIP }
    };

    context.Organizers.Add(organizer);
    context.Attendees.Add(attendee);
    context.SaveChanges();
}

Console.WriteLine($"Organizers: {context.Organizers.Count()}");
Console.WriteLine($"Profiles:   {context.OrganizerProfiles.Count()}");
Console.WriteLine($"Events:     {context.Events.Count()}");
Console.WriteLine($"Attendees:  {context.Attendees.Count()}");
Console.WriteLine($"Badges:     {context.Badges.Count()}");

var a = context.Attendees.Include(x => x.Badge).First();
Console.WriteLine($"{a.FullName} | {a.FullAddress} | Badge #{a.Badge!.BadgeNumber} ({a.Badge.Tier})");
