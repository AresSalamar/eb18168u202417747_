using Repsol.ServiceStations.u202417747.Stations.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202417747.Stations.Interfaces.REST.Resources;
namespace Repsol.ServiceStations.u202417747.Stations.Interfaces.REST.Transform;

public static class FuelPumpStationResourceFromEntityAssembler
{
    public static FuelPumpStationResource ToResourceFromEntity(FuelPumpStation entity) =>
        new(entity.Id, entity.SerialCode, entity.NozzleStandard,
            entity.CalibrationWindow.StartDate, entity.CalibrationWindow.EndDate,
            entity.ActiveDispenseId, entity.AvailabilityState.ToString());
}
