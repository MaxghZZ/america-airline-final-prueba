using AmericanAirlines.FleetManagement.u12345.Shared.Domain.Model.Entities;
namespace AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Aggregates;

public partial class Flight: IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}