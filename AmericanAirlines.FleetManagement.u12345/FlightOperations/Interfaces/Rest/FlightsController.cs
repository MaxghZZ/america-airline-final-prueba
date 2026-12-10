using System.Globalization;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Application.CommandServices;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Commands;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.ValueObjects;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Interfaces.Rest.Resources;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Interfaces.Rest.Transform;
using AmericanAirlines.FleetManagement.u12345.Shared.Domain.Model.Errors;
using Microsoft.AspNetCore.Mvc;

namespace AmericanAirlines.FleetManagement.u12345.FlightOperations.Interfaces.Rest;

[ApiController]
[Route("api/v1/flights")]
[Produces("application/json")]
[Tags("Flights")]
public class FlightsController(
    IFlightCommandService flightCommandService
) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(FlightResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateFlight(
        [FromBody] CreateFlightResource resource,
        CancellationToken cancellationToken)
    {
        if (!DateTime.TryParseExact(
                resource.DepartureTime,
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out var departureTime))
        {
            return BadRequest("DepartureTime must use yyyy-MM-dd HH:mm:ss.");
        }

        if (!Enum.TryParse<EFlightStatus>(
                resource.FlightStatus,
                out var flightStatus) ||
            !Enum.IsDefined(flightStatus) ||
            flightStatus.ToString() != resource.FlightStatus)
        {
            return BadRequest("Invalid flight status.");
        }

        var command = new CreateFlightCommand(
            resource.AircraftId,
            resource.FlightNumber,
            resource.PassengerCount,
            flightStatus,
            departureTime
        );

        var result = await flightCommandService.Handle(
            command,
            cancellationToken
        );

        if (result.IsFailure)
        {
            return result.DomainError.Type switch
            {
                EErrorType.NotFound => NotFound(result.DomainError.Message),
                EErrorType.Conflict => Conflict(result.DomainError.Message),
                _ => BadRequest(result.DomainError.Message)
            };
        }

        var response = FlightResourceFromEntityAssembler
            .ToResourceFromEntity(result.Value!);

        return StatusCode(StatusCodes.Status201Created, response);
    }
}