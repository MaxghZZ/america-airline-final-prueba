using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u12345.Fleet.Interfaces.Rest.Resources;

namespace AmericanAirlines.FleetManagement.u12345.Fleet.Interfaces.Rest.Transform;

public class AircraftResourceFromEntityAssembler
{
    public static AircraftResource ToResourceFromEntity(Aircraft aircraft){
    
        return new AircraftResource(
            aircraft.Id,
            aircraft.TailNumber,
            aircraft.Model,
            new PeriodResource(
                aircraft.MaintenancePeriod.StartDate,
                aircraft.MaintenancePeriod.EndDate
            ),
            aircraft.OperationalStatus.ToString(),
            aircraft.ActiveFlightId
        );
        
    }
}