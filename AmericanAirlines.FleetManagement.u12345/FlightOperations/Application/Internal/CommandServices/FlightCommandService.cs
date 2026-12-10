using AmericanAirlines.FleetManagement.u12345.Fleet.Interfaces.Acl;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Application.CommandServices;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Commands;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Events;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Repositories;
using AmericanAirlines.FleetManagement.u12345.Shared.Application.Model;
using AmericanAirlines.FleetManagement.u12345.Shared.Domain.Model.Errors;
using AmericanAirlines.FleetManagement.u12345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Cortex.Mediator;

namespace AmericanAirlines.FleetManagement.u12345.FlightOperations.Application.Internal.CommandServices;

public class FlightCommandService(
    IFlightRepository flightRepository,
    IFleetContextFacade fleetContextFacade,
    AppDbContext context,
    IMediator mediator
) : IFlightCommandService
{
    public async Task<Result<Flight>> Handle(
        CreateFlightCommand command,
        CancellationToken cancellationToken)
    {
        if (command.DepartureTime > DateTime.UtcNow)
        {
            return Result<Flight>.Failure(
                Error.Validation(
                    "Flight.InvalidDepartureTime",
                    "Departure time cannot be in the future."
                )
            );
        }

        await using var transaction = await context.Database
            .BeginTransactionAsync(cancellationToken);

        var availability = await fleetContextFacade.GetAircraftAvailability(
            command.AircraftId,
            cancellationToken
        );

        if (availability is null)
        {
            return Result<Flight>.Failure(
                Error.NotFound("Aircraft.NotFound", "Aircraft not found.")
            );
        }

        if (availability.RequiresMaintenance)
        {
            return Result<Flight>.Failure(
                Error.Validation(
                    "Aircraft.MaintenanceRequired",
                    "Aircraft requires maintenance"
                )
            );
        }

        if (!availability.IsReadyForFlight)
        {
            return Result<Flight>.Failure(
                Error.Conflict(
                    "Aircraft.AlreadyInFlight",
                    "Aircraft already has an active flight."
                )
            );
        }

        var flight = new Flight(command);

        await flightRepository.AddAsync(flight, cancellationToken);

        // Save first to obtain the generated FlightId.
        await context.SaveChangesAsync(cancellationToken);

        var flightDispatchedEvent = new FlightDispatchedEvent(
            flight.AircraftId,
            flight.Id,
            flight.DepartureTime
        );

        await mediator.PublishAsync(flightDispatchedEvent, cancellationToken);

        // Save the aircraft change made by the event handler.
        await context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return Result<Flight>.Success(flight);
    }
}