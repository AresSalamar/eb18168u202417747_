namespace Repsol.ServiceStations.u202417747.Dispensing.Interfaces.REST.Resources;

public sealed record CreateFuelDispenseEventResource(int PumpStationId, decimal VolumeInLiters,
    decimal UnitPricePerLiter, string AttendantCode, string DispenseStatus, string StartedAt);
