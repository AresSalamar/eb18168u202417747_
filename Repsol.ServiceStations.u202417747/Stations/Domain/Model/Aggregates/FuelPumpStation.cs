using Repsol.ServiceStations.u202417747.Shared.Domain.Model;
using Repsol.ServiceStations.u202417747.Stations.Domain.Model.ValueObjects;
namespace Repsol.ServiceStations.u202417747.Stations.Domain.Model.Aggregates;

/// <summary>Represents a fuel pump station and its calibration and occupancy invariants.</summary>
/// <remarks>Post-exam comparison prepared with ChatGPT for Kevin Salazar Marquina.</remarks>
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

    /// <summary>Checks whether the station is free.</summary>
    /// <returns>True when no active dispense exists.</returns>
    public bool CanAcceptDispense() => ActiveDispenseId is null;

    /// <summary>Records the active dispense without repeating an already applied event.</summary>
    /// <param name="dispenseId">Identifier of the dispense event.</param>
    public void StartDispense(Guid dispenseId)
    {
        if (ActiveDispenseId == dispenseId) return;
        if (!CanAcceptDispense()) throw new InvalidOperationException("Fuel pump station is busy");
        ActiveDispenseId = dispenseId;
    }
}
