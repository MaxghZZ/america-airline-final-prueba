using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Repositories;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Events;
using AmericanAirlines.FleetManagement.u12345.Shared.Application.Internal.EventHandlers;

namespace AmericanAirlines.FleetManagement.u12345.Fleet.Application.Internal.EventHandlers;

public class FlightDispatchedEventHandler(
    IAircraftRepository aircraftRepository
) : IEventHandler<FlightDispatchedEvent>
{
    public async Task Handle(
        FlightDispatchedEvent domainEvent,
        CancellationToken cancellationToken)
    {
        var aircraft = await aircraftRepository.FindByIdAsync(
            domainEvent.AircraftId,
            cancellationToken
        );

        if (aircraft is null)
        {
            throw new InvalidOperationException("Aircraft not found.");
        }

        aircraft.AssignFlight(domainEvent.FlightId);
    }
}