namespace AmericanAirlines.FleetManagement.u12345.FlightOperations.Interfaces.Rest.Resources;

public record CreateFlightResource(
    int AircraftId,
    string FlightNumber,
    int PassengerCount,
    string FlightStatus,
    string DepartureTime
);