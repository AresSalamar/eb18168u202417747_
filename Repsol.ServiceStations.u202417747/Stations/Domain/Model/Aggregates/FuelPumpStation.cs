using Repsol.ServiceStations.u202417747.Shared.Domain.Model;
using Repsol.ServiceStations.u202417747.Stations.Domain.Model.ValueObjects;
namespace Repsol.ServiceStations.u202417747.Stations.Domain.Model.Aggregates;

public sealed class FuelPumpStation : AuditableEntity
{
    public string SerialCode { get; private set; } = string.Empty;
    public string NozzleStandard { get; private set; } = string.Empty;
    public DateRange CalibrationWindow { get; private set; } = null!;
    public Guid? ActiveDispenseId { get; private set; }
    public EAvailabilityState AvailabilityState =>
        CalibrationWindow.Contains(DateOnly.FromDateTime(DateTime.UtcNow))
            ? EAvailabilityState.Operational : EAvailabilityState.CalibrationDue;

    private FuelPumpStation() { }

    public FuelPumpStation(int id, string serialCode, string nozzleStandard, DateRange calibrationWindow)
    {
        if (string.IsNullOrWhiteSpace(serialCode) || serialCode.Length > 24)
            throw new ArgumentException("Invalid serial code");
        if (string.IsNullOrWhiteSpace(nozzleStandard) || nozzleStandard.Length > 20)
            throw new ArgumentException("Invalid nozzle standard");
        Id = id;
        SerialCode = serialCode;
        NozzleStandard = nozzleStandard;
        CalibrationWindow = calibrationWindow;
    }

    public bool CanAcceptDispense() => ActiveDispenseId is null;

    public void StartDispense(Guid dispenseId)
    {
        if (ActiveDispenseId == dispenseId) return;
        if (!CanAcceptDispense()) throw new InvalidOperationException("Fuel pump station is busy");
        ActiveDispenseId = dispenseId;
    }
}
