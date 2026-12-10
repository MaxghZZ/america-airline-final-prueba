using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u12345.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyFleetConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Aircraft>(aircraft =>
        {
            aircraft.HasKey(a => a.Id);
            aircraft.Property(a => a.Id)
                .ValueGeneratedOnAdd();
            
            aircraft.Property(a => a.TailNumber)
                .IsRequired()
                .HasMaxLength(200);
            
            aircraft.Property(a => a.Model)
                .IsRequired()
                .HasMaxLength(200);
            
            aircraft.Ignore(a => a.OperationalStatus);
            
            aircraft.OwnsOne(a => a.MaintenancePeriod, period =>
            {
                period.WithOwner().HasForeignKey("AircraftId");
                period.Property<int>("AircraftId").HasColumnName("id");

                period.Property(p => p.StartDate).IsRequired();
                period.Property(p => p.EndDate).IsRequired();
            });
            
            aircraft.Navigation(a => a.MaintenancePeriod).IsRequired();

            aircraft.Ignore(a => a.DomainEvents);
            
        });
    }
}