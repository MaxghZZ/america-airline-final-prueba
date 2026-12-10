using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Repositories;
using AmericanAirlines.FleetManagement.u12345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using AmericanAirlines.FleetManagement.u12345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace AmericanAirlines.FleetManagement.u12345.FlightOperations.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class FlightRepository(AppDbContext context)
    : BaseRepository<Flight>(context), IFlightRepository
{
    
}