using System.Globalization;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.Commands;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Model.ValueObjects;
using Repsol.ServiceStations.u202417747.Dispensing.Interfaces.REST.Resources;
namespace Repsol.ServiceStations.u202417747.Dispensing.Interfaces.REST.Transform;

public static class CreateFuelDispenseEventCommandFromResourceAssembler
{
    public static CreateFuelDispenseEventCommand ToCommandFromResource(CreateFuelDispenseEventResource resource)
    {
        if (string.IsNullOrWhiteSpace(resource.DispenseStatus) || resource.DispenseStatus.Length > 20 ||
            !Enum.GetNames<EDispenseStatus>().Any(x => x.Equals(resource.DispenseStatus, StringComparison.OrdinalIgnoreCase)) ||
            !Enum.TryParse<EDispenseStatus>(resource.DispenseStatus, true, out var status))
            throw new ArgumentException("Invalid dispense status");
        if (!DateTime.TryParseExact(resource.StartedAt, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var startedAt))
            throw new ArgumentException("Invalid StartedAt format");
        return new(resource.PumpStationId, resource.VolumeInLiters, resource.UnitPricePerLiter,
            resource.AttendantCode, status, startedAt);
    }
}
