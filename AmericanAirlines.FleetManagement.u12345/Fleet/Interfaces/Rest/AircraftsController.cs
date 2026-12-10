using AmericanAirlines.FleetManagement.u12345.Fleet.Application.QueryServices;
using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Model.Queries;
using AmericanAirlines.FleetManagement.u12345.Fleet.Interfaces.Rest.Resources;
using AmericanAirlines.FleetManagement.u12345.Fleet.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;

namespace AmericanAirlines.FleetManagement.u12345.Fleet.Interfaces.Rest;


[ApiController]
[Route("api/v1/aircrafts")]
[Produces("application/json")]
[Tags("Aircrafts")]  
public class AircraftsController(IAircraftQueryService aircraftsQueryService)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AircraftResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAircrafts(CancellationToken cancellationToken){
        
        var query = new GetAllAircraftsQuery();
        
                var aircrafts = await aircraftsQueryService.Handle(query, cancellationToken);
        
                var resources = aircrafts.Select(
                    AircraftResourceFromEntityAssembler.ToResourceFromEntity);
        
                return Ok(resources);
    }
        
    
}

