using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Commands;
using AmericanAirlines.FleetManagement.u12345.Shared.Application.Model;

namespace AmericanAirlines.FleetManagement.u12345.FlightOperations.Application.CommandServices;

public interface IFlightCommandService
{
    Task<Result<Flight>> Handle(
        CreateFlightCommand command,
        CancellationToken cancellationToken
    );
}