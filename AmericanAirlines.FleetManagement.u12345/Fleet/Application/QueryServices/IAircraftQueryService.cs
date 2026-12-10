using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Model.Queries;

namespace AmericanAirlines.FleetManagement.u12345.Fleet.Application.QueryServices;

public interface IAircraftQueryService
{
    Task<IEnumerable<Aircraft>> Handle(
        GetAllAircraftsQuery query,
        CancellationToken cancellationToken
    );

}