using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u12345.Shared.Domain.Repositories;

namespace AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Repositories;

public interface IFlightRepository : IBaseRepository<Flight>
{
}