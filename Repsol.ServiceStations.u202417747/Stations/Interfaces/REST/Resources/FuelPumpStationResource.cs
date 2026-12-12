namespace Repsol.ServiceStations.u202417747.Stations.Interfaces.REST.Resources;

public sealed record FuelPumpStationResource(int Id, string SerialCode, string NozzleStandard,
    DateOnly StartDate, DateOnly EndDate, Guid? ActiveDispenseId, string AvailabilityState);
