using AmericanAirlines.FleetManagement.u12345.Shared.Domain.Model.Entities;

namespace AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Model.Aggregates;

public partial class Aircraft : IAuditableEntity
{
public DateTimeOffset? CreatedAt { get; set; }
public DateTimeOffset? UpdatedAt { get; set; }
}