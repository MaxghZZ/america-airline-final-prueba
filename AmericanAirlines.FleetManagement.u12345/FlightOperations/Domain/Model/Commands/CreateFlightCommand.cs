using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.ValueObjects;

namespace AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Commands;

public record CreateFlightCommand(
    int AircraftId,
    string FlightNumber,
    int PassengerCount,
    EFlightStatus FlightStatus,
    DateTime DepartureTime
);