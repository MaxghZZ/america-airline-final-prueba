using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u12345.FlightOperations.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyFlightOperationsConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Flight>(flight =>
        {
            flight.HasKey(f => f.Id);

            flight.Property(f => f.Id)
                .ValueGeneratedOnAdd();

            flight.Property(f => f.AircraftId)
                .IsRequired();

            flight.Property(f => f.FlightNumber)
                .IsRequired()
                .HasMaxLength(200);

            flight.Property(f => f.PassengerCount)
                .IsRequired();

            flight.Property(f => f.FlightStatus)
                .HasConversion<string>()
                .IsRequired();

            flight.Property(f => f.DepartureTime)
                .IsRequired();

            flight.Ignore(f => f.DomainEvents);
        });
    }
}