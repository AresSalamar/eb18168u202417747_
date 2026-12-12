namespace Repsol.ServiceStations.u202417747.Dispensing.Interfaces.REST.Resources;

public sealed record FuelDispenseEventResource(int Id, int PumpStationId, decimal VolumeInLiters,
    decimal UnitPricePerLiter, decimal TotalAmountCharged, string AttendantCode, string DispenseStatus, string StartedAt);
