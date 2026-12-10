namespace AmericanAirlines.FleetManagement.u12345.Fleet.Interfaces.Acl;

public interface IFleetContextFacade
{
    Task<AircraftAvailability?> GetAircraftAvailability(
        int aircraftId,
        CancellationToken cancellationToken
    );
}

public record AircraftAvailability(
    bool RequiresMaintenance,
    bool IsReadyForFlight
);
