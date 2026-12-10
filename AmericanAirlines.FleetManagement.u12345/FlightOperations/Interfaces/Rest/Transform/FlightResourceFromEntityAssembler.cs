using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Interfaces.Rest.Resources;

namespace AmericanAirlines.FleetManagement.u12345.FlightOperations.Interfaces.Rest.Transform;

public class FlightResourceFromEntityAssembler
{
    public static FlightResource ToResourceFromEntity(Flight flight)
    {
        return new FlightResource(
            flight.Id,
            flight.AircraftId,
            flight.FlightNumber,
            flight.PassengerCount,
            flight.FlightStatus.ToString(),
            flight.DepartureTime
        );
    }
}