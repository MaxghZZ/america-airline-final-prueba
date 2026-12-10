using AmericanAirlines.FleetManagement.u12345.Shared.Domain.Model.Events;

namespace AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Events;

public record FlightDispatchedEvent(
    int AircraftId,
    int FlightId,
    DateTime DepartureTime
) : IEvent;