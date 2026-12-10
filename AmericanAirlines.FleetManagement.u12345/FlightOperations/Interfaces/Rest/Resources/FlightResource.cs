namespace AmericanAirlines.FleetManagement.u12345.FlightOperations.Interfaces.Rest.Resources;

public record FlightResource(
    int Id,
    int AircraftId,
    string FlightNumber,
    int PassengerCount,
    string FlightStatus,
    DateTime DepartureTime
);