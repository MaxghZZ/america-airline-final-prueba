namespace AmericanAirlines.FleetManagement.u12345.Fleet.Interfaces.Rest.Resources;

public record AircraftResource(
    int Id,
    string TailNumber,
    string Model, 
    PeriodResource MaintenancePeriod ,
    string OperationalStatus,
    int? ActiveFlightId
    );
    
    
public record PeriodResource (DateTime StartDate, DateTime EndDate);

// recibe los datos de la respuesta sin auditoria