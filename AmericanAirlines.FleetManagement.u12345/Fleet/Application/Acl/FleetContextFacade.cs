using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Model.ValueObjects;
using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Repositories;
using AmericanAirlines.FleetManagement.u12345.Fleet.Interfaces.Acl;

namespace AmericanAirlines.FleetManagement.u12345.Fleet.Application.Acl;

public class FleetContextFacade(
    IAircraftRepository aircraftRepository
) : IFleetContextFacade
{
    public async Task<AircraftAvailability?> GetAircraftAvailability(
        int aircraftId,
        CancellationToken cancellationToken)
    {
        var aircraft = await aircraftRepository.FindByIdAsNoTrackingAsync(
            aircraftId,
            cancellationToken
        );

        if (aircraft is null)
        {
            return null;
        }

        return new AircraftAvailability(
            aircraft.OperationalStatus == EOperationalStatus.MaintenanceRequired,
            aircraft.IsReadyForFlight()
        );
    }
}