using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u12345.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

public static class AircraftSeeder
{
    public static async Task SeedAsync(
        DbContext context,
        CancellationToken cancellationToken = default)
    {
        var aircrafts = new[]
        {
            new Aircraft(
                "N901AA",
                "Boeing 787-9 Dreamliner",
                new Period(
                    new DateTime(2026, 1, 1),
                    new DateTime(2027, 12, 31)
                )
            ) { Id = 1 },

            new Aircraft(
                "N902AA",
                "Airbus A321neo",
                new Period(
                    new DateTime(2026, 2, 15),
                    new DateTime(2029, 6, 30)
                )
            ) { Id = 2 },

            new Aircraft(
                "N903AA",
                "Boeing 777-300ER",
                new Period(
                    new DateTime(2026, 3, 1),
                    new DateTime(2028, 10, 15)
                )
            ) { Id = 3 },

            new Aircraft(
                "N904AA",
                "Boeing 737 MAX 8",
                new Period(
                    new DateTime(2026, 5, 10),
                    new DateTime(2030, 5, 10)
                )
            ) { Id = 4 },

            new Aircraft(
                "N905AA",
                "Airbus A319-100",
                new Period(
                    new DateTime(2026, 7, 1),
                    new DateTime(2031, 7, 1)
                )
            ) { Id = 5 }
        };

        foreach (var aircraft in aircrafts)
        {
            var exists = await context.Set<Aircraft>()
                .AnyAsync(a => a.Id == aircraft.Id, cancellationToken);

            if (!exists)
            {
                await context.Set<Aircraft>()
                    .AddAsync(aircraft, cancellationToken);
            }
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}