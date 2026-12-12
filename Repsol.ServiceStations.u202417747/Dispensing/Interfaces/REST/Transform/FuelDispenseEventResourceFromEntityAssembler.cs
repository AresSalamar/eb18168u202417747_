using System.Globalization;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.Aggregates;
using Repsol.ServiceStations.u202417747.Dispensing.Interfaces.REST.Resources;
namespace Repsol.ServiceStations.u202417747.Dispensing.Interfaces.REST.Transform;

public static class FuelDispenseEventResourceFromEntityAssembler
{
    public static FuelDispenseEventResource ToResourceFromEntity(FuelDispenseEvent entity) =>
        new(entity.Id, entity.PumpStationId, entity.VolumeInLiters, entity.UnitPricePerLiter,
            entity.TotalAmountCharged, entity.AttendantCode, entity.DispenseStatus.ToString(),
            entity.StartedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
}
