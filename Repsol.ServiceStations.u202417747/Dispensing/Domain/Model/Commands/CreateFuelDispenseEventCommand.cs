using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.ValueObjects;
namespace Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.Commands;

public sealed record CreateFuelDispenseEventCommand(int PumpStationId, decimal VolumeInLiters,
    decimal UnitPricePerLiter, string AttendantCode, EDispenseStatus DispenseStatus, DateTime StartedAt);
