using AmericanAirlines.FleetManagement.u12345.Fleet.Application.Acl;
using AmericanAirlines.FleetManagement.u12345.Fleet.Application.Internal.QueryServices;
using AmericanAirlines.FleetManagement.u12345.Fleet.Application.QueryServices;
using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Repositories;
using AmericanAirlines.FleetManagement.u12345.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using AmericanAirlines.FleetManagement.u12345.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using AmericanAirlines.FleetManagement.u12345.Fleet.Interfaces.Acl;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Application.CommandServices;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Application.Internal.CommandServices;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Domain.Repositories;
using AmericanAirlines.FleetManagement.u12345.FlightOperations.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using AmericanAirlines.FleetManagement.u12345.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Cortex.Mediator.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;


// =====================================



// =====================================
var builder = WebApplication.CreateBuilder(args);
// =====================================


// Fleet ACL
builder.Services.AddScoped<IFleetContextFacade, FleetContextFacade>();

// Flight Operations
builder.Services.AddScoped<IFlightRepository, FlightRepository>();
builder.Services.AddScoped<IFlightCommandService, FlightCommandService>();

// Event handling
builder.Services.AddCortexMediator([typeof(Program)]);

// ========================
// Controllers and API documentation
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Database and initial data
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Database connection string is not configured.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(connectionString)
        .UseAsyncSeeding(async (context, _, cancellationToken) =>
        {
            await AircraftSeeder.SeedAsync(context, cancellationToken);
        })
);
// Fleet dependencies
builder.Services.AddScoped<IAircraftRepository, AircraftRepository>();
builder.Services.AddScoped<IAircraftQueryService, AircraftQueryService>();
// ========================



// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// ========================
// Apply migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();
}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
// ========================


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();