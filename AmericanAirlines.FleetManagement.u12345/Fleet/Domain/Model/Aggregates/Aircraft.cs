using AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Model.ValueObjects;
using AmericanAirlines.FleetManagement.u12345.Shared.Domain.Model.Aggregates.Internal;

namespace AmericanAirlines.FleetManagement.u12345.Fleet.Domain.Model.Aggregates;

public partial class Aircraft : AggregateRoot
{
    public int Id {get; set;}
    public string TailNumber { get; private set; } = string.Empty;
    public string Model {get; private set;}   = string.Empty;
    public Period MaintenancePeriod { get; private set; } = null!;
    public int? ActiveFlightId {get; private set;}

    public EOperationalStatus OperationalStatus =>
        DateTime.UtcNow.Date >= MaintenancePeriod.StartDate.Date &&
        DateTime.UtcNow.Date <= MaintenancePeriod.EndDate.Date
            ? EOperationalStatus.Available
            : EOperationalStatus.MaintenanceRequired;

    private Aircraft()
    { }
        
    public Aircraft(
        string tailNumber, 
        string model,
        Period maintenancePeriod)
        {
            TailNumber = tailNumber;
            Model = model;
            MaintenancePeriod = maintenancePeriod;
        }
    
    public bool IsReadyForFlight()
    {
        return ActiveFlightId is null;
    }
    
    public void AssignFlight(int flightId)
    {
        if (ActiveFlightId == flightId)
        {
            return;
        }
    
        if (ActiveFlightId is not null)
        {
            throw new InvalidOperationException(
                "The aircraft already has an active flight."
            );
        }
    
        ActiveFlightId = flightId;
    }

}