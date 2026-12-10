using AmericanAirlines.FleetManagement.u12345.Fleet.Application.QueryServices;
using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Model.Queries;
using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Repositories;

namespace AmericanAirlines.FleetManagement.u12345.Fleet.Application.Internal.QueryServices;

public class AircraftQueryService(IAircraftRepository aircraftRepository ):
    IAircraftQueryService
{
    public async Task<IEnumerable<Aircraft>> Handle(
        GetAllAircraftsQuery query,
        CancellationToken cancellationToken
    )
    {
        return await aircraftRepository.ListAsNoTrackingAsync(cancellationToken);
        // para leer los aviones sin que EF Core los siga para modificarlos.
    }
}