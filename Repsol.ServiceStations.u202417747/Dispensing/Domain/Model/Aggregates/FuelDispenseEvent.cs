using Repsol.ServiceStations.u202417747.Shared.Domain.Model;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.Commands;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.ValueObjects;
namespace Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.Aggregates;

/// <summary>Represents a validated fuel dispense operation and its calculated charge.</summary>
/// <remarks>Post-exam comparison prepared with ChatGPT for Kevin Salazar Marquina.</remarks>
public sealed class FuelDispenseEvent : AuditableEntity
{
    public Guid DispenseId { get; private set; }
    public int PumpStationId { get; private set; }
    public decimal VolumeInLiters { get; private set; }
    public decimal UnitPricePerLiter { get; private set; }
    public string AttendantCode { get; private set; } = string.Empty;
    public EDispenseStatus DispenseStatus { get; private set; }
    public DateTime StartedAt { get; private set; }
    public decimal TotalAmountCharged => Math.Round(VolumeInLiters * UnitPricePerLiter, 2);

    private FuelDispenseEvent() { }

    public FuelDispenseEvent(CreateFuelDispenseEventCommand command)
    {
        if (command.PumpStationId <= 0) throw new ArgumentException("Invalid pump station id");
        if (command.VolumeInLiters <= 0) throw new ArgumentException("Volume must be greater than zero");
        if (command.UnitPricePerLiter <= 0) throw new ArgumentException("Price must be greater than zero");
        if (string.IsNullOrWhiteSpace(command.AttendantCode) || command.AttendantCode.Length > 16)
            throw new ArgumentException("Invalid attendant code");
        if (!Enum.IsDefined(command.DispenseStatus)) throw new ArgumentException("Invalid dispense status");
        if (command.StartedAt > DateTime.UtcNow) throw new ArgumentException("StartedAt cannot be in the future");
        DispenseId = Guid.NewGuid();
        PumpStationId = command.PumpStationId;
        VolumeInLiters = command.VolumeInLiters;
        UnitPricePerLiter = command.UnitPricePerLiter;
        AttendantCode = command.AttendantCode;
        DispenseStatus = command.DispenseStatus;
        StartedAt = command.StartedAt;
    }
}
