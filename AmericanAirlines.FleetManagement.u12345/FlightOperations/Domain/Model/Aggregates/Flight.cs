using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Commands;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.ValueObjects;
using AmericanAirlines.FleetManagement.u12345.Shared.Domain.Model.Aggregates.Internal;

namespace AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Aggregates;

// datos de vuelo y auditoria, separados con partial
public partial class Flight: AggregateRoot
{
    public int Id { get; private set; }
    public int AircraftId { get; private set; }
    public string FlightNumber { get; private set; }
    public int PassengerCount { get; private set; }
    public EFlightStatus FlightStatus { get; private set; }
    public DateTime DepartureTime { get; private set; }
    
    private Flight()
    {
        
    }
    
    public Flight(CreateFlightCommand command) 
    {
        AircraftId = command.AircraftId;
        FlightNumber = command.FlightNumber;
        PassengerCount = command.PassengerCount;
        FlightStatus = command.FlightStatus;
        DepartureTime = command.DepartureTime;
        
    }
}