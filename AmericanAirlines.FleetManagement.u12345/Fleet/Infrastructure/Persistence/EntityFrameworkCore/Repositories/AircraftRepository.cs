using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Repositories;
using AmericanAirlines.FleetManagement.u12345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using AmericanAirlines.FleetManagement.u12345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace AmericanAirlines.FleetManagement.u12345.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class AircraftRepository(AppDbContext context)
    : BaseRepository<Aircraft>(context), IAircraftRepository
{
}